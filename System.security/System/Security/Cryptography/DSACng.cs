using System.Runtime.Versioning;

namespace System.Security.Cryptography;

public sealed class DSACng : DSA
{
	public CngKey Key => null;

	[SupportedOSPlatform("windows")]
	public DSACng()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public DSACng(int keySize)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public DSACng(CngKey key)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	public override byte[] CreateSignature(byte[] rgbHash)
	{
		return null;
	}

	public override DSAParameters ExportParameters(bool includePrivateParameters)
	{
		return default;
	}

	public override void ImportParameters(DSAParameters parameters)
	{
	}

	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature)
	{
		return false;
	}
}
