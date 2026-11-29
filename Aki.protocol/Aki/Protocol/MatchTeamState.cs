using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MatchTeamState
{
	[OriginalName("WaiteConfirm")]
	WaiteConfirm,
	[OriginalName("ReadyConfirm")]
	ReadyConfirm,
	[OriginalName("EnterInst")]
	EnterInst,
	[OriginalName("EnterInstStart")]
	EnterInstStart
}
