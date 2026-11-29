using System.Buffers;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;

namespace System.Security.Cryptography.X509Certificates;

internal static class X500NameEncoder
{
	private enum ParseState
	{
		Invalid,
		SeekTag,
		SeekTagEnd,
		SeekEquals,
		SeekValueStart,
		SeekValueEnd,
		SeekEndQuote,
		MaybeEndQuote,
		SeekComma
	}

	private static readonly SearchValues<char> s_needsQuotingChars = SearchValues.Create(",+=\"\n<>#;");

	internal static string X500DistinguishedNameDecode(byte[] encodedName, bool printOid, X500DistinguishedNameFlags flags, bool addTrailingDelimiter = false)
	{
		bool reverse = (flags & X500DistinguishedNameFlags.Reversed) == X500DistinguishedNameFlags.Reversed;
		bool quoteIfNeeded = (flags & X500DistinguishedNameFlags.DoNotUseQuotes) != X500DistinguishedNameFlags.DoNotUseQuotes;
		bool flag = (flags & X500DistinguishedNameFlags.DoNotUsePlusSign) != X500DistinguishedNameFlags.DoNotUsePlusSign;
		string dnSeparator;
		if ((flags & X500DistinguishedNameFlags.UseSemicolons) == X500DistinguishedNameFlags.UseSemicolons)
		{
			dnSeparator = "; ";
		}
		else
		{
			dnSeparator = (((flags & (X500DistinguishedNameFlags.UseCommas | X500DistinguishedNameFlags.UseNewLines)) != X500DistinguishedNameFlags.UseNewLines) ? ", " : Environment.NewLine);
		}
		string multiValueSeparator = (flag ? " + " : " ");
		try
		{
			return X500DistinguishedNameDecode(encodedName, printOid, reverse, quoteIfNeeded, dnSeparator, multiValueSeparator, addTrailingDelimiter);
		}
		catch (CryptographicException)
		{
			return "";
		}
	}

	internal static byte[] X500DistinguishedNameEncode(string stringForm, X500DistinguishedNameFlags flags)
	{
		bool flag = (flags & X500DistinguishedNameFlags.Reversed) == X500DistinguishedNameFlags.Reversed;
		bool noQuotes = (flags & X500DistinguishedNameFlags.DoNotUseQuotes) == X500DistinguishedNameFlags.DoNotUseQuotes;
		bool forceUtf8Encoding = (flags & X500DistinguishedNameFlags.ForceUTF8Encoding) == X500DistinguishedNameFlags.ForceUTF8Encoding;
		string dnSeparators;
		if ((flags & X500DistinguishedNameFlags.UseSemicolons) == X500DistinguishedNameFlags.UseSemicolons)
		{
			dnSeparators = ";";
		}
		else if ((flags & X500DistinguishedNameFlags.UseCommas) == X500DistinguishedNameFlags.UseCommas)
		{
			dnSeparators = ",";
		}
		else
		{
			dnSeparators = (((flags & X500DistinguishedNameFlags.UseNewLines) != X500DistinguishedNameFlags.UseNewLines) ? ",;" : "\r\n");
		}
		List<byte[]> list = ParseDistinguishedName(stringForm, dnSeparators, noQuotes, forceUtf8Encoding);
		if (flag)
		{
			list.Reverse();
		}
		AsnWriter asnWriter = new AsnWriter(AsnEncodingRules.DER);
		using (asnWriter.PushSequence())
		{
			foreach (byte[] item in list)
			{
				asnWriter.WriteEncodedValue(item);
			}
		}
		return asnWriter.Encode();
	}

	private static bool NeedsQuoting(ReadOnlySpan<char> rdnValue)
	{
		if (!rdnValue.IsEmpty && !IsQuotableWhitespace(rdnValue[0]))
		{
			if (!IsQuotableWhitespace(rdnValue[rdnValue.Length - 1]))
			{
				return rdnValue.ContainsAny(s_needsQuotingChars);
			}
		}
		return true;
	}

