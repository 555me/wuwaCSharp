using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public sealed class PlotAutoPlayComponent
{
	private UUIExtendToggle? Toggle;

	private TimerHandle? DelayTimer;

	private float WaitTime;

	private Func<bool>? CheckTalkFinishedDelegate;

	private Action? ContinueToNextTalkDelegate;

	public void Init(IPlotAutoPlayComponentContext context)
	{
		Toggle = context.Toggle;
		WaitTime = context.WaitTime;
		CheckTalkFinishedDelegate = context.CheckTalkFinishedDelegate;
		ContinueToNextTalkDelegate = context.ContinueToNextTalkDelegate;
		Toggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		UpdateAutoPlayToggle();
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		ChangeAutoPlay((int)state == 1);
	}

	public void ChangeAutoPlay(bool isAutoPlay)
	{
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		if (plotConfig.AutoPlayState != EAutoPlayState.Manual == isAutoPlay)
		{
			return;
		}
		plotConfig.AutoPlayState = (isAutoPlay ? EAutoPlayState.SemiAuto : EAutoPlayState.Manual);
		plotConfig.AutoPlayStateCache = plotConfig.AutoPlayState;
		UpdateAutoPlayToggle();
		bool flag = IsTalkFinished();
		if (isAutoPlay)
		{
			if (flag)
			{
				ContinueToNextTalkDelegate?.Invoke();
			}
		}
		else
		{
			RemoveDelayTimer();
		}
	}

	public void UpdateAutoPlayToggle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual);
		Toggle.SetToggleState(val, false, false, false);
	}

	public void MuteAutoPlay(bool isMute)
	{
		if (isMute)
		{
			PlotModel.Instance.PlotConfig.AutoPlayState = EAutoPlayState.Manual;
			RemoveDelayTimer();
			UpdateAutoPlayToggle();
			return;
		}
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		plotConfig.AutoPlayState = plotConfig.AutoPlayStateCache;
		UpdateAutoPlayToggle();
		if (plotConfig.AutoPlayState != EAutoPlayState.Manual && IsTalkFinished())
		{
			ContinueToNextTalkDelegate?.Invoke();
		}
	}

	public bool TryDelayPlayNextTalk()
	{
		if (!GetIsAutoPlay())
		{
			return false;
		}
		if (!IsTalkFinished())
		{
			return false;
		}
		DelayPlayNextTalk();
		return true;
	}

	private void DelayPlayNextTalk()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		RemoveDelayTimer();
		DelayTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RemoveDelayTimer();
			ContinueToNextTalkDelegate?.Invoke();
		}), WaitTime, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveDelayTimer()
	{
		if (DelayTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayTimer);
			DelayTimer = null;
		}
	}

	public void Clear()
	{
		RemoveDelayTimer();
		CheckTalkFinishedDelegate = null;
		ContinueToNextTalkDelegate = null;
	}

	public void SetToggleActive(bool active)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)toggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	public bool IsTalkFinished()
	{
		if (CheckTalkFinishedDelegate != null)
		{
			return CheckTalkFinishedDelegate();
		}
		return false;
	}

	public bool GetIsAutoPlay()
	{
		return PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual;
	}
}
