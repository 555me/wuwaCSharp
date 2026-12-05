namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class IPlatformData
{
	public string projectId;

	public string channelId;

	public string platform;

	public string version;

	public string sdkVersion;

	public string sdkServerVersion;

	public IPlatformReleaseData Development;

	public IPlatformReleaseData PreRelease;

	public IPlatformReleaseData Release;
}
