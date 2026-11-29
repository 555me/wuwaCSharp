using System;
using Aki.Config;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RageBufferStateMachine
{
	public delegate void OnUpdateLittleReduce(float curPercent, float targetPercent, bool isNewHit);

	public delegate void OnUpdateLargeReduce(float curPercent, float targetPercent);

	private enum EState
	{
		Origin,
		Hit,
		Animation
	}

	private const float LARGE_TIME = 1000f;

	private EState CurrentLittleState;

	private EState CurrentLargeState;

	private EState CurrentEmptyState;

	private float BufferCountDown;

	private int HitTimes;

	public float TargetPercent;

	public float CurrentPercent;

	private float CurrentTime;

	private float TargetLargePercent;

	private float CurrentLargePercent;

	private float CurrentLargeTime;

	private bool IsNewLittleHit;

	private readonly int ConfigHitDelayTimes;

	private readonly int HitRefreshTimes;

	private readonly int HitBufferDisappearTime;

	private readonly float HitLargePercent;

	private OnUpdateLittleReduce? UpdateLittleReduce;

	private OnUpdateLargeReduce? UpdateLargeReduce;

	private Action? NotifyEmpty;

	public RageBufferStateMachine()
	{
		ConfigHitDelayTimes = ConfigCommonParamById.GetIntConfig("HitDelayTime").Value;
		HitRefreshTimes = ConfigCommonParamById.GetIntConfig("HitRefreshTime").Value;
		HitBufferDisappearTime = ConfigCommonParamById.GetIntConfig("HitBufferDisappearTime").Value;
		HitLargePercent = (float)ConfigCommonParamById.GetIntConfig("HitLargePercent").Value / 10000f;
		CurrentTime = HitBufferDisappearTime;
	}

	public void SetUpdateCallback(OnUpdateLittleReduce updateLittleReduce, OnUpdateLargeReduce updateLargeReduce, Action notifyEmpty)
	{
		UpdateLittleReduce = updateLittleReduce;
		UpdateLargeReduce = updateLargeReduce;
		NotifyEmpty = notifyEmpty;
	}

	public void Update(float delta)
	{
		if (CurrentEmptyState == EState.Animation)
		{
			CurrentEmptyState = EState.Origin;
			NotifyEmpty?.Invoke();
		}
		if (CurrentLittleState == EState.Animation)
		{
			float num = (CurrentPercent - TargetPercent) / CurrentTime;
			CurrentPercent -= delta * num;
			CurrentTime -= delta;
			if (CurrentTime <= 0f)
			{
				CurrentLittleState = EState.Origin;
				CurrentPercent = TargetPercent;
			}
			UpdateLittleReduce?.Invoke(CurrentPercent, TargetPercent, IsNewLittleHit);
		}
		else if (CurrentLittleState == EState.Hit)
		{
			BufferCountDown += delta;
			if (BufferCountDown > (float)ConfigHitDelayTimes)
			{
				CurrentLittleState = EState.Animation;
			}
			UpdateLittleReduce?.Invoke(CurrentPercent, TargetPercent, IsNewLittleHit);
		}
		IsNewLittleHit = false;
		if (CurrentLargeState == EState.Animation)
		{
			CurrentLargeTime -= delta;
			if (CurrentLargeTime <= 0f)
			{
				CurrentLargeState = EState.Origin;
				CurrentLargePercent = TargetLargePercent;
				UpdateLargeReduce?.Invoke(CurrentLargePercent, TargetLargePercent);
			}
		}
		else if (CurrentLargeState == EState.Hit)
		{
			CurrentLargeState = EState.Animation;
			CurrentLargeTime = 1000f;
			UpdateLargeReduce?.Invoke(CurrentLargePercent, TargetLargePercent);
		}
	}

	public void GetHit(float curPercent, float oldPercent)
	{
		if (oldPercent < curPercent)
		{
			return;
		}
		if (oldPercent > 0f && curPercent <= 0f)
		{
			CurrentEmptyState = EState.Animation;
		}
		if (oldPercent - curPercent >= HitLargePercent)
		{
			CurrentLargeState = EState.Hit;
			if (CurrentLittleState == EState.Hit || CurrentLittleState == EState.Animation)
			{
				CurrentLittleState = EState.Animation;
				CurrentTime = 0f;
				CurrentPercent = curPercent;
				TargetPercent = curPercent;
			}
			CurrentLargePercent = oldPercent;
			TargetLargePercent = curPercent;
			return;
		}
		if (CurrentLittleState == EState.Origin)
		{
			CurrentLittleState = EState.Hit;
			HitTimes = 1;
			BufferCountDown = 0f;
			CurrentPercent = oldPercent;
			TargetPercent = curPercent;
			CurrentTime = HitBufferDisappearTime;
		}
		else if (CurrentLittleState == EState.Hit)
		{
			HitTimes++;
			if (HitTimes > HitRefreshTimes)
			{
				CurrentLittleState = EState.Animation;
			}
			BufferCountDown = 0f;
			TargetPercent = curPercent;
		}
		else if (CurrentLittleState == EState.Animation)
		{
			TargetPercent = curPercent;
		}
		IsNewLittleHit = true;
	}

	public void Reset()
	{
		CurrentLittleState = EState.Origin;
		CurrentLargeState = EState.Origin;
		CurrentEmptyState = EState.Origin;
	}
}
