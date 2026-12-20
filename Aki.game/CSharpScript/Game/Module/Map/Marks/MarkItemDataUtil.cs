using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.VillageInfr;

namespace CSharpScript.Game.Module.Map.Marks;

public static class MarkItemDataUtil
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ENUMS, EMarkType> TransformMarkTypeMap = new Dictionary<ENUMS, EMarkType>
	{
		[(ENUMS)0] = EMarkType.None,
		[(ENUMS)1] = EMarkType.Custom,
		[(ENUMS)2] = EMarkType.Quest,
		[(ENUMS)4] = EMarkType.TemporaryTeleport,
		[(ENUMS)5] = EMarkType.SoundBox,
		[(ENUMS)11] = EMarkType.SoundBox,
		[(ENUMS)7] = EMarkType.TreasureBoxDetector,
		[(ENUMS)6] = EMarkType.TreasureBox,
		[(ENUMS)8] = EMarkType.CalmingWindBell,
		[(ENUMS)9] = EMarkType.EnrichmentArea,
		[(ENUMS)10] = EMarkType.EnrichmentCollectProduct,
		[(ENUMS)12] = EMarkType.HonamiScan,
		[(ENUMS)13] = EMarkType.HonamiScanItem,
		[(ENUMS)14] = EMarkType.SoundBox,
		[(ENUMS)15] = EMarkType.SoundBox,
		[(ENUMS)16] = EMarkType.SoundBox
	};

	public static EMarkType TransformMarkTypeToClient(int markType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ENUMS key = (ENUMS)markType;
		return TransformMarkTypeMap.GetValueOrDefault(key, EMarkType.None);
	}

	public static string? GetMarkIcon(int markConfigId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markConfigId);
		if (!configMark.HasValue)
		{
			return null;
		}
		MapMark value = configMark.Value;
		switch ((EMarkType)value.ObjectType)
		{
		case EMarkType.SceneGameplay:
		case EMarkType.FixedSceneGameplay:
		{
			LevelPlayModel instance = LevelPlayModel.Instance;
			value = configMark.Value;
			LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(value.RelativeId);
			if (levelPlayInfo == null || levelPlayInfo.IsClose)
			{
				value = configMark.Value;
				return value.LockMarkPic;
			}
			value = configMark.Value;
			return value.UnlockMarkPic;
		}
		case EMarkType.HonamiScan:
		case EMarkType.HonamiScanItem:
			if (MapModel.Instance.IsConfigMarkIdUnlock(markConfigId))
			{
				value = configMark.Value;
				return value.UnlockMarkPic;
			}
			value = configMark.Value;
			return value.LockMarkPic;
		default:
			value = configMark.Value;
			return value.LockMarkPic;
		}
	}

	public static string? GetMarkTopRightIconPath(int markId, EMarkType markType, bool isDisable, bool isGameplayFinish)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		if (isDisable)
		{
			return UiResourceConfig.Instance.GetResourcePath("SP_MarkBlock");
		}
		if (MapModel.Instance.IsCompleteMark(markId))
		{
			return UiResourceConfig.Instance.GetResourcePath("SP_ComIconFinish");
		}
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (isGameplayFinish)
		{
			if (CSharpScript.Game.Module.Map.MapDefine.MapDefine.CanDisableGameplayFinishMarkType.Contains(markType) && configMark.HasValue)
			{
				MapMark valueOrDefault = configMark.GetValueOrDefault();
				if (valueOrDefault.IsDisableGameplayFinishIcon)
				{
					goto IL_007c;
				}
			}
			return UiResourceConfig.Instance.GetResourcePath("SP_ComIconFinish");
		}
		goto IL_007c;
		IL_007c:
		if (configMark.HasValue)
		{
			MapMark value = configMark.Value;
			int relativeSubType = value.RelativeSubType;
			if (relativeSubType == 9 || relativeSubType == 10)
			{
				(int, int) nightMareTarget = AdventureGuideModel.Instance.GetNightMareTarget(value.MapId, value.RelativeId);
				if (nightMareTarget.Item1 == nightMareTarget.Item2 && nightMareTarget.Item2 > 0)
				{
					return UiResourceConfig.Instance.GetResourcePath("SP_MarkTimeLimit");
				}
			}
			if (relativeSubType == 7)
			{
				int activityId = FlagChallengeBattleModel.Instance.ActivityId;
				FlagChallengeStrongholdData? flagChallengeStrongholdData = FlagChallengeModel.Instance.GetFlagChallengeData(activityId)?.GetStrongholdDataByMarkId(markId);
				if (flagChallengeStrongholdData != null && flagChallengeStrongholdData.IsPass)
				{
					return UiResourceConfig.Instance.GetResourcePath("SP_ComIconFinish");
				}
			}
		}
		if (markType == EMarkType.InfrRoad)
		{
			Nullable roadConfigByMarkId = InfrastructureConfig.Instance.GetRoadConfigByMarkId(markId);
			InfrastructureModel instance = InfrastructureModel.Instance;
			InfrRoadBuild value2 = roadConfigByMarkId.Value;
			if (instance.GetRoadMaterialEnough(value2.Id))
			{
				return UiResourceConfig.Instance.GetResourcePath("SP_InfrastructureUpgradeIcon");
			}
		}
		if (markType == EMarkType.VillageInfr && VillageInfrModel.Instance.GetCanVillageLevelUp())
		{
			return UiResourceConfig.Instance.GetResourcePath("SP_InfrastructureUpgradeIcon");
		}
		if (markType == EMarkType.VillageInfrTree)
		{
			Nullable treeConfigByMarkId = VillageInfrConfig.Instance.GetTreeConfigByMarkId(markId);
			if (treeConfigByMarkId.HasValue)
			{
				InfrV2TreeBuild valueOrDefault2 = treeConfigByMarkId.GetValueOrDefault();
				if (VillageInfrModel.Instance.GetCanTreeLevelUp(valueOrDefault2.Id))
				{
					return UiResourceConfig.Instance.GetResourcePath("SP_InfrastructureUpgradeIcon");
				}
			}
		}
		return null;
	}

	public static bool IsCommonGamePlayMarkComplete(int markId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (!configMark.HasValue)
		{
			return false;
		}
		LevelPlayReportModel instance = LevelPlayReportModel.Instance;
		MapMark value = configMark.Value;
		int relativeDungeonId = value.RelativeDungeonId;
		value = configMark.Value;
		if (instance.IsCommonLevelPlayComplete(relativeDungeonId, value.RelativeId))
		{
			return true;
		}
		value = configMark.Value;
		if (value.ObjectType != 29)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = configMark.Value;
			if (num2 >= value.AssociatedGameplayMarksLength)
			{
				break;
			}
			value = configMark.Value;
			int markId2 = value.AssociatedGameplayMarks(num);
			Nullable configMark2 = MapConfig.Instance.GetConfigMark(markId2);
			if (configMark2.HasValue)
			{
				value = configMark2.Value;
				int relativeDungeonId2 = value.RelativeDungeonId;
				value = configMark2.Value;
				if (instance.IsCommonLevelPlayComplete(relativeDungeonId2, value.RelativeId))
				{
					return true;
				}
			}
			num++;
		}
		return false;
	}
}
