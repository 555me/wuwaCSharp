using System.Collections.Generic;

public interface IQuestChapterData
{
	int ChapterId { get; }

	int QuestType { get; }

	List<int> QuestList { get; }
}
