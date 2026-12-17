using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Forms;
// TS Modules
using static VCardix.TSModules;

namespace VCardix{
    internal class VCardixModule{
        // VCARD VERSION
        // ======================================================================================================
        public enum VCardVersion { [Description("2.1")] V21, [Description("3.0")] V30, [Description("4.0")] V40 }
        public VCardVersion CurrentVersion { get; set; } = VCardVersion.V30;
        // ID-BASED FAST ACCESS DICTIONARY
        // ======================================================================================================
        private readonly Dictionary<Guid, PrefixModule> contactsById = new Dictionary<Guid, PrefixModule>();
        // PUBLIC READONLY LIST IF YOU WANT, WE WILL PROVIDE IT, WE USED DICTIONARY FOR PERFORMANCE
        // ======================================================================================================
        public IReadOnlyCollection<PrefixModule> ContactsList => contactsById.Values;
        // PREFIX
        public class PrefixModule{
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
            public string FullName => string.Join(" ", new[]{ FirstName, MiddleName, LastName }.Where(p => !string.IsNullOrWhiteSpace(p)));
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
            public Image PhotoImage{ get { return TSImageHelper.ImageFromBase64(PhotoBase64); } }
            // IMAGE CLEAR
            public void ClearPhoto(){ PhotoBase64 = null; }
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
                var prop = this.GetType().GetProperty(CurrentDisplayMember);
                if (prop != null)
                {
                    return prop.GetValue(this)?.ToString() ?? "";
                }
                return FullName;
            }
        }
        // ADD DATA
        // ======================================================================================================
        public void AddContact(PrefixModule contact){
            if (contact == null){ throw new ArgumentNullException(nameof(contact)); }
            if (contact.Id == Guid.Empty){ contact.Id = Guid.NewGuid(); }
            contactsById[contact.Id] = contact;
        }
        // UPDATE DATA
        // ======================================================================================================
        public bool UpdateContact(Guid id, PrefixModule updated){
            if (!contactsById.ContainsKey(id)){ return false; }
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
        public bool DeleteContact(Guid id){ return contactsById.Remove(id); }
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
        public static string DecodeQuotedPrintable(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            input = Regex.Replace(input, @"=\r?\n", "");
            input = Regex.Replace(input, @"=\s*$", "");
            var bytes = new List<byte>();
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == '=' && i + 2 < input.Length)
                {
                    string hex = input.Substring(i + 1, 2);
                    if (byte.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
                    {
                        bytes.Add(b);
                        i += 2;
                    }
                    else
                    {
                        bytes.Add((byte)'=');
                    }
                }
                else
                {
                    bytes.Add((byte)input[i]);
                }
            }
            return Encoding.UTF8.GetString(bytes.ToArray());
        }
        // VCARD HELPER: RFC 6350  3.2 - Line Unfolding (remove folding CRLF followed by space/tab)
        // ======================================================================================================
        private static string UnfoldVcfLines(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return raw;
            // RFC 6350  3.2: Lines can be folded by inserting CRLF followed by a single space or tab.
            // Unfolding removes the CRLF and the leading space/tab.
            var unfolded = Regex.Replace(raw, @"\r?\n[ \t]", "");
            var physicalLines = unfolded.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            var logicalLines = new List<string>();
            string currentLine = null;
            bool quotedPrintableContinuation = false;

            foreach (var physicalLine in physicalLines)
            {
                if (currentLine == null)
                {
                    currentLine = physicalLine;
                    quotedPrintableContinuation = currentLine.IndexOf("ENCODING=QUOTED-PRINTABLE", StringComparison.OrdinalIgnoreCase) >= 0
                        && currentLine.EndsWith("=", StringComparison.Ordinal);
                }
                else if (quotedPrintableContinuation)
                {
                    currentLine = currentLine.Substring(0, currentLine.Length - 1) + physicalLine;
                    quotedPrintableContinuation = currentLine.EndsWith("=", StringComparison.Ordinal);
                }
                else
                {
                    logicalLines.Add(currentLine);
                    currentLine = physicalLine;
                    quotedPrintableContinuation = currentLine.IndexOf("ENCODING=QUOTED-PRINTABLE", StringComparison.OrdinalIgnoreCase) >= 0
                        && currentLine.EndsWith("=", StringComparison.Ordinal);
                }
            }

            if (currentLine != null)
                logicalLines.Add(currentLine);

            return string.Join("\r\n", logicalLines);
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
            if (quoted) throw new FormatException("Unterminated quoted vCard parameter.");
            parts.Add(text.Substring(start));
            return parts;
        }

