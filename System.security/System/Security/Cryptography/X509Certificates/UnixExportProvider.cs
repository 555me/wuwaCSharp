using System.Buffers;
using System.Formats.Asn1;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Asn1;
using System.Security.Cryptography.Asn1.Pkcs12;
using System.Security.Cryptography.Pkcs;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography.X509Certificates;

internal abstract class UnixExportProvider : IExportPal, IDisposable
{
	private static readonly Asn1Tag s_contextSpecific0 = new Asn1Tag(TagClass.ContextSpecific, 0, isConstructed: true);

	internal static readonly PbeParameters s_windowsPbe = new PbeParameters(PbeEncryptionAlgorithm.TripleDes3KeyPkcs12, HashAlgorithmName.SHA1, 2000);

	protected ICertificatePalCore _singleCertPal;

	protected X509Certificate2Collection _certs;

	internal UnixExportProvider(ICertificatePalCore singleCertPal)
	{
		_singleCertPal = singleCertPal;
	}

	internal UnixExportProvider(X509Certificate2Collection certs)
	{
		_certs = certs;
	}

	public void Dispose()
	{
		_singleCertPal = null;
		_certs = null;
	}

	protected abstract byte[] ExportPkcs7();

	protected abstract byte[] ExportPkcs8(ICertificatePalCore certificatePal, ReadOnlySpan<char> password);

	public byte[] Export(X509ContentType contentType, SafePasswordHandle password)
	{
		switch (contentType)
		{
		case X509ContentType.Cert:
			return ExportX509Der();
		case X509ContentType.Pfx:
			return ExportPfx(password);
		case X509ContentType.Pkcs7:
			return ExportPkcs7();
		case X509ContentType.SerializedCert:
		case X509ContentType.SerializedStore:
			throw new PlatformNotSupportedException(SR.Cryptography_Unix_X509_SerializedExport);
		default:
			throw new CryptographicException(SR.Cryptography_X509_InvalidContentType);
		}
	}

	private byte[] ExportX509Der()
	{
		if (_singleCertPal != null)
		{
			return _singleCertPal.RawData;
		}
		if (_certs.Count == 0)
		{
			return null;
		}
		return _certs[0].RawData;
	}

	private byte[] ExportPfx(SafePasswordHandle password)
	{
		int num = 1;
		if (_singleCertPal == null)
		{
			num = _certs.Count;
		}
		CertBagAsn[] array = ArrayPool<CertBagAsn>.Shared.Rent(num);
		SafeBagAsn[] array2 = ArrayPool<SafeBagAsn>.Shared.Rent(num);
		AttributeAsn[] array3 = ArrayPool<AttributeAsn>.Shared.Rent(num);
		array3.AsSpan(0, num).Clear();
		AsnWriter tmpWriter = new AsnWriter(AsnEncodingRules.DER);
		ArraySegment<byte> arraySegment = default;
		bool success = false;
		try
		{
			password.DangerousAddRef(ref success);
			ReadOnlySpan<char> passwordSpan = password.DangerousGetSpan();
			int keyIdx = 0;
			int certIdx = 0;
			if (_singleCertPal != null)
			{
				BuildBags(_singleCertPal, passwordSpan, tmpWriter, array, array3, array2, ref certIdx, ref keyIdx);
			}
			else
			{
				foreach (X509Certificate2 cert in _certs)
				{
					BuildBags(cert.Pal, passwordSpan, tmpWriter, array, array3, array2, ref certIdx, ref keyIdx);
				}
			}
			arraySegment = EncodeAuthSafe(tmpWriter, array2, keyIdx, array, array3, certIdx, passwordSpan);
			return MacAndEncode(tmpWriter, arraySegment, passwordSpan);
		}
		finally
		{
			if (success)
			{
				password.DangerousRelease();
			}
			array3.AsSpan(0, num).Clear();
			array.AsSpan(0, num).Clear();
			array2.AsSpan(0, num).Clear();
			ArrayPool<AttributeAsn>.Shared.Return(array3);
			ArrayPool<CertBagAsn>.Shared.Return(array);
			ArrayPool<SafeBagAsn>.Shared.Return(array2);
			if (arraySegment.Array != null)
			{
				CryptoPool.Return(arraySegment);
			}
		}
	}

