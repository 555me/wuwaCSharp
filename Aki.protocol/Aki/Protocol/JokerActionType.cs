using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum JokerActionType
{
	[OriginalName("EnterNewRound")]
	EnterNewRound,
	[OriginalName("DrawCard")]
	DrawCard,
	[OriginalName("PlayCard")]
	PlayCard,
	[OriginalName("TriggerSkill")]
	TriggerSkill,
	[OriginalName("ExecSkill")]
	ExecSkill,
	[OriginalName("SettleResult")]
	SettleResult,
	[OriginalName("HealthHpRefresh")]
	HealthHpRefresh,
	[OriginalName("DisPlayCard")]
	DisPlayCard
}
