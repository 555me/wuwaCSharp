using System.Formats.Asn1;
using System.Security.Cryptography.X509Certificates.Asn1;

namespace System.Security.Cryptography.X509Certificates;

internal class ManagedX509ExtensionProcessor
{
	public virtual bool SupportsLegacyBasicConstraintsExtension => false;

	public virtual byte[] EncodeX509KeyUsageExtension(X509KeyUsageFlags keyUsages)
	{
		KeyUsageFlagsAsn value = (KeyUsageFlagsAsn)(ReverseBitOrder((byte)keyUsages) | (ReverseBitOrder((byte)((ushort)keyUsages >> 8)) << 8));
		AsnWriter asnWriter = new AsnWriter(AsnEncodingRules.DER);
		asnWriter.WriteNamedBitList(value);
		return asnWriter.Encode();
	}

	public virtual void DecodeX509KeyUsageExtension(byte[] encoded, out X509KeyUsageFlags keyUsages)
	{
		KeyUsageFlagsAsn keyUsageFlagsAsn;
		try
		{
			AsnValueReader asnValueReader = new AsnValueReader(encoded, AsnEncodingRules.BER);
			keyUsageFlagsAsn = asnValueReader.ReadNamedBitListValue<KeyUsageFlagsAsn>();
			asnValueReader.ThrowIfNotEmpty();
		}
		catch (AsnContentException inner)
		{
			throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding, inner);
		}
		keyUsages = (X509KeyUsageFlags)(ReverseBitOrder((byte)keyUsageFlagsAsn) | (ReverseBitOrder((byte)((ushort)keyUsageFlagsAsn >> 8)) << 8));
	}

	public virtual byte[] EncodeX509BasicConstraints2Extension(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint)
	{
		BasicConstraintsAsn basicConstraintsAsn = new BasicConstraintsAsn
		{
			CA = certificateAuthority
		};
		if (hasPathLengthConstraint)
		{
			basicConstraintsAsn.PathLengthConstraint = pathLengthConstraint;
		}
		AsnWriter asnWriter = new AsnWriter(AsnEncodingRules.DER);
		basicConstraintsAsn.Encode(asnWriter);
		return asnWriter.Encode();
	}

	public virtual void DecodeX509BasicConstraintsExtension(byte[] encoded, out bool certificateAuthority, out bool hasPathLengthConstraint, out int pathLengthConstraint)
	{
		throw new PlatformNotSupportedException(SR.NotSupported_LegacyBasicConstraints);
	}

	public virtual void DecodeX509BasicConstraints2Extension(byte[] encoded, out bool certificateAuthority, out bool hasPathLengthConstraint, out int pathLengthConstraint)
	{
		BasicConstraintsAsn basicConstraintsAsn = BasicConstraintsAsn.Decode(encoded, AsnEncodingRules.BER);
		certificateAuthority = basicConstraintsAsn.CA;
		hasPathLengthConstraint = basicConstraintsAsn.PathLengthConstraint.HasValue;
		pathLengthConstraint = basicConstraintsAsn.PathLengthConstraint.GetValueOrDefault();
	}

	public virtual byte[] EncodeX509EnhancedKeyUsageExtension(OidCollection usages)
	{
		AsnWriter asnWriter = new AsnWriter(AsnEncodingRules.DER);
		using (asnWriter.PushSequence())
		{
			foreach (Oid usage in usages)
			{
				asnWriter.WriteObjectIdentifierForCrypto(usage.Value);
			}
		}
		return asnWriter.Encode();
	}

	public virtual void DecodeX509EnhancedKeyUsageExtension(byte[] encoded, out OidCollection usages)
	{
		try
		{
			AsnReader asnReader = new AsnReader(encoded, AsnEncodingRules.BER);
			AsnReader asnReader2 = asnReader.ReadSequence();
			asnReader.ThrowIfNotEmpty();
			usages = new OidCollection();
			while (asnReader2.HasData)
			{
				usages.Add(new Oid(asnReader2.ReadObjectIdentifier(), null));
			}
		}
		catch (AsnContentException inner)
		{
			throw new CryptographicException(SR.Cryptography_Der_Invalid_Encoding, inner);
		}
	}

	private static byte ReverseBitOrder(byte b)
	{
		return (byte)((ulong)((b * 8623620610L) & 0x10884422010L) % 1023uL);
	}
}
