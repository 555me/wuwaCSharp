using CSharpScript.Game.Module.QuestMultiLine.View.Items;

namespace CSharpScript.Game.Module.QuestMultiLine.View;

public interface IAnimationSequencerContext
{
	QuestMultiLineMapPanel MapPanel { get; set; }

	QuestMultiLineTimeLinePanel TimeLinePanel { get; set; }

	QuestMultiLineView View { get; set; }
}
