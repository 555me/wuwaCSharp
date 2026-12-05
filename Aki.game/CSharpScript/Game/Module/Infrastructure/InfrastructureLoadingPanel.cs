using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureLoadingPanel : UiPanelBase
{
	private LevelSequencePlayer SeqPlayer;

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		SeqPlayer.BindSequenceCloseEvent(OnSequenceClose);
		SeqPlayer.PlayLevelSequenceByName("Start");
	}

	public void CloseSelf()
	{
		SeqPlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			InfrastructureModel.Instance.DestroyLoadingPanel();
		}
	}
}
