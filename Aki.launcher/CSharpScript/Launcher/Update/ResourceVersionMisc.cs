using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.Update;

public class ResourceVersionMisc : AppVersionMisc
{
	protected override string GetUpdateVersionKey()
	{
		return "ResourceVersion";
	}

	protected override string GetSaveUpdateVersionKey()
	{
		return "SavedResourceVersion";
	}

	protected override string GetIndexFilePrefix()
	{
		return "PatchList_";
	}

	protected override string GetMountFileName()
	{
		return "ResourceMount.txt";
	}

	public override string GetResType()
	{
		return EResType.Resource.ToEnumString();
	}

	protected override string GetRemoteVersion()
	{
		return RemoteInfo.Instance.Config.ResourceVersion;
	}

	protected override Dictionary<string, string> GetRemoteSha1Map()
	{
		return RemoteInfo.Instance.Config.ResourceIndexSha1;
	}
}
