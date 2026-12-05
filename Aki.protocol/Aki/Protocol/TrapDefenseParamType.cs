using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TrapDefenseParamType
{
	[OriginalName("InitCoin")]
	InitCoin,
	[OriginalName("SellAddPercent")]
	SellAddPercent,
	[OriginalName("AuxiliaryCount")]
	AuxiliaryCount,
	[OriginalName("SlotCount")]
	SlotCount,
	[OriginalName("PutBuildingCount")]
	PutBuildingCount
}
