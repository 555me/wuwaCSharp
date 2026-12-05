using CSharpScript.Launcher.NetworkDetection;

namespace CSharpScript.Game.Module.NetworkDetection;

public interface INetworkDetectionItemData
{
	INetworkDetectionEntry EntryData { get; set; }

	INetworkDetectionResult? Result { get; set; }

	bool Proceed { get; set; }

	string? ErrorCodeText { get; set; }
}
