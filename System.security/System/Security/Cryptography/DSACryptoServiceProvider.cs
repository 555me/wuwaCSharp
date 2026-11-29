using System.IO;
using System.Runtime.Versioning;

namespace System.Security.Cryptography;

public sealed class DSACryptoServiceProvider : DSA, ICspAsymmetricAlgorithm
{
	private readonly DSA _impl;

	private bool _publicOnly;

	private static readonly KeySizes[] s_legalKeySizesWindowsCsp = new KeySizes[1]
	{
		new KeySizes(512, 1024, 64)
	};

	private static readonly KeySizes[] s_legalKeySizesAndroid = new KeySizes[1]
	{
		new KeySizes(1024, 1024, 0)
	};

	private static readonly KeySizes[] s_legalKeySizes = (OperatingSystem.IsAndroid() ? s_legalKeySizesAndroid : s_legalKeySizesWindowsCsp);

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
			if (!value.IsLegalSize(s_legalKeySizes))
			{
				throw new CryptographicException(SR.Cryptography_InvalidKeySize);
			}
			_impl.KeySize = value;
		}
	}

	public override KeySizes[] LegalKeySizes => s_legalKeySizes.CloneKeySizesArray();

	public bool PersistKeyInCsp { get; set; }

	public bool PublicOnly => _publicOnly;

	public override string SignatureAlgorithm => "http://www.w3.org/2000/09/xmldsig#dsa-sha1";

	public static bool UseMachineKeyStore { get; set; }

	[UnsupportedOSPlatform("ios")]
	[UnsupportedOSPlatform("tvos")]
	public DSACryptoServiceProvider()
		: this(1024)
	{
	}

	[UnsupportedOSPlatform("ios")]
	[UnsupportedOSPlatform("tvos")]
	public DSACryptoServiceProvider(int dwKeySize)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(dwKeySize, "dwKeySize");
		_impl = DSA.Create();
		KeySize = dwKeySize;
	}

	[SupportedOSPlatform("windows")]
	public DSACryptoServiceProvider(int dwKeySize, CspParameters parameters)
	{
		throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_CAPI_Required, "CspParameters"));
	}

	[SupportedOSPlatform("windows")]
	public DSACryptoServiceProvider(CspParameters parameters)
	{
		throw new PlatformNotSupportedException(SR.Format(SR.Cryptography_CAPI_Required, "CspParameters"));
	}

	public override byte[] CreateSignature(byte[] rgbHash)
	{
		return _impl.CreateSignature(rgbHash);
	}

	public override bool TryCreateSignature(ReadOnlySpan<byte> hash, Span<byte> destination, out int bytesWritten)
	{
		return _impl.TryCreateSignature(hash, destination, out bytesWritten);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_impl.Dispose();
			base.Dispose(disposing);
		}
	}

	public byte[] ExportCspBlob(bool includePrivateParameters)
	{
		return ExportParameters(includePrivateParameters).ToKeyBlob();
	}

	public override DSAParameters ExportParameters(bool includePrivateParameters)
	{
		return _impl.ExportParameters(includePrivateParameters);
	}

	public override void FromXmlString(string xmlString)
	{
		_impl.FromXmlString(xmlString);
	}

	protected override byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return CryptographicOperations.HashData(hashAlgorithm, new ReadOnlySpan<byte>(data, offset, count));
	}

	protected override byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return CryptographicOperations.HashData(hashAlgorithm, data);
	}

	protected override bool TryHashData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, out int bytesWritten)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return CryptographicOperations.TryHashData(hashAlgorithm, data, destination, out bytesWritten);
	}

	public void ImportCspBlob(byte[] keyBlob)
	{
		DSAParameters parameters = keyBlob.ToDSAParameters(!IsPublic(keyBlob), null);
		ImportParameters(parameters);
	}

	public override void ImportParameters(DSAParameters parameters)
	{
		if (parameters.Y != null && parameters.Y.Length > 128)
		{
			throw new CryptographicException(SR.Argument_InvalidValue);
		}
		_impl.ImportParameters(parameters);
		_publicOnly = parameters.X == null;
	}

	public override void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<byte> passwordBytes, ReadOnlySpan<byte> source, out int bytesRead)
	{
		_impl.ImportEncryptedPkcs8PrivateKey(passwordBytes, source, out bytesRead);
	}

	public override void ImportEncryptedPkcs8PrivateKey(ReadOnlySpan<char> password, ReadOnlySpan<byte> source, out int bytesRead)
	{
		_impl.ImportEncryptedPkcs8PrivateKey(password, source, out bytesRead);
	}

	public byte[] SignData(byte[] buffer)
	{
		return _impl.SignData(buffer, HashAlgorithmName.SHA1);
	}

	public byte[] SignData(byte[] buffer, int offset, int count)
	{
		return _impl.SignData(buffer, offset, count, HashAlgorithmName.SHA1);
	}

	public byte[] SignData(Stream inputStream)
	{
		return _impl.SignData(inputStream, HashAlgorithmName.SHA1);
	}

	public override string ToXmlString(bool includePrivateParameters)
	{
		return _impl.ToXmlString(includePrivateParameters);
	}

	public override byte[] SignData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return _impl.SignData(data, offset, count, hashAlgorithm);
	}

	public override byte[] SignData(Stream data, HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return _impl.SignData(data, hashAlgorithm);
	}

	public override bool TrySignData(ReadOnlySpan<byte> data, Span<byte> destination, HashAlgorithmName hashAlgorithm, out int bytesWritten)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return _impl.TrySignData(data, destination, hashAlgorithm, out bytesWritten);
	}

	public byte[] SignHash(byte[] rgbHash, string str)
	{
		ArgumentNullException.ThrowIfNull(rgbHash, "rgbHash");
		if (PublicOnly)
		{
			throw new CryptographicException(SR.Cryptography_CSP_NoPrivateKey);
		}
		if (rgbHash.Length != 20)
		{
			throw new CryptographicException(SR.Format(SR.Cryptography_InvalidHashSize, "SHA1", 20));
		}
		if (str != null && !string.Equals(str, "SHA1", StringComparison.OrdinalIgnoreCase))
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, str);
		}
		return CreateSignature(rgbHash);
	}

	public bool VerifyData(byte[] rgbData, byte[] rgbSignature)
	{
		return _impl.VerifyData(rgbData, rgbSignature, HashAlgorithmName.SHA1);
	}

	public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature)
	{
		ArgumentNullException.ThrowIfNull(rgbHash, "rgbHash");
		ArgumentNullException.ThrowIfNull(rgbSignature, "rgbSignature");
		if (str != null && !string.Equals(str, "SHA1", StringComparison.OrdinalIgnoreCase))
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, str);
		}
		return _impl.VerifySignature(rgbHash, rgbSignature);
	}

	public override bool VerifyData(byte[] data, int offset, int count, byte[] signature, HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return _impl.VerifyData(data, offset, count, signature, hashAlgorithm);
	}

	public override bool VerifyData(Stream data, byte[] signature, HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return _impl.VerifyData(data, signature, hashAlgorithm);
	}

	public override bool VerifyData(ReadOnlySpan<byte> data, ReadOnlySpan<byte> signature, HashAlgorithmName hashAlgorithm)
	{
		if (hashAlgorithm != HashAlgorithmName.SHA1)
		{
			throw new CryptographicException(SR.Cryptography_UnknownHashAlgorithm, hashAlgorithm.Name);
		}
		return _impl.VerifyData(data, signature, hashAlgorithm);
	}

	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature)
	{
		return _impl.VerifySignature(rgbHash, rgbSignature);
	}

	public override bool VerifySignature(ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature)
	{
		return _impl.VerifySignature(hash, signature);
	}

	private static bool IsPublic(byte[] keyBlob)
	{
		ArgumentNullException.ThrowIfNull(keyBlob, "keyBlob");
		if (keyBlob[0] != 6)
		{
			return false;
		}
		if ((keyBlob[11] != 49 && keyBlob[11] != 51) || keyBlob[10] != 83 || keyBlob[9] != 83 || keyBlob[8] != 68)
		{
			return false;
		}
		return true;
	}
}
