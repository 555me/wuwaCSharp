using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GolemCrackState
{
	[OriginalName("GolemCrackLocked")]
	GolemCrackLocked,
	[OriginalName("GolemCrackUnlocked")]
	GolemCrackUnlocked,
	[OriginalName("GolemCrackFinished")]
	GolemCrackFinished
}
