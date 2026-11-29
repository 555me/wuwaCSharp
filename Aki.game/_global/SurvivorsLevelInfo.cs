using Aki.Protocol;

public class SurvivorsLevelInfo : ISurvivorsLevelInfo
{
	public int LevelId { get; set; }

	public long OpenTime { get; set; }

	public bool IsEndlessMode { get; set; }

	public ModeInfo Info { get; set; }
}
