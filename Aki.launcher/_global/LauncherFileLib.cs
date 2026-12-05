using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Util;
using UnrealEngine;

public class LauncherFileLib : IStaticVariableResetter
{
	public static bool HadDeletion;

	static LauncherFileLib()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		HadDeletion = false;
	}

	public static void ResetStaticDefaultValue()
	{
		HadDeletion = false;
	}

	public static void ClearOldPackageResDir(string oldVer = "")
	{
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string text = UKuroLauncherLibrary.GameSavedDir() + "Resources/";
		TArray<string> directories = UKuroStaticLibrary.GetDirectories(text);
		string text2 = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadConfig, "") ?? "";
		LauncherLog.Instance.Info("pre download record", ("preVer", (object)text2));
		if (!string.IsNullOrEmpty(text2))
		{
			VersionInfo item = VersionInfo.TryParse(appVersion).Item2;
			VersionInfo item2 = VersionInfo.TryParse(text2).Item2;
			if (item != null && item2 != null && VersionInfo.LessThanOrEqual(item2, item))
			{
				text2 = "";
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("appVer", appVersion);
				buffer[1] = ("preVer", text2);
				instance.Info("pre download record is <= appVer, preVer reset.", buffer);
			}
		}
		int num = directories.Num();
		for (int i = 0; i < num; i++)
		{
			string text3 = directories.Get(i);
			if (!(text3 == appVersion) && !(text3 == EResType.Video.ToEnumString()) && (string.IsNullOrEmpty(text2) || !(text3 == text2)) && (string.IsNullOrEmpty(oldVer) || !(text3 == oldVer)))
			{
				UKuroLauncherLibrary.DeleteDirectory(text + text3);
				HadDeletion = true;
			}
		}
	}

	public static void ClearResDirs(string resDir, ISet<string> retainVersions)
	{
		TArray<string> directories = UKuroStaticLibrary.GetDirectories(resDir);
		int num = directories.Num();
		for (int i = 0; i < num; i++)
		{
			string text = directories.Get(i);
			if (!retainVersions.Contains(text))
			{
				UKuroLauncherLibrary.DeleteDirectory(resDir + text);
				HadDeletion = true;
			}
		}
	}

	public static void RemoveDownloadFile(string filePath)
	{
		if (!string.IsNullOrEmpty(filePath) && UBlueprintPathsLibrary.FileExists(filePath))
		{
			UKuroLauncherLibrary.DeleteFile(filePath);
		}
		string text = filePath + ".download";
		if (!string.IsNullOrEmpty(filePath) && UBlueprintPathsLibrary.FileExists(text))
		{
			UKuroLauncherLibrary.DeleteFile(text);
		}
	}
}
