using System;

public static class EMapExploreToolCheckTipIdExtensions
{
	public static string ToEnumString(this EMapExploreToolCheckTipId value)
	{
		return value switch
		{
			EMapExploreToolCheckTipId.NotHost => "OnylHostUse", 
			EMapExploreToolCheckTipId.NotOnGround => "ExploreStateError", 
			EMapExploreToolCheckTipId.IllegalExploreToolUsingPos => "ExplorePositionError", 
			EMapExploreToolCheckTipId.InFight => "ExploreFighting", 
			EMapExploreToolCheckTipId.NotHaveCountryAccess => "ExploreUnauthorized", 
			EMapExploreToolCheckTipId.ToolActivating => "ExploreActivating", 
			EMapExploreToolCheckTipId.SoundBoxAllCollected => "ExploreShengXiaCollectAll", 
			EMapExploreToolCheckTipId.Exolore_ShengXiaNoDetect => "Exolore_ShengXiaNoDetect", 
			EMapExploreToolCheckTipId.TempTeleporterCostNotEnough => "ExploreTeleporterItemLack", 
			EMapExploreToolCheckTipId.SoundBoxDetectorCostNotEnough => "ExploreShengXiaItemLack", 
			EMapExploreToolCheckTipId.SoundBoxUseReachLimit => "ShengXiaDetectTip", 
			EMapExploreToolCheckTipId.TempTeleporterPlacementBanned => "ExploreTeleporterBan", 
			EMapExploreToolCheckTipId.AbnormalGravityCannotAddTemporary => "ErrorCode_2200054_Text", 
			_ => value.ToString(), 
		};
	}

	public static EMapExploreToolCheckTipId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMapExploreToolCheckTipId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMapExploreToolCheckTipId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMapExploreToolCheckTipId.NotHost;
			return false;
		}
		switch (name)
		{
		case "OnylHostUse":
			value = EMapExploreToolCheckTipId.NotHost;
			return true;
		case "ExploreStateError":
			value = EMapExploreToolCheckTipId.NotOnGround;
			return true;
		case "ExplorePositionError":
			value = EMapExploreToolCheckTipId.IllegalExploreToolUsingPos;
			return true;
		case "ExploreFighting":
			value = EMapExploreToolCheckTipId.InFight;
			return true;
		case "ExploreUnauthorized":
			value = EMapExploreToolCheckTipId.NotHaveCountryAccess;
			return true;
		case "ExploreActivating":
			value = EMapExploreToolCheckTipId.ToolActivating;
			return true;
		case "ExploreShengXiaCollectAll":
			value = EMapExploreToolCheckTipId.SoundBoxAllCollected;
			return true;
		case "Exolore_ShengXiaNoDetect":
			value = EMapExploreToolCheckTipId.Exolore_ShengXiaNoDetect;
			return true;
		case "ExploreTeleporterItemLack":
			value = EMapExploreToolCheckTipId.TempTeleporterCostNotEnough;
			return true;
		case "ExploreShengXiaItemLack":
			value = EMapExploreToolCheckTipId.SoundBoxDetectorCostNotEnough;
			return true;
		case "ShengXiaDetectTip":
			value = EMapExploreToolCheckTipId.SoundBoxUseReachLimit;
			return true;
		case "ExploreTeleporterBan":
			value = EMapExploreToolCheckTipId.TempTeleporterPlacementBanned;
			return true;
		case "ErrorCode_2200054_Text":
			value = EMapExploreToolCheckTipId.AbnormalGravityCannotAddTemporary;
			return true;
		default:
			value = EMapExploreToolCheckTipId.NotHost;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[13]
		{
			"OnylHostUse", "ExploreStateError", "ExplorePositionError", "ExploreFighting", "ExploreUnauthorized", "ExploreActivating", "ExploreShengXiaCollectAll", "Exolore_ShengXiaNoDetect", "ExploreTeleporterItemLack", "ExploreShengXiaItemLack",
			"ShengXiaDetectTip", "ExploreTeleporterBan", "ErrorCode_2200054_Text"
		};
	}

	public static EMapExploreToolCheckTipId[] GetValues()
	{
		return new EMapExploreToolCheckTipId[13]
		{
			EMapExploreToolCheckTipId.NotHost,
			EMapExploreToolCheckTipId.NotOnGround,
			EMapExploreToolCheckTipId.IllegalExploreToolUsingPos,
			EMapExploreToolCheckTipId.InFight,
			EMapExploreToolCheckTipId.NotHaveCountryAccess,
			EMapExploreToolCheckTipId.ToolActivating,
			EMapExploreToolCheckTipId.SoundBoxAllCollected,
			EMapExploreToolCheckTipId.Exolore_ShengXiaNoDetect,
			EMapExploreToolCheckTipId.TempTeleporterCostNotEnough,
			EMapExploreToolCheckTipId.SoundBoxDetectorCostNotEnough,
			EMapExploreToolCheckTipId.SoundBoxUseReachLimit,
			EMapExploreToolCheckTipId.TempTeleporterPlacementBanned,
			EMapExploreToolCheckTipId.AbnormalGravityCannotAddTemporary
		};
	}

	public static string[] GetNames()
	{
		return new string[13]
		{
			"NotHost", "NotOnGround", "IllegalExploreToolUsingPos", "InFight", "NotHaveCountryAccess", "ToolActivating", "SoundBoxAllCollected", "Exolore_ShengXiaNoDetect", "TempTeleporterCostNotEnough", "SoundBoxDetectorCostNotEnough",
			"SoundBoxUseReachLimit", "TempTeleporterPlacementBanned", "AbnormalGravityCannotAddTemporary"
		};
	}
}
