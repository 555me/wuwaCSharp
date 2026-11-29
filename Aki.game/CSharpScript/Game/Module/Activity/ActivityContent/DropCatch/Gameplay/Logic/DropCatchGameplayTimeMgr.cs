using System;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayTimeMgr : DropCatchGameplayBaseMgr
{
	private float GameplayTime;

	private float TotalTime;

	private float RemainingTime;

	public DropCatchGameplayTimeMgr(IGameplayLogicContext context)
		: base(context)
	{
	}

	public override void Init()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Context.GetProxy().GetGameplayConfig();
		int num;
		if (!gameplayConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			DropCatchGameplay valueOrDefault = gameplayConfig.GetValueOrDefault();
			num = valueOrDefault.GameplayTime;
		}
		TotalTime = num * TimeUtil.Instance.InverseMillisecond;
		GameplayTime = 0f;
		UpdateTime(0f);
	}

	public override void OnTick(float deltaTime)
	{
		UpdateTime(deltaTime);
		CheckGameOver();
	}

	private void CheckGameOver()
	{
		if (RemainingTime <= 0f)
		{
			Context.GetProxy().SettleGameplay(EDropCatchGameplaySettleReason.TimeUp);
			EventSystem.Instance.Emit<EArcadeGameplayType, int>(EEventName.OnArcadeGameplayFinish, (EArcadeGameplayType)0, Context.GetProxy().GetCurGameplayId());
		}
	}

	public void UpdateTime(float deltaTime)
	{
		GameplayTime += deltaTime;
		RemainingTime = Math.Max(0f, TotalTime - GameplayTime);
		Context.GetProxy().GetGameplayView()?.UpdateRemainTime();
	}

	public float GetTime()
	{
		return GameplayTime;
	}

	public float GetRemainingTime()
	{
		return RemainingTime;
	}

	public void AddTime(float time)
	{
		TotalTime += time * (float)TimeUtil.Instance.InverseMillisecond;
		Context.GetProxy().GetGameplayViewModel()?.AddAddTime(time);
	}
}
