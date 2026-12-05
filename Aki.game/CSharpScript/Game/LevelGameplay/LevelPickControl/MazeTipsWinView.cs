using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelPickControl;

public class MazeTipsWinView : UiViewBase
{
	public MazeTipsWinView(UiViewInfo viewInfo)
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
