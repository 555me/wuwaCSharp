using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

public sealed class ECDiffieHellmanCng : ECDiffieHellman
{
	public CngAlgorithm HashAlgorithm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[]? HmacKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public CngKey Key => null;

	public ECDiffieHellmanKeyDerivationFunction KeyDerivationFunction
	{
		get
		{
			return ECDiffieHellmanKeyDerivationFunction.Hash;
		}
		set
		{
		}
	}

	public byte[]? Label
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[]? SecretAppend
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[]? SecretPrepend
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[]? Seed
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool UseSecretAgreementAsHmacKey => false;

	public override ECDiffieHellmanPublicKey PublicKey => null;

	[SupportedOSPlatform("windows")]
	public ECDiffieHellmanCng()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public ECDiffieHellmanCng(int keySize)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public ECDiffieHellmanCng(CngKey key)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public ECDiffieHellmanCng(ECCurve curve)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	public SafeNCryptSecretHandle DeriveSecretAgreementHandle(CngKey otherPartyPublicKey)
	{
		return null;
	}

	public SafeNCryptSecretHandle DeriveSecretAgreementHandle(ECDiffieHellmanPublicKey otherPartyPublicKey)
	{
		return null;
	}

	public byte[] DeriveKeyMaterial(CngKey otherPartyPublicKey)
	{
		return null;
	}

	[Obsolete("ToXmlString and FromXmlString have no implementation for ECC types, and are obsolete. Use a standard import and export format such as ExportSubjectPublicKeyInfo or ImportSubjectPublicKeyInfo for public keys and ExportPkcs8PrivateKey or ImportPkcs8PrivateKey for private keys.", DiagnosticId = "SYSLIB0042", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public void FromXmlString(string xml, ECKeyXmlFormat format)
	{
	}

	[Obsolete("ToXmlString and FromXmlString have no implementation for ECC types, and are obsolete. Use a standard import and export format such as ExportSubjectPublicKeyInfo or ImportSubjectPublicKeyInfo for public keys and ExportPkcs8PrivateKey or ImportPkcs8PrivateKey for private keys.", DiagnosticId = "SYSLIB0042", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public string ToXmlString(ECKeyXmlFormat format)
	{
		return null;
	}
}
