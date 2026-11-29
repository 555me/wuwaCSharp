using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DynamicSpawnerConditionListenType
{
	[OriginalName("SpawnerActive")]
	SpawnerActive,
	[OriginalName("SpawnerInactive")]
	SpawnerInactive
}
