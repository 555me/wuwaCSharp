using CSharpScript.Game.Ui;

public class KurotatoEliteWaveTipsPanel : UiPanelBase
{
	private LevelSequencePlayer SeqPlayer;

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	public void PlayEliteWave()
	{
		SetUiActive(visibility: true);
		SeqPlayer.PlayOrReplaySequenceByName("Start");
	}
}
