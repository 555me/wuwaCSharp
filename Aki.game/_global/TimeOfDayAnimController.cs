using System;
using CSharpScript.Game.Ui;

public class TimeOfDayAnimController : IStaticVariableResetter
{
	public static int TickId;

	public static CustomPromise? PrePromise;

	public static Action? CallBack;

	static TimeOfDayAnimController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TickId = 0;
		PrePromise = null;
		CallBack = () =>
		{
		};
	}

	public static void ResetStaticDefaultValue()
	{
		TickId = 0;
		PrePromise = null;
		CallBack = null;
	}

	public static void PlayTimeAnimation(double startSecond, double setSecond, Action callBack)
	{
		CallBack = callBack;
		UiLayer.Instance.SetShowNormalMaskLayer(show: true);
		TimeOfDayController.Instance.PauseTime();
		TimeOfDayController.Instance.SyncGlobalGameTime(TodDayTime.ConvertToOneDaySecond(setSecond), fromAnimNeed: true);
		UiManager.Instance.OpenView(EUiViewName.TimeOfDayLoadingView, null, (bool success, int viewId) =>
		{
			UiLayer.Instance.SetShowNormalMaskLayer(show: false);
			TimeOfDayController.Instance.ResumeTimeScale();
			if (CallBack != null)
			{
				CallBack();
			}
		});
	}
}
