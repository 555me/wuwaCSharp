using Aki.Config;
using CSharpScript.Game.Camera;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackWorldTimeDilationManager : IQuickHackTimeScaleManager
{
	private bool IsChangeTimeScale;

	private TimerHandle? TimerHandle;

	public void BeginTimeScale(QuickHackDevice config, int ownerEntityId)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		int timeScaleDuration = config.TimeScaleDuration;
		if (timeScaleDuration == 0)
		{
			return;
		}
		float num = MathUtils.Instance.Clamp(config.TimeDilation, 0f, 1f);
		if (num >= 1f)
		{
			return;
		}
		IsChangeTimeScale = true;
		GameModeController.Instance.SetTimeDilation(num, ETimeDilationType.QuickHack);
		CameraController.Instance.SetTimeDilation(1f);
		if (timeScaleDuration > 0)
		{
			TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				TimerHandle = null;
				EndInternal();
			}), (float)timeScaleDuration, (Stat)null, (string)null, true, 1f);
		}
	}

	public void EndTimeScale()
	{
		TimerHandle? timerHandle = TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		TimerHandle = null;
		EndInternal();
	}

	private void EndInternal()
	{
		if (IsChangeTimeScale)
		{
			GameModeController.Instance.SetTimeDilation(1f, ETimeDilationType.QuickHack);
			IsChangeTimeScale = false;
		}
	}
}
