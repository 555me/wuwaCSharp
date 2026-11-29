using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolExamResult
{
	public int ExamId;

	public int Score;

	public int Rank;

	public bool IsPublished;

	public SolarSchoolExamResult(int examId, int score, int rank, bool isPublished = false)
	{
		ExamId = examId;
		Score = score;
		Rank = rank;
		IsPublished = isPublished;
	}

	public string? GetRankIcon()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Nullable exam = SolarSchoolConfig.Instance.GetExam(ExamId);
		if (!exam.HasValue)
		{
			return null;
		}
		SolarSchoolExam value = exam.Value;
		int scoreRankGroupId = value.ScoreRankGroupId;
		IReadOnlyList<SolarSchoolExamScoreRank> examScoreRankListByGroupId = SolarSchoolConfig.Instance.GetExamScoreRankListByGroupId(scoreRankGroupId);
		if (examScoreRankListByGroupId == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("examId", ExamId);
			buffer[1] = ("rankGroupId", scoreRankGroupId);
			instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 名次组缺行，无名次图标", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		foreach (SolarSchoolExamScoreRank item in examScoreRankListByGroupId)
		{
			SolarSchoolExamScoreRank current = item;
			if (Score >= current.ScoreMin && Score <= current.ScoreMax)
			{
				return string.IsNullOrEmpty(current.RankIcon) ? null : current.RankIcon;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("examId", ExamId);
		buffer2[1] = ("rankGroupId", scoreRankGroupId);
		buffer2[2] = ("score", Score);
		instance2.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 分数不落在任何名次区间，无名次图标", (ReadOnlySpan<(string, object)>)buffer2);
		return null;
	}
}
