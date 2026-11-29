using System;
using CSharpScript.Game.Ui;

public class SdkLoadPopUpView : UiViewBase
{
	private const int TIMERGAP = 1000;

	private SdkLoadPopUpViewData? Data;

	private TimerHandle? TimerHandle;

	private int CurrentLeftTime;

	public SdkLoadPopUpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		if (OpenParam != null)
		{
			Data = OpenParam as SdkLoadPopUpViewData;
		}
		CheckCountDown();
	}

	private void CancelTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void CheckCountDown()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		int? num = Data?.ForceCloseTime;
		if (!num.HasValue || !(num > 0))
		{
			return;
		}
		CurrentLeftTime = num.Value;
		CancelTimer();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			CurrentLeftTime--;
			if (CurrentLeftTime < 0)
			{
				CloseMe();
				Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "SDK:读取中弹窗触发自动关闭", new ReadOnlySpan<(string, object)>(("reason", (object)Data.OpenReason)));
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeShow()
	{
		UiLayer.Instance.SetShowMaskLayer("SdkLoading", show: true);
	}

	protected override void OnBeforeHide()
	{
		UiLayer.Instance.SetShowMaskLayer("SdkLoading", show: false);
		CancelTimer();
	}
}
