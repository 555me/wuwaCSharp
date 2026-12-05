using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public static class EMatchThreeResourceIdExtensions
{
	public static string ToEnumString(this EMatchThreeResourceId value)
	{
		return value switch
		{
			EMatchThreeResourceId.TileNormal => "UiItem_TileNor", 
			EMatchThreeResourceId.TileUltimate => "UiItem_TileUltimate", 
			EMatchThreeResourceId.TileHourglass => "UiItem_TileSandglass", 
			EMatchThreeResourceId.TileCharger => "UiItem_TileAbsorb", 
			EMatchThreeResourceId.TileIce => "UiItem_TileIce", 
			EMatchThreeResourceId.AdditionBomb => "UiItem_ItemArrowX", 
			EMatchThreeResourceId.AdditionCrossClear => "UiItem_ItemArrowCross", 
			EMatchThreeResourceId.AdditionChain => "UiItem_ItemSkillChain", 
			EMatchThreeResourceId.UltimateTrail => "UiItem_ItemEffectUltimate", 
			EMatchThreeResourceId.EnergyTrail => "UiItem_ItemEffectRemove", 
			EMatchThreeResourceId.AllureTrail => "UiItem_ItemEffectXin", 
			EMatchThreeResourceId.ChainTrail => "UiItem_ItemEffectChain", 
			EMatchThreeResourceId.ChainDetonationTrail => "UiItem_ItemEffectChain_2", 
			EMatchThreeResourceId.MechanicTrail => "UiItem_ItemEffectProp", 
			EMatchThreeResourceId.RecycleChargerTrail => "UiItem_ItemEffectAbsorb", 
			EMatchThreeResourceId.RecycleHourglassTrail => "UiItem_ItemEffectSandglass", 
			EMatchThreeResourceId.SkillTrailCurveX => "Cure_CharacterX", 
			EMatchThreeResourceId.SkillTrailCurveY => "Cure_CharacterY", 
			EMatchThreeResourceId.SkillTrailCurveX2 => "Cure_CharacterX_2", 
			EMatchThreeResourceId.SkillTrailCurveY2 => "Cure_CharacterY_2", 
			EMatchThreeResourceId.ChainSkillTrailCurve => "Cure_Xian", 
			EMatchThreeResourceId.EnergyTrailCurveX => "Cure_energyX", 
			EMatchThreeResourceId.EnergyTrailCurveY => "Cure_energyY", 
			EMatchThreeResourceId.MechanicTrailCurveX => "Cure_ItemX", 
			EMatchThreeResourceId.MechanicTrailCurveY => "Cure_ItemY", 
			EMatchThreeResourceId.FallCurve => "Cure_Array", 
			EMatchThreeResourceId.EnvTips => "UiItem_GamePlayTipsEnv", 
			EMatchThreeResourceId.SkillTips => "UiItem_GamePlayTipsSkill", 
			EMatchThreeResourceId.ScorePop => "UiItem_GamePlayScore", 
			EMatchThreeResourceId.GradePop => "UiItem_GamePlayGrade", 
			EMatchThreeResourceId.IconTileUltimate => "SP_IconTileUltimate", 
			EMatchThreeResourceId.IconTileHourglass => "SP_IconTileSandglass", 
			EMatchThreeResourceId.IconTileCharger => "SP_IconTileAbsorb", 
			EMatchThreeResourceId.IconTileIce => "SP_IconIce", 
			EMatchThreeResourceId.IconTileRed => "SP_IconTile1", 
			EMatchThreeResourceId.IconTileYellow => "SP_IconTile2", 
			EMatchThreeResourceId.IconTileBlue => "SP_IconTile3", 
			EMatchThreeResourceId.IconTileGreen => "SP_IconTile4", 
			EMatchThreeResourceId.IconTilePurple => "SP_IconTile5", 
			EMatchThreeResourceId.IconScore => "SP_PointsIcon", 
			EMatchThreeResourceId.ProgressBgNormal => "SP_ProgressBarBgNor", 
			EMatchThreeResourceId.ProgressBgEndless => "SP_ProgressBarBgSP", 
			_ => value.ToString(), 
		};
	}

	public static EMatchThreeResourceId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMatchThreeResourceId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMatchThreeResourceId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMatchThreeResourceId.TileNormal;
			return false;
		}
		switch (name)
		{
		case "UiItem_TileNor":
			value = EMatchThreeResourceId.TileNormal;
			return true;
		case "UiItem_TileUltimate":
			value = EMatchThreeResourceId.TileUltimate;
			return true;
		case "UiItem_TileSandglass":
			value = EMatchThreeResourceId.TileHourglass;
			return true;
		case "UiItem_TileAbsorb":
			value = EMatchThreeResourceId.TileCharger;
			return true;
		case "UiItem_TileIce":
			value = EMatchThreeResourceId.TileIce;
			return true;
		case "UiItem_ItemArrowX":
			value = EMatchThreeResourceId.AdditionBomb;
			return true;
		case "UiItem_ItemArrowCross":
			value = EMatchThreeResourceId.AdditionCrossClear;
			return true;
		case "UiItem_ItemSkillChain":
			value = EMatchThreeResourceId.AdditionChain;
			return true;
		case "UiItem_ItemEffectUltimate":
			value = EMatchThreeResourceId.UltimateTrail;
			return true;
		case "UiItem_ItemEffectRemove":
			value = EMatchThreeResourceId.EnergyTrail;
			return true;
		case "UiItem_ItemEffectXin":
			value = EMatchThreeResourceId.AllureTrail;
			return true;
		case "UiItem_ItemEffectChain":
			value = EMatchThreeResourceId.ChainTrail;
			return true;
		case "UiItem_ItemEffectChain_2":
			value = EMatchThreeResourceId.ChainDetonationTrail;
			return true;
		case "UiItem_ItemEffectProp":
			value = EMatchThreeResourceId.MechanicTrail;
			return true;
		case "UiItem_ItemEffectAbsorb":
			value = EMatchThreeResourceId.RecycleChargerTrail;
			return true;
		case "UiItem_ItemEffectSandglass":
			value = EMatchThreeResourceId.RecycleHourglassTrail;
			return true;
		case "Cure_CharacterX":
			value = EMatchThreeResourceId.SkillTrailCurveX;
			return true;
		case "Cure_CharacterY":
			value = EMatchThreeResourceId.SkillTrailCurveY;
			return true;
		case "Cure_CharacterX_2":
			value = EMatchThreeResourceId.SkillTrailCurveX2;
			return true;
		case "Cure_CharacterY_2":
			value = EMatchThreeResourceId.SkillTrailCurveY2;
			return true;
		case "Cure_Xian":
			value = EMatchThreeResourceId.ChainSkillTrailCurve;
			return true;
		case "Cure_energyX":
			value = EMatchThreeResourceId.EnergyTrailCurveX;
			return true;
		case "Cure_energyY":
			value = EMatchThreeResourceId.EnergyTrailCurveY;
			return true;
		case "Cure_ItemX":
			value = EMatchThreeResourceId.MechanicTrailCurveX;
			return true;
		case "Cure_ItemY":
			value = EMatchThreeResourceId.MechanicTrailCurveY;
			return true;
		case "Cure_Array":
			value = EMatchThreeResourceId.FallCurve;
			return true;
		case "UiItem_GamePlayTipsEnv":
			value = EMatchThreeResourceId.EnvTips;
			return true;
		case "UiItem_GamePlayTipsSkill":
			value = EMatchThreeResourceId.SkillTips;
			return true;
		case "UiItem_GamePlayScore":
			value = EMatchThreeResourceId.ScorePop;
			return true;
		case "UiItem_GamePlayGrade":
			value = EMatchThreeResourceId.GradePop;
			return true;
		case "SP_IconTileUltimate":
			value = EMatchThreeResourceId.IconTileUltimate;
			return true;
		case "SP_IconTileSandglass":
			value = EMatchThreeResourceId.IconTileHourglass;
			return true;
		case "SP_IconTileAbsorb":
			value = EMatchThreeResourceId.IconTileCharger;
			return true;
		case "SP_IconIce":
			value = EMatchThreeResourceId.IconTileIce;
			return true;
		case "SP_IconTile1":
			value = EMatchThreeResourceId.IconTileRed;
			return true;
		case "SP_IconTile2":
			value = EMatchThreeResourceId.IconTileYellow;
			return true;
		case "SP_IconTile3":
			value = EMatchThreeResourceId.IconTileBlue;
			return true;
		case "SP_IconTile4":
			value = EMatchThreeResourceId.IconTileGreen;
			return true;
		case "SP_IconTile5":
			value = EMatchThreeResourceId.IconTilePurple;
			return true;
		case "SP_PointsIcon":
			value = EMatchThreeResourceId.IconScore;
			return true;
		case "SP_ProgressBarBgNor":
			value = EMatchThreeResourceId.ProgressBgNormal;
			return true;
		case "SP_ProgressBarBgSP":
			value = EMatchThreeResourceId.ProgressBgEndless;
			return true;
		default:
			value = EMatchThreeResourceId.TileNormal;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[42]
		{
			"UiItem_TileNor", "UiItem_TileUltimate", "UiItem_TileSandglass", "UiItem_TileAbsorb", "UiItem_TileIce", "UiItem_ItemArrowX", "UiItem_ItemArrowCross", "UiItem_ItemSkillChain", "UiItem_ItemEffectUltimate", "UiItem_ItemEffectRemove",
			"UiItem_ItemEffectXin", "UiItem_ItemEffectChain", "UiItem_ItemEffectChain_2", "UiItem_ItemEffectProp", "UiItem_ItemEffectAbsorb", "UiItem_ItemEffectSandglass", "Cure_CharacterX", "Cure_CharacterY", "Cure_CharacterX_2", "Cure_CharacterY_2",
			"Cure_Xian", "Cure_energyX", "Cure_energyY", "Cure_ItemX", "Cure_ItemY", "Cure_Array", "UiItem_GamePlayTipsEnv", "UiItem_GamePlayTipsSkill", "UiItem_GamePlayScore", "UiItem_GamePlayGrade",
			"SP_IconTileUltimate", "SP_IconTileSandglass", "SP_IconTileAbsorb", "SP_IconIce", "SP_IconTile1", "SP_IconTile2", "SP_IconTile3", "SP_IconTile4", "SP_IconTile5", "SP_PointsIcon",
			"SP_ProgressBarBgNor", "SP_ProgressBarBgSP"
		};
	}

	public static EMatchThreeResourceId[] GetValues()
	{
		return new EMatchThreeResourceId[42]
		{
			EMatchThreeResourceId.TileNormal,
			EMatchThreeResourceId.TileUltimate,
			EMatchThreeResourceId.TileHourglass,
			EMatchThreeResourceId.TileCharger,
			EMatchThreeResourceId.TileIce,
			EMatchThreeResourceId.AdditionBomb,
			EMatchThreeResourceId.AdditionCrossClear,
			EMatchThreeResourceId.AdditionChain,
			EMatchThreeResourceId.UltimateTrail,
			EMatchThreeResourceId.EnergyTrail,
			EMatchThreeResourceId.AllureTrail,
			EMatchThreeResourceId.ChainTrail,
			EMatchThreeResourceId.ChainDetonationTrail,
			EMatchThreeResourceId.MechanicTrail,
			EMatchThreeResourceId.RecycleChargerTrail,
			EMatchThreeResourceId.RecycleHourglassTrail,
			EMatchThreeResourceId.SkillTrailCurveX,
			EMatchThreeResourceId.SkillTrailCurveY,
			EMatchThreeResourceId.SkillTrailCurveX2,
			EMatchThreeResourceId.SkillTrailCurveY2,
			EMatchThreeResourceId.ChainSkillTrailCurve,
			EMatchThreeResourceId.EnergyTrailCurveX,
			EMatchThreeResourceId.EnergyTrailCurveY,
			EMatchThreeResourceId.MechanicTrailCurveX,
			EMatchThreeResourceId.MechanicTrailCurveY,
			EMatchThreeResourceId.FallCurve,
			EMatchThreeResourceId.EnvTips,
			EMatchThreeResourceId.SkillTips,
			EMatchThreeResourceId.ScorePop,
			EMatchThreeResourceId.GradePop,
			EMatchThreeResourceId.IconTileUltimate,
			EMatchThreeResourceId.IconTileHourglass,
			EMatchThreeResourceId.IconTileCharger,
			EMatchThreeResourceId.IconTileIce,
			EMatchThreeResourceId.IconTileRed,
			EMatchThreeResourceId.IconTileYellow,
			EMatchThreeResourceId.IconTileBlue,
			EMatchThreeResourceId.IconTileGreen,
			EMatchThreeResourceId.IconTilePurple,
			EMatchThreeResourceId.IconScore,
			EMatchThreeResourceId.ProgressBgNormal,
			EMatchThreeResourceId.ProgressBgEndless
		};
	}

	public static string[] GetNames()
	{
		return new string[42]
		{
			"TileNormal", "TileUltimate", "TileHourglass", "TileCharger", "TileIce", "AdditionBomb", "AdditionCrossClear", "AdditionChain", "UltimateTrail", "EnergyTrail",
			"AllureTrail", "ChainTrail", "ChainDetonationTrail", "MechanicTrail", "RecycleChargerTrail", "RecycleHourglassTrail", "SkillTrailCurveX", "SkillTrailCurveY", "SkillTrailCurveX2", "SkillTrailCurveY2",
			"ChainSkillTrailCurve", "EnergyTrailCurveX", "EnergyTrailCurveY", "MechanicTrailCurveX", "MechanicTrailCurveY", "FallCurve", "EnvTips", "SkillTips", "ScorePop", "GradePop",
			"IconTileUltimate", "IconTileHourglass", "IconTileCharger", "IconTileIce", "IconTileRed", "IconTileYellow", "IconTileBlue", "IconTileGreen", "IconTilePurple", "IconScore",
			"ProgressBgNormal", "ProgressBgEndless"
		};
	}
}