        private static CardLine ReadCardLine(string line)
        {
            if (line.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0) throw new FormatException("Invalid character in vCard property.");
            bool quoted = false;
            int colon = -1;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"') quoted = !quoted;
                else if (!quoted && line[i] == ':') { colon = i; break; }
            }
            if (colon <= 0) throw new FormatException("Invalid vCard property: expected a header and a value.");
            var parts = SplitCardHeader(line.Substring(0, colon), ';');
            int dot = parts[0].IndexOf('.');
            string name = dot < 0 ? parts[0] : parts[0].Substring(dot + 1);
            if (!Regex.IsMatch(name, @"^[A-Za-z0-9-]+$") || (dot >= 0 && !Regex.IsMatch(parts[0].Substring(0, dot), @"^[A-Za-z0-9-]+$")))
                throw new FormatException("Invalid vCard property name.");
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

        private static IEnumerable<string> ReadCardLogicalLines(string text)
        {
            var line = new StringBuilder();
            bool qp = false, binary = false;
            using (var reader = new StringReader(text))
            {
                for (string physical = reader.ReadLine(); physical != null; physical = reader.ReadLine())
                {
                    if (line.Length > 0 && physical.Length > 0 && (physical[0] == ' ' || physical[0] == '\t'))
                    {
                        line.Append(physical, 1, physical.Length - 1);
                        continue;
                    }
                    if (line.Length > 0 && qp && line[line.Length - 1] == '=' &&
                        !physical.StartsWith("END:", StringComparison.OrdinalIgnoreCase) && !physical.StartsWith("BEGIN:", StringComparison.OrdinalIgnoreCase))
                    {
                        line.Length--;
                        line.Append(physical.Length > 0 && (physical[0] == ' ' || physical[0] == '\t') ? physical.Substring(1) : physical);
                        continue;
                    }
                    // Legacy writers (including previous VCardix builds) put the first photo chunk on a bare new line.
                    if (line.Length > 0 && binary && physical.Length > 0 && Regex.IsMatch(physical, @"^[A-Za-z0-9+/=]+$"))
                    {
                        line.Append(physical);
                        continue;
                    }
                    if (line.Length > 0) yield return line.ToString();
                    line.Clear();
                    qp = binary = false;
                    if (physical.Length == 0) continue;
                    line.Append(physical);
                    // Parse the complete logical header after unfolding; this probe recognizes common legacy encodings.
                    int colon = physical.IndexOf(':');
                    if (colon > 0)
                    {
                        string hdr = physical.Substring(0, colon);
                        qp = hdr.IndexOf("QUOTED-PRINTABLE", StringComparison.OrdinalIgnoreCase) >= 0;
                        string prop = hdr.Split(';')[0];
                        binary = (prop.Equals("PHOTO", StringComparison.OrdinalIgnoreCase) || prop.EndsWith(".PHOTO", StringComparison.OrdinalIgnoreCase))
                            && (hdr.IndexOf("ENCODING=", StringComparison.OrdinalIgnoreCase) >= 0 || physical.Substring(colon + 1).StartsWith("data:", StringComparison.OrdinalIgnoreCase));
                    }
                }
            }
            if (line.Length > 0) yield return line.ToString();
        }

