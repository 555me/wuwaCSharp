public interface IPeriodicityChallengeTypeData
{
	float LeftTime { get; set; }

	int CurrentNum { get; set; }

	int TotalNum { get; set; }

	bool IsFinish { get; set; }

	bool RedPoint { get; set; }

	string SubText { get; set; }
}
