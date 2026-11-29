using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SimpleCombatEntityDieReason
{
	[OriginalName("HpZero")]
	HpZero,
	[OriginalName("ReachInstEndpoint")]
	ReachInstEndpoint
}
