using Aki.Protocol;
using CSharpScript.Game.Ui;

public class FloroRanchStageFailState : FloroRanchStateBase
{
	public FloroRanchStageFailState(FloroRanchStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		FloroRanchGamePlayModel instance = FloroRanchGamePlayModel.Instance;
		int activityId = instance.ActivityId;
		int subInstanceId = instance.SubInstanceId;
		FloroRanchController.Instance.SendFloroRanchSettleDataRequest(activityId, subInstanceId, (FloroRanchSettleDataResponse? response) =>
		{
			if (response == null || !response.ShowMvp)
			{
				FloroRanchGamePlayModel.Instance.ExitGame(needSettle: true);
			}
			else
			{
				FloroRanchGamePlayModel.Instance.OpenAndRecordView(EUiViewName.FloroRanchDungeonFailSettleView, response);
			}
		});
	}
}
