using System.Text.RegularExpressions;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform;

public class CloudGameManagerLauncher : Singleton
{
	public const string CLOUD_GAME_REBOOT_CMD = "-Reboot";

	public const string CLOUD_GAME_PRE_LAUNCH_CMD = "-CloudGamePreLaunch";

	private readonly Regex CloudGameServerTagRegex = new Regex("-ServerTag=([^\\s]+)");

	private bool IsInited;

	public bool IsPreLaunch;

	public string ServerTag = "";

	private static CloudGameManagerLauncher? _instance;

	public static CloudGameManagerLauncher Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CloudGameManagerLauncher();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		if (!Platform.Instance.IsCloudGame() || IsInited)
		{
			return;
		}
		IsInited = true;
		string commandLine = UKismetSystemLibrary.GetCommandLine();
		IsPreLaunch = commandLine.Contains("-CloudGamePreLaunch");
		bool flag = commandLine.Contains("-Reboot");
		Match match = CloudGameServerTagRegex.Match(commandLine);
		if (match.Success)
		{
			ServerTag = match.Groups[1].Value;
		}
		if (!IsPreLaunch)
		{
			Match match2 = new Regex("-CloudGamePlatform=([^\\s]+)").Match(commandLine);
			if (match2.Success)
			{
				Platform.Instance.CloudGamePlatform = match2.Groups[1].Value;
			}
		}
		if (IsPreLaunch && !flag)
		{
			LauncherStorageLib.Instance.LockDbPath(isLockDbPath: true, "CloudGameManagerLauncher");
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("IsPreLaunch", IsPreLaunch);
		buffer[1] = ("isReboot", flag);
		buffer[2] = ("ServerTag", ServerTag);
		instance.Info("云游戏初始化 launcher", buffer);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CloudGameManagerLauncher? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CloudGameManagerLauncher()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
