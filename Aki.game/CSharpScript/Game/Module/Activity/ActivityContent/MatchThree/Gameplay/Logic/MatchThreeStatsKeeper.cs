using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class MatchThreeStatsKeeper : ISolvedSequencesConsumer
{
	private int[] GradeRoundCounts = Array.Empty<int>();

	private int TurnScore;

	public int BigSkillCount { get; private set; }

	public int SmallSkillCount { get; private set; }

	public int GeneratedBombCount { get; private set; }

	public int GeneratedCrossCount { get; private set; }

	public int GeneratedUltimateCount { get; private set; }

	public int ClearedBombCount { get; private set; }

	public int ClearedCrossCount { get; private set; }

	public int ClearedUltimateCount { get; private set; }

	public int MaxSegmentScore { get; private set; }

	public int HourglassTurnGain { get; private set; }

	public IReadOnlyList<int> RoundCountByGrade => EnsureGradeRoundCounts();

	public void AddSkillCast(bool isUltimate)
	{
		if (isUltimate)
		{
			BigSkillCount++;
		}
		else
		{
			SmallSkillCount++;
		}
	}

	public void AddGeneratedBomb()
	{
		GeneratedBombCount++;
	}

	public void AddGeneratedCross()
	{
		GeneratedCrossCount++;
	}

	public void AddGeneratedUltimate()
	{
		GeneratedUltimateCount++;
	}

	public void AddClearedBomb()
	{
		ClearedBombCount++;
	}

	public void AddClearedCross()
	{
		ClearedCrossCount++;
	}

	public void OnSequencesSolved(SolvedData solved)
	{
		MaxSegmentScore = Math.Max(MaxSegmentScore, solved.SegmentScore);
		HourglassTurnGain += solved.SegmentTurnGain;
		TurnScore += solved.SegmentScore;
		List<EPieceType> clearedThisSegment = solved.ClearedThisSegment;
		for (int i = 0; i < clearedThisSegment.Count; i++)
		{
			if (clearedThisSegment[i] == EPieceType.Ultimate)
			{
				ClearedUltimateCount++;
			}
		}
	}

	public void BeginTurn()
	{
		TurnScore = 0;
	}

	public void CountTurnGrade()
	{
		if (TurnScore > 0)
		{
			MatchThreeConfig.Instance.GetCommentConfig(TurnScore, out var gradeLevel);
			int[] array = EnsureGradeRoundCounts();
			int num = gradeLevel - 1;
			if (num < 0 || num >= array.Length)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("GradeLevel", gradeLevel);
				buffer[1] = ("TurnScore", TurnScore);
				buffer[2] = ("档数", array.Length);
				instance.Error((ELogModule)349, (ELogAuthor)88, "[CountTurnGrade] 档位越界，本回合不计入", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				array[num]++;
			}
		}
	}

	private int[] EnsureGradeRoundCounts()
	{
		if (GradeRoundCounts.Length == 0)
		{
			GradeRoundCounts = new int[MatchThreeConfig.Instance.ScoreGradeCount];
		}
		return GradeRoundCounts;
	}

	public void Reset()
	{
		BigSkillCount = 0;
		SmallSkillCount = 0;
		GeneratedBombCount = 0;
		GeneratedCrossCount = 0;
		GeneratedUltimateCount = 0;
		ClearedBombCount = 0;
		ClearedCrossCount = 0;
		ClearedUltimateCount = 0;
		MaxSegmentScore = 0;
		HourglassTurnGain = 0;
		TurnScore = 0;
		GradeRoundCounts = Array.Empty<int>();
	}
}