	private static bool IsQuotableWhitespace(char c)
	{
		if (c != ' ')
		{
			if (c >= '\t')
			{
				return c <= '\r';
			}
			return false;
		}
		return true;
	}

	private static void AppendOid(ref ValueStringBuilder decodedName, string oidValue)
	{
		Oid oid = new Oid(oidValue);
		if (StringComparer.Ordinal.Equals(oid.FriendlyName, oidValue) || string.IsNullOrEmpty(oid.FriendlyName))
		{
			decodedName.Append("OID.");
			decodedName.Append(oid.Value);
		}
		else
		{
			decodedName.Append(oid.FriendlyName);
		}
		decodedName.Append('=');
	}

	private static List<byte[]> ParseDistinguishedName(string stringForm, string dnSeparators, bool noQuotes, bool forceUtf8Encoding)
	{
		List<byte[]> list = new List<byte[]>(16);
		ReadOnlySpan<char> readOnlySpan = stringForm;
		int length = readOnlySpan.Length;
		int num = -1;
		int num2 = -1;
		ReadOnlySpan<char> readOnlySpan2 = default;
		int num3 = -1;
		int num4 = -1;
		bool hadEscapedQuote = false;
		ParseState parseState = ParseState.SeekTag;
		for (int i = 0; i < length; i++)
		{
			char c = readOnlySpan[i];
			switch (parseState)
			{
			case ParseState.SeekTag:
				if (char.IsWhiteSpace(c))
				{
					continue;
				}
				if (char.IsControl(c))
				{
					parseState = ParseState.Invalid;
				}
				else
				{
					num = i;
					num2 = i + 1;
					parseState = ParseState.SeekTagEnd;
				}
				goto IL_01e6;
			case ParseState.SeekTagEnd:
				if (c == '=')
				{
					goto case ParseState.SeekEquals;
				}
				if (char.IsWhiteSpace(c))
				{
					parseState = ParseState.SeekEquals;
				}
				else if (char.IsControl(c))
				{
					parseState = ParseState.Invalid;
				}
				else
				{
					num2 = i + 1;
				}
				goto IL_01e6;
			case ParseState.SeekEquals:
				if (c == '=')
				{
					int num5 = num;
					readOnlySpan2 = ParseOid(readOnlySpan.Slice(num5, num2 - num5));
					num = -1;
					parseState = ParseState.SeekValueStart;
				}
				else if (!char.IsWhiteSpace(c))
				{
					parseState = ParseState.Invalid;
				}
				goto IL_01e6;
			case ParseState.SeekValueStart:
				if (char.IsWhiteSpace(c))
				{
					continue;
				}
				if (c == '"' && !noQuotes)
				{
					parseState = ParseState.SeekEndQuote;
					num3 = i + 1;
				}
				else
				{
					if (dnSeparators.Contains(c))
					{
						num3 = i;
						num4 = i;
						goto case ParseState.SeekComma;
					}
					parseState = ParseState.SeekValueEnd;
					num3 = i;
					num4 = i + 1;
				}
				goto IL_01e6;
			case ParseState.SeekEndQuote:
				if (c == '"')
				{
					parseState = ParseState.MaybeEndQuote;
					num4 = i;
				}
				goto IL_01e6;
			case ParseState.MaybeEndQuote:
				if (c == '"')
				{
					parseState = ParseState.SeekEndQuote;
					hadEscapedQuote = true;
					num4 = -1;
					goto IL_01e6;
				}
				parseState = ParseState.SeekComma;
				goto case ParseState.SeekComma;
			case ParseState.SeekValueEnd:
				if (dnSeparators.Contains(c))
				{
					goto case ParseState.SeekComma;
				}
				if (char.IsWhiteSpace(c))
				{
					continue;
				}
				num4 = i + 1;
				goto IL_01e6;
			case ParseState.SeekComma:
				if (dnSeparators.Contains(c))
				{
					ReadOnlySpan<char> tagOid = readOnlySpan2;
					int num5 = num3;
					list.Add(ParseRdn(tagOid, readOnlySpan.Slice(num5, num4 - num5), hadEscapedQuote, forceUtf8Encoding));
					num3 = -1;
					num4 = -1;
					parseState = ParseState.SeekTag;
				}
				else if (!char.IsWhiteSpace(c))
				{
					parseState = ParseState.Invalid;
				}
				goto IL_01e6;
			default:
				{
					throw new CryptographicException(SR.Cryptography_Invalid_X500Name);
				}
				IL_01e6:
				if (parseState != ParseState.Invalid)
				{
					continue;
				}
				break;
			}
			break;
		}
		switch (parseState)
		{
		case ParseState.SeekValueStart:
			num3 = readOnlySpan.Length;
			num4 = num3;
			goto case ParseState.SeekValueEnd;
		case ParseState.SeekValueEnd:
		case ParseState.MaybeEndQuote:
		case ParseState.SeekComma:
		{
			ReadOnlySpan<char> tagOid2 = readOnlySpan2;
			int num5 = num3;
			list.Add(ParseRdn(tagOid2, readOnlySpan.Slice(num5, num4 - num5), hadEscapedQuote, forceUtf8Encoding));
			break;
		}
		default:
			throw new CryptographicException(SR.Cryptography_Invalid_X500Name);
		case ParseState.SeekTag:
			break;
		}
		return list;
	}

