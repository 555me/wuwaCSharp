using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GridEventState
{
	[OriginalName("UnTrigger")]
	UnTrigger,
	[OriginalName("PreBeginPloting")]
	PreBeginPloting,
	[OriginalName("BeginPloting")]
	BeginPloting,
	[OriginalName("PreBeginPlotEffecting")]
	PreBeginPlotEffecting,
	[OriginalName("BeginPlotEffecting")]
	BeginPlotEffecting,
	[OriginalName("PreEndPloting")]
	PreEndPloting,
	[OriginalName("EndPloting")]
	EndPloting,
	[OriginalName("PreEndPlotEffecting")]
	PreEndPlotEffecting,
	[OriginalName("EndPlotEffecting")]
	EndPlotEffecting,
	[OriginalName("PreTakeGrid")]
	PreTakeGrid,
	[OriginalName("TakeGrid")]
	TakeGrid,
	[OriginalName("PreFinishAward")]
	PreFinishAward,
	[OriginalName("FinishAward")]
	FinishAward,
	[OriginalName("End")]
	End
}
