using System;

public class BusinessTipsCurrencyItem : CommonCurrencyItem
{
	private TimerHandle? RefreshTimer;

	public override void AddEventListener()
	{
	}

	public override void RemoveEventListener()
	{
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		RemoveTimer();
	}

	public void PlayReduceTweener(int curValue, int targetValue)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		if (RefreshTimer != null)
		{
			RemoveTimer();
		}
		float curTime = 0f;
		int lastValue = curValue;
		float tweenTime = 1000f;
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			curTime = Math.Min(curTime + delta, tweenTime);
			int num = (lastValue += (int)Math.Floor((double)((float)(targetValue - lastValue) * (delta / tweenTime)) * Random.Shared.NextDouble()));
			RefreshCountText(num.ToString());
			if (curTime >= tweenTime)
			{
				RefreshCountText(targetValue.ToString());
				RemoveTimer();
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (RefreshTimer != null && TimerSystem.GameplayTimeInstance.Has(RefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}
}
