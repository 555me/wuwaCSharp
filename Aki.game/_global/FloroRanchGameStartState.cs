using CSharpScript.Game.Ui;

public class FloroRanchGameStartState : FloroRanchStateBase
{
	public FloroRanchGameStartState(FloroRanchStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchGamePlayView, null, (bool _, int _) =>
		{
			if (FloroRanchGamePlayModel.Instance.IsOver)
			{
				StageFsm.ChangeState(EFloroRanchStageStateType.StageSuccess);
			}
			else
			{
				StageFsm.ChangeState(EFloroRanchStageStateType.DailyInStage);
			}
		});
	}
}
