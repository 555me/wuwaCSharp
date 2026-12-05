using System;

namespace CSharpScript.Game.LevelGamePlay;

public class QuestContext : GeneralContext
{
	public int QuestId;

	public QuestContext()
	{
		Type = EGeneralContextType.Quest;
	}

	public override void Reset()
	{
		QuestId = 0;
	}

	public static QuestContext Create(int questId = 0, Nullable subType = null)
	{
		QuestContext obj = GeneralContext.GetObj(EGeneralContextType.Quest, subType, () => new QuestContext()) as QuestContext;
		obj.QuestId = questId;
		return obj;
	}
}
