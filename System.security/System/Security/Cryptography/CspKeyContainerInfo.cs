using System.Runtime.Versioning;

namespace System.Security.Cryptography;

[SupportedOSPlatform("windows")]
public sealed class CspKeyContainerInfo
{
	public bool Accessible
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public bool Exportable
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public bool HardwareDevice
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public string KeyContainerName
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public KeyNumber KeyNumber
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public bool MachineKeyStore
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public bool Protected
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public string ProviderName
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public int ProviderType
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public bool RandomlyGenerated
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public bool Removable
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public string UniqueKeyContainerName
	{
		get
		{
			throw GetPlatformNotSupported();
		}
	}

	public CspKeyContainerInfo(CspParameters parameters)
	{
		throw GetPlatformNotSupported();
	}

	private static PlatformNotSupportedException GetPlatformNotSupported()
	{
		return new PlatformNotSupportedException(SR.Format(SR.Cryptography_CAPI_Required, "CspKeyContainerInfo"));
	}
}
