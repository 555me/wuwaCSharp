using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.Update;

public class LauncherVersionMisc : AppVersionMisc
{
	protected override string GetUpdateVersionKey()
	{
		return "LauncherVersion";
	}

	protected override string GetSaveUpdateVersionKey()
	{
		return "SavedLauncherVersion";
	}

	protected override string GetIndexFilePrefix()
	{
		return "UpdaterPatchList_";
	}

	protected override string GetMountFileName()
	{
		return "LauncherMount.txt";
	}

	public override string GetResType()
	{
		return EResType.Launcher.ToEnumString();
	}

	protected override string GetRemoteVersion()
	{
		return RemoteInfo.Instance.Config.LauncherVersion;
	}

	protected override Dictionary<string, string> GetRemoteSha1Map()
	{
		return RemoteInfo.Instance.Config.LauncherIndexSha1;
	}
}
