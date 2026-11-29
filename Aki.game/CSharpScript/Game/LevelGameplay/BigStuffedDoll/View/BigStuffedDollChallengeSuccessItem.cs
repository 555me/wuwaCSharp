using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedDollChallengeSuccessItem : UiPanelBase
{
	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnStart()
	{
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void ShowTip()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ShowAsync();
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	private void OnSequenceClose(string sequenceName)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceName == "Start")
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Close");
		}
		else if (sequenceName == "Close")
		{
			HideAsync();
			BigStuffedDollModel.Instance.EnterNextGameStage();
		}
	}
}
