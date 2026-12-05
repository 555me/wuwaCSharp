using CSharpScript.Launcher.NetworkDetection;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public interface IHotFixNetworkDetectionLayoutItemData : IHotFixLayoutData
{
	INetworkDetectionEntry EntryData { get; set; }

	INetworkDetectionResult? Result { get; set; }

	bool Proceed { get; set; }

	string? ErrorCodeText { get; set; }
}
