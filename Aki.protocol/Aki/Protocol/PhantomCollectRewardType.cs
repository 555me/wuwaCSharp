using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhantomCollectRewardType
{
	[OriginalName("PhantomsCollect")]
	PhantomsCollect,
	[OriginalName("DataDock")]
	DataDock,
	[OriginalName("PhantomSideQuest")]
	PhantomSideQuest,
	[OriginalName("Max")]
	Max
}
