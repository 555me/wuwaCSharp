using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoleTowerSettleReason
{
	[OriginalName("RoleTowerSettleReasonNone")]
	None,
	[OriginalName("RoleTowerSettleReasonAllPass")]
	AllPass,
	[OriginalName("RoleTowerSettleReasonTimeOut")]
	TimeOut,
	[OriginalName("RoleTowerSettleReasonTeamDead")]
	TeamDead,
	[OriginalName("RoleTowerSettleReasonManual")]
	Manual
}
