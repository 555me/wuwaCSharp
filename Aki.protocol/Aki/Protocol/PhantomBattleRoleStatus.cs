using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhantomBattleRoleStatus
{
	[OriginalName("PhantomBattleLife")]
	PhantomBattleLife,
	[OriginalName("PhantomBattleMaxLife")]
	PhantomBattleMaxLife,
	[OriginalName("PhantomBattleCostPoint")]
	PhantomBattleCostPoint
}