        private static Encoding CardEncoding(CardLine line, bool legacyBytes)
        {
            string charset = line.Param("CHARSET");
            if (!string.IsNullOrWhiteSpace(charset))
            {
                try { return Encoding.GetEncoding(charset, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
                catch (ArgumentException) { throw new FormatException("Unsupported vCard character set: " + charset); }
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
                default: throw new FormatException("Unsupported or missing vCard version.");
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
            if (data.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && comma >= 0 &&
                data.Substring(0, comma).EndsWith(";base64", StringComparison.OrdinalIgnoreCase))
                data = data.Substring(comma + 1);
            else if (!line.Base64) return null; // Preserve URI photos without fetching third-party URLs.
            if (data.Length == 0) return null;
            try { return Convert.ToBase64String(Convert.FromBase64String(data)); }
            catch (FormatException) { return null; }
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
            byte[] bytes = File.ReadAllBytes(filePath);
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
                    if (utf8Bom) throw new FormatException("The vCard declares UTF-8 but contains invalid bytes.", ex);
                    text = wire;
                    legacyBytes = true;
                }
            }
            var result = new List<PrefixModule>();
            List<CardLine> block = null;
            string versionText = null;
            foreach (string line in ReadCardLogicalLines(text))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (line.Equals("BEGIN:VCARD", StringComparison.OrdinalIgnoreCase))
                {
                    if (block != null) throw new FormatException("Incomplete vCard before BEGIN:VCARD.");
                    block = new List<CardLine>();
                    versionText = null;
                }
                else if (line.Equals("END:VCARD", StringComparison.OrdinalIgnoreCase))
                {
                    if (block == null) throw new FormatException("Unexpected END:VCARD.");
                    var version = ParseCardVersion(versionText);
                    if (version == VCardVersion.V40 && legacyBytes) throw new FormatException("vCard 4.0 must use UTF-8.");
                    if (block.Count == 0) throw new FormatException("The vCard contains no contact properties.");
                    result.Add(ProjectCard(block, version, legacyBytes));
                    block = null;
                }
                else
                {
                    if (block == null) throw new FormatException("Expected BEGIN:VCARD.");
                    var p = ReadCardLine(line);
                    if (p.Name == "VERSION" && p.Group == null)
                    {
                        if (versionText != null) throw new FormatException("Duplicate vCard version.");
                        versionText = p.Value.Trim();
                    }
                    else block.Add(p);
                }
            }
            if (block != null) throw new FormatException("Missing END:VCARD.");
            if (result.Count == 0) throw new FormatException("The file contains no vCards.");
            return result;
        }

