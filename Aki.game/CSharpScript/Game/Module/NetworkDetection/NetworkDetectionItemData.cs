using CSharpScript.Launcher.NetworkDetection;

namespace CSharpScript.Game.Module.NetworkDetection;

public class NetworkDetectionItemData : INetworkDetectionItemData
{
	public INetworkDetectionEntry EntryData { get; set; }

	public INetworkDetectionResult? Result { get; set; }

	public bool Proceed { get; set; }

	public string? ErrorCodeText { get; set; }
}
