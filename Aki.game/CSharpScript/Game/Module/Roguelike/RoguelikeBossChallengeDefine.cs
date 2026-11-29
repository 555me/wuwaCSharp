using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeDefine
{
	private interface IIndexedBossData
	{
		RoguelikeBossChallengeBossData BossData { get; set; }

		int OriginalIndex { get; set; }
	}

	private class IndexedBossData : IIndexedBossData
	{
		public RoguelikeBossChallengeBossData BossData { get; set; } = new RoguelikeBossChallengeBossData();

		public int OriginalIndex { get; set; }
	}

	public const int ROGUELIKE_BOSS_CHALLENGE_INSTANCE_SUCCESS = 3032;

	public static ERoguelikeBossChallengeBossState ConvertProtoToBossState(RogueTowerTrialBossState protoState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)protoState switch
		{
			2 => ERoguelikeBossChallengeBossState.Finished, 
			1 => ERoguelikeBossChallengeBossState.Processing, 
			0 => ERoguelikeBossChallengeBossState.Locked, 
			_ => ERoguelikeBossChallengeBossState.Locked, 
		};
	}

	private static int GetBossStateSortPriority(ERoguelikeBossChallengeBossState state)
	{
		return state switch
		{
			ERoguelikeBossChallengeBossState.Finished => 0, 
			ERoguelikeBossChallengeBossState.Processing => 1, 
			ERoguelikeBossChallengeBossState.Locked => 2, 
			_ => 3, 
		};
	}

	public static List<RoguelikeBossChallengeBossData> SortBossDataListStable(List<RoguelikeBossChallengeBossData> dataList)
	{
		List<IndexedBossData> list = new List<IndexedBossData>();
		for (int i = 0; i < dataList.Count; i++)
		{
			IndexedBossData indexedBossData = new IndexedBossData();
			indexedBossData.BossData = dataList[i];
			indexedBossData.OriginalIndex = i;
			list.Add(indexedBossData);
		}
		list.Sort((IndexedBossData a, IndexedBossData b) =>
		{
			int num = GetBossStateSortPriority(a.BossData.State) - GetBossStateSortPriority(b.BossData.State);
			return (num == 0) ? (a.OriginalIndex - b.OriginalIndex) : num;
		});
		List<RoguelikeBossChallengeBossData> list2 = new List<RoguelikeBossChallengeBossData>();
		foreach (IndexedBossData item in list)
		{
			list2.Add(item.BossData);
		}
		return list2;
	}
}