        private void ReplaceContacts(IEnumerable<PrefixModule> parsed)
        {
            var next = new Dictionary<Guid, PrefixModule>();
            foreach (var contact in parsed)
            {
                if (contact.Id == Guid.Empty || next.ContainsKey(contact.Id)) contact.Id = Guid.NewGuid();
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

        public int MergeLoadVcf(string filePath)
        {
            var parsed = ReadVCardFile(filePath);
            int skipped = 0;
            foreach (var contact in parsed)
            {
                if (contactsById.Values.Any(c => c.IsDuplicateWith(contact))) { skipped++; continue; }
                if (contact.Id == Guid.Empty || contactsById.ContainsKey(contact.Id)) contact.Id = Guid.NewGuid();
                AddContact(contact);
            }
            return skipped;
        }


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
            foreach (string canonical in ReadCardLogicalLines(body))
            {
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
        public void SaveVcf(string filePath)
        {
            var output = new StringBuilder(ContactsList.Count * 512);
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

                string displayName = new[] { c.FullName, c.Organization, c.Email1, c.Email2, c.Email3,
                    c.PhoneMobile, c.PhoneHome, c.PhoneWork, c.Website }.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s))
                    ?? "Unnamed contact";

                AppendRaw("BEGIN:VCARD");
                if (CurrentVersion == VCardVersion.V21)
                {
                    AppendRaw("VERSION:2.1");
                    AddText("UID", string.IsNullOrWhiteSpace(c.VCardUid) ? c.Id.ToString("D") : c.VCardUid);
                    string EncodeQP(string text) => EncodeQuotedPrintable(Text(text), 998, true);
                    if (!string.IsNullOrEmpty(c.LastName) || !string.IsNullOrEmpty(c.FirstName) || !string.IsNullOrEmpty(c.MiddleName))
                    {
                        AppendRaw("N;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:" + $"{EncodeQP(c.LastName ?? "")};" + $"{EncodeQP(c.FirstName ?? "")};" + $"{EncodeQP(c.MiddleName ?? "")};;");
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
                    Add($"N:{Text(c.LastName)};{Text(c.FirstName)};{Text(c.MiddleName)};;");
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
                output.Append(ApplyStoredProperties(c, CurrentVersion, body.ToString())).Append("END:VCARD\r\n");
            }
            WriteContactFile(filePath, temp => File.WriteAllText(temp, output.ToString(), new UTF8Encoding(false)));
        }
        // CSV LOAD/SAVE
        // ======================================================================================================
        public void LoadCsv(string filePath)
        {
            var parsedContacts = ReadCsvContacts(filePath);
            if (parsedContacts.Count == 0) return;
            contactsById.Clear();
            foreach (var contact in parsedContacts)
                AddContact(contact);
        }
        // MERGE LOAD CSV: Adds contacts without clearing existing ones; skips duplicates.
        // Returns the number of skipped (duplicate) contacts.
        // ======================================================================================================
        public int MergeLoadCsv(string filePath)
        {
            var contactList = ReadCsvContacts(filePath);
            int skippedCount = 0;
            foreach (var contact in contactList)
            {
                if (contact != null)
                {
                    lock (contactsById)
                    {
                        bool isDuplicate = contactsById.Values.Any(existing => existing.IsDuplicateWith(contact));
                        if (!isDuplicate)
                        {
                            if (contact.Id == Guid.Empty || contactsById.ContainsKey(contact.Id))
                                contact.Id = Guid.NewGuid();
                            contactsById[contact.Id] = contact;
                        }
                        else
                        {
                            skippedCount++;
                        }
                    }
                }
            }
            return skippedCount;
        }
        // Validate and stage the entire import before replacing or merging contacts.
        private List<PrefixModule> ReadCsvContacts(string filePath)
        {
            var records = ParseCsvRecords(File.ReadAllText(filePath, Encoding.UTF8));
            int headerIndex = records.FindIndex(row => row.Any(value => !string.IsNullOrWhiteSpace(value)));
            if (headerIndex < 0) return new List<PrefixModule>();

            var headers = records[headerIndex];
            var map = BuildCsvHeaderMap(headers);
            if (!map.Values.Any(IsCsvContactColumn))
                throw new InvalidDataException("The CSV header contains no recognized contact columns.");

            var contacts = new List<PrefixModule>();
            for (int i = headerIndex + 1; i < records.Count; i++)
            {
                var values = records[i];
                if (values.All(string.IsNullOrWhiteSpace)) continue;
                if (values.Length != headers.Length)
                    throw new InvalidDataException($"CSV record {i + 1} has {values.Length} fields; expected {headers.Length}.");

                var contact = ParseCsvRow(headers, map, values);
                if (contact != null) contacts.Add(contact);
            }
            return contacts;
        }

        private static bool IsCsvContactColumn(string target)
        {
            switch (target)
            {
                case "FirstName": case "MiddleName": case "LastName": case "Birthday":
                case "Organization": case "Note": case "Website": case "PhotoBase64":
                case "PhoneMobile": case "PhoneHome": case "PhoneWork": case "PhoneValue":
                case "Email1": case "Email2": case "Email3": case "EmailValue": case "Address":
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
                else if (lower.Contains("address") || lower.Contains("street"))
                    map[h] = "Address";
                else if (lower.Contains("photo") || lower.Contains("image") || lower.Contains("base64"))
                    map[h] = "PhotoBase64";
                else
                    map[h] = h;
            }
            return map;
        }
        private PrefixModule ParseCsvRow(string[] headers, Dictionary<string, string> map, string[] values)
        {
            var contact = new PrefixModule { Id = Guid.NewGuid() };
            var phones = new List<(string type, string value)>();
            var emails = new List<string>();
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
                    case "FirstName": contact.FirstName = val; break;
                    case "MiddleName": contact.MiddleName = val; break;
                    case "LastName": contact.LastName = val; break;
                    case "Birthday":
                        if (DateTime.TryParse(val, out var dt)) contact.Birthday = dt;
                        break;
                    case "Organization": contact.Organization = val; break;
                    case "Note": contact.Note = rawVal; break;
                    case "Website": contact.Website = val; break;
                    case "PhotoBase64":
                        // Google's Photo column contains a URL, not base64 -> keep only real base64 data
                        if (!val.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                            !val.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
                            !val.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                            contact.PhotoBase64 = val;
                        break;
                    case "PhoneMobile": contact.PhoneMobile = val; break;
                    case "PhoneHome": contact.PhoneHome = val; break;
                    case "PhoneWork": contact.PhoneWork = val; break;
                    case "Email1": contact.Email1 = val; break;
                    case "Email2": contact.Email2 = val; break;
                    case "Email3": contact.Email3 = val; break;
                    case "PhoneValue":
                        string phoneLabel = "";
                        if (col > 0 && map.TryGetValue(headers[col - 1].Trim(), out string previousTarget) &&
                            previousTarget == "PhoneType")
                            phoneLabel = values[col - 1].Trim();
                        phones.Add((phoneLabel, val));
                        break;
                    case "EmailValue":
                        emails.Add(val);
                        break;
                    case "Address":
                        string lowerHeader = header.ToLowerInvariant();
                        if (lowerHeader.Contains("po box"))
                            addressPoBox = val;
                        else if (lowerHeader.Contains("extended"))
                            addressExtended = val;
                        else if (lowerHeader.Contains("formatted"))
                            addressFormatted = val;
                        else if (lowerHeader.Contains("street") || lowerHeader.Contains("address line"))
                            addressStreet = val;
                        else if (lowerHeader.Contains("city"))
                            addressCity = val;
                        else if (lowerHeader.Contains("postal") || lowerHeader.Contains("zip"))
                            addressPostal = val;
                        else if (lowerHeader.Contains("region") || lowerHeader.Contains("state"))
                            addressRegion = val;
                        else if (lowerHeader.Contains("country"))
                            addressCountry = val;
                        else
                            addressStreet = val;
                        break;
                }
            }
            var untypedPhones = new List<string>();
            foreach (var (type, value) in phones)
            {
                string lowerType = type.ToLowerInvariant();
                if (lowerType.Contains("mobile") || lowerType.Contains("cell") || lowerType.Contains("cep") || lowerType.Contains("mobil") || lowerType.Contains("cellular"))
                    contact.PhoneMobile = value;
                else if (lowerType.Contains("home") || lowerType.Contains("ev"))
                    contact.PhoneHome = value;
                else if (lowerType.Contains("work") || lowerType.Contains("iş") || lowerType.Contains("business") || lowerType.Contains("office") || lowerType.Contains("company"))
                    contact.PhoneWork = value;
                else
                    untypedPhones.Add(value);
            }
            foreach (var value in untypedPhones)
            {
                if (string.IsNullOrEmpty(contact.PhoneMobile)) contact.PhoneMobile = value;
                else if (string.IsNullOrEmpty(contact.PhoneHome)) contact.PhoneHome = value;
                else if (string.IsNullOrEmpty(contact.PhoneWork)) contact.PhoneWork = value;
                else break;
            }
            foreach (var value in emails)
            {
                if (string.IsNullOrEmpty(contact.Email1)) contact.Email1 = value;
                else if (string.IsNullOrEmpty(contact.Email2)) contact.Email2 = value;
                else if (string.IsNullOrEmpty(contact.Email3)) contact.Email3 = value;
                else break;
            }
            // Fall back to Google's formatted address when no structured parts are present
            if (string.IsNullOrEmpty(addressStreet) && !string.IsNullOrEmpty(addressFormatted))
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
            if (string.IsNullOrEmpty(contact.FirstName) && string.IsNullOrEmpty(contact.MiddleName) &&
                string.IsNullOrEmpty(contact.LastName) && string.IsNullOrEmpty(contact.Organization) &&
                string.IsNullOrEmpty(contact.Note) && string.IsNullOrEmpty(contact.Website) &&
                string.IsNullOrEmpty(contact.PhotoBase64) && string.IsNullOrEmpty(contact.PhoneMobile) &&
                string.IsNullOrEmpty(contact.PhoneHome) && string.IsNullOrEmpty(contact.PhoneWork) &&
                string.IsNullOrEmpty(contact.Email1) && string.IsNullOrEmpty(contact.Email2) &&
                string.IsNullOrEmpty(contact.Email3) && string.IsNullOrEmpty(contact.Address) &&
                !contact.Birthday.HasValue)
                return null;
            return contact;
        }
        private static void WriteContactFile(string filePath, Action<string> write)
        {
            string destination = Path.GetFullPath(filePath);
            string stagingPath = Path.Combine(Path.GetDirectoryName(destination), "." + Path.GetRandomFileName() + ".tmp");
            try
            {
                write(stagingPath);
                if (File.Exists(destination)) File.Replace(stagingPath, destination, null);
                else File.Move(stagingPath, destination);
            }
            finally
            {
                if (File.Exists(stagingPath)) File.Delete(stagingPath);
            }
        }

        public void SaveCsv(string filePath, bool includePhoto = false)
        {
            WriteContactFile(filePath, temp => WriteCsv(temp, includePhoto));
        }

        private void WriteCsv(string filePath, bool includePhoto){
            using (var sw = new StreamWriter(filePath, false, Encoding.UTF8)){
                // Google Contacts compatible export (Label-based headers, 2026 format)
                string header = "\"First Name\",\"Middle Name\",\"Last Name\",\"Organization Name\",\"Birthday\",\"Notes\"," +
                                "\"Website 1 - Label\",\"Website 1 - Value\"," +
                                "\"E-mail 1 - Label\",\"E-mail 1 - Value\",\"E-mail 2 - Label\",\"E-mail 2 - Value\",\"E-mail 3 - Label\",\"E-mail 3 - Value\"," +
                                "\"Phone 1 - Label\",\"Phone 1 - Value\",\"Phone 2 - Label\",\"Phone 2 - Value\",\"Phone 3 - Label\",\"Phone 3 - Value\"," +
                                "\"Address 1 - Label\",\"Address 1 - Formatted\",\"Address 1 - Street\",\"Address 1 - City\",\"Address 1 - PO Box\",\"Address 1 - Region\",\"Address 1 - Postal Code\",\"Address 1 - Country\",\"Address 1 - Extended Address\"";
                if (includePhoto){
                    header += ",\"Photo\"";
                }
                sw.Write(header);
                sw.WriteLine();
                var contacts = ContactsList.OrderBy(c => TSNaturalSortKey(c.FullName ?? "")).ToList();
                for (int i = 0; i < contacts.Count; i++){
                    var c = contacts[i];
                    var addressParts = SplitStoredAddress(c.Address ?? "");
                    string poBox = addressParts.Length > 0 ? UnescapeVCardValue(addressParts[0]) : "";
                    string extended = addressParts.Length > 1 ? UnescapeVCardValue(addressParts[1]) : "";
                    string street = addressParts.Length > 2 ? UnescapeVCardValue(addressParts[2]) : "";
                    string city = addressParts.Length > 3 ? UnescapeVCardValue(addressParts[3]) : "";
                    string region = addressParts.Length > 4 ? UnescapeVCardValue(addressParts[4]) : "";
                    string postal = addressParts.Length > 5 ? UnescapeVCardValue(addressParts[5]) : "";
                    string country = addressParts.Length > 6 ? UnescapeVCardValue(addressParts[6]) : "";
                    // Google style formatted address: "street, city region postal country"
                    string formatted = string.Join(", ",
                        new[] { street, city, string.IsNullOrEmpty(region) ? "" : region,
                                postal, country }.Where(p => !string.IsNullOrWhiteSpace(p)));
                    if (string.IsNullOrEmpty(formatted) && !string.IsNullOrEmpty(poBox))
                        formatted = poBox;
                    var phoneLabels = new[] { "Mobile", "Home", "Work" };
                    var phoneValues = new[] { c.PhoneMobile, c.PhoneHome, c.PhoneWork };
                    var emailLabels = new[] { "Work", "Other", "Other" };
                    var emailValues = new[] { c.Email1, c.Email2, c.Email3 };
                    string addressLabel = "Home";
                    var row = new List<string>{
                        EscapeCsv(c.FirstName), EscapeCsv(c.MiddleName), EscapeCsv(c.LastName),
                        EscapeCsv(c.Organization),
                        c.Birthday?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
                        EscapeCsv(c.Note),
                        EscapeCsv("Homepage"), EscapeCsv(c.Website),
                        // E-Mails
                        EscapeCsv(emailLabels[0]), EscapeCsv(emailValues[0]),
                        EscapeCsv(emailLabels[1]), EscapeCsv(emailValues[1]),
                        EscapeCsv(emailLabels[2]), EscapeCsv(emailValues[2]),
                        // Phones
                        EscapeCsv(phoneLabels[0]), EscapeCsv(phoneValues[0]),
                        EscapeCsv(phoneLabels[1]), EscapeCsv(phoneValues[1]),
                        EscapeCsv(phoneLabels[2]), EscapeCsv(phoneValues[2]),
                        // Address
                        EscapeCsv(addressLabel), EscapeCsv(formatted),
                        EscapeCsv(street), EscapeCsv(city), EscapeCsv(poBox),
                        EscapeCsv(region), EscapeCsv(postal), EscapeCsv(country), EscapeCsv(extended)
                    };
                    if (includePhoto){
                        row.Add(EscapeCsv(c.PhotoBase64));
                    }
                    if (i > 0) sw.WriteLine();
                    sw.Write(string.Join(",", row));
                }
            }
        }
        // ESCAPE CSV
        // ======================================================================================================
        private string EscapeCsv(string s){
            if (string.IsNullOrEmpty(s))
                return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r")){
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
                        throw new InvalidDataException($"Unexpected character after a quoted field in CSV record {records.Count + 1}.");
                }
                else if (c == '"')
                {
                    if (startedField)
                        throw new InvalidDataException($"Unexpected quote in an unquoted field in CSV record {records.Count + 1}.");
                    inQuotes = startedField = true;
                }
                else
                {
                    startedField = true;
                    field.Append(c);
                }
            }

