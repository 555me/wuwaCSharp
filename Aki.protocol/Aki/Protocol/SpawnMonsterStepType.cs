using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SpawnMonsterStepType
{
	[OriginalName("Prepare")]
	Prepare,
	[OriginalName("Active")]
	Active,
	[OriginalName("Refreshed")]
	Refreshed,
	[OriginalName("End")]
	End
}
