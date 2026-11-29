using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Statistics;

public class DartsStatsBuilder
{
	public static DartsStatsSnapshot Build(DartsFinishPayload payload, DartsRuleRuntimeConfig rule)
	{
		List<DartsThrowRecord> list = new List<DartsThrowRecord>();
		foreach (DartsThrowRecord record in payload.Records)
		{
			if (record.Owner == EDartsSide.Player)
			{
				list.Add(record);
			}
		}
		Dictionary<int, List<DartsThrowRecord>> dictionary = GroupRecordsByRound(list);
		int num = 0;
		int num2 = 0;
		foreach (List<DartsThrowRecord> value in dictionary.Values)
		{
			switch (DartsScoreUtil.GetSpecialTurnScore(value, rule))
			{
			case EDartsSpecialTurnScore.LowTon:
				num++;
				break;
			case EDartsSpecialTurnScore.HatTrick:
				num2++;
				break;
			}
		}
		int num3 = 0;
		foreach (DartsThrowRecord item in list)
		{
			num3 += item.AppliedScore;
		}
		int count = dictionary.Count;
		int count2 = list.Count;
		return new DartsStatsSnapshot
		{
			Mode = payload.Mode,
			RoundsPlayed = count,
			ThrowCount = count2,
			AppliedScoreTotal = num3,
			RoundAverage = ((count > 0) ? ((float)num3 / (float)count) : 0f),
			ThrowAverage = ((count2 > 0) ? ((float)num3 / (float)count2) : 0f),
			LowTonCount = num,
			HatTrickCount = num2
		};
	}

	private static Dictionary<int, List<DartsThrowRecord>> GroupRecordsByRound(List<DartsThrowRecord> records)
	{
		Dictionary<int, List<DartsThrowRecord>> dictionary = new Dictionary<int, List<DartsThrowRecord>>();
		foreach (DartsThrowRecord record in records)
		{
			if (!dictionary.TryGetValue(record.Round, out var value))
			{
				value = new List<DartsThrowRecord>();
			}
			value.Add(record);
			dictionary[record.Round] = value;
		}
		return dictionary;
	}
}
