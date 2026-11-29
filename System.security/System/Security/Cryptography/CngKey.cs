using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

public sealed class CngKey : IDisposable
{
	public CngAlgorithm Algorithm => null;

	public CngAlgorithmGroup? AlgorithmGroup => null;

	public CngExportPolicies ExportPolicy => CngExportPolicies.None;

	public SafeNCryptKeyHandle Handle => null;

	public bool IsEphemeral => false;

	public bool IsMachineKey => false;

	public string? KeyName => null;

	public int KeySize => 0;

	public CngKeyUsages KeyUsage => CngKeyUsages.None;

	public nint ParentWindowHandle
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public CngProvider? Provider => null;

	public SafeNCryptProviderHandle ProviderHandle => null;

	public CngUIPolicy UIPolicy => null;

	public string? UniqueName => null;

	public void Delete()
	{
	}

	public void Dispose()
	{
	}

	public byte[] Export(CngKeyBlobFormat format)
	{
		return null;
	}

	public CngProperty GetProperty(string name, CngPropertyOptions options)
	{
		return default;
	}

	public bool HasProperty(string name, CngPropertyOptions options)
	{
		return false;
	}

	public void SetProperty(CngProperty property)
	{
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Create(CngAlgorithm algorithm)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Create(CngAlgorithm algorithm, string? keyName)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Create(CngAlgorithm algorithm, string? keyName, CngKeyCreationParameters? creationParameters)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static bool Exists(string keyName)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static bool Exists(string keyName, CngProvider provider)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static bool Exists(string keyName, CngProvider provider, CngKeyOpenOptions options)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Import(byte[] keyBlob, CngKeyBlobFormat format)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Import(byte[] keyBlob, CngKeyBlobFormat format, CngProvider provider)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Open(SafeNCryptKeyHandle keyHandle, CngKeyHandleOpenOptions keyHandleOpenOptions)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Open(string keyName)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Open(string keyName, CngProvider provider)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public static CngKey Open(string keyName, CngProvider provider, CngKeyOpenOptions openOptions)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}
}
