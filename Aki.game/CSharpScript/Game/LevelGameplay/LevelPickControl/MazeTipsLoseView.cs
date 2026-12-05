using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelPickControl;

public class MazeTipsLoseView : UiViewBase
{
	public MazeTipsLoseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		UiViewSequence.AddSequenceFinishEvent(UiViewSequence.StartSequenceName, OnStartSequenceEnd);
	}

	private void OnStartSequenceEnd(string _)
	{
		UiViewSequence.RemoveSequenceFinishEvent(UiViewSequence.StartSequenceName, OnStartSequenceEnd);
		CloseMe();
	}
}
