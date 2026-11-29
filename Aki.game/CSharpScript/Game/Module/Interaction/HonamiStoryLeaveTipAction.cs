using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Interaction;

public class HonamiStoryLeaveTipAction : InteractConfirmActionBase
{
	protected override bool OnExecute(InteractSecondConfirmContext context)
	{
		HonamiStoryLeaveTipParams param = new HonamiStoryLeaveTipParams
		{
			LeaveType = EHonamiStoryLeaveType.InteractLeave,
			ConfirmCallback = () =>
			{
				ExecuteFinish(confirmResult: true);
			},
			CancelCallback = () =>
			{
				ExecuteFinish(confirmResult: false);
			}
		};
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryLeaveTip, param);
		return true;
	}

	protected override void OnCancel()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.HonamiStoryLeaveTip))
		{
			UiManager.Instance.CloseView(EUiViewName.HonamiStoryLeaveTip);
		}
		ExecuteFinish(confirmResult: false);
	}
}
