using System.Collections.Generic;

public class QuestChapterData : IQuestChapterData
{
	public int ChapterId { get; set; }

	public int QuestType { get; set; }

	public List<int> QuestList { get; set; } = new List<int>();
}
