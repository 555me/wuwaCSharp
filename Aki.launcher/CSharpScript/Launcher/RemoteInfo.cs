using System.Collections.Generic;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher;

public class RemoteInfo : Singleton
{
	private RemoteVersionConfig? VersionConfig;

	public RemoteConfig? Config;

	public RemoteVersionConfig? PreVerConfig;

	public readonly bool EnableResourceQualityTier = true;

	public readonly Dictionary<ETier, RemoteVersionConfig> NewTierConfig = new Dictionary<ETier, RemoteVersionConfig>();

	public ETier ActiveTier;

	private static RemoteInfo? _instance;

	public RemoteVersionConfig? NewConfig
	{
		get
		{
			return VersionConfig;
		}
		set
		{
			VersionConfig = value;
		}
	}

	public static RemoteInfo Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new RemoteInfo();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool IsResourceQualityTierEnabled()
	{
		if (!EnableResourceQualityTier)
		{
			return false;
		}
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsOnlyPlatform() && !CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform())
		{
			return CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform();
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		RemoteInfo? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static RemoteInfo()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
