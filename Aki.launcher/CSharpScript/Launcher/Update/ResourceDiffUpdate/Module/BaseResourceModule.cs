using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Module;

public abstract class BaseResourceModule : IResourceTypeModule
{
	public abstract UniTask<bool> PrepareManifests();

	public abstract PackClassification ClassifyPacks(ResourceSelectionContext context, ETier tier = ETier.None, bool forceMax = false);

	public abstract long GetLocalSize(IReadOnlyList<string> pakNames);

	public abstract void Delete(IReadOnlyList<string> pakNames);

	protected void DegradeToMinPack(ETier tier)
	{
		LauncherLog.Instance.Info("Optional package 玩家执行了资源清理，包体选择记录退化为精简包", default(ReadOnlySpan<(string, object)>));
		if (!LauncherPackageStateLib.SetSavedPackageType(tier, EResUpdateType.Min))
		{
			LauncherLog.Instance.Error("Optional package 包体选择记录退化失败", default(ReadOnlySpan<(string, object)>));
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsOnlyPlatform() && !LauncherPackageStateLib.SetPackageType(tier, EResUpdateType.Min))
		{
			LauncherLog.Instance.Error("Optional package 同步启动器包体类型失败", default(ReadOnlySpan<(string, object)>));
		}
	}
}
