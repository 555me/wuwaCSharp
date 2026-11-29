using Cysharp.Threading.Tasks;

namespace CSharpScript.Launcher.Ui.HotFix;

public interface IResourceUpdateView
{
	UniTask<bool> ShowNotEnoughSpaceConfirmation(long totalSize);

	void UpdatePatchProgress(long receiveSize, long curProgress, long totalProgress, long downloadSpeed);
}
