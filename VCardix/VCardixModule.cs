using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Forms;
// TS Modules
using static VCardix.TSModules;

namespace VCardix
{
    internal class VCardixModule
    {
        // VCARD VERSION
        // ======================================================================================================
        public enum VCardVersion { [Description("2.1")] V21, [Description("3.0")] V30, [Description("4.0")] V40 }
        public VCardVersion CurrentVersion { get; set; } = VCardVersion.V30;
        internal const long MaxFileBytes = 64L * 1024 * 1024;
        internal const int MaxContacts = 50000;
        internal const int MaxPhotoBytes = 16 * 1024 * 1024;
        internal const long MaxPhotoPixels = 16000000;
        private const int MaxFieldChars = 1024 * 1024;
        private const int MaxLogicalChars = 24 * 1024 * 1024;
        private const int MaxProperties = 1024;
        private const long MaxModelChars = 64L * 1024 * 1024;

        private static Exception LimitError() => MarkInputError(new InvalidDataException("Input limit exceeded."), "vcerr_input_limit");
        private static Exception PhotoError() => MarkInputError(new InvalidDataException("Invalid or too large photo."), "vcerr_photo_invalid");

        private static byte[] ReadBoundedBytes(string path, long limit = MaxFileBytes)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.SequentialScan))
            {
                long length = stream.Length;
                if (length > limit) throw LimitError();
                var result = new byte[checked((int)length)];
                int offset = 0;
                while (offset < result.Length)
                {
                    int read = stream.Read(result, offset, Math.Min(65536, result.Length - offset));
                    if (read == 0) throw new IOException();
                    offset += read;
                }
                if (stream.ReadByte() != -1 || stream.Length != length) throw LimitError();
                return result;
            }
        }

        private static string ReadStrictText(string path)
        {
            byte[] bytes = ReadBoundedBytes(path);
            Encoding encoding = StrictVCardUtf8; int offset = 0;
            if (bytes.Length >= 4 && bytes[0] == 255 && bytes[1] == 254 && bytes[2] == 0 && bytes[3] == 0)
            { encoding = new UTF32Encoding(false, false, true); offset = 4; }
            else if (bytes.Length >= 4 && bytes[0] == 0 && bytes[1] == 0 && bytes[2] == 254 && bytes[3] == 255)
            { encoding = new UTF32Encoding(true, false, true); offset = 4; }
            else if (bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191) offset = 3;
            else if (bytes.Length >= 2 && bytes[0] == 255 && bytes[1] == 254)
            { encoding = new UnicodeEncoding(false, false, true); offset = 2; }
            else if (bytes.Length >= 2 && bytes[0] == 254 && bytes[1] == 255)
            { encoding = new UnicodeEncoding(true, false, true); offset = 2; }
            try
            {
                string text = encoding.GetString(bytes, offset, bytes.Length - offset);
                if (text.IndexOf('\0') >= 0) throw new DecoderFallbackException();
                return text;
            }
            catch (DecoderFallbackException ex)
            {
                throw MarkInputError(new InvalidDataException("Invalid input encoding.", ex), "vcerr_input_encoding");
            }
        }

        internal static byte[] ReadPhotoFile(string path)
        {
            byte[] bytes = ReadBoundedBytes(path, MaxPhotoBytes);
            ValidatePhotoBytes(bytes);
            return bytes;
        }

        private static void ValidatePhotoBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0 || bytes.Length > MaxPhotoBytes) throw PhotoError();
            try
            {
                using (var stream = new MemoryStream(bytes, false))
                using (var image = Image.FromStream(stream, false, false))
                {
                    Guid format = image.RawFormat.Guid;
                    if (!new[] { ImageFormat.Png.Guid, ImageFormat.Jpeg.Guid,
                        ImageFormat.Gif.Guid, ImageFormat.Bmp.Guid,
                        ImageFormat.Tiff.Guid, ImageFormat.Icon.Guid }.Contains(format))
                        throw PhotoError();
                    if (image.Width <= 0 || image.Height <= 0 || image.Width > 8192 || image.Height > 8192 ||
                        (long)image.Width * image.Height > MaxPhotoPixels) throw PhotoError();
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ExternalException || ex is OutOfMemoryException)
            { throw PhotoError(); }
        }

        internal static string ValidatePhotoBase64(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            if (value.Length > MaxLogicalChars) throw PhotoError();
            try
            {
                byte[] bytes = Convert.FromBase64String(value);
                ValidatePhotoBytes(bytes);
                return Convert.ToBase64String(bytes);
            }
            catch (FormatException) { throw PhotoError(); }
        }
        internal string UnnamedContactLabel { get; set; } = "Unnamed contact"; // Headless/emergency fallback
        private static T MarkInputError<T>(T exception, string key, params object[] arguments) where T : Exception
        {
            exception.Data["VCardix.ErrorKey"] = key;
            exception.Data["VCardix.ErrorArguments"] = arguments;
            return exception;
        }
        internal static string LocalizeInputError(Exception exception, TSGetLangs language)
        {
            Debug.WriteLine(exception);
            if (exception.Data["VCardix.ErrorKey"] is string key)
            {
                string template = language.TSReadLangs("VCardixErrors", key);
                if (!string.IsNullOrWhiteSpace(template) && template != "N/A Langs")
                {
                    try { return string.Format(template, exception.Data["VCardix.ErrorArguments"] as object[] ?? new object[0]); }
                    catch (FormatException) { }
                }
            }
            return exception.Message;
        }
        // ID-BASED FAST ACCESS DICTIONARY
        // ======================================================================================================
        private readonly Dictionary<Guid, PrefixModule> contactsById = new Dictionary<Guid, PrefixModule>();
        // PUBLIC READONLY LIST IF YOU WANT, WE WILL PROVIDE IT, WE USED DICTIONARY FOR PERFORMANCE
        // ======================================================================================================
        public IReadOnlyCollection<PrefixModule> ContactsList => contactsById.Values;
        // PREFIX
        public class PrefixModule
        {
            // UID
            public Guid Id { get; set; } = Guid.NewGuid();
            // Preserve imported properties independently of the editable fields and internal identifier.
            public string VCardUid { get; set; }
            public string VCardSourceVersion { get; set; }
            public List<string> VCardProperties { get; set; }
            public Dictionary<string, int> VCardPrimaryFields { get; set; }
            public string[] VCardOriginalValues { get; set; }
            // NAME
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string FullName => string.Join(" ", new[] { FirstName, MiddleName, LastName }.Where(p => !string.IsNullOrWhiteSpace(p)));
            // BIRTHDAY
            public DateTime? Birthday { get; set; }
            // PHONE
            public string PhoneMobile { get; set; }
            public string PhoneHome { get; set; }
            public string PhoneWork { get; set; }
            // EMAIL
            public string Email1 { get; set; }
            public string Email2 { get; set; }
            public string Email3 { get; set; }
            // OTHER INFO
            public string Address { get; set; }
            public string Organization { get; set; }
            public string Website { get; set; }
            public string Note { get; set; }
            // PHOTO
            public string PhotoBase64 { get; set; }
            // IMAGE PREFIX
            [ScriptIgnore]
            public Image PhotoImage { get { return TSImageHelper.ImageFromBase64(PhotoBase64); } }
            // IMAGE CLEAR
            public void ClearPhoto() { PhotoBase64 = null; }
            public string CurrentDisplayMember { get; set; } = "FullName";

            public bool IsDuplicateWith(PrefixModule other)
            {
                if (other == null) return false;
                bool thisUid = !string.IsNullOrWhiteSpace(VCardUid);
                bool otherUid = !string.IsNullOrWhiteSpace(other.VCardUid);
                if (thisUid && otherUid && !string.Equals(VCardUid, other.VCardUid, StringComparison.Ordinal)) return false;
                bool stableIdentity = (thisUid && otherUid) || (Id != Guid.Empty && Id == other.Id);
                bool hasContactRoute = new[] { PhoneMobile, PhoneHome, PhoneWork, Email1, Email2, Email3 }.Any(x => !string.IsNullOrWhiteSpace(x));
                if (!stableIdentity && !hasContactRoute) return false;
                if (!CardSlots(this).Select(x => x ?? "").SequenceEqual(CardSlots(other).Select(x => x ?? ""), StringComparer.Ordinal)) return false;
                return (VCardProperties ?? Enumerable.Empty<string>()).SequenceEqual(other.VCardProperties ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
            }
            public override string ToString()
            {
                switch (CurrentDisplayMember)
                {
                    case "FirstName": return FirstName ?? "";
                    case "LastName": return LastName ?? "";
                    case "PhoneMobile": return PhoneMobile ?? "";
                    case "PhoneHome": return PhoneHome ?? "";
                    case "PhoneWork": return PhoneWork ?? "";
                    default: return FullName;
                }
            }
        }
        // ADD DATA
        // ======================================================================================================
        public void AddContact(PrefixModule contact)
        {
            if (contact == null) throw new ArgumentNullException(nameof(contact));
            if (contactsById.TryGetValue(contact.Id, out var existing) && ReferenceEquals(existing, contact)) return;
            if (contactsById.Count >= MaxContacts) throw LimitError();
            ValidateContactSize(contact);
            while (contact.Id == Guid.Empty || contactsById.ContainsKey(contact.Id)) contact.Id = Guid.NewGuid();
            contactsById.Add(contact.Id, contact);
        }
        // UPDATE DATA
        // ======================================================================================================
        public bool UpdateContact(Guid id, PrefixModule updated)
        {
            if (!contactsById.ContainsKey(id)) { return false; }
            var existing = contactsById[id];
            //
            existing.FirstName = updated.FirstName;
            existing.MiddleName = updated.MiddleName;
            existing.LastName = updated.LastName;
            //
            existing.Birthday = updated.Birthday;
            //
            existing.PhoneMobile = updated.PhoneMobile;
            existing.PhoneHome = updated.PhoneHome;
            existing.PhoneWork = updated.PhoneWork;
            //
            existing.Email1 = updated.Email1;
            existing.Email2 = updated.Email2;
            existing.Email3 = updated.Email3;
            //
            existing.Address = updated.Address;
            existing.Organization = updated.Organization;
            existing.Website = updated.Website;
            existing.Note = updated.Note;
            existing.PhotoBase64 = updated.PhotoBase64;
            return true;
        }
        // DELETE DATA
        // ======================================================================================================
        public bool DeleteContact(Guid id) { return contactsById.Remove(id); }
        // ENCODE & DECODE QUOTED PRINTABLE
        // ======================================================================================================
        public static string EncodeQuotedPrintable(string input, int maxLineLength = 76, bool encodeSemicolon = false)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            var bytes = Encoding.UTF8.GetBytes(input);
            var sb = new StringBuilder();
            int linePos = 0;
            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];
                string toAppend;
                if (b == 61)
                {
                    toAppend = "=3D";
                }
                else if (encodeSemicolon && b == 59)
                {
                    // RFC 2045: ";" is printable, but in vCard N/ADR it is the structural
                    // field separator, so it must be encoded (=3B) to survive round-trip.
                    toAppend = "=3B";
                }
                else
                {
                    bool isPrintable = (b >= 33 && b <= 60) || (b >= 62 && b <= 126);
                    if (isPrintable)
                    {
                        toAppend = ((char)b).ToString();
                    }
                    else if (b == 9 || b == 32)
                    {
                        // RFC 2045: trailing whitespace at end of a line must be encoded.
                        // Wrap happens at maxLineLength - 3, so a space/tab near that boundary
                        // is at risk of becoming trailing before a soft break -> encode it.
                        bool atLineEnd = (i == bytes.Length - 1) || (linePos + 1 >= maxLineLength - 3);
                        toAppend = atLineEnd ? "=" + b.ToString("X2") : ((char)b).ToString();
                    }
                    else
                    {
                        toAppend = "=" + b.ToString("X2");
                    }
                }
                if (linePos + toAppend.Length > maxLineLength - 3)
                {
                    sb.Append("=\r\n");
                    linePos = 0;
                }
                sb.Append(toAppend);
                linePos += toAppend.Length;
            }
            return sb.ToString();
        }
        // VCARD HELPER: RFC 6350  3.2 - Line Folding (insert CRLF + space every 75 bytes)
        // ======================================================================================================
        private static string FoldVcfLine(string line, int maxBytes = 75)
        {
            if (string.IsNullOrEmpty(line) || Encoding.UTF8.GetByteCount(line) <= maxBytes)
                return line;
            if (maxBytes < 5)
                throw new ArgumentOutOfRangeException(nameof(maxBytes));

            var folded = new StringBuilder(line.Length);
            int segmentStart = 0;
            int segmentBytes = 0;
            for (int i = 0; i < line.Length;)
            {
                int width = char.IsSurrogatePair(line, i) ? 2 : 1;
                char ch = line[i];
                int bytes = width == 2 ? 4 : ch <= 0x7F ? 1 : ch <= 0x7FF ? 2 : 3;
                if (segmentBytes + bytes > maxBytes)
                {
                    folded.Append(line, segmentStart, i - segmentStart).Append("\r\n ");
                    segmentStart = i;
                    segmentBytes = 1; // Continuation whitespace counts toward the limit.
                }
                segmentBytes += bytes;
                i += width;
            }
            return folded.Append(line, segmentStart, line.Length - segmentStart).ToString();
        }
        // VCARD HELPER: Unescape vCard text values per RFC 6350  3.4 /  3.3
        // ======================================================================================================
        private static string UnescapeVCardValue(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            // RFC 6350  3.4: \; => ;, \, => ,, \n or \N => newline, \\ => \
            // Process escape sequences left-to-right in a single pass so that
            // sequences like "\\N" (literal backslash + N) are not mis-decoded.
            var sb = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '\\' && i + 1 < text.Length)
                {
                    char next = text[i + 1];
                    switch (next)
                    {
                        case ';': sb.Append(';'); i++; break;
                        case ',': sb.Append(','); i++; break;
                        case 'N':
                        case 'n': sb.Append('\n'); i++; break;
                        case '\\': sb.Append('\\'); i++; break;
                        case '\r':
                            // v2.1 line continuation: drop the backslash and the line ending
                            if (i + 2 < text.Length && text[i + 2] == '\n') i += 2;
                            else i++;
                            break;
                        default:
                            // Unknown escape: keep the backslash literally
                            sb.Append('\\');
                            break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
        // VCARD HELPER: Split on unescaped semicolons (RFC 6350  3.4)
        // Structural separators in N/ADR/ORG are bare ";"; a literal ";" is written as "\;".
        // ======================================================================================================
        private static string[] SplitVCardSemicolon(string input)
        {
            if (input == null) return new string[] { "" };
            var parts = new List<string>();
            var sb = new StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == '\\' && i + 1 < input.Length)
                {
                    // Keep the escape sequence together so "\;" is not treated as a separator
                    sb.Append(c);
                    sb.Append(input[i + 1]);
                    i++;
                }
                else if (c == ';')
                {
                    parts.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
            parts.Add(sb.ToString());
            return parts.ToArray();
        }
        // VCARD HELPER: Escape vCard text values per RFC 6350  3.4
        // ======================================================================================================
        private static string EscapeVCardValue(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            // Per RFC 6350  3.4: backslash, comma, semicolon, and newlines must be escaped
            return text.Replace("\\", "\\\\").Replace(";", "\\;")
                       .Replace(",", "\\,").Replace("\r\n", "\\n")
                       .Replace("\n", "\\n");
        }
        // VCARD HELPER: Escape text value per RFC 6350  3.4 for ADR components
        // (escapes semicolons too, so a literal ";" inside a component round-trips correctly;
        //  the ADR property separator remains the unescaped ";" between components)
        // ======================================================================================================
        private static string EscapeAdrComponent(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace("\\", "\\\\")
                       .Replace(";", "\\;")
                       .Replace(",", "\\,")
                       .Replace("\r\n", "\\n")
                       .Replace("\n", "\\n");
        }
        // ADDRESS STORAGE: The internal Address field stores the RFC 6350 ADR value form:
        // 7 components joined by ";", where ";" inside a component is written "\;" (and
        // "\,", "\\", "\n" for comma/backslash/newline). This is unambiguous and round-trips.
        // ======================================================================================================
        internal static string AddressForDisplay(string storedAddress)
        {
            if (string.IsNullOrEmpty(storedAddress)) return storedAddress;
            var comps = SplitVCardSemicolon(storedAddress);
            var sb = new StringBuilder();
            for (int i = 0; i < comps.Length; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(UnescapeVCardValue(comps[i]));
            }
            return sb.ToString();
        }
        internal static string AddressForStorage(string displayAddress)
        {
            if (string.IsNullOrEmpty(displayAddress)) return displayAddress;
            var parts = displayAddress.Split(';');
            var comps = new List<string>();
            foreach (var p in parts)
                comps.Add(EscapeAdrComponent(p));
            return string.Join(";", comps);
        }
        internal static string[] SplitStoredAddress(string storedAddress)
        {
            return SplitVCardSemicolon(storedAddress ?? "");
        }
        internal static string UnescapeAddressComponent(string storedComponent)
        {
            return UnescapeVCardValue(storedComponent ?? "");
        }
        internal static string JoinStoredAddress(string[] rawComponents)
        {
            var comps = new List<string>();
            foreach (var p in rawComponents)
                comps.Add(EscapeAdrComponent(p ?? ""));
            return string.Join(";", comps);
        }
        // ======================================================================================================
        // VCF parsing is shared by replacement imports and merges. Commit only complete, parsed cards.
        private static readonly UTF8Encoding StrictVCardUtf8 = new UTF8Encoding(false, true);
        private static readonly Encoding BytePreservingEncoding = Encoding.GetEncoding(28591);

        private sealed class CardLine
        {
            public string Name;
            public string Header;
            public string Value;
            public string Group;
            public readonly Dictionary<string, string> Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public readonly HashSet<string> Types = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            public string Param(string name) => Parameters.TryGetValue(name, out string value) ? value : null;
            public bool QuotedPrintable => string.Equals(Param("ENCODING"), "QUOTED-PRINTABLE", StringComparison.OrdinalIgnoreCase);
            public bool Base64 => Name == "PHOTO" && (string.Equals(Param("ENCODING"), "B", StringComparison.OrdinalIgnoreCase)
                || string.Equals(Param("ENCODING"), "BASE64", StringComparison.OrdinalIgnoreCase) || Value.StartsWith("data:", StringComparison.OrdinalIgnoreCase));
        }

        private static List<string> SplitCardHeader(string text, char separator)
        {
            var parts = new List<string>();
            bool quoted = false;
            int start = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '"') quoted = !quoted;
                else if (!quoted && text[i] == separator)
                {
                    parts.Add(text.Substring(start, i - start));
                    start = i + 1;
                }
            }
            if (quoted) throw MarkInputError(new FormatException("Unterminated quoted vCard parameter."), "vcerr_vcard_property");
            parts.Add(text.Substring(start));
            return parts;
        }

        private static CardLine ReadCardLine(string line)
        {
            if (line.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0) throw MarkInputError(new FormatException("Invalid character in vCard property."), "vcerr_vcard_property");
            bool quoted = false;
            int colon = -1;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"') quoted = !quoted;
                else if (!quoted && line[i] == ':') { colon = i; break; }
            }
            if (colon <= 0) throw MarkInputError(new FormatException("Invalid vCard property: expected a header and a value."), "vcerr_vcard_property");
            var parts = SplitCardHeader(line.Substring(0, colon), ';');
            int dot = parts[0].IndexOf('.');
            string name = dot < 0 ? parts[0] : parts[0].Substring(dot + 1);
            if (!Regex.IsMatch(name, @"^[A-Za-z0-9-]+$") || (dot >= 0 && !Regex.IsMatch(parts[0].Substring(0, dot), @"^[A-Za-z0-9-]+$")))
                throw MarkInputError(new FormatException("Invalid vCard property name."), "vcerr_vcard_property");
            var property = new CardLine { Header = line.Substring(0, colon), Name = name.ToUpperInvariant(), Value = line.Substring(colon + 1), Group = dot < 0 ? null : parts[0].Substring(0, dot) };
            foreach (string part in parts.Skip(1))
            {
                int eq = part.IndexOf('=');
                if (eq < 0) { if (part.Length > 0) property.Types.Add(part.Trim()); continue; }
                string key = part.Substring(0, eq).Trim();
                string raw = part.Substring(eq + 1).Trim();
                if (key.Equals("TYPE", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string val in raw.Split(','))
                        if (val.Trim().Trim('"').Length > 0) property.Types.Add(val.Trim().Trim('"'));
                }
                property.Parameters[key] = raw.Trim('"');
            }
            return property;
        }

        private static IEnumerable<(string Text, bool BarePhotoChunk)> ReadCardLogicalLines(string text)
        {
            var line = new StringBuilder();
            bool qp = false, binary = false, barePhotoChunk = false;
            using (var reader = new StringReader(text))
            {
                for (string physical = reader.ReadLine(); physical != null; physical = reader.ReadLine())
                {
                    if (physical.Length > MaxLogicalChars || line.Length > MaxLogicalChars - physical.Length) throw LimitError();
                    if (line.Length > 0 && qp && line[line.Length - 1] == '=' &&
                        !physical.StartsWith("END:", StringComparison.OrdinalIgnoreCase) && !physical.StartsWith("BEGIN:", StringComparison.OrdinalIgnoreCase))
                    {
                        line.Length--;
                        line.Append(physical.Length > 0 && (physical[0] == ' ' || physical[0] == '\t') ? physical.Substring(1) : physical);
                        continue;
                    }
                    if (line.Length > 0 && physical.Length > 0 && (physical[0] == ' ' || physical[0] == '\t'))
                    {
                        line.Append(physical, 1, physical.Length - 1);
                        continue;
                    }
                    // vCard 2.1 BASE64 accepts binary content on separate physical lines; 3.0/4.0 require ordinary folding.
                    if (line.Length > 0 && binary && physical.Length > 0 && Regex.IsMatch(physical, @"^[A-Za-z0-9+/=]+$"))
                    {
                        line.Append(physical);
                        barePhotoChunk = true;
                        continue;
                    }
                    if (line.Length > 0) yield return (line.ToString(), barePhotoChunk);
                    line.Clear();
                    qp = binary = barePhotoChunk = false;
                    if (physical.Length == 0) continue;
                    line.Append(physical);
                    // Inspect the physical header to identify vCard 2.1 BASE64 and quoted-printable continuations.
                    int colon = physical.IndexOf(':');
                    if (colon > 0)
                    {
                        string hdr = physical.Substring(0, colon);
                        qp = hdr.IndexOf("QUOTED-PRINTABLE", StringComparison.OrdinalIgnoreCase) >= 0;
                        string prop = hdr.Split(';')[0];
                        binary = (prop.Equals("PHOTO", StringComparison.OrdinalIgnoreCase) || prop.EndsWith(".PHOTO", StringComparison.OrdinalIgnoreCase))
                            && Regex.IsMatch(hdr, @"(?:^|;)ENCODING=(?:""BASE64""|BASE64)(?:;|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                    }
                }
            }
            if (line.Length > 0) yield return (line.ToString(), barePhotoChunk);
        }

        private static Encoding CardEncoding(CardLine line, bool legacyBytes)
        {
            string charset = line.Param("CHARSET");
            if (!string.IsNullOrWhiteSpace(charset))
            {
                try { return Encoding.GetEncoding(charset, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
                catch (ArgumentException) { throw MarkInputError(new FormatException("Unsupported vCard character set: " + charset), "vcerr_vcard_charset", charset); }
            }
            return legacyBytes ? Encoding.GetEncoding(1252) : StrictVCardUtf8;
        }

        private static string DecodeCardText(string value, CardLine line, bool legacyBytes)
        {
            if (line.QuotedPrintable)
            {
                var bytes = new List<byte>();
                Encoding encoding = CardEncoding(line, legacyBytes);
                for (int i = 0; i < value.Length;)
                {
                    if (value[i] == '=' && i + 2 < value.Length && byte.TryParse(value.Substring(i + 1, 2),
                        NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte octet))
                    {
                        bytes.Add(octet);
                        i += 3;
                    }
                    else
                    {
                        int width = char.IsSurrogatePair(value, i) ? 2 : 1;
                        bytes.AddRange(legacyBytes ? BytePreservingEncoding.GetBytes(value.Substring(i, width)) : encoding.GetBytes(value.Substring(i, width)));
                        i += width;
                    }
                }
                value = encoding.GetString(bytes.ToArray());
            }
            else if (legacyBytes && value.Any(c => c > 127))
                value = CardEncoding(line, true).GetString(BytePreservingEncoding.GetBytes(value));
            return UnescapeVCardValue(value);
        }

        private static string[] DecodeCardParts(CardLine line, bool legacyBytes)
        {
            return SplitVCardSemicolon(line.Value).Select(value => DecodeCardText(value, line, legacyBytes)).ToArray();
        }

        private static VCardVersion ParseCardVersion(string text)
        {
            switch (text)
            {
                case "2.1": return VCardVersion.V21;
                case "3.0": return VCardVersion.V30;
                case "4.0": return VCardVersion.V40;
                default: throw MarkInputError(new FormatException("Unsupported or missing vCard version."), "vcerr_vcard_version");
            }
        }

        private static int CardPreference(CardLine line)
        {
            if (int.TryParse(line.Param("PREF"), NumberStyles.None, CultureInfo.InvariantCulture, out int pref) && pref >= 1 && pref <= 100) return pref;
            return line.Types.Contains("PREF") ? 1 : 101;
        }

        private static string CardTelSlot(CardLine line)
        {
            if (line.Types.Contains("CELL") || line.Types.Contains("MOBILE")) return "TEL0";
            if (line.Types.Contains("HOME")) return "TEL1";
            if (line.Types.Contains("WORK")) return "TEL2";
            return null;
        }

        private static string ReadInlinePhoto(CardLine line)
        {
            string data = line.Value.Trim();
            int comma = data.IndexOf(',');
            if (data.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                if (comma < 0) throw PhotoError();
                if (!data.Substring(0, comma).EndsWith(";base64", StringComparison.OrdinalIgnoreCase)) return null;
                data = data.Substring(comma + 1);
            }
            else if (!line.Base64) return null; // Preserve URI photos without fetching third-party URLs.
            if (data.Length == 0) throw PhotoError();
            return ValidatePhotoBase64(data);
        }

        private static string[] CardSlots(PrefixModule c) => new[] { c.FirstName, c.MiddleName, c.LastName, c.PhoneMobile, c.PhoneHome,
            c.PhoneWork, c.Email1, c.Email2, c.Email3, c.Address, c.Organization, c.Website, c.Note,
            c.Birthday?.ToString("yyyyMMdd", CultureInfo.InvariantCulture), c.PhotoBase64 };

        private static readonly string[] CardSlotKeys = { "N", "N", "N", "TEL0", "TEL1", "TEL2", "EMAIL0", "EMAIL1", "EMAIL2", "ADR", "ORG", "URL", "NOTE", "BDAY", "PHOTO" };

        private static bool SlotUnchanged(PrefixModule c, string key)
        {
            if (key == "FN") key = "N";
            if (c.VCardOriginalValues == null || c.VCardOriginalValues.Length != CardSlotKeys.Length) return false;
            string[] now = CardSlots(c);
            for (int i = 0; i < now.Length; i++)
                if (CardSlotKeys[i] == key && !string.Equals(now[i] ?? "", c.VCardOriginalValues[i] ?? "", StringComparison.Ordinal)) return false;
            return true;
        }

        private static PrefixModule ProjectCard(List<CardLine> fields, VCardVersion version, bool legacyBytes)
        {
            var c = new PrefixModule { VCardSourceVersion = version.ToString(), VCardProperties = new List<string>(), VCardPrimaryFields = new Dictionary<string, int>(StringComparer.Ordinal) };
            string formattedName = null;
            var phones = new List<int>();
            var emails = new List<int>();
            for (int i = 0; i < fields.Count; i++)
            {
                var p = fields[i];
                string raw = p.Header + ":" + p.Value;
                if (legacyBytes && !p.QuotedPrintable && p.Value.Any(ch => ch > 127))
                {
                    string converted = CardEncoding(p, true).GetString(BytePreservingEncoding.GetBytes(p.Value));
                    var hp = SplitCardHeader(p.Header, ';').Where(s => !s.StartsWith("CHARSET=", StringComparison.OrdinalIgnoreCase));
                    raw = string.Join(";", hp) + (version == VCardVersion.V21 ? ";CHARSET=UTF-8:" : ":") + converted;
                }
                c.VCardProperties.Add(raw);
                if (p.Name == "TEL") { phones.Add(i); continue; }
                if (p.Name == "EMAIL") { emails.Add(i); continue; }
                if (c.VCardPrimaryFields.ContainsKey(p.Name == "X-VCARDIX-BDAY" ? "BDAY" : p.Name)) continue;
                switch (p.Name)
                {
                    case "UID":
                        c.VCardUid = DecodeCardText(p.Value, p, legacyBytes);
                        string uid = c.VCardUid;
                        if (uid.StartsWith("urn:uuid:", StringComparison.OrdinalIgnoreCase)) uid = uid.Substring(9);
                        if (Guid.TryParse(uid, out Guid id) && id != Guid.Empty) c.Id = id;
                        break;
                    case "N":
                        var name = DecodeCardParts(p, legacyBytes);
                        c.LastName = name.ElementAtOrDefault(0);
                        c.FirstName = name.ElementAtOrDefault(1);
                        c.MiddleName = name.ElementAtOrDefault(2);
                        break;
                    case "FN": formattedName = DecodeCardText(p.Value, p, legacyBytes); break;
                    case "X-VCARDIX-BDAY":
                    case "BDAY":
                        string date = DecodeCardText(p.Value, p, legacyBytes);
                        if (!string.Equals(p.Param("VALUE"), "text", StringComparison.OrdinalIgnoreCase) &&
                            DateTime.TryParseExact(date, new[] { "yyyyMMdd", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthday))
                            c.Birthday = birthday;
                        break;
                    case "ADR":
                        var parts = DecodeCardParts(p, legacyBytes);
                        c.Address = JoinStoredAddress(Enumerable.Range(0, 7).Select(n => parts.ElementAtOrDefault(n) ?? "").ToArray());
                        break;
                    case "ORG": c.Organization = DecodeCardParts(p, legacyBytes).ElementAtOrDefault(0); break;
                    case "URL": c.Website = DecodeCardText(p.Value, p, legacyBytes); break;
                    case "NOTE": c.Note = DecodeCardText(p.Value, p, legacyBytes); break;
                    case "PHOTO": c.PhotoBase64 = ReadInlinePhoto(p); break;
                    default: continue;
                }
                c.VCardPrimaryFields[p.Name == "X-VCARDIX-BDAY" ? "BDAY" : p.Name] = i;
            }
            // FN need not be split into culturally ambiguous given/family parts.
            if (string.IsNullOrWhiteSpace(c.FullName)) c.FirstName = formattedName;
            var pendingPhones = new List<int>();
            foreach (int i in phones.OrderBy(n => CardPreference(fields[n])))
            {
                string slot = CardTelSlot(fields[i]);
                if (slot == null) { pendingPhones.Add(i); continue; }
                if (!c.VCardPrimaryFields.ContainsKey(slot)) c.VCardPrimaryFields[slot] = i;
            }
            foreach (int i in pendingPhones)
            {
                string slot = new[] { "TEL0", "TEL1", "TEL2" }.FirstOrDefault(x => !c.VCardPrimaryFields.ContainsKey(x));
                if (slot != null) c.VCardPrimaryFields[slot] = i;
            }
            string PhoneAt(string key)
            {
                if (!c.VCardPrimaryFields.TryGetValue(key, out int index)) return null;
                var line = fields[index];
                string val = DecodeCardText(line.Value, line, legacyBytes);
                return val.StartsWith("tel:", StringComparison.OrdinalIgnoreCase) ? val.Substring(4) : val;
            }
            c.PhoneMobile = PhoneAt("TEL0"); c.PhoneHome = PhoneAt("TEL1"); c.PhoneWork = PhoneAt("TEL2");
            int emailSlot = 0;
            foreach (int i in emails.OrderBy(n => CardPreference(fields[n])).Take(3))
            {
                string email = DecodeCardText(fields[i].Value, fields[i], legacyBytes);
                c.VCardPrimaryFields["EMAIL" + emailSlot] = i;
                if (emailSlot == 0) c.Email1 = email;
                else if (emailSlot == 1) c.Email2 = email;
                else c.Email3 = email;
                emailSlot++;
            }
            c.VCardOriginalValues = CardSlots(c);
            return c;
        }

        private static List<PrefixModule> ReadVCardFile(string filePath)
        {
            string text;
            bool legacyBytes = false;
            byte[] bytes = ReadBoundedBytes(filePath);
            bool utf8Bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            int start = utf8Bom ? 3 : 0;
            try { text = StrictVCardUtf8.GetString(bytes, start, bytes.Length - start); }
            catch (DecoderFallbackException)
            {
                string wire = BytePreservingEncoding.GetString(bytes, start, bytes.Length - start);
                // Repair a broken fold inside a UTF-8 character before falling back to legacy character sets.
                string repaired = Regex.Replace(wire, @"(?<=[\x80-\xFF])\r?\n[ \t](?=[\x80-\xBF])", "");
                try { text = StrictVCardUtf8.GetString(BytePreservingEncoding.GetBytes(repaired)); }
                catch (DecoderFallbackException ex)
                {
                    if (utf8Bom) throw MarkInputError(new FormatException("The vCard declares UTF-8 but contains invalid bytes.", ex), "vcerr_vcard_encoding");
                    text = wire;
                    legacyBytes = true;
                }
            }
            var result = new List<PrefixModule>();
            List<CardLine> block = null;
            string versionText = null;
            bool barePhotoChunk = false;
            foreach (var logical in ReadCardLogicalLines(text))
            {
                string line = logical.Text;
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (line.Equals("BEGIN:VCARD", StringComparison.OrdinalIgnoreCase))
                {
                    if (block != null) throw MarkInputError(new FormatException("Incomplete vCard before BEGIN:VCARD."), "vcerr_vcard_structure");
                    block = new List<CardLine>();
                    versionText = null;
                    barePhotoChunk = false;
                }
                else if (line.Equals("END:VCARD", StringComparison.OrdinalIgnoreCase))
                {
                    if (block == null) throw MarkInputError(new FormatException("Unexpected END:VCARD."), "vcerr_vcard_structure");
                    var version = ParseCardVersion(versionText);
                    if (barePhotoChunk && version != VCardVersion.V21) throw MarkInputError(new FormatException("Invalid vCard photo folding."), "vcerr_vcard_property");
                    if (version == VCardVersion.V40 && legacyBytes) throw MarkInputError(new FormatException("vCard 4.0 must use UTF-8."), "vcerr_vcard_encoding");
                    if (block.Count == 0) throw MarkInputError(new FormatException("The vCard contains no contact properties."), "vcerr_vcard_empty");
                    if (result.Count >= MaxContacts) throw LimitError();
                    result.Add(ProjectCard(block, version, legacyBytes));
                    block = null;
                }
                else
                {
                    if (block == null) throw MarkInputError(new FormatException("Expected BEGIN:VCARD."), "vcerr_vcard_structure");
                    barePhotoChunk |= logical.BarePhotoChunk;
                    var p = ReadCardLine(line);
                    if (p.Name == "VERSION" && p.Group == null)
                    {
                        if (versionText != null) throw MarkInputError(new FormatException("Duplicate vCard version."), "vcerr_vcard_version");
                        versionText = p.Value.Trim();
                    }
                    else { if (block.Count >= MaxProperties) throw LimitError(); block.Add(p); }
                }
            }
            if (block != null) throw MarkInputError(new FormatException("Missing END:VCARD."), "vcerr_vcard_structure");
            if (result.Count == 0) throw MarkInputError(new FormatException("The file contains no vCards."), "vcerr_vcard_empty");
            return result;
        }

        private static long ValidateContactSize(PrefixModule c)
        {
            if (c == null) throw MarkInputError(new InvalidDataException(), "vcerr_json_invalid");
            long size = 0;
            string[] slots = CardSlots(c);
            for (int i = 0; i < slots.Length; i++)
            {
                int length = slots[i]?.Length ?? 0;
                if (length > (i == slots.Length - 1 ? MaxLogicalChars : MaxFieldChars)) throw LimitError();
                size += length;
            }
            if (c.VCardProperties != null)
            {
                if (c.VCardProperties.Count > MaxProperties) throw LimitError();
                foreach (string property in c.VCardProperties)
                {
                    if (property == null || property.Length > MaxLogicalChars) throw LimitError();
                    size += property.Length;
                }
            }
            return size;
        }

        private static int DuplicateHash(PrefixModule c)
        {
            unchecked
            {
                int hash = 17;
                foreach (string value in CardSlots(c)) hash = hash * 31 + StringComparer.Ordinal.GetHashCode(value ?? "");
                foreach (string value in c.VCardProperties ?? Enumerable.Empty<string>())
                    hash = hash * 31 + StringComparer.Ordinal.GetHashCode(value ?? "");
                return hash;
            }
        }

        private int MergeContacts(List<PrefixModule> parsed)
        {
            var buckets = new Dictionary<int, List<PrefixModule>>();
            var ids = new HashSet<Guid>(contactsById.Keys);
            var added = new List<PrefixModule>();
            long size = 0;
            void Index(PrefixModule contact)
            {
                int key = DuplicateHash(contact);
                if (!buckets.TryGetValue(key, out var values)) buckets.Add(key, values = new List<PrefixModule>());
                values.Add(contact);
            }
            foreach (var c in contactsById.Values) { size += ValidateContactSize(c); Index(c); }
            int skipped = 0;
            foreach (var c in parsed)
            {
                int key = DuplicateHash(c);
                if (buckets.TryGetValue(key, out var candidates) && candidates.Any(x => x.IsDuplicateWith(c))) { skipped++; continue; }
                size += ValidateContactSize(c);
                if (size > MaxModelChars || contactsById.Count + added.Count >= MaxContacts) throw LimitError();
                while (c.Id == Guid.Empty || !ids.Add(c.Id)) c.Id = Guid.NewGuid();
                added.Add(c); Index(c);
            }
            foreach (var c in added) contactsById.Add(c.Id, c);
            return skipped;
        }

        private void ReplaceContacts(IEnumerable<PrefixModule> parsed)
        {
            var next = new Dictionary<Guid, PrefixModule>();
            long size = 0;
            foreach (var contact in parsed)
            {
                size += ValidateContactSize(contact);
                if (size > MaxModelChars || next.Count >= MaxContacts) throw LimitError();
                while (contact.Id == Guid.Empty || next.ContainsKey(contact.Id)) contact.Id = Guid.NewGuid();
                next.Add(contact.Id, contact);
            }
            contactsById.Clear();
            foreach (var entry in next) contactsById.Add(entry.Key, entry.Value);
        }

        public void LoadVcf(string filePath)
        {
            var parsed = ReadVCardFile(filePath);
            ReplaceContacts(parsed);
            string version = parsed[0].VCardSourceVersion;
            if (parsed.All(c => c.VCardSourceVersion == version)) CurrentVersion = (VCardVersion)Enum.Parse(typeof(VCardVersion), version);
        }

        public int MergeLoadVcf(string filePath) => MergeContacts(ReadVCardFile(filePath));


        // Preserve data the fixed-size editor does not expose, and only replace the edited slot.
        private static string ApplyStoredProperties(PrefixModule c, VCardVersion target, string body)
        {
            if (c.VCardProperties == null || c.VCardProperties.Count == 0 || c.VCardPrimaryFields == null ||
                !Enum.TryParse(c.VCardSourceVersion, out VCardVersion source) || !Enum.IsDefined(typeof(VCardVersion), source)) return body;

            var primary = new Dictionary<int, string>();
            foreach (var entry in c.VCardPrimaryFields)
                if (entry.Value >= 0 && entry.Value < c.VCardProperties.Count && !primary.ContainsKey(entry.Value))
                    primary.Add(entry.Value, entry.Key);
            var emitted = new HashSet<string>(StringComparer.Ordinal);
            var output = new StringBuilder(body.Length + 128);
            var remaining = new List<string>();
            int emailIndex = 0;
            var emailSlots = new[] { c.Email1, c.Email2, c.Email3 };
            foreach (var logical in ReadCardLogicalLines(body))
            {
                string canonical = logical.Text;
                var p = ReadCardLine(canonical);
                if (p.Name == "BEGIN" || p.Name == "VERSION" || p.Name == "PRODID" || p.Name == "UID")
                {
                    output.Append(FoldVcfLine(canonical)).Append("\r\n");
                    continue;
                }
                remaining.Add(canonical);
            }

            for (int i = 0; i < c.VCardProperties.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(c.VCardProperties[i])) continue;
                var p = ReadCardLine(c.VCardProperties[i]);
                if (p.Name == "BEGIN" || p.Name == "END" || p.Name == "VERSION" || p.Name == "PRODID" || p.Name == "UID") continue;
                bool hasSlot = primary.TryGetValue(i, out string slot);
                if ((hasSlot && !SlotUnchanged(c, slot)) || ((p.Name == "FN" || p.Name == "N") && !SlotUnchanged(c, "N"))) continue;
                var line = RenderStoredProperty(p, source, target);
                if (line == null) continue; // Use the normalized writer for values it represents more accurately.
                output.Append(FoldVcfLine(line)).Append("\r\n");
                if (hasSlot) emitted.Add(slot);
            }

            foreach (string canonical in remaining)
            {
                var p = ReadCardLine(canonical);
                string slot = p.Name == "TEL" ? CardTelSlot(p) ?? p.Name : p.Name;
                if (p.Name == "EMAIL")
                {
                    while (emailIndex < emailSlots.Length && string.IsNullOrEmpty(emailSlots[emailIndex])) emailIndex++;
                    slot = "EMAIL" + emailIndex++;
                }
                if (!emitted.Contains(slot)) output.Append(FoldVcfLine(canonical)).Append("\r\n");
            }
            return output.ToString();
        }

        private static string RenderStoredProperty(CardLine p, VCardVersion source, VCardVersion target)
        {
            if (p.Name == "FN" && string.IsNullOrWhiteSpace(DecodeCardText(p.Value, p, false))) return null;
            if (p.Name == "BDAY" || p.Name == "X-VCARDIX-BDAY")
            {
                string birthday = DecodeCardText(p.Value, p, false);
                if (!string.Equals(p.Param("VALUE"), "text", StringComparison.OrdinalIgnoreCase) &&
                    DateTime.TryParseExact(birthday, new[] { "yyyyMMdd", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    return null; // Canonical writer controls the complete date format.
                if (target == VCardVersion.V40 && p.Name == "X-VCARDIX-BDAY")
                    return Regex.IsMatch(birthday, @"^(?:--[0-9]{2}(?:[0-9]{2})?|---[0-9]{2}|[0-9]{4}(?:-[0-9]{2})?)$") ? "BDAY:" + birthday : "BDAY;VALUE=text:" + EscapeVCardValue(birthday);
                if (target != VCardVersion.V40 && source == VCardVersion.V40)
                {
                    // Older versions cannot represent a yearless date or a textual birthday.
                    // Keep it as an extension instead of inventing a year or discarding it.
                    return "X-VCARDIX-BDAY:" + EscapeVCardValue(birthday);
                }
            }
            if (p.Name == "PHOTO")
            {
                string data = ReadInlinePhoto(p);
                if (!string.IsNullOrEmpty(data))
                {
                    string mime = TSImageHelper.DetectMimeTypeFromBase64(data);
                    string subtype = mime.Substring(mime.IndexOf('/') + 1).ToUpperInvariant();
                    if (target == VCardVersion.V40) return "PHOTO:data:" + mime + ";base64," + data;
                    return "PHOTO;ENCODING=" + (target == VCardVersion.V30 ? "b" : "BASE64") + ";TYPE=" + subtype + ":" + data;
                }
                if (Uri.TryCreate(p.Value, UriKind.Absolute, out Uri photoUri))
                    return (target == VCardVersion.V21 ? "PHOTO;VALUE=URL:" : target == VCardVersion.V30 ? "PHOTO;VALUE=uri:" : "PHOTO:") + photoUri.OriginalString;
                return null;
            }
            if (p.Name == "TEL")
            {
                string phone = DecodeCardText(p.Value, p, false);
                string group = p.Group == null ? "" : p.Group + ".";
                var types = p.Types.Select(t => t.ToLowerInvariant()).Where(t => Regex.IsMatch(t, "^[a-z0-9-]+$")).ToList();
                if (target == VCardVersion.V40)
                {
                    bool explicitUri = string.Equals(p.Param("VALUE"), "uri", StringComparison.OrdinalIgnoreCase);
                    bool otherUri = explicitUri && Uri.TryCreate(phone, UriKind.Absolute, out _) && !phone.StartsWith("tel:", StringComparison.OrdinalIgnoreCase);
                    string tel = phone.StartsWith("tel:", StringComparison.OrdinalIgnoreCase) ? phone.Substring(4) : phone;
                    string uri = otherUri ? phone : NormalizePhoneNumber(tel);
                    if (source == target && explicitUri && uri != null && uri == phone) return p.Header + ":" + p.Value;
                    return group + "TEL" + (types.Count == 0 ? "" : ";TYPE=" + string.Join(",", types)) +
                        (CardPreference(p) <= 100 ? ";PREF=" + CardPreference(p).ToString(CultureInfo.InvariantCulture) : "") +
                        (string.IsNullOrEmpty(uri) ? ";VALUE=text:" + EscapeVCardValue(tel) : ";VALUE=uri:" + uri);
                }
                if (phone.StartsWith("tel:", StringComparison.OrdinalIgnoreCase)) phone = phone.Substring(4);
                if (p.Types.Contains("PREF") || CardPreference(p) == 1) types.Add("pref");
                return group + "TEL" + (types.Count == 0 ? "" : target == VCardVersion.V21 ? ";" + string.Join(";", types) : ";TYPE=" + string.Join(",", types)) + ":" + EscapeVCardValue(phone);
            }

            if (source == target) return p.Header + ":" + p.Value;

            if (p.Name == "ADR" || p.Name == "N" || p.Name == "ORG")
            {
                // Structured values must be split before decoding legacy quoted-printable.
                var parts = DecodeCardParts(p, false);
                string header = p.Group == null ? p.Name : p.Group + "." + p.Name;
                if (p.Name == "ADR" && p.Types.Count > 0)
                {
                    string[] types = p.Types.Where(t => Regex.IsMatch(t, "^[A-Za-z0-9-]+$")).ToArray();
                    if (types.Length > 0) header += target == VCardVersion.V21 ? ";" + string.Join(";", types) : ";TYPE=" + string.Join(",", types);
                }
                if (target == VCardVersion.V21 && parts.Any(part => part.Any(ch => ch < 32 || ch > 126)))
                    return header + ";CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + string.Join(";", parts.Select(part => EncodeQuotedPrintable(part, 998, true)));
                return header + ":" + string.Join(";", parts.Select(EscapeVCardValue));
            }

            if (p.QuotedPrintable || p.Param("CHARSET") != null || p.Name == "FN" || p.Name == "NOTE" || p.Name == "EMAIL")
            {
                string header = (p.Group == null ? "" : p.Group + ".") + p.Name;
                string[] types = p.Types.Where(t => Regex.IsMatch(t, "^[A-Za-z0-9-]+$")).ToArray();
                if (p.Name == "EMAIL" && types.Length > 0)
                    header += target == VCardVersion.V21 ? ";" + string.Join(";", types) : ";TYPE=" + string.Join(",", types);
                if (target == VCardVersion.V40 && p.Name == "EMAIL" && CardPreference(p) <= 100)
                    header += ";PREF=" + CardPreference(p).ToString(CultureInfo.InvariantCulture);
                string value = DecodeCardText(p.Value, p, false);
                if (target == VCardVersion.V21 && (p.Name == "FN" || value.Any(ch => ch < 32 || ch > 126)))
                    return header + ";CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + EncodeQuotedPrintable(value, 998);
                return header + ":" + EscapeVCardValue(value);
            }

            // Keep fields not displayed by the editor rather than dropping vendor extensions.
            return p.Header + ":" + p.Value;
        }
        // VCARD HELPER: Convert explicit global numbers and context-qualified local numbers to RFC 3966 URIs.
        // ======================================================================================================
        private static string NormalizePhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;
            string subscriber = phone.Trim();
            bool hasScheme = subscriber.StartsWith("tel:", StringComparison.OrdinalIgnoreCase);
            if (hasScheme)
                subscriber = subscriber.Substring(4);

            var parts = subscriber.Split(';');
            // Spaces are a common display separator, but are never valid inside a tel URI.
            string number = hasScheme ? parts[0] : parts[0].Replace(" ", "");
            bool global = Regex.IsMatch(number, @"\A\+[0-9().-]*[0-9][0-9().-]*\z");
            if (!global && !Regex.IsMatch(number, @"\A[0-9A-Fa-f*#().-]*[0-9A-Fa-f*#][0-9A-Fa-f*#().-]*\z"))
                return null;

            string qualifier = null;
            string context = null;
            var others = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 1; i < parts.Length; i++)
            {
                var param = Regex.Match(parts[i], @"\A([a-z0-9-]+)(?:=(.*))?\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                if (!param.Success)
                    return null;
                string name = param.Groups[1].Value.ToLowerInvariant();
                string value = param.Groups[2].Value;
                switch (name)
                {
                    case "phone-context":
                        const string domain = @"(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)*[a-z](?:[a-z0-9-]*[a-z0-9])?\.?";
                        if (global || context != null ||
                            !Regex.IsMatch(value, @"\A(?:\+[0-9().-]*[0-9][0-9().-]*|" + domain + @")\z",
                                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                            return null;
                        context = parts[i];
                        break;
                    case "ext":
                        if (qualifier != null || !Regex.IsMatch(value, @"\A[0-9().-]*[0-9][0-9().-]*\z"))
                            return null;
                        qualifier = parts[i];
                        break;
                    case "isub":
                        if (qualifier != null || !Regex.IsMatch(value, @"\A(?:[A-Za-z0-9._~!$&'()*+,=:@/?-]|%[0-9A-Fa-f]{2})+\z"))
                            return null;
                        qualifier = parts[i];
                        break;
                    default:
                        if (others.ContainsKey(name) || (param.Groups[2].Success &&
                            !Regex.IsMatch(value, @"\A(?:[A-Za-z0-9._~!$&'()*+\[\]/:-]|%[0-9A-Fa-f]{2})+\z")))
                            return null;
                        others.Add(name, parts[i]);
                        break;
                }
            }
            if (!global && context == null)
                return null;

            var uri = new StringBuilder("tel:").Append(number);
            if (qualifier != null) uri.Append(';').Append(qualifier);
            if (context != null) uri.Append(';').Append(context);
            foreach (string parameter in others.Values)
                uri.Append(';').Append(parameter);
            return uri.ToString();
        }
        private static string[] OriginalNameExtras(PrefixModule c)
        {
            if (c.VCardPrimaryFields != null && c.VCardProperties != null &&
                c.VCardPrimaryFields.TryGetValue("N", out int index) && index >= 0 && index < c.VCardProperties.Count)
            {
                var property = ReadCardLine(c.VCardProperties[index]);
                if (property.Name == "N")
                {
                    var parts = DecodeCardParts(property, false);
                    return new[] { parts.ElementAtOrDefault(3) ?? "", parts.ElementAtOrDefault(4) ?? "" };
                }
            }
            return new[] { "", "" };
        }
        private void EnsureModelBudget()
        {
            long size = 0;
            foreach (var c in ContactsList) { size += ValidateContactSize(c); if (size > MaxModelChars) throw LimitError(); }
        }
        public void SaveVcf(string filePath)
        {
            EnsureModelBudget();
            WriteContactFile(filePath, temp =>
            {
                using (var output = new StreamWriter(temp, false, new UTF8Encoding(false)))
                {
                    bool isV40 = CurrentVersion == VCardVersion.V40;
                    foreach (var c in ContactsList.OrderBy(c => TSNaturalSortKey(c.FullName ?? "")))
                    {
                        var body = new StringBuilder();
                        // Accept CR-only text as well as CRLF/LF without introducing extra content lines.
                        string Text(string value) => EscapeVCardValue(value?.Replace("\r\n", "\n").Replace('\r', '\n'));
                        void AppendRaw(string line) => body.Append(line).Append("\r\n");
                        void Add(string line) => AppendRaw(FoldVcfLine(line));
                        void AddText(string property, string value)
                        {
                            if (!string.IsNullOrEmpty(value))
                                Add(property + ":" + Text(value));
                        }
                        void AddPhone(string type, string value)
                        {
                            if (string.IsNullOrWhiteSpace(value))
                                return;
                            if (!isV40)
                            {
                                AddText("TEL;TYPE=" + type.ToUpperInvariant() + ",VOICE", value);
                                return;
                            }
                            string uri = NormalizePhoneNumber(value);
                            Add(uri == null
                                ? $"TEL;TYPE={type},voice;VALUE=text:{Text(value)}"
                                : $"TEL;TYPE={type},voice;VALUE=uri:{uri}");
                        }

                        var extras = OriginalNameExtras(c);
                        string nameWithExtras = string.Join(" ", new[] { extras[0], c.FullName, extras[1] }.Where(x => !string.IsNullOrWhiteSpace(x)));
                        string displayName = new[] { nameWithExtras, c.Organization, c.Email1, c.Email2, c.Email3,
                    c.PhoneMobile, c.PhoneHome, c.PhoneWork, c.Website }.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s))
                            ?? UnnamedContactLabel;

                        AppendRaw("BEGIN:VCARD");
                        if (CurrentVersion == VCardVersion.V21)
                        {
                            AppendRaw("VERSION:2.1");
                            AddText("UID", string.IsNullOrWhiteSpace(c.VCardUid) ? c.Id.ToString("D") : c.VCardUid);
                            string EncodeQP(string text) => EncodeQuotedPrintable(Text(text), 998, true);
                            if (!string.IsNullOrEmpty(c.LastName) || !string.IsNullOrEmpty(c.FirstName) || !string.IsNullOrEmpty(c.MiddleName) || extras.Any(x => x.Length > 0))
                            {
                                AppendRaw("N;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + $"{EncodeQP(c.LastName ?? "")};" + $"{EncodeQP(c.FirstName ?? "")};" + $"{EncodeQP(c.MiddleName ?? "")};{EncodeQP(extras[0])};{EncodeQP(extras[1])}");
                            }
                            else
                            {
                                AppendRaw("N:;;;;");
                            }
                            // FN also identifies contacts without a structured name.
                            AppendRaw("FN;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + EncodeQP(displayName));
                            if (c.Birthday.HasValue)
                                AppendRaw("BDAY:" + c.Birthday.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                            if (!string.IsNullOrEmpty(c.PhoneMobile))
                                AppendRaw($"TEL;CELL;VOICE:{Text(c.PhoneMobile)}");
                            if (!string.IsNullOrEmpty(c.PhoneHome))
                                AppendRaw($"TEL;HOME;VOICE:{Text(c.PhoneHome)}");
                            if (!string.IsNullOrEmpty(c.PhoneWork))
                                AppendRaw($"TEL;WORK;VOICE:{Text(c.PhoneWork)}");
                            if (!string.IsNullOrEmpty(c.Email1))
                                AppendRaw($"EMAIL;INTERNET:{Text(c.Email1)}");
                            if (!string.IsNullOrEmpty(c.Email2))
                                AppendRaw($"EMAIL;INTERNET:{Text(c.Email2)}");
                            if (!string.IsNullOrEmpty(c.Email3))
                                AppendRaw($"EMAIL;INTERNET:{Text(c.Email3)}");
                            {
                                var addressComps = SplitStoredAddress(c.Address ?? "");
                                // RFC 6350  6.3.1: ADR = PO Box;Extended;Street;Locality;Region;Postal;Country
                                // Stored Address is already in RFC 6350 escaped form
                                var parts = new List<string>
                        {
                            addressComps.Length > 0 ? addressComps[0] : "",
                            addressComps.Length > 1 ? addressComps[1] : "",
                            addressComps.Length > 2 ? addressComps[2] : "",
                            addressComps.Length > 3 ? addressComps[3] : "",
                            addressComps.Length > 4 ? addressComps[4] : "",
                            addressComps.Length > 5 ? addressComps[5] : "",
                            addressComps.Length > 6 ? addressComps[6] : ""
                        };
                                if (parts.Any(p => !string.IsNullOrEmpty(p)))
                                    Add("ADR;HOME;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + string.Join(";", parts.Select(part => EncodeQuotedPrintable(part, 998, true))));
                            }
                            if (!string.IsNullOrEmpty(c.Organization))
                                Add("ORG;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + EncodeQP(c.Organization));
                            if (!string.IsNullOrEmpty(c.Website))
                                AppendRaw($"URL:{Text(c.Website)}");
                            if (!string.IsNullOrEmpty(c.Note))
                                Add("NOTE;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + EncodeQP(c.Note));
                            if (!string.IsNullOrEmpty(c.PhotoBase64))
                                AppendRaw($"PHOTO;ENCODING=BASE64;TYPE={TSImageHelper.DetectMimeTypeFromBase64(c.PhotoBase64)}:\r\n{TSImageHelper.FoldBase64(c.PhotoBase64)}");
                        }
                        else
                        {
                            Add(isV40 ? "VERSION:4.0" : "VERSION:3.0");
                            Add($"PRODID:-//{Application.ProductName}//{TS_VersionEngine.TS_SoftwareVersion(1)}//EN");
                            string uid = c.VCardUid;
                            if (isV40)
                            {
                                if (string.IsNullOrWhiteSpace(uid))
                                    Add($"UID:urn:uuid:{c.Id:D}");
                                else if (Regex.IsMatch(uid, @"\A[A-Za-z][A-Za-z0-9+.-]*:[!-~]+\z") &&
                                         Uri.IsWellFormedUriString(uid, UriKind.Absolute))
                                    Add("UID:" + uid);
                                else
                                    AddText("UID;VALUE=text", uid);
                            }
                            else
                            {
                                AddText("UID", string.IsNullOrWhiteSpace(uid) ? c.Id.ToString("D") : uid);
                            }
                            Add($"N:{Text(c.LastName)};{Text(c.FirstName)};{Text(c.MiddleName)};{Text(extras[0])};{Text(extras[1])}");
                            AddText("FN", displayName);
                            if (c.Birthday.HasValue)
                            {
                                string format = isV40 ? "yyyyMMdd" : "yyyy-MM-dd";
                                Add("BDAY:" + c.Birthday.Value.ToString(format, CultureInfo.InvariantCulture));
                            }
                            AddPhone("cell", c.PhoneMobile);
                            AddPhone("home", c.PhoneHome);
                            AddPhone("work", c.PhoneWork);
                            string emailProperty = isV40 ? "EMAIL" : "EMAIL;TYPE=INTERNET";
                            AddText(emailProperty, c.Email1);
                            AddText(emailProperty, c.Email2);
                            AddText(emailProperty, c.Email3);
                            var addressComps = SplitStoredAddress(c.Address ?? "");
                            var addressParts = Enumerable.Range(0, 7).Select(i => i < addressComps.Length ? addressComps[i] : "").ToArray();
                            if (addressParts.Any(p => !string.IsNullOrEmpty(p)))
                                Add((isV40 ? "ADR;TYPE=home:" : "ADR;TYPE=HOME:") + string.Join(";", addressParts));
                            AddText("ORG", c.Organization);
                            if (!string.IsNullOrEmpty(c.Website))
                                Add("URL:" + c.Website.Replace("\r", "%0D").Replace("\n", "%0A"));
                            AddText("NOTE", c.Note);
                            if (!string.IsNullOrEmpty(c.PhotoBase64))
                            {
                                string photo = Regex.Replace(c.PhotoBase64, @"\s+", "");
                                string mime = TSImageHelper.DetectMimeTypeFromBase64(photo);
                                if (isV40)
                                    Add($"PHOTO:data:{mime};base64,{photo}");
                                else
                                    Add($"PHOTO;ENCODING=b;TYPE={mime.Substring(mime.IndexOf('/') + 1).ToUpperInvariant()}:{photo}");
                            }
                        }
                        output.Write(ApplyStoredProperties(c, CurrentVersion, body.ToString()));
                        output.Write("END:VCARD\r\n");
                    }
                }
            });
        }
        // CSV LOAD/SAVE
        // ======================================================================================================
        public void LoadCsv(string filePath)
        {
            ReplaceContacts(ReadCsvContacts(filePath));
        }
        // MERGE LOAD CSV: Adds contacts without clearing existing ones; skips duplicates.
        // Returns the number of skipped (duplicate) contacts.
        // ======================================================================================================
        public int MergeLoadCsv(string filePath) => MergeContacts(ReadCsvContacts(filePath));
        // Validate and stage the entire import before replacing or merging contacts.
        private List<PrefixModule> ReadCsvContacts(string filePath)
        {
            var records = ParseCsvRecords(ReadStrictText(filePath));
            int headerIndex = records.FindIndex(row => row.Any(value => !string.IsNullOrWhiteSpace(value)));
            if (headerIndex < 0) throw MarkInputError(new InvalidDataException(), "vcerr_csv_empty");

            var headers = records[headerIndex];
            var namedHeaders = headers.Select(h => h?.Trim()).Where(h => !string.IsNullOrEmpty(h)).ToArray();
            if (namedHeaders.Distinct(StringComparer.OrdinalIgnoreCase).Count() != namedHeaders.Length)
                throw MarkInputError(new InvalidDataException(), "vcerr_csv_conflict");
            var map = BuildCsvHeaderMap(headers);
            if (!map.Values.Any(IsCsvContactColumn))
                throw MarkInputError(new InvalidDataException("The CSV header contains no recognized contact columns."), "vcerr_csv_header");

            var contacts = new List<PrefixModule>();
            for (int i = headerIndex + 1; i < records.Count; i++)
            {
                var values = records[i];
                if (values.All(string.IsNullOrWhiteSpace)) continue;
                if (values.Length != headers.Length)
                    throw MarkInputError(new InvalidDataException($"CSV record {i + 1} has {values.Length} fields; expected {headers.Length}."), "vcerr_csv_count", i + 1, values.Length, headers.Length);

                var contact = ParseCsvRow(headers, map, values);
                if (contact != null) { if (contacts.Count >= MaxContacts) throw LimitError(); contacts.Add(contact); }
            }
            if (contacts.Count == 0) throw MarkInputError(new InvalidDataException(), "vcerr_csv_empty");
            return contacts;
        }

        private static bool IsCsvContactColumn(string target)
        {
            switch (target)
            {
                case "FirstName":
                case "MiddleName":
                case "LastName":
                case "Birthday":
                case "Organization":
                case "Note":
                case "Website":
                case "PhotoBase64":
                case "PhoneMobile":
                case "PhoneHome":
                case "PhoneWork":
                case "PhoneValue":
                case "Email1":
                case "Email2":
                case "Email3":
                case "EmailValue":
                case "Address":
                    return true;
                default:
                    return false;
            }
        }

        private Dictionary<string, string> BuildCsvHeaderMap(string[] headers)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < headers.Length; i++)
            {
                string h = headers[i]?.Trim();
                if (string.IsNullOrEmpty(h)) continue;
                string lower = h.ToLowerInvariant();
                if (lower == "first name" || lower == "given name")
                    map[h] = "FirstName";
                else if (lower == "middle name" || lower == "additional name")
                    map[h] = "MiddleName";
                else if (lower == "last name" || lower == "family name" || lower == "surname")
                    map[h] = "LastName";
                else if (lower == "birthday" || lower == "birth date" || lower == "bday")
                    map[h] = "Birthday";
                else if (lower == "organization name" || lower == "org" || lower == "company" || lower == "organization 1 - name")
                    map[h] = "Organization";
                else if (lower == "notes" || lower == "note")
                    map[h] = "Note";
                else if (lower == "website" || lower == "url" || lower.Contains("website") && lower.Contains("value"))
                    map[h] = "Website";
                else if (lower == "e-mail address" || lower == "email address" || lower == "e-mail" || lower == "email")
                    map[h] = "Email1";
                else if (lower.StartsWith("address") && (lower.Contains("type") || lower.Contains("label")))
                    map[h] = "AddressType";
                else if (lower.StartsWith("address"))
                    map[h] = "Address";
                else if ((lower.Contains("phone") && (lower.Contains("type") || lower.Contains("label"))))
                    map[h] = "PhoneType";
                else if (lower.Contains("phone") && lower.Contains("value"))
                    map[h] = "PhoneValue";
                else if (lower.Contains("phone") && (lower.Contains("mobile") || lower.Contains("cell") || lower.Contains("cep")))
                    map[h] = "PhoneMobile";
                else if (lower.Contains("phone") && (lower.Contains("home") || lower.Contains("ev")))
                    map[h] = "PhoneHome";
                else if (lower.Contains("phone") && (lower.Contains("work") || lower.Contains("iş") || lower.Contains("business") || lower.Contains("office")))
                    map[h] = "PhoneWork";
                else if ((lower.Contains("e-mail") || lower.Contains("email")) && (lower.Contains("type") || lower.Contains("label")))
                    map[h] = "EmailType";
                else if ((lower.Contains("e-mail") || lower.Contains("email")) && lower.Contains("value"))
                    map[h] = "EmailValue";
                else if ((lower.Contains("e-mail") || lower.Contains("email")) && lower.Contains("1"))
                    map[h] = "Email1";
                else if ((lower.Contains("e-mail") || lower.Contains("email")) && lower.Contains("2"))
                    map[h] = "Email2";
                else if ((lower.Contains("e-mail") || lower.Contains("email")) && lower.Contains("3"))
                    map[h] = "Email3";
                else if (lower == "e-mail address" || lower == "email address" || lower == "e-mail" || lower == "email")
                    map[h] = "Email1";
                else if (lower.Contains("address") || lower.Contains("street"))
                    map[h] = "Address";
                else if (lower.Contains("photo") || lower.Contains("image") || lower.Contains("base64"))
                    map[h] = "PhotoBase64";
                else
                    map[h] = h;
            }
            return map;
        }
        private static DateTime ParseCsvBirthday(string value)
        {
            var dates = new HashSet<DateTime>();
            foreach (string pattern in new[] { "yyyy-MM-dd", "yyyyMMdd", "yyyy/MM/dd", "dd.MM.yyyy",
                "d.M.yyyy", "M/d/yyyy", "d/M/yyyy", "MM/dd/yyyy", "dd/MM/yyyy" })
                if (DateTime.TryParseExact(value, pattern, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result)) dates.Add(result.Date);
            if (dates.Count != 1) throw MarkInputError(new InvalidDataException(), "vcerr_csv_date");
            return dates.Single();
        }

        private static string CsvLabel(string[] headers, Dictionary<string, string> map, string[] values, int col, string target)
        {
            var prefix = Regex.Match(headers[col].Trim(), @"^(?:Phone|E-mail|Email)\s+\d+", RegexOptions.IgnoreCase);
            if (prefix.Success)
            {
                for (int i = 0; i < headers.Length; i++)
                    if (map.TryGetValue(headers[i].Trim(), out string kind) && kind == target &&
                        headers[i].Trim().StartsWith(prefix.Value + " ", StringComparison.OrdinalIgnoreCase))
                        return values[i]?.Trim() ?? "";
            }
            return col > 0 && map.TryGetValue(headers[col - 1].Trim(), out string previous) && previous == target
                ? values[col - 1]?.Trim() ?? "" : "";
        }

        private static string PhoneType(string value)
        {
            string type = (value ?? "").Trim().ToLowerInvariant();
            if (type.Contains("mobile") || type.Contains("cell") || type.Contains("cep") || type.Contains("mobil")) return "cell";
            if (type.Contains("home") || type == "ev") return "home";
            if (type.Contains("work") || type.Contains("business") || type.Contains("office") || type.Contains("company") || type == "is") return "work";
            return Regex.IsMatch(type, @"^[a-z0-9-]+$") ? type : "other";
        }

        private static string EmailType(string value)
        {
            string type = (value ?? "").Trim().ToLowerInvariant();
            return Regex.IsMatch(type, @"^[a-z0-9-]+$") ? type : "other";
        }

        private static void StoreCsvRoutes(PrefixModule contact, List<(string type, string value)> phones, List<(string type, string value)> emails)
        {
            bool needsMetadata = contact.VCardProperties != null && contact.VCardProperties.Count > 0;
            if (contact.VCardProperties == null) contact.VCardProperties = new List<string>();
            if (contact.VCardPrimaryFields == null) contact.VCardPrimaryFields = new Dictionary<string, int>(StringComparer.Ordinal);
            var pending = new List<int>();
            foreach (var phone in phones)
            {
                string type = PhoneType(phone.type);
                int index = contact.VCardProperties.Count;
                contact.VCardProperties.Add("TEL;TYPE=" + type + ":" + EscapeVCardValue(phone.value));
                string slot = type == "cell" ? "TEL0" : type == "home" ? "TEL1" : type == "work" ? "TEL2" : null;
                if (slot != null && !contact.VCardPrimaryFields.ContainsKey(slot)) contact.VCardPrimaryFields.Add(slot, index);
                else { pending.Add(index); needsMetadata = true; }
            }
            foreach (int index in pending)
            {
                string slot = new[] { "TEL0", "TEL1", "TEL2" }.FirstOrDefault(k => !contact.VCardPrimaryFields.ContainsKey(k));
                if (slot != null) contact.VCardPrimaryFields.Add(slot, index);
            }
            for (int i = 0; i < emails.Count; i++)
            {
                int index = contact.VCardProperties.Count;
                contact.VCardProperties.Add("EMAIL;TYPE=" + EmailType(emails[i].type) + ":" + EscapeVCardValue(emails[i].value));
                if (i < 3) contact.VCardPrimaryFields.Add("EMAIL" + i, index);
                if (i >= 3 || EmailType(emails[i].type) != (i == 0 ? "work" : "other")) needsMetadata = true;
            }
            string ValueAt(string slot) => contact.VCardPrimaryFields.TryGetValue(slot, out int index)
                ? DecodeCardText(ReadCardLine(contact.VCardProperties[index]).Value, ReadCardLine(contact.VCardProperties[index]), false) : null;
            contact.PhoneMobile = ValueAt("TEL0"); contact.PhoneHome = ValueAt("TEL1"); contact.PhoneWork = ValueAt("TEL2");
            contact.Email1 = ValueAt("EMAIL0"); contact.Email2 = ValueAt("EMAIL1"); contact.Email3 = ValueAt("EMAIL2");
            if (!needsMetadata)
            {
                contact.VCardProperties = null;
                contact.VCardPrimaryFields = null;
                return;
            }
            if (contact.VCardProperties.Count != 0)
            {
                contact.VCardSourceVersion = VCardVersion.V30.ToString();
                contact.VCardOriginalValues = CardSlots(contact);
            }
        }

        private static string SingleCsvValue(string previous, string value)
        {
            if (previous != null && !string.Equals(previous, value, StringComparison.Ordinal))
                throw MarkInputError(new InvalidDataException(), "vcerr_csv_conflict");
            return value;
        }
        private PrefixModule ParseCsvRow(string[] headers, Dictionary<string, string> map, string[] values)
        {
            var contact = new PrefixModule { Id = Guid.NewGuid() };
            var phones = new List<(string type, string value)>();
            var emails = new List<(string type, string value)>();
            var addressGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string addressPoBox = null, addressExtended = null, addressStreet = null, addressCity = null,
                   addressRegion = null, addressPostal = null, addressCountry = null, addressFormatted = null;
            for (int col = 0; col < headers.Length && col < values.Length; col++)
            {
                string header = headers[col]?.Trim();
                string val = values[col]?.Trim();
                string rawVal = values[col];
                if (string.IsNullOrEmpty(header) || string.IsNullOrEmpty(val)) continue;
                if (!map.TryGetValue(header, out string target)) continue;
                switch (target)
                {
                    case "FirstName": contact.FirstName = SingleCsvValue(contact.FirstName, val); break;
                    case "MiddleName": contact.MiddleName = SingleCsvValue(contact.MiddleName, val); break;
                    case "LastName": contact.LastName = SingleCsvValue(contact.LastName, val); break;
                    case "Birthday":
                        contact.Birthday = ParseCsvBirthday(val);
                        break;
                    case "Organization": contact.Organization = SingleCsvValue(contact.Organization, val); break;
                    case "Note": contact.Note = SingleCsvValue(contact.Note, rawVal); break;
                    case "Website": contact.Website = SingleCsvValue(contact.Website, val); break;
                    case "PhotoBase64":
                        if (Uri.TryCreate(val, UriKind.Absolute, out Uri uri) &&
                            (uri.Scheme == "http" || uri.Scheme == "https"))
                        {
                            if (contact.VCardProperties == null) contact.VCardProperties = new List<string>();
                            contact.VCardProperties.Add("PHOTO;VALUE=uri:" + uri.OriginalString);
                        }
                        else if (val.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                            contact.PhotoBase64 = ReadInlinePhoto(ReadCardLine("PHOTO:" + val));
                        else contact.PhotoBase64 = ValidatePhotoBase64(val);
                        break;
                    case "PhoneMobile": phones.Add(("mobile", val)); break;
                    case "PhoneHome": phones.Add(("home", val)); break;
                    case "PhoneWork": phones.Add(("work", val)); break;
                    case "Email1": emails.Add(("work", val)); break;
                    case "Email2": case "Email3": emails.Add(("other", val)); break;
                    case "PhoneValue": phones.Add((CsvLabel(headers, map, values, col, "PhoneType"), val)); break;
                    case "EmailValue": emails.Add((CsvLabel(headers, map, values, col, "EmailType"), val)); break;
                    case "Address":
                        string lowerHeader = header.ToLowerInvariant();
                        var addressGroup = Regex.Match(lowerHeader, @"^address\s+\d+");
                        if (addressGroup.Success) addressGroups.Add(addressGroup.Value);
                        if (addressGroups.Count > 1) throw MarkInputError(new InvalidDataException(), "vcerr_csv_conflict");
                        if (lowerHeader.Contains("po box"))
                            addressPoBox = SingleCsvValue(addressPoBox, val);
                        else if (lowerHeader.Contains("extended"))
                            addressExtended = SingleCsvValue(addressExtended, val);
                        else if (lowerHeader.Contains("formatted"))
                            addressFormatted = SingleCsvValue(addressFormatted, val);
                        else if (lowerHeader.Contains("street") || lowerHeader.Contains("address line"))
                            addressStreet = SingleCsvValue(addressStreet, val);
                        else if (lowerHeader.Contains("city"))
                            addressCity = SingleCsvValue(addressCity, val);
                        else if (lowerHeader.Contains("postal") || lowerHeader.Contains("zip"))
                            addressPostal = SingleCsvValue(addressPostal, val);
                        else if (lowerHeader.Contains("region") || lowerHeader.Contains("state"))
                            addressRegion = SingleCsvValue(addressRegion, val);
                        else if (lowerHeader.Contains("country"))
                            addressCountry = SingleCsvValue(addressCountry, val);
                        else
                            addressStreet = SingleCsvValue(addressStreet, val);
                        break;
                    case "PhoneType": case "EmailType": case "AddressType": break;
                    default:
                        if (header.StartsWith("Website", StringComparison.OrdinalIgnoreCase) &&
                            (header.IndexOf("Label", StringComparison.OrdinalIgnoreCase) >= 0 || header.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0)) break;
                        if (contact.VCardProperties == null) contact.VCardProperties = new List<string>();
                        contact.VCardProperties.Add("X-VCARDIX-CSV;X-HEADER=" +
                            Convert.ToBase64String(Encoding.UTF8.GetBytes(header)) + ":" + EscapeVCardValue(rawVal));
                        break;
                }
            }
            // Fall back to Google's formatted address when no structured parts are present
            if (new[] { addressPoBox, addressExtended, addressStreet, addressCity, addressRegion, addressPostal, addressCountry }.All(string.IsNullOrEmpty) &&
                !string.IsNullOrEmpty(addressFormatted))
                addressStreet = addressFormatted;
            if (!string.IsNullOrEmpty(addressStreet) || !string.IsNullOrEmpty(addressCity) ||
                !string.IsNullOrEmpty(addressPoBox) || !string.IsNullOrEmpty(addressExtended) ||
                !string.IsNullOrEmpty(addressRegion) || !string.IsNullOrEmpty(addressPostal) ||
                !string.IsNullOrEmpty(addressCountry))
            {
                string[] adrParts = new string[7];
                adrParts[0] = addressPoBox ?? "";
                adrParts[1] = addressExtended ?? "";
                adrParts[2] = addressStreet ?? "";
                adrParts[3] = addressCity ?? "";
                adrParts[4] = addressRegion ?? "";
                adrParts[5] = addressPostal ?? "";
                adrParts[6] = addressCountry ?? "";
                contact.Address = JoinStoredAddress(adrParts);
            }
            StoreCsvRoutes(contact, phones, emails);
            if (string.IsNullOrEmpty(contact.FirstName) && string.IsNullOrEmpty(contact.MiddleName) &&
                string.IsNullOrEmpty(contact.LastName) && string.IsNullOrEmpty(contact.Organization) &&
                string.IsNullOrEmpty(contact.Note) && string.IsNullOrEmpty(contact.Website) &&
                string.IsNullOrEmpty(contact.PhotoBase64) && string.IsNullOrEmpty(contact.PhoneMobile) &&
                string.IsNullOrEmpty(contact.PhoneHome) && string.IsNullOrEmpty(contact.PhoneWork) &&
                string.IsNullOrEmpty(contact.Email1) && string.IsNullOrEmpty(contact.Email2) &&
                string.IsNullOrEmpty(contact.Email3) && string.IsNullOrEmpty(contact.Address) &&
                !contact.Birthday.HasValue && (contact.VCardProperties == null || contact.VCardProperties.Count == 0))
                return null;
            return contact;
        }
        internal static void WriteContactFile(string filePath, Action<string> write)
        {
            string destination = Path.GetFullPath(filePath);
            string stagingPath = Path.Combine(Path.GetDirectoryName(destination), "." + Guid.NewGuid().ToString("N") + ".tmp");
            bool replace = File.Exists(destination);
            long size = 0; DateTime modified = default;
            if (replace)
            {
                var existing = new FileInfo(destination);
                if ((existing.Attributes & FileAttributes.ReparsePoint) != 0) throw MarkInputError(new IOException(), "vcerr_target_changed");
                size = existing.Length; modified = existing.LastWriteTimeUtc;
            }
            try
            {
                using (new FileStream(stagingPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
                write(stagingPath);
                using (var stream = new FileStream(stagingPath, FileMode.Open, FileAccess.Write, FileShare.None))
                {
                    if (stream.Length > MaxFileBytes) throw LimitError();
                    stream.Flush(true);
                }
                if (replace)
                {
                    var current = new FileInfo(destination);
                    if (!current.Exists || current.Length != size || current.LastWriteTimeUtc != modified ||
                        (current.Attributes & FileAttributes.ReparsePoint) != 0)
                        throw MarkInputError(new IOException(), "vcerr_target_changed");
                    File.Replace(stagingPath, destination, null);
                }
                else File.Move(stagingPath, destination);
            }
            finally
            {
                try { if (File.Exists(stagingPath)) File.Delete(stagingPath); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        private static readonly Regex RouteProperty = new Regex(@"^(?:[A-Za-z0-9-]+\.)?(TEL|EMAIL)[;:]",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static List<(string label, string value)> CsvRoutes(PrefixModule c, bool phone)
        {
            string kind = phone ? "TEL" : "EMAIL";
            var output = new List<(string label, string value)>();
            var emitted = new HashSet<string>(StringComparer.Ordinal);
            var primary = new Dictionary<int, string>();
            foreach (var pair in c.VCardPrimaryFields ?? new Dictionary<string, int>())
                if (pair.Key.StartsWith(kind, StringComparison.Ordinal) && !primary.ContainsKey(pair.Value)) primary.Add(pair.Value, pair.Key);
            if (c.VCardProperties != null)
                for (int i = 0; i < c.VCardProperties.Count; i++)
                {
                    string raw = c.VCardProperties[i];
                    var match = RouteProperty.Match(raw);
                    if (!match.Success || !match.Groups[1].Value.Equals(kind, StringComparison.OrdinalIgnoreCase)) continue;
                    if (primary.TryGetValue(i, out string slot) && !SlotUnchanged(c, slot)) continue;
                    var property = ReadCardLine(raw);
                    string value = DecodeCardText(property.Value, property, false);
                    if (phone && value.StartsWith("tel:", StringComparison.OrdinalIgnoreCase)) value = value.Substring(4);
                    string label = phone ? (property.Types.Contains("CELL") || property.Types.Contains("MOBILE") ? "Mobile" :
                        property.Types.Contains("HOME") ? "Home" : property.Types.Contains("WORK") ? "Work" : "Other") :
                        property.Types.Contains("HOME") ? "Home" : property.Types.Contains("WORK") ? "Work" : "Other";
                    if (!string.IsNullOrEmpty(value)) output.Add((label, value));
                    if (slot != null) emitted.Add(slot);
                }
            string[] values = phone ? new[] { c.PhoneMobile, c.PhoneHome, c.PhoneWork } : new[] { c.Email1, c.Email2, c.Email3 };
            string[] labels = phone ? new[] { "Mobile", "Home", "Work" } : new[] { "Work", "Other", "Other" };
            for (int i = 0; i < values.Length; i++)
                if (!emitted.Contains(kind + i) && !string.IsNullOrEmpty(values[i])) output.Add((labels[i], values[i]));
            return output;
        }

        internal bool CsvMayLoseData() => ContactsList.Any(c => !string.IsNullOrEmpty(c.PhotoBase64) ||
            !string.IsNullOrEmpty(c.VCardUid) || (c.VCardProperties != null && c.VCardProperties.Any(raw =>
            {
                if (!RouteProperty.IsMatch(raw)) return true;
                var property = ReadCardLine(raw);
                return property.Group != null || property.Parameters.Keys.Any(k => !k.Equals("TYPE", StringComparison.OrdinalIgnoreCase)) ||
                    property.Types.Any(type => !new[] { "CELL", "MOBILE", "HOME", "WORK", "OTHER", "VOICE", "INTERNET" }.Contains(type, StringComparer.OrdinalIgnoreCase));
            })));

        private static bool IsSpreadsheetFormula(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            string text = value.TrimStart();
            return value[0] == '\t' || value[0] == '\r' || value[0] == '\n' ||
                (text.Length != 0 && "=+-@".IndexOf(text[0]) >= 0);
        }

        internal bool CsvHasSpreadsheetValues() => ContactsList.Any(c =>
            CardSlots(c).Take(CardSlotKeys.Length - 1).Any(IsSpreadsheetFormula) ||
            CsvRoutes(c, true).Any(x => IsSpreadsheetFormula(x.value)) ||
            CsvRoutes(c, false).Any(x => IsSpreadsheetFormula(x.value)));

        public void SaveCsv(string filePath, bool includePhoto, bool spreadsheetSafe)
        {
            EnsureModelBudget();
            WriteContactFile(filePath, temp => WriteCsv(temp, includePhoto, spreadsheetSafe));
        }

        private void WriteCsv(string filePath, bool includePhoto, bool spreadsheetSafe)
        {
            var contacts = ContactsList.OrderBy(c => TSNaturalSortKey(c.FullName ?? ""))
                .Select(c => (contact: c, phones: CsvRoutes(c, true), emails: CsvRoutes(c, false))).ToList();
            int phoneCount = Math.Max(3, contacts.Select(c => c.phones.Count).DefaultIfEmpty(0).Max());
            int emailCount = Math.Max(3, contacts.Select(c => c.emails.Count).DefaultIfEmpty(0).Max());
            if (phoneCount + emailCount > 110) throw LimitError();
            var headers = new List<string> { "First Name", "Middle Name", "Last Name", "Organization Name", "Birthday", "Notes", "Website 1 - Label", "Website 1 - Value" };
            for (int i = 1; i <= emailCount; i++) { headers.Add("E-mail " + i + " - Label"); headers.Add("E-mail " + i + " - Value"); }
            for (int i = 1; i <= phoneCount; i++) { headers.Add("Phone " + i + " - Label"); headers.Add("Phone " + i + " - Value"); }
            headers.AddRange(new[] { "Address 1 - Label", "Address 1 - Formatted", "Address 1 - Street", "Address 1 - City",
                "Address 1 - PO Box", "Address 1 - Region", "Address 1 - Postal Code", "Address 1 - Country", "Address 1 - Extended Address" });
            if (includePhoto) headers.Add("Photo");
            using (var sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                sw.Write(string.Join(",", headers.Select(v => "\"" + v + "\"")));
                foreach (var (contact, phones, emails) in contacts)
                {
                    var c = contact;
                    var parts = SplitStoredAddress(c.Address ?? "");
                    string PartAt(int index) => index < parts.Length ? UnescapeVCardValue(parts[index]) : "";
                    string street = PartAt(2), city = PartAt(3), region = PartAt(4), postal = PartAt(5), country = PartAt(6), po = PartAt(0), extended = PartAt(1);
                    string formatted = string.Join(", ", new[] { street, city, region, postal, country }.Where(p => !string.IsNullOrWhiteSpace(p)));
                    if (formatted.Length == 0) formatted = po;
                    var row = new List<string> { c.FirstName, c.MiddleName, c.LastName, c.Organization,
                        c.Birthday?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), c.Note, "Homepage", c.Website };
                    for (int i = 0; i < emailCount; i++)
                    {
                        row.Add(i < emails.Count ? emails[i].label : "");
                        row.Add(i < emails.Count ? emails[i].value : "");
                    }
                    for (int i = 0; i < phoneCount; i++)
                    {
                        row.Add(i < phones.Count ? phones[i].label : "");
                        row.Add(i < phones.Count ? phones[i].value : "");
                    }
                    row.AddRange(new[] { "Home", formatted, street, city, po, region, postal, country, extended });
                    if (includePhoto) row.Add(c.PhotoBase64);
                    sw.WriteLine();
                    sw.Write(string.Join(",", row.Select(v => EscapeCsv(v, spreadsheetSafe))));
                }
            }
        }
        private static string EscapeCsv(string s, bool spreadsheetSafe)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (spreadsheetSafe && IsSpreadsheetFormula(s)) s = "'" + s;
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
            {
                s = s.Replace("\"", "\"\"");
                return $"\"{s}\"";
            }
            return s;
        }
        // Parse complete records, preserving line endings inside quoted values.
        private static List<string[]> ParseCsvRecords(string text)
        {
            var records = new List<string[]>();
            var fields = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false, afterQuote = false, startedField = false;

            for (int i = 0; i < text.Length; i++)
            {
                if (field.Length > MaxLogicalChars || fields.Count >= 256 || records.Count > MaxContacts + 1) throw LimitError();
                char c = text[i];
                if (inQuotes)
                {
                    if (c != '"') field.Append(c);
                    else if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                        afterQuote = true;
                    }
                }
                else if (c == ',' || c == '\r' || c == '\n')
                {
                    fields.Add(field.ToString());
                    field.Clear();
                    startedField = afterQuote = false;
                    if (c != ',')
                    {
                        records.Add(fields.ToArray());
                        fields.Clear();
                        if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                    }
                }
                else if (afterQuote)
                {
                    if (c != ' ' && c != '\t')
                        throw MarkInputError(new InvalidDataException($"Unexpected character after a quoted field in CSV record {records.Count + 1}."), "vcerr_csv_quotes", records.Count + 1);
                }
                else if (c == '"')
                {
                    if (startedField)
                        throw MarkInputError(new InvalidDataException($"Unexpected quote in an unquoted field in CSV record {records.Count + 1}."), "vcerr_csv_quotes", records.Count + 1);
                    inQuotes = startedField = true;
                }
                else
                {
                    startedField = true;
                    field.Append(c);
                }
            }

            if (inQuotes)
                throw MarkInputError(new InvalidDataException($"Unclosed quoted field in CSV record {records.Count + 1}."), "vcerr_csv_quotes", records.Count + 1);
            if (startedField || fields.Count > 0)
            {
                fields.Add(field.ToString());
                records.Add(fields.ToArray());
            }
            if (records.Count > MaxContacts + 1 || fields.Count > 256 || field.Length > MaxLogicalChars) throw LimitError();
            return records;
        }
        // JSON LOAD/SAVE
        // ======================================================================================================
        private static List<PrefixModule> ReadJsonContacts(string filePath)
        {
            string text = ReadStrictText(filePath);
            if (string.IsNullOrWhiteSpace(text)) throw MarkInputError(new FormatException("The JSON contact file is empty."), "vcerr_json_invalid");
            var serializer = new JavaScriptSerializer { MaxJsonLength = checked((int)MaxFileBytes), RecursionLimit = 64 };
            List<PrefixModule> contacts;
            try { contacts = serializer.Deserialize<List<PrefixModule>>(text); }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is FormatException)
            { throw MarkInputError(new InvalidDataException("Invalid contact JSON.", ex), "vcerr_json_invalid"); }
            if (contacts == null || contacts.Count == 0 || contacts.Any(c => c == null)) throw MarkInputError(new FormatException("The JSON contact list is invalid."), "vcerr_json_invalid");
            if (contacts.Count > MaxContacts) throw LimitError();
            foreach (var c in contacts)
            {
                ValidateContactSize(c);
                if (!string.IsNullOrEmpty(c.PhotoBase64)) c.PhotoBase64 = ValidatePhotoBase64(c.PhotoBase64);
                if (c.VCardProperties != null && c.VCardProperties.Count > 0)
                {
                    if (!Enum.TryParse(c.VCardSourceVersion, out VCardVersion source) || !Enum.IsDefined(typeof(VCardVersion), source) ||
                        c.VCardPrimaryFields == null || c.VCardOriginalValues == null || c.VCardOriginalValues.Length != CardSlotKeys.Length)
                        throw MarkInputError(new InvalidDataException(), "vcerr_json_invalid");
                    var properties = c.VCardProperties.Select(ReadCardLine).ToArray();
                    var used = new HashSet<int>();
                    foreach (var pair in c.VCardPrimaryFields)
                    {
                        if (pair.Value < 0 || pair.Value >= properties.Length || !used.Add(pair.Value)) throw MarkInputError(new InvalidDataException(), "vcerr_json_invalid");
                        string name = pair.Key.StartsWith("TEL", StringComparison.Ordinal) ? "TEL" :
                            pair.Key.StartsWith("EMAIL", StringComparison.Ordinal) ? "EMAIL" : pair.Key;
                        if (!(CardSlotKeys.Contains(pair.Key) || pair.Key == "FN" || pair.Key == "UID") ||
                            !(properties[pair.Value].Name == name || (name == "BDAY" && properties[pair.Value].Name == "X-VCARDIX-BDAY")))
                            throw MarkInputError(new InvalidDataException(), "vcerr_json_invalid");
                    }
                    foreach (var property in properties.Where(v => v.Name == "PHOTO")) ReadInlinePhoto(property);
                }
                else if (c.VCardPrimaryFields != null && c.VCardPrimaryFields.Count > 0)
                    throw MarkInputError(new InvalidDataException(), "vcerr_json_invalid");
                c.CurrentDisplayMember = "FullName";
            }
            return contacts;
        }

        public void LoadJson(string filePath) => ReplaceContacts(ReadJsonContacts(filePath));

        public int MergeLoadJson(string filePath) => MergeContacts(ReadJsonContacts(filePath));
        public void SaveJson(string filePath)
        {
            EnsureModelBudget();
            var serializer = new JavaScriptSerializer { MaxJsonLength = checked((int)MaxFileBytes), RecursionLimit = 64 };
            var orderedContacts = ContactsList.OrderBy(c => TSNaturalSortKey(c.FullName ?? ""))
                .Select(c => new PrefixModule
                {
                    Id = c.Id,
                    VCardUid = c.VCardUid,
                    VCardSourceVersion = c.VCardSourceVersion,
                    VCardProperties = c.VCardProperties,
                    VCardPrimaryFields = c.VCardPrimaryFields,
                    VCardOriginalValues = c.VCardOriginalValues,
                    FirstName = c.FirstName,
                    MiddleName = c.MiddleName,
                    LastName = c.LastName,
                    Birthday = c.Birthday.HasValue
                        ? DateTime.SpecifyKind(c.Birthday.Value.Date, DateTimeKind.Utc)
                        : (DateTime?)null,
                    PhoneMobile = c.PhoneMobile,
                    PhoneHome = c.PhoneHome,
                    PhoneWork = c.PhoneWork,
                    Email1 = c.Email1,
                    Email2 = c.Email2,
                    Email3 = c.Email3,
                    Address = c.Address,
                    Organization = c.Organization,
                    Website = c.Website,
                    Note = c.Note,
                    PhotoBase64 = c.PhotoBase64,
                    CurrentDisplayMember = c.CurrentDisplayMember
                }).ToList();
            // JavaScriptSerializer converts Unspecified/Local DateTime to UTC, shifting the date by the
            // local UTC offset (e.g. 17 May -> 16 May). Saving Birthday as Utc wall-clock keeps the
            // date exact across round-trips without mutating the in-memory contacts.
            string json = serializer.Serialize(orderedContacts);
            WriteContactFile(filePath, temp => File.WriteAllText(temp, json, Encoding.UTF8));
        }
        // DYNAMIC ADVANCED SEARCH ENGINE
        // ======================================================================================================
        public IEnumerable<PrefixModule> SearchContacts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return ContactsList;
            bool Match(string value) => !string.IsNullOrEmpty(value) && value.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
            return ContactsList.Where(c => Match(c.FullName) || Match(c.PhoneMobile) || Match(c.PhoneHome) || Match(c.PhoneWork) ||
                Match(c.Email1) || Match(c.Email2) || Match(c.Email3) || Match(c.Address) || Match(c.Organization) ||
                Match(c.Website) || Match(c.Note) || (c.VCardProperties != null && c.VCardProperties.Any(p => RouteProperty.IsMatch(p) && Match(p)))).ToList();
        }
    }
    // TS IMAGE HELPER
    // ======================================================================================================
    public class TSImageHelper
    {
        // IMAGE SET AND DISPOSE - IMAGE DYNAMIC DPI & DYNAMIC RESIZER
        // =========================
        public static void SetPictureBoxImage(PictureBox pictureBox, Image newImage)
        {
            if (pictureBox == null) return;
            Image old = pictureBox.Image;
            if (newImage == null)
            {
                pictureBox.Image = null;
                old?.Dispose();
                return;
            }
            var resized = ResizeImageToDeviceDpi(newImage, pictureBox.Width, pictureBox.Height, TSDpiHelper.EffectiveDpi(pictureBox));
            pictureBox.Image = resized;
            old?.Dispose();
            if (!ReferenceEquals(old, newImage))
                newImage.Dispose();
        }
        public static Image ResizeImageToDeviceDpi(Image img, int maxWidth, int maxHeight, int deviceDpi)
        {
            int baseW = img.Width;
            int baseH = img.Height;
            float scale = TSDpiHelper.Scale(deviceDpi);
            int scaledW = (int)(baseW * scale);
            int scaledH = (int)(baseH * scale);
            double ratio = Math.Min((double)maxWidth / scaledW, (double)maxHeight / scaledH);
            int finalW = Math.Max(1, (int)(scaledW * ratio));
            int finalH = Math.Max(1, (int)(scaledH * ratio));
            var bmp = new Bitmap(finalW, finalH);
            bmp.SetResolution(deviceDpi, deviceDpi);
            using (var g = Graphics.FromImage(bmp))
            {
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(img, 0, 0, finalW, finalH);
            }
            return bmp;
        }
        // IMAGE TO BASE64
        // =========================
        public static Image ImageFromBase64(string base64)
        {
            if (string.IsNullOrEmpty(base64) || base64.Length > VCardixModule.MaxPhotoBytes * 2) return null;
            try
            {
                byte[] bytes = Convert.FromBase64String(base64);
                if (bytes.Length > VCardixModule.MaxPhotoBytes) return null;
                using (var ms = new MemoryStream(bytes))
                {
                    using (var img = Image.FromStream(ms, false, false))
                    {
                        if (img.Width > 8192 || img.Height > 8192 || (long)img.Width * img.Height > VCardixModule.MaxPhotoPixels) return null;
                        return new Bitmap(img);
                    }
                }
            }
            catch
            {
                return null;
            }
        }
        // DETECT MIME TYPE FROM BASE64 DATA (PNG, JPEG, GIF, BMP, TIFF)
        // =========================
        public static string DetectMimeTypeFromBase64(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return "image/png";
            try
            {
                string prefix = base64.Substring(0, Math.Min(base64.Length, 16));
                byte[] bytes = Convert.FromBase64String(prefix);
                if (bytes.Length < 4) return "image/png";
                // Check magic bytes
                if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                    return "image/png";
                if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                    return "image/jpeg";
                if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46)
                    return "image/gif";
                if (bytes[0] == 0x42 && bytes[1] == 0x4D)
                    return "image/bmp";
                if ((bytes[0] == 0x49 && bytes[1] == 0x49 && bytes[2] == 0x2A && bytes[3] == 0x00) ||
                    (bytes[0] == 0x4D && bytes[1] == 0x4D && bytes[2] == 0x00 && bytes[3] == 0x2A))
                    return "image/tiff";
                if (bytes[0] == 0x00 && bytes[1] == 0x00 && bytes[2] == 0x01 && bytes[3] == 0x00)
                    return "image/x-icon";
                return "image/png";
            }
            catch
            {
                return "image/png";
            }
        }
        // BASE 64 FOLD / RFC 2426 - RFC 6350
        // =========================
        public static string FoldBase64(string base64, int foldLength = 75)
        {
            if (string.IsNullOrEmpty(base64))
                return string.Empty;
            var sb = new StringBuilder();
            for (int i = 0; i < base64.Length; i += foldLength)
            {
                int len = Math.Min(foldLength, base64.Length - i);
                if (i > 0)
                {
                    sb.Append("\r\n ");
                }
                sb.Append(base64, i, len);
            }
            return sb.ToString();
        }
    }
}