using CSharpScript.Game.Module.QuestMultiLine.View.Items;

namespace CSharpScript.Game.Module.QuestMultiLine.View;

public class AnimationSequencerContext : IAnimationSequencerContext
{
	public QuestMultiLineMapPanel MapPanel { get; set; }

	public QuestMultiLineTimeLinePanel TimeLinePanel { get; set; }

	public QuestMultiLineView View { get; set; }
}
