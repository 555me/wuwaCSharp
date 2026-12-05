using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

[EnumExtensions]
public enum PlatformSdkServerMsg
{
	[EnumStringMember("HttpFail")]
	BadHttp,
	[EnumStringMember("PsnAuthFail")]
	PsnAuthFail
}
