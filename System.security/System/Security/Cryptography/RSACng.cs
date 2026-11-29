using System.Runtime.Versioning;

namespace System.Security.Cryptography;

public sealed class RSACng : RSA
{
	public CngKey Key => null;

	[SupportedOSPlatform("windows")]
	public RSACng()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public RSACng(int keySize)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public RSACng(CngKey key)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	public override RSAParameters ExportParameters(bool includePrivateParameters)
	{
		return default;
	}

	public override void ImportParameters(RSAParameters parameters)
	{
	}
}
