using CSharpScript.Core.Common;

[EnumExtensions]
public enum EMapExploreToolCheckTipId
{
	[EnumStringMember("OnylHostUse")]
	NotHost,
	[EnumStringMember("ExploreStateError")]
	NotOnGround,
	[EnumStringMember("ExplorePositionError")]
	IllegalExploreToolUsingPos,
	[EnumStringMember("ExploreFighting")]
	InFight,
	[EnumStringMember("ExploreUnauthorized")]
	NotHaveCountryAccess,
	[EnumStringMember("ExploreActivating")]
	ToolActivating,
	[EnumStringMember("ExploreShengXiaCollectAll")]
	SoundBoxAllCollected,
	[EnumStringMember("Exolore_ShengXiaNoDetect")]
	Exolore_ShengXiaNoDetect,
	[EnumStringMember("ExploreTeleporterItemLack")]
	TempTeleporterCostNotEnough,
	[EnumStringMember("ExploreShengXiaItemLack")]
	SoundBoxDetectorCostNotEnough,
	[EnumStringMember("ShengXiaDetectTip")]
	SoundBoxUseReachLimit,
	[EnumStringMember("ExploreTeleporterBan")]
	TempTeleporterPlacementBanned,
	[EnumStringMember("ErrorCode_2200054_Text")]
	AbnormalGravityCannotAddTemporary
}
