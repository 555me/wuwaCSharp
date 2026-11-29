using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.WorldMap.SubViews.CommonGamePlay;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeStrongholdData
{
	public readonly int Id;

	public FlagStronghold StrongholdConfig;

	private bool IsPassIntl;

	public bool IsPass => IsPassIntl;

	public FlagChallengeStrongholdData(int id)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		StrongholdConfig = FlagChallengeConfig.Instance.GetStrongholdConfig(id).Value;
	}

	public void Refresh(FlagStrongholdInfo strongholdData)
	{
		IsPassIntl = strongholdData.IsPass;
	}

	public EFlagChallengeStrongholdType GetStrongholdType()
	{
		return (EFlagChallengeStrongholdType)StrongholdConfig.Type;
	}

	public bool IsBossStronghold()
	{
		return GetStrongholdType() == EFlagChallengeStrongholdType.Boss;
	}

	public FVector GetUiRelativePos()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Span<int> uiRelativePosBytes = StrongholdConfig.GetUiRelativePosBytes();
		return new FVector((float)uiRelativePosBytes[0], (float)uiRelativePosBytes[1], 0f);
	}

	public int GetIndex()
	{
		return StrongholdConfig.Index;
	}

	public IMapMoraleLvItemData GetMapFlagChallengeLvItemData()
	{
		int monsterLevel = StrongholdConfig.MonsterLevel;
		int strongholdActivityId = FlagChallengeUtils.GetStrongholdActivityId(Id);
		EFlagChallengeLevelDiffType levelDiffType = FlagChallengeModel.Instance.GetLevelDiffType(strongholdActivityId, monsterLevel);
		string lvColor = "";
		string bgColor = "";
		switch (levelDiffType)
		{
		case EFlagChallengeLevelDiffType.Easy:
			lvColor = "#494A4AFF";
			bgColor = "#A1A0A0FF";
			break;
		case EFlagChallengeLevelDiffType.Normal:
			lvColor = "#5C4421FF";
			bgColor = "#B09A58FF";
			break;
		case EFlagChallengeLevelDiffType.Hard:
			lvColor = "#6A3838FF";
			bgColor = "#C38484FF";
			break;
		}
		return new MapMoraleLvItemData
		{
			TitleId = "Morale_32_MapIcon_EnemyLv_Title",
			Lv = monsterLevel,
			LvColor = lvColor,
			BgColor = bgColor
		};
	}

	public bool IsLowLevel()
	{
		if (IsPassIntl)
		{
			return false;
		}
		FlagChallengeModel instance = FlagChallengeModel.Instance;
		int strongholdActivityId = FlagChallengeUtils.GetStrongholdActivityId(Id);
		if (instance.IsReachTargetLevel(strongholdActivityId, StrongholdConfig.RecommendLevel))
		{
			return false;
		}
		return instance.GetTotalLevel(strongholdActivityId) < instance.GetMaxLevel(strongholdActivityId);
	}

	public int GetMarkId()
	{
		return StrongholdConfig.MarkId;
	}

	public bool CanTeleport()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int markId = GetMarkId();
		if (markId == 0)
		{
			return false;
		}
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		CreatureModel instance = CreatureModel.Instance;
		MapMark value = configMark.Value;
		EntityHandle entityByPbDataId = instance.GetEntityByPbDataId(value.EntityConfigId);
		if (entityByPbDataId == null)
		{
			return false;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		if (entity == null || ((Entity)entity).GetComponent<SceneItemStateComponent>()?.State != SceneItemStateComponent.ESceneItemState.Active)
		{
			return false;
		}
		return true;
	}

	public bool IsUnlocked()
	{
		return FlagChallengeModel.Instance.IsTeleportUnlock(GetMarkId());
	}
}
