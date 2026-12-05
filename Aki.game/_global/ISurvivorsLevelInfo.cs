using Aki.Protocol;

public interface ISurvivorsLevelInfo
{
	int LevelId { get; }

	long OpenTime { get; }

	bool IsEndlessMode { get; }

	ModeInfo Info { get; }
}
