using System.IO;
using System.Runtime.Versioning;

namespace System.Security.Cryptography;

public sealed class RSACryptoServiceProvider : RSA, ICspAsymmetricAlgorithm, IRuntimeAlgorithm
{
	private readonly RSA _impl;

	private bool _publicOnly;

	[SupportedOSPlatform("windows")]
	public CspKeyContainerInfo CspKeyContainerInfo
	{
		get
		{
			throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_CAPI_Required, "CspKeyContainerInfo"));
		}
	}

	public override string? KeyExchangeAlgorithm => _impl.KeyExchangeAlgorithm;

	public override int KeySize
	{
		get
		{
			return _impl.KeySize;
		}
		set
		{
			_impl.KeySize = value;
		}
	}

	public override KeySizes[] LegalKeySizes => _impl.LegalKeySizes;

	public bool PersistKeyInCsp { get; set; }

	public bool PublicOnly => _publicOnly;

	public override string SignatureAlgorithm => "http://www.w3.org/2000/09/xmldsig#rsa-sha1";

	public static bool UseMachineKeyStore { get; set; }

	[UnsupportedOSPlatform("browser")]
	public RSACryptoServiceProvider()
		: this(1024)
	{
	}

	[UnsupportedOSPlatform("browser")]
	public RSACryptoServiceProvider(int dwKeySize)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(dwKeySize, "dwKeySize");
		_impl = RSA.Create(dwKeySize);
	}

	[SupportedOSPlatform("windows")]
	public RSACryptoServiceProvider(int dwKeySize, CspParameters parameters)
	{
		throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_CAPI_Required, "CspParameters"));
	}

	[SupportedOSPlatform("windows")]
	public RSACryptoServiceProvider(CspParameters parameters)
	{
		throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_CAPI_Required, "CspParameters"));
	}

	public byte[] Decrypt(byte[] rgb, bool fOAEP)
	{
		ArgumentNullException.ThrowIfNull(rgb, "rgb");
		if (rgb.Length != KeySize / 8)
		{
			throw new CryptographicException(SR.Cryptography_RSA_DecryptWrongSize);
		}
		return _impl.Decrypt(rgb, fOAEP ? RSAEncryptionPadding.OaepSHA1 : RSAEncryptionPadding.Pkcs1);
	}

	public override byte[] Decrypt(byte[] data, RSAEncryptionPadding padding)
	{
		ArgumentNullException.ThrowIfNull(data, "data");
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (!(padding == RSAEncryptionPadding.Pkcs1))
		{
			if (!(padding == RSAEncryptionPadding.OaepSHA1))
			{
				throw PaddingModeNotSupported();
			}
			return Decrypt(data, fOAEP: true);
		}
		return Decrypt(data, fOAEP: false);
	}

	public override bool TryDecrypt(ReadOnlySpan<byte> data, Span<byte> destination, RSAEncryptionPadding padding, out int bytesWritten)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (data.Length != KeySize / 8)
		{
			throw new CryptographicException(SR.Cryptography_RSA_DecryptWrongSize);
		}
		if (padding != RSAEncryptionPadding.Pkcs1 && padding != RSAEncryptionPadding.OaepSHA1)
		{
			throw PaddingModeNotSupported();
		}
		return _impl.TryDecrypt(data, destination, padding, out bytesWritten);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_impl.Dispose();
			base.Dispose(disposing);
		}
	}

	public byte[] Encrypt(byte[] rgb, bool fOAEP)
	{
		ArgumentNullException.ThrowIfNull(rgb, "rgb");
		return _impl.Encrypt(rgb, fOAEP ? RSAEncryptionPadding.OaepSHA1 : RSAEncryptionPadding.Pkcs1);
	}

	public override byte[] Encrypt(byte[] data, RSAEncryptionPadding padding)
	{
		ArgumentNullException.ThrowIfNull(data, "data");
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (!(padding == RSAEncryptionPadding.Pkcs1))
		{
			if (!(padding == RSAEncryptionPadding.OaepSHA1))
			{
				throw PaddingModeNotSupported();
			}
			return Encrypt(data, fOAEP: true);
		}
		return Encrypt(data, fOAEP: false);
	}

	public override bool TryEncrypt(ReadOnlySpan<byte> data, Span<byte> destination, RSAEncryptionPadding padding, out int bytesWritten)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSAEncryptionPadding.Pkcs1 && padding != RSAEncryptionPadding.OaepSHA1)
		{
			throw PaddingModeNotSupported();
		}
		return _impl.TryEncrypt(data, destination, padding, out bytesWritten);
	}

	public byte[] ExportCspBlob(bool includePrivateParameters)
	{
		return ExportParameters(includePrivateParameters).ToKeyBlob();
	}

	public override RSAParameters ExportParameters(bool includePrivateParameters)
	{
		return _impl.ExportParameters(includePrivateParameters);
	}

	public override void FromXmlString(string xmlString)
	{
		_impl.FromXmlString(xmlString);
	}

	public void ImportCspBlob(byte[] keyBlob)
	{
		RSAParameters parameters = keyBlob.ToRSAParameters(!IsPublic(keyBlob));
		ImportParameters(parameters);
	}

	public override void ImportParameters(RSAParameters parameters)
	{
		if (parameters.Exponent == null || parameters.Exponent.Length > 4)
		{
			throw new CryptographicException(SR.Argument_InvalidValue);
		}
		_impl.ImportParameters(parameters);
		_publicOnly = parameters.P == null || parameters.P.Length == 0;
	}

	public override void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<byte> passwordBytes, ReadOnlySpan<byte> source, out int bytesRead)
	{
		_impl.ImportEncryptedPkcs8PrivateKey(passwordBytes, source, out bytesRead);
	}

	public override void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<char> password, ReadOnlySpan<byte> source, out int bytesRead)
	{
		_impl.ImportEncryptedPkcs8PrivateKey(password, source, out bytesRead);
	}

	public override byte[] SignData(Stream data, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.SignData(data, hashAlgorithm, padding);
	}

	public override byte[] SignData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.SignData(data, offset, count, hashAlgorithm, padding);
	}

	public override bool TrySignData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding, out int bytesWritten)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.TrySignData(data, destination, hashAlgorithm, padding, out bytesWritten);
	}

	public byte[] SignData(byte[] buffer, int offset, int count, object halg)
	{
		return _impl.SignData(buffer, offset, count, CapiHelper.ObjToHashAlgorithmName(halg), RSASignaturePadding.Pkcs1);
	}

	public byte[] SignData(byte[] buffer, object halg)
	{
		return _impl.SignData(buffer, CapiHelper.ObjToHashAlgorithmName(halg), RSASignaturePadding.Pkcs1);
	}

	public byte[] SignData(Stream inputStream, object halg)
	{
		return _impl.SignData(inputStream, CapiHelper.ObjToHashAlgorithmName(halg), RSASignaturePadding.Pkcs1);
	}

	public override byte[] SignHash(byte[] hash, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.SignHash(hash, hashAlgorithm, padding);
	}

	public override bool TrySignHash(ReadOnlySpan<byte> hash, Span<byte> destination, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding, out int bytesWritten)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.TrySignHash(hash, destination, hashAlgorithm, padding, out bytesWritten);
	}

	public byte[] SignHash(byte[] rgbHash, string str)
	{
		ArgumentNullException.ThrowIfNull(rgbHash, "rgbHash");
		if (PublicOnly)
		{
			throw new CryptographicException(SR.Cryptography_CSP_NoPrivateKey);
		}
		HashAlgorithmName hashAlgorithm = CapiHelper.NameOrOidToHashAlgorithmName(str);
		return _impl.SignHash(rgbHash, hashAlgorithm, RSASignaturePadding.Pkcs1);
	}

	public override string ToXmlString(bool includePrivateParameters)
	{
		return _impl.ToXmlString(includePrivateParameters);
	}

	public bool VerifyData(byte[] buffer, object halg, byte[] signature)
	{
		return _impl.VerifyData(buffer, signature, CapiHelper.ObjToHashAlgorithmName(halg), RSASignaturePadding.Pkcs1);
	}

	public override bool VerifyData(byte[] data, int offset, int count, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.VerifyData(data, offset, count, signature, hashAlgorithm, padding);
	}

	public override bool VerifyData(ReadOnlySpan<byte> data, ReadOnlySpan<byte> signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.VerifyData(data, signature, hashAlgorithm, padding);
	}

	public override bool VerifyHash(byte[] hash, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		ArgumentNullException.ThrowIfNull(hash, "hash");
		ArgumentNullException.ThrowIfNull(signature, "signature");
		return VerifyHash((ReadOnlySpan<byte>)hash, (ReadOnlySpan<byte>)signature, hashAlgorithm, padding);
	}

	public override bool VerifyHash(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding)
	{
		ArgumentNullException.ThrowIfNull(padding, "padding");
		if (padding != RSASignaturePadding.Pkcs1)
		{
			throw PaddingModeNotSupported();
		}
		CheckSHA3HashAlgorithm(hashAlgorithm);
		return _impl.VerifyHash(hash, signature, hashAlgorithm, padding);
	}

	public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature)
	{
		ArgumentNullException.ThrowIfNull(rgbHash, "rgbHash");
		ArgumentNullException.ThrowIfNull(rgbSignature, "rgbSignature");
		return VerifyHash((ReadOnlySpan<byte>)rgbHash, (ReadOnlySpan<byte>)rgbSignature, CapiHelper.NameOrOidToHashAlgorithmName(str), RSASignaturePadding.Pkcs1);
	}

	private static CryptographicException PaddingModeNotSupported()
	{
		return new CryptographicException(SR.Cryptography_InvalidPaddingMode);
	}

	private static bool IsPublic(byte[] keyBlob)
	{
		ArgumentNullException.ThrowIfNull(keyBlob, "keyBlob");
		if (keyBlob[0] != 6)
		{
			return false;
		}
		if (keyBlob[11] != 49 || keyBlob[10] != 65 || keyBlob[9] != 83 || keyBlob[8] != 82)
		{
			return false;
		}
		return true;
	}

	private static void CheckSHA3HashAlgorithm(HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm == HashAlgorithmName.SHA3_256 || hashAlgorithm == HashAlgorithmName.SHA3_384 || hashAlgorithm == HashAlgorithmName.SHA3_512)
		{
			throw new CryptographicException(SR.Format(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name));
		}
	}
}
