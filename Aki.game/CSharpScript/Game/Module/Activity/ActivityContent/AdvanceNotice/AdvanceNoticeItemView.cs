using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.AdvanceNotice;

public class AdvanceNoticeItemView : UiPanelBase
{
	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}
}
