using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public abstract class AppVersionMisc
{
	protected string PackageVersion = "";

	protected string LocalResourceVersion = "";

	protected List<string>? LocalResourceVersions;

	protected string LocalSaveResourceVersion = "";

	protected List<string>? LocalSaveResourceVersions;

	protected string LatestVersion = "";

	protected bool HasUpdatedResource;

	protected List<string>? IndexSha1s;

	protected List<string>? UpdateVersionNodes;

	protected List<string>? UpdatePreVersionNodes;

	private bool BasePackageNeedDownloadRes;

	private bool NeedRevertVersion;

	private readonly HashSet<string> RevertVersions = new HashSet<string>();

	public void Init(UObject worldContext)
	{
		PackageVersion = UKuroLauncherLibrary.GetAppVersion();
		SetVersions(LauncherStorageLib.Instance.GetDeviceSavedString(GetUpdateVersionKey(), PackageVersion), LauncherStorageLib.Instance.GetDeviceSavedString(GetSaveUpdateVersionKey(), PackageVersion), GetRemoteVersion(), GetRemoteSha1Map());
		List<string> list = new List<string>();
		foreach (string localSaveResourceVersion in LocalSaveResourceVersions)
		{
			if (!(localSaveResourceVersion == PackageVersion) || BasePackageNeedDownloadRes)
			{
				list.Add(localSaveResourceVersion);
			}
		}
		if (LocalSaveResourceVersion != LatestVersion && LatestVersion != PackageVersion)
		{
			list.Add(LatestVersion);
		}
		UpdateVersionNodes = list;
		UpdatePreVersionNodes = new List<string>();
		if (LatestVersion == PackageVersion && BasePackageNeedDownloadRes)
		{
			UpdatePreVersionNodes.Add(PackageVersion);
		}
		if (LatestVersion != PackageVersion)
		{
			UpdatePreVersionNodes.Add(PackageVersion);
		}
		for (int i = 0; i < UpdateVersionNodes.Count - 1; i++)
		{
			string item = UpdateVersionNodes[i];
			UpdatePreVersionNodes.Add(item);
		}
	}

	protected void SetVersions(string resVersion, string resSaveVersion, string latestVersion, Dictionary<string, string> sha1Map)
	{
		List<string> list = new List<string>(resVersion.Split(','));
		string text = list[list.Count - 1];
		List<string> list2 = new List<string>(resSaveVersion.Split(','));
		string text2 = list2[list2.Count - 1];
		if (string.IsNullOrEmpty(latestVersion))
		{
			LauncherLog.Instance.Warn("远程版本号为空，使用包体版本号做为线上最新版本号", default(ReadOnlySpan<(string, object)>));
			LocalResourceVersions = list;
			LocalResourceVersion = text;
			LocalSaveResourceVersions = list2;
			LocalSaveResourceVersion = text2;
			LatestVersion = PackageVersion;
			HasUpdatedResource = true;
			return;
		}
		LatestVersion = latestVersion;
		var (flag, versionInfo) = VersionInfo.TryParse(latestVersion);
		var (flag2, versionInfo2) = VersionInfo.TryParse(text);
		var (flag3, versionInfo3) = VersionInfo.TryParse(text2);
		if (!flag || versionInfo == null || !flag2 || versionInfo2 == null || !flag3 || versionInfo3 == null)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Type", GetResType());
			buffer[1] = ("latestVer", latestVersion);
			buffer[2] = ("localVer", text);
			buffer[3] = ("localSaveVer", text2);
			instance.Error("转版本号失败", buffer);
			throw new Exception("转版本号失败");
		}
		bool flag4 = false;
		bool flag5 = false;
		NeedRevertVersion = false;
		if (!VersionInfo.PackageEquals(versionInfo, versionInfo2))
		{
			text = PackageVersion;
			list = new List<string> { text };
			flag4 = true;
		}
		else if (versionInfo.Patch < versionInfo2.Patch)
		{
			NeedRevertVersion = true;
			for (int i = versionInfo.Patch + 1; i <= versionInfo2.Patch; i++)
			{
				RevertVersions.Add($"{versionInfo.Major}.{versionInfo.Minor}.{i}");
			}
		}
		if (!VersionInfo.PackageEquals(versionInfo, versionInfo2))
		{
			text2 = PackageVersion;
			list2 = new List<string> { text2 };
			flag5 = true;
		}
		else if (versionInfo.Patch < versionInfo3.Patch)
		{
			NeedRevertVersion = true;
			for (int j = versionInfo.Patch + 1; j <= versionInfo3.Patch; j++)
			{
				RevertVersions.Add($"{versionInfo.Major}.{versionInfo.Minor}.{j}");
			}
		}
		if (NeedRevertVersion)
		{
			LocalResourceVersions = new List<string>();
			foreach (string item in list)
			{
				if (!RevertVersions.Contains(item))
				{
					LocalResourceVersions.Add(item);
				}
			}
			LocalResourceVersion = LocalResourceVersions[LocalResourceVersions.Count - 1];
			LocalSaveResourceVersions = new List<string>();
			foreach (string item2 in list2)
			{
				if (!RevertVersions.Contains(item2))
				{
					LocalSaveResourceVersions.Add(item2);
				}
			}
			LocalSaveResourceVersion = LocalSaveResourceVersions[LocalSaveResourceVersions.Count - 1];
			if (LocalResourceVersion == latestVersion)
			{
				flag4 = true;
			}
			if (LocalSaveResourceVersion == latestVersion)
			{
				flag5 = true;
			}
		}
		else
		{
			LocalResourceVersions = list;
			LocalResourceVersion = text;
			LocalSaveResourceVersions = list2;
			LocalSaveResourceVersion = text2;
		}
		if (flag4)
		{
			UpdateVersion(null, bNewPackage: true);
		}
		if (flag5)
		{
			UpdateSavedVersion(null, bNewPackage: true);
		}
		BasePackageNeedDownloadRes = sha1Map.ContainsKey(PackageVersion);
		IndexSha1s = new List<string>();
		foreach (string localSaveResourceVersion in LocalSaveResourceVersions)
		{
			if (!(localSaveResourceVersion == PackageVersion) || BasePackageNeedDownloadRes)
			{
				IndexSha1s.Add(sha1Map[localSaveResourceVersion]);
			}
		}
		if (LocalSaveResourceVersion != LatestVersion)
		{
			IndexSha1s.Add(sha1Map[LatestVersion]);
		}
		HasUpdatedResource = ((LatestVersion == PackageVersion) ? (!BasePackageNeedDownloadRes) : (LocalResourceVersion == LatestVersion));
	}

	public bool NeedRevert()
	{
		return NeedRevertVersion;
	}

	public HashSet<string> GetRevertVersions()
	{
		return RevertVersions;
	}

	public bool HasNewResourceVersionBaseOnPackage()
	{
		return PackageVersion != LatestVersion;
	}

	public bool IsBasePackageSplited()
	{
		return BasePackageNeedDownloadRes;
	}

	public bool IsFirstUpdateResources()
	{
		if (!(LatestVersion == PackageVersion))
		{
			return LatestVersion != LocalSaveResourceVersion;
		}
		return BasePackageNeedDownloadRes;
	}

	public virtual bool NeedCheckAppRestart()
	{
		return true;
	}

	public bool HasUpdated()
	{
		return HasUpdatedResource;
	}

	public string GetLatestVersion()
	{
		return LatestVersion;
	}

	public void UpdateVersion(UObject worldContext, bool bNewPackage = false)
	{
		if (bNewPackage)
		{
			string value = string.Join(",", LocalResourceVersions);
			LauncherStorageLib.Instance.SetDeviceSavedString(GetUpdateVersionKey(), value);
			if (UKuroLauncherLibrary.NeedRestartApp() > 0)
			{
				UKuroLauncherLibrary.SetRestartApp((byte)1);
			}
			return;
		}
		LocalResourceVersion = LatestVersion;
		if (LocalResourceVersions.Count <= 0 || LocalResourceVersions[LocalResourceVersions.Count - 1] != LatestVersion)
		{
			LocalResourceVersions.Add(LatestVersion);
		}
		string value2 = string.Join(",", LocalResourceVersions);
		LauncherStorageLib.Instance.SetDeviceSavedString(GetUpdateVersionKey(), value2);
	}

	public void UpdateSavedVersion(UObject worldContext, bool bNewPackage = false)
	{
		if (bNewPackage)
		{
			string text = string.Join(",", LocalSaveResourceVersions);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type", GetResType());
			buffer[1] = ("Versions", text);
			instance.Info("UpdateSavedVersion", buffer);
			LauncherStorageLib.Instance.SetDeviceSavedString(GetSaveUpdateVersionKey(), text);
			if (UKuroLauncherLibrary.NeedRestartApp() > 0)
			{
				UKuroLauncherLibrary.SetRestartApp((byte)1);
			}
			return;
		}
		LocalSaveResourceVersion = LatestVersion;
		if (LocalSaveResourceVersions.Count <= 0 || LocalSaveResourceVersions[LocalSaveResourceVersions.Count - 1] != LatestVersion)
		{
			LocalSaveResourceVersions.Add(LatestVersion);
		}
		string text2 = string.Join(",", LocalSaveResourceVersions);
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("Type", GetResType());
		buffer2[1] = ("Versions", text2);
		instance2.Info("UpdateSavedVersion", buffer2);
		LauncherStorageLib.Instance.SetDeviceSavedString(GetSaveUpdateVersionKey(), text2);
	}

	public virtual void ClearAllPatchVersion(UObject worldContext)
	{
		LauncherStorageLib.Instance.DeleteDeviceSavedString(GetUpdateVersionKey());
		LauncherStorageLib.Instance.DeleteDeviceSavedString(GetSaveUpdateVersionKey());
		if (GetResType() == EResType.Launcher.ToEnumString())
		{
			LauncherStorageLib.Instance.DeleteDeviceSavedString("__kr_blvr__");
		}
	}

	public List<PatchFileInfo> ReadPatchFileInfoList()
	{
		AppPathMisc pathMisc = new AppPathMisc();
		return ResourceUpdate.ReadPatchInfoList(GetIndexSavePaths(pathMisc), UpdatePreVersionNodes, this, pathMisc).Item2;
	}

	public string GetPackageVersion()
	{
		return PackageVersion;
	}

	public List<string> GetIndexSha1s()
	{
		return IndexSha1s;
	}

	public List<string> GetIndexSavePaths(AppPathMisc pathMisc)
	{
		List<string> list = new List<string>();
		foreach (string indexFileName in GetIndexFileNames())
		{
			list.Add($"{pathMisc.GetPatchSaveDir()}{GetPackageVersion()}/{GetResType()}/{indexFileName}");
		}
		return list;
	}

	public List<string> GetUpdatePreVersions()
	{
		return UpdatePreVersionNodes;
	}

	public List<string> GetIndexFileNames()
	{
		List<string> list = new List<string>();
		foreach (string updateVersionNode in UpdateVersionNodes)
		{
			list.Add(GetIndexFilePrefix() + updateVersionNode + ".txt");
		}
		return list;
	}

	public string GetMountFilePath()
	{
		return $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{GetPackageVersion()}/{GetMountFileName()}";
	}

	protected abstract string GetMountFileName();

	public abstract string GetResType();

	protected abstract string GetUpdateVersionKey();

	protected abstract string GetSaveUpdateVersionKey();

	protected abstract string GetIndexFilePrefix();

	protected abstract string GetRemoteVersion();

	protected abstract Dictionary<string, string> GetRemoteSha1Map();
}