	private static ReadOnlySpan<char> ParseOid(ReadOnlySpan<char> str)
	{
		if (str.Length > "OID.".Length && str.StartsWith("OID.", StringComparison.OrdinalIgnoreCase))
		{
			return str.Slice("OID.".Length);
		}
		return new Oid(str.ToString()).Value;
	}

	private static byte[] ParseRdn(ReadOnlySpan<char> tagOid, ReadOnlySpan<char> chars, bool hadEscapedQuote, bool forceUtf8Encoding)
	{
		scoped ReadOnlySpan<char> str;
		if (hadEscapedQuote)
		{
			Span<char> span = ((chars.Length <= 256) ? stackalloc char[256] : ((Span<char>)new char[chars.Length]));
			Span<char> destination = span;
			str = destination[..ExtractValue(chars, destination)];
		}
		else
		{
			str = chars;
		}
		AsnWriter asnWriter = new AsnWriter(AsnEncodingRules.DER);
		using (asnWriter.PushSetOf())
		{
			using (asnWriter.PushSequence())
			{
				try
				{
					asnWriter.WriteObjectIdentifier(tagOid);
				}
				catch (ArgumentException inner)
				{
					throw new CryptographicException(SR.Cryptography_Invalid_X500Name, inner);
				}
				if (tagOid.SequenceEqual("1.2.840.113549.1.9.1"))
				{
					try
					{
						asnWriter.WriteCharacterString(UniversalTagNumber.IA5String, str);
					}
					catch (EncoderFallbackException)
					{
						throw new CryptographicException(SR.Cryptography_Invalid_IA5String);
					}
				}
				else if (forceUtf8Encoding)
				{
					asnWriter.WriteCharacterString(UniversalTagNumber.UTF8String, str);
				}
				else
				{
					try
					{
						asnWriter.WriteCharacterString(UniversalTagNumber.PrintableString, str);
					}
					catch (EncoderFallbackException)
					{
						asnWriter.WriteCharacterString(UniversalTagNumber.UTF8String, str);
					}
				}
			}
		}
		return asnWriter.Encode();
	}

