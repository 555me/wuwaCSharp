using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Launcher.Define;

public interface IDiffUpdateUiEvent
{
	bool? ShouldShowNoticeWindow { get; set; }

	Action<long, string?>? TryShowNoticeWindowOnce { get; set; }

	UniTask WaitFrame(int? num = null);

	UniTask ShowInfo(bool bWithProgress, string? textId, bool bUseTag = false);

	UniTask UpdateProgress(bool bNeedWait, float rate, string textId, params string[] args);

	UniTask UpdatePatchDownProgress(bool bNeedWait, float rate, string fileName, string speedText, string sizeCurrent, string sizeTotal);

	UniTask<bool> ShowDialog(bool bSelect, string titleId, string contentId, string? leftId, string? rightId, string? middleId, params string[] contentArgs);

	bool IsCompatible();

	UniTask<bool> ShowNotEnoughSpaceConfirmation(long totalSize);

	void UpdatePatchProgress(long receiveSize, long curProgress, long totalProgress, long downloadSpeed);
}
