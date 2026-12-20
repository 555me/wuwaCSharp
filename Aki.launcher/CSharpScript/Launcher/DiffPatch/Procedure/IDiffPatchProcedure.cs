using System;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Launcher.DiffPatch.Procedure;

public interface IDiffPatchProcedure
{
	Func<DiffUpdate, HotFixManager, UniTask> RegistryExtraPack { get; set; }

	Func<DiffUpdate, bool, UniTask> OnAfterAnalyzeRequireFiles { get; set; }

	bool HadOldResCleaned { get; }

	UniTask<bool> Start();

	UniTask<bool> GetRemoteVersionConfig();

	UniTask<bool> IsAppVersionChange();

	UniTask<bool> IsPostUpdateAppVersionChange();

	UniTask<bool> UpdateResource(bool bUseBgDownload, DiffUpdate update, bool bIsLauncher);

	void PreComplete();

	UniTask<bool> Complete();
}
