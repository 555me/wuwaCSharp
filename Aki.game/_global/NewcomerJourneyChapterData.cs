using System.Collections.Generic;
using Aki.Protocol;

public class NewcomerJourneyChapterData
{
	public int Id;

	public List<NewcomerJourneyTaskData>? TaskDataList;

	public Dictionary<int, NewcomerJourneyTaskData>? TaskDataMap;

	public NewbieAdventureV2ChapterPb? Data;

	public int ChapterId = -1;

	public NewcomerJourneyChapterData(int id)
	{
		Id = id;
	}
}
