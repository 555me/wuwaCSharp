using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FallDownBarStateMachine(Action<float> fallDownChangeFunction)
{
	private float Duration;

	private float CurrentDuration;

	private float TimeDilation = 1f;

	private bool IsEnable;

	public void Update(float delta)
	{
		if (IsEnable)
		{
			CurrentDuration += delta * TimeDilation;
			float obj = CurrentDuration / Duration;
			fallDownChangeFunction(obj);
		}
	}

	public void OnFallDownStart(float duration)
	{
		Duration = duration * (float)TimeUtil.Instance.InverseMillisecond;
		CurrentDuration = 0f;
		IsEnable = true;
	}

	public void OnChangeTimeDilation(float timeDilation)
	{
		TimeDilation = timeDilation;
	}

	public void OnFallDownEnd()
	{
		IsEnable = false;
	}

	public void OnDestroy()
	{
		IsEnable = false;
		TimeDilation = 1f;
	}
}
