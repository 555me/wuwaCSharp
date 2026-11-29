using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components.TearItem;

public class PrizeDrawingTearItemBase : UiPanelBase
{
	protected List<IKujiAwardData>? RewardList;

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

	public void SetRewardList(List<IKujiAwardData> rewardList)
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
}
