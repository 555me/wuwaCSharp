using CSharpScript.Game.Ui;

public class HonamiStoryDragItemFrameItem : UiPanelBase
{
	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		if (!LevelSequencePlayer.IsPlayingSequence("Loop"))
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Loop");
		}
	}
}
