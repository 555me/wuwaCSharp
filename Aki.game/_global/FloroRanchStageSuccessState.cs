using Aki.Protocol;
using CSharpScript.Game.Ui;

public class FloroRanchStageSuccessState : FloroRanchStateBase
{
	public FloroRanchStageSuccessState(FloroRanchStageFsm stageFsm)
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
			else if (response.SettleData.IsUnlimited)
			{
				FloroRanchGamePlayModel.Instance.OpenAndRecordView(EUiViewName.FloroRanchDungeonEndlessSettleView, response);
			}
			else
			{
				FloroRanchGamePlayModel.Instance.OpenAndRecordView(EUiViewName.FloroRanchDungeonSuccessSettleView, response);
			}
		});
	}
}
