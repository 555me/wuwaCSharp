using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.WorldMap.SubViews.CommonGamePlay;

namespace CSharpScript.Game.Module.Morale.Data;

public class MoraleAreaFlagData
{
	public int Id;

	public int AreaId;

	public List<MoraleAreaPlotData> AreaPlotDataList = new List<MoraleAreaPlotData>();

	public Dictionary<int, MoraleAreaPlotData> AreaPlotDataMap = new Dictionary<int, MoraleAreaPlotData>();

	public bool IsActive;

	public bool HasBox;

	public int BoxReceivedCount;

	public int BoxTotalCount;

	public FlagArea Config;

	public Nullable TypeConfig;

	public bool IsSelect;

	public bool IsNewUnlock;

	public bool IsGetBox
	{
		get
		{
			if (BoxTotalCount <= 0)
			{
				return false;
			}
			return BoxReceivedCount >= BoxTotalCount;
		}
	}

	public static MoraleAreaFlagData Create(FlagArea config)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		MoraleAreaFlagData moraleAreaFlagData = new MoraleAreaFlagData(config);
		moraleAreaFlagData.Init();
		return moraleAreaFlagData;
	}

	private MoraleAreaFlagData(FlagArea config)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Id = config.Id;
		AreaId = config.FlagAreaId;
		Config = config;
		TypeConfig = MoraleConfig.Instance.GetFlagTypeConfig(config.FlagType);
		HasBox = config.BoxRewardId > 0;
		BoxTotalCount = config.TreasureBoxEntitysLength;
	}

	private void Init()
	{
		InitPlotData();
	}

	private void InitPlotData()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!TypeConfig.HasValue)
		{
			return;
		}
		MoraleFlagType value = TypeConfig.Value;
		if (value.ShowUiMap == 0)
		{
			return;
		}
		int[] flagPlotListArray = Config.GetFlagPlotListArray();
		if (flagPlotListArray != null)
		{
			foreach (int num in flagPlotListArray)
			{
				MoraleAreaPlotData moraleAreaPlotData = new MoraleAreaPlotData
				{
					Id = num,
					FlagId = Id,
					AreaId = AreaId
				};
				AreaPlotDataMap[num] = moraleAreaPlotData;
				AreaPlotDataList.Add(moraleAreaPlotData);
			}
		}
	}

	public void SetActiveState(bool isActive)
	{
		IsActive = isActive;
	}

	public void SetBoxReceivedCount(int count)
	{
		BoxReceivedCount = count;
	}

	public bool HasBoxCanGet()
	{
		if (!HasBox)
		{
			return false;
		}
		if (!IsActive)
		{
			return false;
		}
		if (IsGetBox)
		{
			return false;
		}
		return BoxTotalCount > 0;
	}

	public void SetSelectState(bool isSelect)
	{
		IsSelect = isSelect;
	}

	public bool IsFlagType(EMoraleFlagType flagType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (TypeConfig.HasValue)
		{
			MoraleFlagType value = TypeConfig.Value;
			return value.TypeId == (int)flagType;
		}
		return false;
	}

	public bool IsHighDifficultyChallenge()
	{
		return IsFlagType(EMoraleFlagType.HighDifficulty);
	}

	public IMapMoraleLvItemData GetMapMoraleLvItemData()
	{
		int maxMonsterLv = Config.MaxMonsterLv;
		EMoraleLevelDiffType moraleLevelDiffType = MoraleBattleModel.Instance.GetMoraleLevelDiffType(maxMonsterLv);
		string lvColor = "";
		string bgColor = "";
		switch (moraleLevelDiffType)
		{
		case EMoraleLevelDiffType.Easy:
			lvColor = "#494A4AFF";
			bgColor = "#A1A0A0FF";
			break;
		case EMoraleLevelDiffType.Normal:
			lvColor = "#5C4421FF";
			bgColor = "#B09A58FF";
			break;
		case EMoraleLevelDiffType.Hard:
			lvColor = "#6A3838FF";
			bgColor = "#C38484FF";
			break;
		}
		return new MapMoraleLvItemData
		{
			TitleId = "Morale_title_13",
			Lv = maxMonsterLv,
			LvColor = lvColor,
			BgColor = bgColor
		};
	}

	public bool IsLowMoraleLv()
	{
		if (MoraleModel.Instance.IsRichTargetMoraleLv(Config.MaxMonsterLv))
		{
			return false;
		}
		int moraleMaxLevel = MoraleBattleModel.Instance.GetMoraleMaxLevel();
		return MoraleModel.Instance.GetSumMoraleLv() < moraleMaxLevel;
	}

	public void SetNewUnlockState(bool isNewUnlock)
	{
		IsNewUnlock = isNewUnlock;
	}
}
