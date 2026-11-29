using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum InstanceType
{
	[OriginalName("NoneInstance")]
	NoneInstance,
	[OriginalName("BigWorldInstance")]
	BigWorldInstance,
	[OriginalName("NormalInstance")]
	NormalInstance,
	[OriginalName("MirrorInstance")]
	MirrorInstance,
	[OriginalName("TowerChallengeInstance")]
	TowerChallengeInstance,
	[OriginalName("CycleTowerChallenge")]
	CycleTowerChallenge,
	[OriginalName("QuestRecall")]
	QuestRecall
}
