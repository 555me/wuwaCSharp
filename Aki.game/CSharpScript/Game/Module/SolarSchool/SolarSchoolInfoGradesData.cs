namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolInfoGradesData
{
	public ESolarSchoolExamType ExamType { get; }

	public bool HasResult { get; }

	public int Score { get; }

	public int Rank { get; }

	public string? RankTextId { get; }

	public string? RankIconPath { get; }

	public SolarSchoolInfoGradesData(ESolarSchoolExamType examType, bool hasResult, int score, int rank, string? rankTextId, string? rankIconPath)
	{
		ExamType = examType;
		HasResult = hasResult;
		Score = score;
		Rank = rank;
		RankTextId = rankTextId;
		RankIconPath = rankIconPath;
	}
}
