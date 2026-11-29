using System.IO;
using System.Runtime.Versioning;

namespace System.Security.Cryptography;

public sealed class ECDsaCng : ECDsa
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

	public CngKey Key => null;

	[SupportedOSPlatform("windows")]
	public ECDsaCng()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public ECDsaCng(int keySize)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public ECDsaCng(CngKey key)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public ECDsaCng(ECCurve curve)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[Obsolete("ToXmlString and FromXmlString have no implementation for ECC types, and are obsolete. Use a standard import and export format such as ExportSubjectPublicKeyInfo or ImportSubjectPublicKeyInfo for public keys and ExportPkcs8PrivateKey or ImportPkcs8PrivateKey for private keys.", DiagnosticId = "SYSLIB0042", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public void FromXmlString(string xml, ECKeyXmlFormat format)
	{
	}

	public byte[] SignData(byte[] data)
	{
		return null;
	}

	public byte[] SignData(byte[] data, int offset, int count)
	{
		return null;
	}

	public byte[] SignData(Stream data)
	{
		return null;
	}

	[Obsolete("ToXmlString and FromXmlString have no implementation for ECC types, and are obsolete. Use a standard import and export format such as ExportSubjectPublicKeyInfo or ImportSubjectPublicKeyInfo for public keys and ExportPkcs8PrivateKey or ImportPkcs8PrivateKey for private keys.", DiagnosticId = "SYSLIB0042", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public string ToXmlString(ECKeyXmlFormat format)
	{
		return null;
	}

	public bool VerifyData(byte[] data, byte[] signature)
	{
		return false;
	}

	public bool VerifyData(byte[] data, int offset, int count, byte[] signature)
	{
		return false;
	}

	public bool VerifyData(Stream data, byte[] signature)
	{
		return false;
	}

	public override byte[] SignHash(byte[] hash)
	{
		return null;
	}

	public override bool VerifyHash(byte[] hash, byte[] signature)
	{
		return false;
	}
}
