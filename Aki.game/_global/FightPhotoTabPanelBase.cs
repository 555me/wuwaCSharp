using CSharpScript.Game.Ui;

public class FightPhotoTabPanelBase : UiPanelBase
{
	private LevelSequencePlayer? SequencePlayer;

	public void PlaySwitchAnim()
	{
		PlaySequence("Switch");
	}

	protected void PlaySequence(string sequenceName)
	{
		if (SequencePlayer == null)
		{
			SequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		SequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}
}
