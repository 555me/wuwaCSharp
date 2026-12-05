using System.Collections.Generic;
using Aki.Config;

public class QuestReviewTreeData(QuestReviewTree config)
{
	private QuestReviewTree Config = config;

	public int Id => Config.Id;

	public List<int> QuestLines => new List<int>(Config.QuestLines());
}
