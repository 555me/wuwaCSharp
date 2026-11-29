using System.Formats.Asn1;

namespace System.Security.Cryptography.X509Certificates.Asn1;

internal struct CertificateTemplateAsn
{
	internal string TemplateID;

	internal int TemplateMajorVersion;

	internal int? TemplateMinorVersion;

	internal static CertificateTemplateAsn Decode(ReadOnlyMemory<byte> encoded, AsnEncodingRules ruleSet)
	{
		return Decode(Asn1Tag.Sequence, encoded, ruleSet);
	}

	internal static CertificateTemplateAsn Decode(Asn1Tag expectedTag, ReadOnlyMemory<byte> encoded, AsnEncodingRules ruleSet)
	{
		try
		{
			AsnValueReader reader = new AsnValueReader(encoded.Span, ruleSet);
			DecodeCore(ref reader, expectedTag, out var decoded);
			reader.ThrowIfNotEmpty();
			return decoded;
		}
		catch (AsnContentException inner)
		{
			throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding, inner);
		}
	}

	private static void DecodeCore(ref AsnValueReader reader, Asn1Tag expectedTag, out CertificateTemplateAsn decoded)
	{
		decoded = default;
		AsnValueReader asnValueReader = reader.ReadSequence(expectedTag);
		decoded.TemplateID = asnValueReader.ReadObjectIdentifier();
		if (!asnValueReader.TryReadInt32(out decoded.TemplateMajorVersion))
		{
			asnValueReader.ThrowIfNotEmpty();
		}
		if (asnValueReader.HasData && asnValueReader.PeekTag().HasSameClassAndValue(Asn1Tag.Integer))
		{
			if (asnValueReader.TryReadInt32(out var value))
			{
				decoded.TemplateMinorVersion = value;
			}
			else
			{
				asnValueReader.ThrowIfNotEmpty();
			}
		}
		asnValueReader.ThrowIfNotEmpty();
	}
}
