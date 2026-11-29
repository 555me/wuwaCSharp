using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FloroRanchPlayTaskType
{
	[OriginalName("DayStart")]
	DayStart,
	[OriginalName("DaySettleActions")]
	DaySettleActions,
	[OriginalName("Event")]
	Event,
	[OriginalName("Shop")]
	Shop,
	[OriginalName("Gacha")]
	Gacha,
	[OriginalName("StageStart")]
	StageStart,
	[OriginalName("StageEnd")]
	StageEnd,
	[OriginalName("WageSettleTask")]
	WageSettleTask
}
