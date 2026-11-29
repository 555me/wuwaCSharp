using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Plot;

public class PlotTimeOfDay
{
	private bool IsPauseInPlot;

	private bool IsPauseConfig;

	private bool IsInherit;

	private int CachePrePlotTime;

	private int CachePreSeqTime;

	private bool NeedResetTime;

	private TimerHandle? TimerId;

	public void OnPlotStart(bool pauseTime)
	{
		if (!IsPauseConfig)
		{
			IsPauseConfig = pauseTime;
			if (pauseTime)
			{
				IsPauseInPlot = true;
				NeedResetTime = TimeOfDayModel.Instance.TimeRunLockState;
				TimeOfDayModel.Instance.SetUseClientLockState(enable: true);
				TimeOfDayModel.Instance.SetTimeRunLockStateClient(state: true);
				TimeOfDayModel.Instance.SetTimeSyncLockStateClient(state: true);
				CachePrePlotTime = (int)TimeOfDayModel.Instance.GameTime.Second;
			}
		}
	}

	public void OnSeqStart()
	{
		StopTween();
		CachePreSeqTime = (int)TimeOfDayModel.Instance.GameTime.Second;
		IsInherit = false;
	}

	public void OnSeqEnd()
	{
		StopTween();
		TimeOfDayModel.Instance.SetTimeRunLockStateClient(IsPauseInPlot);
		if (IsInherit && CachePreSeqTime != 0 && Math.Abs((double)CachePreSeqTime - TimeOfDayModel.Instance.GameTime.Second) > 9.99999993922529E-09)
		{
			TimeOfDayController.Instance.AdjustTime(CachePreSeqTime, (SceneDateUpdateReason)1);
		}
		IsInherit = false;
		CachePreSeqTime = 0;
	}

	public void OnPlotEnd()
	{
		if (IsPauseConfig)
		{
			TimeOfDayModel.Instance.SetUseClientLockState(enable: false);
			TimeOfDayModel.Instance.SetTimeRunLockStateClient(state: false);
			TimeOfDayModel.Instance.SetTimeSyncLockStateClient(state: false);
			if (NeedResetTime && Math.Abs((double)CachePrePlotTime - TimeOfDayModel.Instance.GameTime.Second) > 9.99999993922529E-09)
			{
				TimeOfDayController.Instance.AdjustTime(CachePrePlotTime, (SceneDateUpdateReason)1);
			}
			CachePrePlotTime = 0;
			IsPauseConfig = false;
			IsPauseInPlot = false;
		}
	}

	public void PauseTime()
	{
		if (!IsPauseInPlot)
		{
			TimeOfDayModel.Instance.SetTimeRunLockStateClient(state: true);
			IsPauseInPlot = true;
			Log.Instance.Info((ELogModule)94, (ELogAuthor)27, "[TimeRunLockState] 剧情行为锁定时间", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void ResumeTime()
	{
		if (IsPauseInPlot)
		{
			TimeOfDayModel.Instance.SetTimeRunLockStateClient(state: false);
			Log.Instance.Info((ELogModule)94, (ELogAuthor)27, "[TimeRunLockState] 剧情行为解锁时间", default(ReadOnlySpan<(string, object)>));
			IsPauseInPlot = false;
		}
	}

	public void SetTime(int second)
	{
		TimeOfDayController.Instance.AdjustTime(second, (SceneDateUpdateReason)1);
	}

	public void SetTimeDuration(bool isInherit, int startSecond, int endSecond, int tweenSecond)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		StopTween();
		IsInherit = isInherit;
		int num = startSecond;
		if (num > 86400)
		{
			num = 0;
		}
		if (tweenSecond <= 0)
		{
			TimeOfDayController.Instance.AdjustTime(num, (SceneDateUpdateReason)1);
			return;
		}
		int num2 = endSecond;
		if (num2 > 86400)
		{
			num2 = 0;
		}
		if (num2 < num)
		{
			num2 += 86400;
		}
		double num3 = TodDayTime.ConvertFromRealTimeSecond(tweenSecond);
		double num4 = 1.0;
		if (num3 > 0.0)
		{
			num4 = (double)(num2 - num) / num3;
		}
		TimeOfDayModel.Instance.SetTimeRunLockStateClient(state: false);
		Log.Instance.Info((ELogModule)94, (ELogAuthor)27, "[TimeRunLockState] Seq解锁时间", default(ReadOnlySpan<(string, object)>));
		TimeOfDayController.Instance.AdjustTime(num, (SceneDateUpdateReason)1);
		TimeOfDayController.Instance.ChangeTimeScale((float)num4);
		TimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			TimeOfDayController.Instance.AdjustTime(endSecond, (SceneDateUpdateReason)1);
			TimerId = null;
			TimeOfDayController.Instance.ResumeTimeScale();
			TimeOfDayModel.Instance.SetTimeRunLockStateClient(IsPauseInPlot);
			Log.Instance.Info((ELogModule)94, (ELogAuthor)27, "[TimeRunLockState] Seq恢复时间锁定", new ReadOnlySpan<(string, object)>(("IsPauseInPlot", (object)IsPauseInPlot)));
		}), (float)(tweenSecond * TimeUtil.Instance.InverseMillisecond), (Stat)null, (string)null, true, 1f);
	}

	private void StopTween()
	{
		if (TimerId != null)
		{
			if (TimerSystem.Instance.Has(TimerId))
			{
				TimerSystem.Instance.Remove(TimerId);
			}
			TimeOfDayController.Instance.ResumeTimeScale();
			TimerId = null;
		}
	}
}