	private void BuildBags(ICertificatePalCore certPal, ReadOnlySpan<char> passwordSpan, AsnWriter tmpWriter, CertBagAsn[] certBags, AttributeAsn[] certAttrs, SafeBagAsn[] keyBags, ref int certIdx, ref int keyIdx)
	{
		tmpWriter.WriteOctetString(certPal.RawData);
		certBags[certIdx] = new CertBagAsn
		{
			CertId = "1.2.840.113549.1.9.22.1",
			CertValue = tmpWriter.Encode()
		};
		tmpWriter.Reset();
		if (certPal.HasPrivateKey)
		{
			byte[] array = new byte[6] { 4, 4, 0, 0, 0, 0 };
			MemoryMarshal.Write(array.AsSpan(2), in keyIdx);
			AttributeAsn attributeAsn = new AttributeAsn
			{
				AttrType = "1.2.840.113549.1.9.21",
				AttrValues = new ReadOnlyMemory<byte>[1] { array }
			};
			keyBags[keyIdx] = new SafeBagAsn
			{
				BagId = "1.2.840.113549.1.12.10.1.2",
				BagValue = ExportPkcs8(certPal, passwordSpan),
				BagAttributes = new AttributeAsn[1] { attributeAsn }
			};
			certAttrs[certIdx] = attributeAsn;
			keyIdx++;
		}
		certIdx++;
	}

	private static ArraySegment<byte> EncodeAuthSafe(AsnWriter tmpWriter, SafeBagAsn[] keyBags, int keyCount, CertBagAsn[] certBags, AttributeAsn[] certAttrs, int certIdx, ReadOnlySpan<char> passwordSpan)
	{
		string encryptionAlgorithmOid = null;
		bool isPkcs = false;
		string hmacOid = null;
		ArraySegment<byte> arraySegment = default;
		ArraySegment<byte> arraySegment2 = default;
		try
		{
			if (keyCount > 0)
			{
				arraySegment = EncodeKeys(tmpWriter, keyBags, keyCount);
			}
			Span<byte> span = stackalloc byte[16];
			RandomNumberGenerator.Fill(span);
			Span<byte> certContentsIv = stackalloc byte[8];
			if (certIdx > 0)
			{
				arraySegment2 = EncodeCerts(tmpWriter, certBags, certAttrs, certIdx, span, passwordSpan, certContentsIv, out hmacOid, out encryptionAlgorithmOid, out isPkcs);
			}
			return EncodeAuthSafe(tmpWriter, arraySegment, arraySegment2, isPkcs, hmacOid, encryptionAlgorithmOid, span, certContentsIv);
		}
		finally
		{
			if (arraySegment2.Array != null)
			{
				CryptoPool.Return(arraySegment2);
			}
			if (arraySegment.Array != null)
			{
				CryptoPool.Return(arraySegment);
			}
		}
	}

	private static ArraySegment<byte> EncodeKeys(AsnWriter tmpWriter, SafeBagAsn[] keyBags, int keyCount)
	{
		using (tmpWriter.PushSequence())
		{
			for (int i = 0; i < keyCount; i++)
			{
				keyBags[i].Encode(tmpWriter);
			}
		}
		int bytesWritten = tmpWriter.GetEncodedLength();
		byte[] array = CryptoPool.Rent(bytesWritten);
		if (!tmpWriter.TryEncode(array, out bytesWritten))
		{
			throw new InvalidOperationException();
		}
		tmpWriter.Reset();
		return new ArraySegment<byte>(array, 0, bytesWritten);
	}

	private static ArraySegment<byte> EncodeCerts(AsnWriter tmpWriter, CertBagAsn[] certBags, AttributeAsn[] certAttrs, int certCount, Span<byte> salt, ReadOnlySpan<char> passwordSpan, Span<byte> certContentsIv, out string hmacOid, out string encryptionAlgorithmOid, out bool isPkcs12)
	{
		tmpWriter.PushSequence();
		PasswordBasedEncryption.InitiateEncryption(s_windowsPbe, out var cipher, out hmacOid, out encryptionAlgorithmOid, out isPkcs12);
		using (cipher)
		{
			for (int num = certCount - 1; num >= 0; num--)
			{
				tmpWriter.PushSequence();
				tmpWriter.WriteObjectIdentifierForCrypto("1.2.840.113549.1.12.10.1.3");
				tmpWriter.PushSequence(s_contextSpecific0);
				certBags[num].Encode(tmpWriter);
				tmpWriter.PopSequence(s_contextSpecific0);
				if (certAttrs[num].AttrType != null)
				{
					tmpWriter.PushSetOf();
					certAttrs[num].Encode(tmpWriter);
					tmpWriter.PopSetOf();
				}
				tmpWriter.PopSequence();
			}
			tmpWriter.PopSequence();
			int num2 = cipher.BlockSize >> 3;
			byte[] array = CryptoPool.Rent(checked(tmpWriter.GetEncodedLength() + num2));
			int count = PasswordBasedEncryption.Encrypt(passwordSpan, ReadOnlySpan<byte>.Empty, cipher, isPkcs12, tmpWriter, s_windowsPbe, salt, array, certContentsIv);
			tmpWriter.Reset();
			return new ArraySegment<byte>(array, 0, count);
		}
	}

