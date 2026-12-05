using System;

public class PinballLevelRecordData
{
	public int LevelId;

	public int ChapterId;

	public int[] LevelStarConditionIds = Array.Empty<int>();

	public int LevelScore;

	public int LevelPassedTime;

	public EPinballLevelShowType LevelShowType = EPinballLevelShowType.Normal;

	public EPinballLevelPassStatus PassStatus = EPinballLevelPassStatus.Unfinished;
}
