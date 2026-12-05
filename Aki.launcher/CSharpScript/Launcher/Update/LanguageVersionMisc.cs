using System.Collections.Generic;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class LanguageVersionMisc : AppVersionMisc
{
	public string LanguageCode = "";

	private VersionItem? LangVersion;

	private bool IsSetLangVersion;

	public LanguageVersionMisc(string languageCode)
	{
		LanguageCode = languageCode;
	}

	protected override string GetUpdateVersionKey()
	{
		return "LanguageVersion_" + LanguageCode;
	}

	protected override string GetSaveUpdateVersionKey()
	{
		return "SavedLanguageVersion_" + LanguageCode;
	}

	protected override string GetIndexFilePrefix()
	{
		return "PatchList_" + LanguageCode + "_";
	}

	protected override string GetMountFileName()
	{
		return "Resource_" + LanguageCode + "_Mount.txt";
	}

	public override string GetResType()
	{
		return EResType.Resource.ToEnumString() + "_" + LanguageCode;
	}

	protected override string GetRemoteVersion()
	{
		if (!IsSetLangVersion)
		{
			if (RemoteInfo.Instance.Config?.Versions != null)
			{
				foreach (VersionItem version in RemoteInfo.Instance.Config.Versions)
				{
					if (version.Name == LanguageCode)
					{
						LangVersion = version;
						break;
					}
				}
			}
			IsSetLangVersion = true;
		}
		return LangVersion?.Version;
	}

	protected override Dictionary<string, string> GetRemoteSha1Map()
	{
		if (!IsSetLangVersion)
		{
			if (RemoteInfo.Instance.Config?.Versions != null)
			{
				foreach (VersionItem version in RemoteInfo.Instance.Config.Versions)
				{
					if (version.Name == LanguageCode)
					{
						LangVersion = version;
						break;
					}
				}
			}
			IsSetLangVersion = true;
		}
		return LangVersion?.IndexSha1;
	}

	public override void ClearAllPatchVersion(UObject worldContext)
	{
		base.ClearAllPatchVersion(worldContext);
		LauncherStorageLib.Instance.DeleteDeviceSavedString(GetUseLanguageSaveKey());
	}

	public bool HasMountFile()
	{
		return UBlueprintPathsLibrary.FileExists(GetMountFilePath());
	}

	public (long, long) CalculateLocalSize()
	{
		List<PatchFileInfo> list = ReadPatchFileInfoList();
		long num = 0L;
		long num2 = 0L;
		foreach (PatchFileInfo item in list)
		{
			num2 += item.PakSize.GetValueOrDefault();
			num2 += item.SigSize.GetValueOrDefault();
			num2 += item.UtocSize.GetValueOrDefault();
			num2 += item.UcasSize.GetValueOrDefault();
			if (UBlueprintPathsLibrary.FileExists(item.SavePath + EResFile.PAK.ToEnumString()))
			{
				num += item.PakSize.GetValueOrDefault();
			}
			else
			{
				string text = item.SavePath + EResFile.PAK.ToEnumString() + ".download";
				if (UBlueprintPathsLibrary.FileExists(text))
				{
					num += UKuroLauncherLibrary.GetFileSize(text);
				}
			}
			if (UBlueprintPathsLibrary.FileExists(item.SavePath + EResFile.SIG.ToEnumString()))
			{
				num += item.SigSize.GetValueOrDefault();
			}
			else
			{
				string text2 = item.SavePath + EResFile.SIG.ToEnumString() + ".download";
				if (UBlueprintPathsLibrary.FileExists(text2))
				{
					num += UKuroLauncherLibrary.GetFileSize(text2);
				}
			}
			if (UBlueprintPathsLibrary.FileExists(item.SavePath + EResFile.UTOC.ToEnumString()))
			{
				num += item.UtocSize.GetValueOrDefault();
			}
			else
			{
				string text3 = item.SavePath + EResFile.UTOC.ToEnumString() + ".download";
				if (UBlueprintPathsLibrary.FileExists(text3))
				{
					num += UKuroLauncherLibrary.GetFileSize(text3);
				}
			}
			if (UBlueprintPathsLibrary.FileExists(item.SavePath + EResFile.UCAS.ToEnumString()))
			{
				num += item.UcasSize.GetValueOrDefault();
				continue;
			}
			string text4 = item.SavePath + EResFile.UCAS.ToEnumString() + ".download";
			if (UBlueprintPathsLibrary.FileExists(text4))
			{
				num += UKuroLauncherLibrary.GetFileSize(text4);
			}
		}
		return (num, num2);
	}

	public bool NeedUpdate()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			return true;
		}
		if (LanguageCode == LauncherLanguageLib.Instance.PackageLanguage)
		{
			return true;
		}
		string text = (LauncherStorageLib.Instance.GetDeviceSavedString(GetUseLanguageSaveKey(), "") ?? "").Trim();
		if (text == null || text.Length <= 0)
		{
			if (HasNewResourceVersionBaseOnPackage())
			{
				return !IsFirstUpdateResources();
			}
			return false;
		}
		return true;
	}

	public override bool NeedCheckAppRestart()
	{
		return false;
	}

	public void DeleteSavedVersion(UObject worldContext)
	{
		LauncherStorageLib.Instance.SetDeviceSavedString(GetSaveUpdateVersionKey(), PackageVersion);
		LauncherStorageLib.Instance.DeleteDeviceSavedString(GetUseLanguageSaveKey());
	}

	private string GetUseLanguageSaveKey()
	{
		return "UseLanguage_" + LanguageCode;
	}

	public void SetUseLanguagePackage()
	{
		LauncherStorageLib.Instance.SetDeviceSavedString(GetUseLanguageSaveKey(), "1");
	}
}
