using CSharpScript.Game.Ui;

public class KurotatoBossSpawnTipsPanel : UiPanelBase
{
	private LevelSequencePlayer SeqPlayer;

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	public void PlayBossSpawn()
	{
		SetUiActive(visibility: true);
		SeqPlayer.PlayOrReplaySequenceByName("Start");
	}
}
