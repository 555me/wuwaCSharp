public class SurvivorsRogueWaveCompleteTipsPanel : SurvivorsRogueTipsPanelBase
{
	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Start")
			{
				SequencePlayer.PlayOrReplaySequenceByName("Close");
			}
			else if (sequenceName == "Close")
			{
				Hide();
				SurvivorsRogueController.Instance.RequestEnterStep(ESurvivorsStepType.End);
			}
		});
	}
}
