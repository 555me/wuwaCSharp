using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MatchPlayerLeaveReason
{
	[OriginalName("NotConfirm")]
	NotConfirm,
	[OriginalName("Refuse")]
	Refuse,
	[OriginalName("Initiative")]
	Initiative,
	[OriginalName("BeKick")]
	BeKick,
	[OriginalName("HostLeave")]
	HostLeave,
	[OriginalName("EnterInstance")]
	EnterInstance,
	[OriginalName("MatchServerDisable")]
	MatchServerDisable,
	[OriginalName("MatchGM")]
	MatchGm,
	[OriginalName("EnterBigWorldInst")]
	EnterBigWorldInst,
	[OriginalName("EnableFunction")]
	EnableFunction,
	[OriginalName("DisabledOnlineNodeEvent")]
	DisabledOnlineNodeEvent,
	[OriginalName("DoCloseOnlineMatching")]
	DoCloseOnlineMatching,
	[OriginalName("PlayFlow")]
	PlayFlow,
	[OriginalName("MatchClientVersion")]
	MatchClientVersion
}
