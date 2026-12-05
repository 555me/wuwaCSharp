using System;
using Aki.Protocol;

public class NewcomerJourneyTaskData
{
	public int Id;

	public ConditionTask? TaskData;

	public Nullable Config;

	public int ChapterId = -1;

	public NewcomerJourneyTaskData(int id)
	{
		Id = id;
	}
}
