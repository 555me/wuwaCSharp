using CSharpScript.Launcher.Platform;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class AppPathMisc
{
	private string SaveDir = "";

	private string Platform = "";

	private string InternalUse = "";

	public string GetPatchSaveDir()
	{
		if (string.IsNullOrEmpty(SaveDir))
		{
			SaveDir = UKuroLauncherLibrary.GameSavedDir() + "Resources/";
		}
		return SaveDir;
	}

	public string GetPlatform()
	{
		if (string.IsNullOrEmpty(Platform))
		{
			Platform = KuroApplication.IniPlatformNameIncludeEditor();
		}
		return Platform;
	}

	public string GetInternalUseType()
	{
		if (string.IsNullOrEmpty(InternalUse))
		{
			InternalUse = UKuroLauncherLibrary.GetAppInternalUseType();
		}
		return InternalUse;
	}

	public string GetManifestRoute(string resUri, string latestVersion, string manifestName)
	{
		return $"{resUri}/{GetPlatform()}/{latestVersion}/{manifestName}.txt";
	}

	public string GetResFileRoute(string resUri, string latestVersion, string fileName)
	{
		return $"{resUri}/{GetPlatform()}/{latestVersion}/{fileName}";
	}

	public string GetManifestPath(string packageVersion, string latestVersion, string manifestName)
	{
		return $"{GetPatchSaveDir()}{packageVersion}/ResManifest/{manifestName}_{latestVersion}.txt";
	}

	public string GetResFilePath(string packageVersion, string patchVersion, string resType, string fileName)
	{
		return GetResFileDir(packageVersion, patchVersion, resType) + fileName;
	}

	public string GetResFileDir(string packageVersion, string patchVersion, string resType)
	{
		string text = $"{GetPatchSaveDir()}{packageVersion}/{resType}/{patchVersion}/";
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
		{
			return text;
		}
		return text.ToLower();
	}

	public string GetMountManifestPath(string packageVersion, string mountFileName)
	{
		return GetPatchSaveDir() + packageVersion + "/Mount/" + mountFileName;
	}

	public string GetDiffFilePath(string packageVersion, string latestVersion, string resType, string fileName)
	{
		return $"{GetPatchSaveDir()}{packageVersion}/Diff/{resType}/{latestVersion}/{fileName}";
	}

	public (long, long) GetTotalAndFreeSpace(string dirPath)
	{
		long item = 0L;
		return (UKuroLauncherLibrary.GetTotalAndFreeSpace(dirPath, ref item), item);
	}
}
