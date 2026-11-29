using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingTearItemBase : UiPanelBase
{
	protected List<ISolarSchoolPrizeAwardData>? RewardList;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly Dictionary<int, string[]> RareToTexIdMap = new Dictionary<int, string[]>
	{
		{
			0,
			new string[1] { "T_PrizeDrawingTearLevelS" }
		},
		{
			1,
			new string[2] { "T_PrizeDrawingTearLevelA", "T_PrizeDrawingTearLevelA_Nml" }
		},
		{
			2,
			new string[2] { "T_PrizeDrawingTearLevelB", "T_PrizeDrawingTearLevelB_Nml" }
		},
		{
			3,
			new string[2] { "T_PrizeDrawingTearLevelC", "T_PrizeDrawingTearLevelC_Nml" }
		},
		{
			4,
			new string[2] { "T_PrizeDrawingTearLevelD", "T_PrizeDrawingTearLevelD_Nml" }
		},
		{
			5,
			new string[2] { "T_PrizeDrawingTearLevelE", "T_PrizeDrawingTearLevelE_Nml" }
		},
		{
			6,
			new string[2] { "T_PrizeDrawingTearLevelF", "T_PrizeDrawingTearLevelF_Nml" }
		}
	};

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.PlaySequencePurely("Reveal");
		LevelSequencePlayer.StopCurrentSequence();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}

	public void PlayRevelAnimation()
	{
		LevelSequencePlayer?.PlaySequencePurely("Reveal");
	}

	public void SetRewardList(List<ISolarSchoolPrizeAwardData> rewardList)
	{
		RewardList = rewardList;
	}

	protected string RareIdToTexPath(int id, bool isNormal = false)
	{
		if (!RareToTexIdMap.TryGetValue(id, out string[] value))
		{
			return "";
		}
		string resourceId = ((isNormal && value.Length > 1) ? value[1] : value[0]);
		return UiResourceConfig.Instance.GetResourcePath(resourceId);
	}

	protected string GetItemIconPath(int itemId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable item = SolarSchoolConfig.Instance.GetItem(itemId);
		object obj;
		if (!item.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolItem valueOrDefault = item.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}
}
