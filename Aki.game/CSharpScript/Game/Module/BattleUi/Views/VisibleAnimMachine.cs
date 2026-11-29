using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class VisibleAnimMachine
{
	private enum EVisibleAnimState
	{
		Hide,
		Show,
		ShowAnim,
		HideAnim
	}

	public int State;

	public bool Visible;

	public Action<bool>? VisibleCallback;

	public Action<bool>? PlayAnimCallback;

	public Action<bool>? StopAnimCallback;

	private TimerHandle? AnimTimer;

	public void InitCallback(Action<bool>? visibleCallback, Action<bool>? playAnimCallback, Action<bool>? stopAnimCallback)
	{
		VisibleCallback = visibleCallback;
		PlayAnimCallback = playAnimCallback;
		StopAnimCallback = stopAnimCallback;
	}

	public void InitVisible(bool value)
	{
		Visible = value;
		if (value)
		{
			State = 1;
		}
		else
		{
			State = 0;
		}
	}

	public void SetVisible(bool value, float animTime)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		if (Visible == value)
		{
			return;
		}
		Visible = value;
		StopAnimCallback?.Invoke(!value);
		if (animTime > 0f)
		{
			if (value)
			{
				VisibleCallback?.Invoke(obj: true);
				State = 2;
			}
			else
			{
				State = 3;
			}
			PlayAnimCallback?.Invoke(value);
			DestroyTimer();
			AnimTimer = TimerSystem.Instance.Delay((TTimerAction)OnAnimFinish, animTime, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			if (value)
			{
				State = 1;
			}
			else
			{
				State = 0;
			}
			VisibleCallback?.Invoke(value);
		}
	}

	public void ForcePlayShowAnim(int animTime)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		if (State != 2)
		{
			if (State == 3)
			{
				StopAnimCallback?.Invoke(obj: false);
			}
			State = 2;
			PlayAnimCallback?.Invoke(obj: true);
			DestroyTimer();
			AnimTimer = TimerSystem.Instance.Delay((TTimerAction)OnAnimFinish, (float)animTime, (Stat)null, (string)null, true, 1f);
		}
	}

	public void Reset()
	{
		DestroyTimer();
	}

	public void Deactivate()
	{
		DestroyTimer();
		if (State == 3)
		{
			StopAnimCallback?.Invoke(obj: false);
		}
		else if (State == 2)
		{
			StopAnimCallback?.Invoke(obj: true);
		}
	}

	private void OnAnimFinish(float _)
	{
		AnimTimer = null;
		if (State == 3)
		{
			State = 0;
			VisibleCallback?.Invoke(obj: false);
		}
		else if (State == 2)
		{
			State = 1;
		}
	}

	private void DestroyTimer()
	{
		if (AnimTimer != null)
		{
			TimerSystem.Instance.Remove(AnimTimer);
			AnimTimer = null;
		}
	}
}
