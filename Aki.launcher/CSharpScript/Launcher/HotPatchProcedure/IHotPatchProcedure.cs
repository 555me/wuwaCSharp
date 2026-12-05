using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Launcher.HotPatchProcedure;

public interface IHotPatchProcedure
{
	UniTask<bool> Start();

	UniTask<bool> GetRemoteVersionConfig();

	UniTask<bool> IsAppVersionChange();

	UniTask<bool> UpdateResource(bool bUseBgDownload, params ResourceUpdate[] updates);

	bool NeedRestart(params ResourceUpdate[] updates);

	UniTask<bool> MountPak(params ResourceUpdate[] updates);

	void PreComplete();

	UniTask<bool> Complete();
}