            if (inQuotes)
                throw new InvalidDataException($"Unclosed quoted field in CSV record {records.Count + 1}.");
            if (startedField || fields.Count > 0)
            {
                fields.Add(field.ToString());
                records.Add(fields.ToArray());
            }
            return records;
        }
        // JSON LOAD/SAVE
        // ======================================================================================================
        private static List<PrefixModule> ReadJsonContacts(string filePath)
        {
            string text = File.ReadAllText(filePath, StrictVCardUtf8);
            if (string.IsNullOrWhiteSpace(text)) throw new FormatException("The JSON contact file is empty.");
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var contacts = serializer.Deserialize<List<PrefixModule>>(text);
            if (contacts == null || contacts.Any(c => c == null)) throw new FormatException("The JSON contact list is invalid.");
            return contacts;
        }

        public void LoadJson(string filePath) => ReplaceContacts(ReadJsonContacts(filePath));

        public int MergeLoadJson(string filePath)
        {
            var parsed = ReadJsonContacts(filePath);
            int skipped = 0;
            foreach (var contact in parsed)
            {
                if (contactsById.Values.Any(existing => existing.IsDuplicateWith(contact))) { skipped++; continue; }
                if (contact.Id == Guid.Empty || contactsById.ContainsKey(contact.Id)) contact.Id = Guid.NewGuid();
                AddContact(contact);
            }
            return skipped;
        }
        public void SaveJson(string filePath){
            var serializer = new JavaScriptSerializer{ MaxJsonLength = Int32.MaxValue };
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
        public IEnumerable<PrefixModule> SearchContacts(string keyword){
            if (string.IsNullOrWhiteSpace(keyword))
                return ContactsList;
            return ContactsList.AsParallel().Where(c =>
                    c.GetType().GetProperties().Where(p => p.PropertyType == typeof(string)).Select(p => p.GetValue(c) as string)
                     .Any(value => !string.IsNullOrEmpty(value) && value.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
        }
    }
    // TS IMAGE HELPER
    // ======================================================================================================
    public class TSImageHelper{
        // IMAGE SET AND DISPOSE - IMAGE DYNAMIC DPI & DYNAMIC RESIZER
        // =========================
        public static void SetPictureBoxImage(PictureBox pictureBox, Image newImage){
            if (pictureBox == null) return;
            Image old = pictureBox.Image;
            if (newImage == null){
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
        public static Image ResizeImageToDeviceDpi(Image img, int maxWidth, int maxHeight, int deviceDpi){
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
            using (var g = Graphics.FromImage(bmp)){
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
        public static Image ImageFromBase64(string base64){
            if (string.IsNullOrEmpty(base64)) return null;
            try{
                byte[] bytes = Convert.FromBase64String(base64);
                using (var ms = new MemoryStream(bytes)){
                    using (var img = Image.FromStream(ms)){
                        return new Bitmap(img);
                    }
                }
            }
            catch{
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
                byte[] bytes = Convert.FromBase64String(base64);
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
        public static string FoldBase64(string base64, int foldLength = 75){
            if (string.IsNullOrEmpty(base64))
                return string.Empty;
            var sb = new StringBuilder();
            for (int i = 0; i < base64.Length; i += foldLength){
                int len = Math.Min(foldLength, base64.Length - i);
                if (i > 0)
                {
                    sb.Append("\r\n ");
                }
                sb.Append(base64, i, len);
            }
            return sb.ToString();
        }
        // BASE64 TO IMAGE / V2.1 - 3.0 - 4.0 | Fold & Non Fold
        // =========================
        public static string ExtractPhotoBase64(string vcf){
            // The vcf content is already unfolded when this is called from LoadVcf,
            // but we still handle folded content for backward compatibility.
            // First unfold the PHOTO section if needed
            string processed = Regex.Replace(vcf, @"\r?\n[ \t]", "");
            string[] lines = processed.Replace("\r", "").Split('\n');
            StringBuilder base64Builder = new StringBuilder();
            bool photoSection = false;
            // v4.0: PHOTO:data:image/png;base64,iVBOR...
            Regex dataUriRegex = new Regex(@"base64[,:]", RegexOptions.IgnoreCase);
            foreach (string line in lines)
            {
                if (line.StartsWith("PHOTO", StringComparison.OrdinalIgnoreCase))
                {
                    Match match = dataUriRegex.Match(line);
                    if (match.Success)
                    {
                        // v4.0 data URI: base64, veya base64: sonrası base64
                        int idx = match.Index + match.Length;
                        base64Builder.Append(line.Substring(idx).Trim());
                        photoSection = true;
                        continue;
                    }
                    // v2.1/v3.0: PHOTO;ENCODING=BASE64;TYPE=image/png:...
                    int colonIdx = line.IndexOf(':');
                    if (colonIdx >= 0)
                    {
                        string afterColon = line.Substring(colonIdx + 1).Trim();
                        if (!string.IsNullOrEmpty(afterColon))
                        {
                            base64Builder.Append(afterColon);
                        }
                    }
                    photoSection = true;
                    continue;
                }
                if (photoSection)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        photoSection = false;
                    }
                    else if (line.StartsWith(" ") || line.StartsWith("\t"))
                    {
                        base64Builder.Append(line.Trim());
                    }
                    else if (line.Contains(":") || line.Contains(";"))
                    {
                        photoSection = false;
                    }
                    else
                    {
                        base64Builder.Append(line.Trim());
                    }
                }
            }
            string raw = base64Builder.ToString();
            var clean = new StringBuilder();
            foreach (char c in raw)
            {
                if (char.IsLetterOrDigit(c) || c == '+' || c == '/' || c == '=')
                    clean.Append(c);
            }
            int pad = clean.Length % 4;
            if (pad != 0)
                clean.Append(new string('=', 4 - pad));
            return clean.ToString();
        }
    }
}