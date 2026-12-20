using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FailReason
{
	[OriginalName("DefaultFail")]
	DefaultFail,
	[OriginalName("AutoFail")]
	AutoFail,
	[OriginalName("EntityStateFail")]
	EntityStateFail,
	[OriginalName("TimeoutFail")]
	TimeoutFail,
	[OriginalName("LeaveInstFail")]
	LeaveInstFail,
	[OriginalName("InstFail")]
	InstFail,
	[OriginalName("CharacterDieFail")]
	CharacterDieFail,
	[OriginalName("EntityDieFail")]
	EntityDieFail,
	[OriginalName("OutRangeFail")]
	OutRangeFail,
	[OriginalName("GiveUpFail")]
	GiveUpFail,
	[OriginalName("SneakTimeoutFail")]
	SneakTimeoutFail,
	[OriginalName("TransferFail")]
	TransferFail,
	[OriginalName("PlayerMotionState")]
	PlayerMotionState,
	[OriginalName("NpcTraceOutRange")]
	NpcTraceOutRange,
	[OriginalName("NpcTraceAlertFull")]
	NpcTraceAlertFull,
	[OriginalName("DataLayerFail")]
	DataLayerFail,
	[OriginalName("PlayerLevelPlayMoveStateFail")]
	PlayerLevelPlayMoveStateFail,
	[OriginalName("CompareVarFail")]
	CompareVarFail,
	[OriginalName("TimeRange")]
	TimeRange,
	[OriginalName("ClearCabinFail")]
	ClearCabinFail,
	[OriginalName("YuXueModeChange")]
	YuXueModeChange,
	[OriginalName("QuestHpUnlockSwitch")]
	QuestHpUnlockSwitch
}
