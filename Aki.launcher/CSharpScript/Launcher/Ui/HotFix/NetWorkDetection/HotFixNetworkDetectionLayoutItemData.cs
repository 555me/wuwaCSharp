using CSharpScript.Launcher.NetworkDetection;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public class HotFixNetworkDetectionLayoutItemData : IHotFixNetworkDetectionLayoutItemData, IHotFixLayoutData
{
	public int? Index { get; set; }

	public INetworkDetectionEntry EntryData { get; set; }

	public INetworkDetectionResult? Result { get; set; }

	public bool Proceed { get; set; }

	public string? ErrorCodeText { get; set; }
}
