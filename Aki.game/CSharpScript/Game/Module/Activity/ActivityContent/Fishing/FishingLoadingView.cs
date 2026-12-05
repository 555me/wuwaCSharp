using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingLoadingView : UiViewBase
{
	public FishingLoadingView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnStart()
	{
		bool needOpenDock = (bool)OpenParam;
		TTimerAction val2 = default;
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected Obj, but got Unknown
			//IL_005b: Expected Obj, but got Unknown
			if (needOpenDock)
			{
				UiManager.Instance.OpenView(EUiViewName.FishingDockView, null, (bool flag, int num) =>
				{
					CloseMe();
				});
			}
			else
			{
				TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
				TTimerAction val = val2;
				if (val == null)
				{
					val2 = (float num) =>
					{
						CloseMe();
					};
					TTimerAction val3 = val2;
					val2 = val2;
					val = val3;
				}
				gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			}
		});
	}
}
