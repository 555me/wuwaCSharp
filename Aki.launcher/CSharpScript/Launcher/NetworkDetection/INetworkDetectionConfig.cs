namespace CSharpScript.Launcher.NetworkDetection;

public class INetworkDetectionConfig
{
	public string? ip { get; set; }

	public string? PingUrl { get; set; }

	public int[]? UdpPort { get; set; }

	public string[]? LoginUrl { get; set; }
}