	private static int ExtractValue(ReadOnlySpan<char> chars, Span<char> destination)
	{
		bool flag = false;
		int result = 0;
		ReadOnlySpan<char> readOnlySpan = chars;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			char c = readOnlySpan[i];
			if (c == '"' && !flag)
			{
				flag = true;
				continue;
			}
			flag = false;
			destination[result++] = c;
		}
		return result;
	}

	private static string X500DistinguishedNameDecode(byte[] encodedName, bool printOid, bool reverse, bool quoteIfNeeded, string dnSeparator, string multiValueSeparator, bool addTrailingDelimiter)
	{
		try
		{
			AsnReader asnReader = new AsnReader(encodedName, AsnEncodingRules.DER);
			AsnReader asnReader2 = asnReader.ReadSequence();
			List<AsnReader> list = new List<AsnReader>();
			asnReader.ThrowIfNotEmpty();
			while (asnReader2.HasData)
			{
				list.Add(asnReader2.ReadSetOf(skipSortOrderValidation: true));
			}
			Span<char> initialBuffer = stackalloc char[512];
			ValueStringBuilder decodedName = new ValueStringBuilder(initialBuffer);
			int count = list.Count;
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				int index = (reverse ? (count - i - 1) : i);
				if (flag)
				{
					decodedName.Append(dnSeparator);
				}
				else
				{
					flag = true;
				}
				AsnReader asnReader3 = list[index];
				bool flag2 = false;
				while (asnReader3.HasData)
				{
					AsnReader asnReader4 = asnReader3.ReadSequence();
					string oidValue = asnReader4.ReadObjectIdentifier();
					string text = ReadAttributeValue(asnReader4, out var binaryFallback);
					asnReader4.ThrowIfNotEmpty();
					if (flag2)
					{
						decodedName.Append(multiValueSeparator);
					}
					else
					{
						flag2 = true;
					}
					if (printOid)
					{
						AppendOid(ref decodedName, oidValue);
					}
					int num;
					if (quoteIfNeeded && NeedsQuoting(text))
					{
						num = ((!binaryFallback) ? 1 : 0);
						if (num != 0)
						{
							decodedName.Append('"');
							text = text.Replace("\"", "\"\"");
						}
					}
					else
					{
						num = 0;
					}
					decodedName.Append(text);
					if (num != 0)
					{
						decodedName.Append('"');
					}
				}
			}
			if (addTrailingDelimiter && decodedName.Length > 0)
			{
				decodedName.Append(dnSeparator);
			}
			string result = decodedName.ToString();
			decodedName.Dispose();
			return result;
		}
		catch (AsnContentException inner)
		{
			throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding, inner);
		}
	}

	private static string ReadAttributeValue(AsnReader tavReader, out bool binaryFallback)
	{
		Asn1Tag asn1Tag = tavReader.PeekTag();
		if (asn1Tag.TagClass == TagClass.Universal)
		{
			switch ((UniversalTagNumber)asn1Tag.TagValue)
			{
			case UniversalTagNumber.UTF8String:
			case UniversalTagNumber.NumericString:
			case UniversalTagNumber.PrintableString:
			case UniversalTagNumber.TeletexString:
			case UniversalTagNumber.IA5String:
			case UniversalTagNumber.BMPString:
				binaryFallback = false;
				return tavReader.ReadCharacterString((UniversalTagNumber)asn1Tag.TagValue).TrimEnd('\0');
			case UniversalTagNumber.OctetString:
			{
				if (tavReader.TryReadPrimitiveOctetString(out var contents))
				{
					binaryFallback = true;
					return BinaryEncode(contents);
				}
				throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding);
			}
			}
		}
		binaryFallback = true;
		return BinaryEncode(tavReader.ReadEncodedValue());
		static string BinaryEncode(ReadOnlyMemory<byte> data)
		{
			return string.Create(1 + data.Length * 2, data, (Span<char> buff, ReadOnlyMemory<byte> state) =>
			{
				buff[0] = '#';
				HexConverter.EncodeToUtf16(state.Span, buff.Slice(1));
			});
		}
	}
}
