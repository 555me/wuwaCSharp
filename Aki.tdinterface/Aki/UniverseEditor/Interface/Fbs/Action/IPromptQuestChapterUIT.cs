using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPromptQuestChapterUIT
{
	public EQuestChapterState ChapterState { get; set; }

	public int QuestId { get; set; }

	public byte NullMask { get; set; }

	public IPromptQuestChapterUIT()
	{
		ChapterState = EQuestChapterState.Start;
		QuestId = 0;
		NullMask = 0;
	}
}
