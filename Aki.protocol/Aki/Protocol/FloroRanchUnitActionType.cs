using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FloroRanchUnitActionType
{
	[OriginalName("OpBuff")]
	OpBuff,
	[OriginalName("OpUnit")]
	OpUnit,
	[OriginalName("UnitSettle")]
	UnitSettle,
	[OriginalName("UnitResourcesChange")]
	UnitResourcesChange,
	[OriginalName("Eating")]
	Eating,
	[OriginalName("EvolveUpdate")]
	EvolveUpdate,
	[OriginalName("Mix")]
	Mix,
	[OriginalName("Sacrifice")]
	Sacrifice,
	[OriginalName("DebugActionInfo")]
	DebugActionInfo,
	[OriginalName("BeEat")]
	BeEat,
	[OriginalName("ChangePoint")]
	ChangePoint,
	[OriginalName("ActionStop")]
	ActionStop,
	[OriginalName("ToyLvUp")]
	ToyLvUp,
	[OriginalName("ChangeTag")]
	ChangeTag,
	[OriginalName("StageTributeChange")]
	StageTributeChange,
	[OriginalName("SelfDefineValue")]
	SelfDefineValue
}
