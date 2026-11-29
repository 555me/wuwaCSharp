using System.Runtime.Versioning;

namespace System.Security.Cryptography;

public sealed class TripleDESCng : TripleDES
{
	[SupportedOSPlatform("windows")]
	public TripleDESCng()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public TripleDESCng(string keyName)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public TripleDESCng(string keyName, CngProvider provider)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public TripleDESCng(string keyName, CngProvider provider, CngKeyOpenOptions openOptions)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	public override void GenerateKey()
	{
	}

	public override void GenerateIV()
	{
	}

	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[]? rgbIV)
	{
		return null;
	}

	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[]? rgbIV)
	{
		return null;
	}
}
