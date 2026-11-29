using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ResetQuestFocusModeReason
{
	[OriginalName("EnterSealedArea")]
	EnterSealedArea,
	[OriginalName("ForceOccupyFail")]
	ForceOccupyFail,
	[OriginalName("EnterMultiMode")]
	EnterMultiMode,
	[OriginalName("BtSuspend")]
	BtSuspend,
	[OriginalName("EnterSpecialScene")]
	EnterSpecialScene,
	[OriginalName("ClientRequest")]
	ClientRequest,
	[OriginalName("QuestFinish")]
	QuestFinish,
	[OriginalName("LoginEventCheck")]
	LoginEventCheck,
	[OriginalName("GmRequest")]
	GmRequest
}
