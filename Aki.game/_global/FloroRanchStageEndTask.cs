using Aki.Protocol;
using CSharpScript.Game.Ui;

public class FloroRanchStageEndTask : FloroRanchDailyTaskBase
{
	private readonly FloroRanchStageEnd StageEndData;

	public FloroRanchStageEndTask(FloroRanchStageEnd data)
	{
		StageEndData = data;
	}

	protected override void OnExecute()
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchPhaseSettleView, new FloroRanchPhaseSettleViewParam
		{
			StageEndData = StageEndData,
			CloseCallback = (bool isSettle) =>
			{
				Complete(() =>
				{
					if (isSettle)
					{
						if (StageEndData.Win || StageEndData.IsUnlimitedMode)
						{
							FloroRanchGamePlayModel.Instance.ChangeState(EFloroRanchStageStateType.StageSuccess);
						}
						else
						{
							FloroRanchGamePlayModel.Instance.ChangeState(EFloroRanchStageStateType.StageFail);
						}
					}
				});
			}
		});
	}
}
