using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum AceBattleAntiCheatingLogType
{
	[OriginalName("LogType_SecGetReportData2Flow")]
	LogTypeSecGetReportData2Flow,
	[OriginalName("LogType_SecFBRoundStartFlow")]
	LogTypeSecFbroundStartFlow,
	[OriginalName("LogType_SecFBRoundEndFlow")]
	LogTypeSecFbroundEndFlow,
	[OriginalName("LogType_SecRoleFightFlow_BigWorldStart")]
	LogTypeSecRoleFightFlowBigWorldStart,
	[OriginalName("LogType_SecRoleFightFlow_BigWorldEnd")]
	LogTypeSecRoleFightFlowBigWorldEnd,
	[OriginalName("LogType_SecRoleFightFlow_InstStart")]
	LogTypeSecRoleFightFlowInstStart,
	[OriginalName("LogType_SecRoleFightFlow_InstEnd")]
	LogTypeSecRoleFightFlowInstEnd,
	[OriginalName("LogType_SecWorldInfoFlow_Start")]
	LogTypeSecWorldInfoFlowStart,
	[OriginalName("LogType_SecWorldInfoFlow_End")]
	LogTypeSecWorldInfoFlowEnd,
	[OriginalName("LogType_SecWorldStartFlow")]
	LogTypeSecWorldStartFlow,
	[OriginalName("LogType_SecWorldSEndFlow")]
	LogTypeSecWorldSendFlow
}
