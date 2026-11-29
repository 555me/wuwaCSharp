using Cysharp.Threading.Tasks;

namespace CSharpScript.Launcher.PreDownload;

public interface IPreDownloadUiEvent
{
	UniTask UpdatePatchDownProgress(bool bNeedWait, float rate, string fileName, string speedText, string sizeCurrent, string sizeTotal);

	UniTask BinPatchProgress(bool bNeedWait, float rate, string textId, params string[] args);

	UniTask<bool> ShowDialog(bool bSelect, string title, string content, string? leftBtn, string? rightBtn, string? middleBtn, params string[] contentArgs);
}
