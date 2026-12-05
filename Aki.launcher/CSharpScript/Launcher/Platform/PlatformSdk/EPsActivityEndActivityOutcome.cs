using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

[EnumExtensions]
public enum EPsActivityEndActivityOutcome
{
	[EnumStringMember("completed")]
	Completed,
	[EnumStringMember("failed")]
	Failed,
	[EnumStringMember("abandoned")]
	Abandoned
}