	private static ArraySegment<byte> EncodeAuthSafe(AsnWriter tmpWriter, ReadOnlyMemory<byte> encodedKeyContents, ReadOnlyMemory<byte> encodedCertContents, bool isPkcs12, string hmacOid, string encryptionAlgorithmOid, Span<byte> salt, Span<byte> certContentsIv)
	{
		tmpWriter.PushSequence();
		if (!encodedKeyContents.IsEmpty)
		{
			tmpWriter.PushSequence();
			tmpWriter.WriteObjectIdentifier("1.2.840.113549.1.7.1");
			tmpWriter.PushSequence(s_contextSpecific0);
			ReadOnlySpan<byte> span = encodedKeyContents.Span;
			tmpWriter.WriteOctetString(span);
			tmpWriter.PopSequence(s_contextSpecific0);
			tmpWriter.PopSequence();
		}
		if (!encodedCertContents.IsEmpty)
		{
			tmpWriter.PushSequence();
			tmpWriter.WriteObjectIdentifier("1.2.840.113549.1.7.6");
			tmpWriter.PushSequence(s_contextSpecific0);
			tmpWriter.PushSequence();
			tmpWriter.WriteInteger(0L);
			tmpWriter.PushSequence();
			tmpWriter.WriteObjectIdentifier("1.2.840.113549.1.7.1");
			PasswordBasedEncryption.WritePbeAlgorithmIdentifier(tmpWriter, isPkcs12, encryptionAlgorithmOid, salt, s_windowsPbe.IterationCount, hmacOid, certContentsIv);
			tmpWriter.WriteOctetString(encodedCertContents.Span, s_contextSpecific0);
			tmpWriter.PopSequence();
			tmpWriter.PopSequence();
			tmpWriter.PopSequence(s_contextSpecific0);
			tmpWriter.PopSequence();
		}
		tmpWriter.PopSequence();
		int bytesWritten = tmpWriter.GetEncodedLength();
		byte[] array = CryptoPool.Rent(bytesWritten);
		if (!tmpWriter.TryEncode(array, out bytesWritten))
		{
			throw new InvalidOperationException();
		}
		tmpWriter.Reset();
		return new ArraySegment<byte>(array, 0, bytesWritten);
	}

	private static byte[] MacAndEncode(AsnWriter tmpWriter, ReadOnlyMemory<byte> encodedAuthSafe, ReadOnlySpan<char> passwordSpan)
	{
		Span<byte> span = stackalloc byte[20];
		Span<byte> span2 = stackalloc byte[20];
		Span<byte> span3 = stackalloc byte[20];
		RandomNumberGenerator.Fill(span2);
		Pkcs12Kdf.DeriveMacKey(passwordSpan, HashAlgorithmName.SHA1, s_windowsPbe.IterationCount, span2, span);
		if (HMACSHA1.HashData(span, encodedAuthSafe.Span, span3) != 20)
		{
			throw new CryptographicException();
		}
		CryptographicOperations.ZeroMemory(span);
		tmpWriter.PushSequence();
		tmpWriter.WriteInteger(3L);
		tmpWriter.PushSequence();
		tmpWriter.WriteObjectIdentifier("1.2.840.113549.1.7.1");
		tmpWriter.PushSequence(s_contextSpecific0);
		tmpWriter.WriteOctetString(encodedAuthSafe.Span);
		tmpWriter.PopSequence(s_contextSpecific0);
		tmpWriter.PopSequence();
		tmpWriter.PushSequence();
		tmpWriter.PushSequence();
		tmpWriter.PushSequence();
		tmpWriter.WriteObjectIdentifier("1.3.14.3.2.26");
		tmpWriter.PopSequence();
		tmpWriter.WriteOctetString(span3);
		tmpWriter.PopSequence();
		tmpWriter.WriteOctetString(span2);
		tmpWriter.WriteInteger(s_windowsPbe.IterationCount);
		tmpWriter.PopSequence();
		tmpWriter.PopSequence();
		return tmpWriter.Encode();
	}
}
