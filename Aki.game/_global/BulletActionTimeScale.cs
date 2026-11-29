using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;

public class BulletActionTimeScale : BulletActionBase
{
	private float CurrentTimeScaleValue;

	private PawnTimeScaleComponent? BulletAttackerTimeScaleComponent;

	private float LastSetTimeScale;

	private float LastTopForeverTimeScale;

	public BulletActionTimeScale(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		if (BulletInfo.BulletDataMain.TimeScale.TimeScaleWithAttacker)
		{
			BulletAttackerTimeScaleComponent = BulletInfo.Attacker.GetComponent<PawnTimeScaleComponent>();
			return;
		}
		BulletInfo.TimeScaleList = new PriorityQueue<TimeScale>((Comparison<TimeScale>)PawnTimeScaleComponent.CompareScalePriority);
		BulletInfo.TimeScaleMap = new Dictionary<int, TimeScale>();
		BulletInfo.TimeScaleId = 1;
		double worldTimeSeconds = Time.Instance.WorldTimeSeconds;
		Dictionary<int, BulletPersistentTimeScale> persistentTimeScaleMap = BulletModel.Instance.PersistentTimeScaleMap;
		foreach (BulletPersistentTimeScale value in persistentTimeScaleMap.Values)
		{
			double num = worldTimeSeconds - (double)value.StartTime;
			if (num >= (double)value.Duration)
			{
				persistentTimeScaleMap.Remove(value.TimeScaleId);
				continue;
			}
			if (value.CenterLocation != null)
			{
				Vector lastFramePosition = BulletInfo.CollisionInfo.LastFramePosition;
				if (lastFramePosition == null || Math.Abs(lastFramePosition.X - value.CenterLocation.X) > (double)value.Radius || Math.Abs(lastFramePosition.Y - value.CenterLocation.Y) > (double)value.Radius || Math.Abs(lastFramePosition.Z - value.CenterLocation.Z) > (double)value.Radius)
				{
					continue;
				}
			}
			BulletUtil.SetTimeScale(BulletInfo, value.Priority, value.TimeDilation, value.Curve, value.Duration, value.SourceType, num, value.TimeScaleId);
		}
	}

	protected override void OnTick(float delta)
	{
		float timeDilation = ((Entity)BulletInfo.Entity).TimeDilation;
		if (BulletInfo.BulletDataMain.TimeScale.TimeScaleWithAttacker)
		{
			PawnTimeScaleComponent bulletAttackerTimeScaleComponent = BulletAttackerTimeScaleComponent;
			CurrentTimeScaleValue = (((EntityComponent)bulletAttackerTimeScaleComponent).Active ? bulletAttackerTimeScaleComponent.CurrentTimeScale : 1f);
			if (LastSetTimeScale != CurrentTimeScaleValue)
			{
				LastSetTimeScale = CurrentTimeScaleValue;
				BulletInfo.Actor.CustomTimeDilation = CurrentTimeScaleValue;
				EffectUtil.SetEffectTimeScale(BulletInfo.EffectInfo.Effect, bulletAttackerTimeScaleComponent, timeDilation);
			}
			return;
		}
		double worldTimeSeconds = Time.Instance.WorldTimeSeconds;
		while (!BulletInfo.TimeScaleList.Empty && (BulletInfo.TimeScaleList.Top.EndTime <= worldTimeSeconds || BulletInfo.TimeScaleList.Top.MarkDelete))
		{
			TimeScale timeScale = BulletInfo.TimeScaleList.Pop();
			BulletInfo.TimeScaleMap.Remove(timeScale.Id);
		}
		if (!BulletInfo.TimeScaleList.Empty)
		{
			CurrentTimeScaleValue = BulletInfo.TimeScaleList.Top.CalculateTimeScale();
		}
		else
		{
			CurrentTimeScaleValue = 1f;
		}
		timeDilation *= CurrentTimeScaleValue;
		Entity? attacker = BulletInfo.Attacker;
		float num = ((attacker == null) ? ((float?)null) : attacker.GetComponent<PawnTimeScaleComponent>()?.GetTopForeverTimeScale(ESourceEffectGroup.LogicAndView)) ?? CharacterModel.Instance.InverseSelfCenteredTimeDilation;
		CurrentTimeScaleValue *= num;
		if (LastSetTimeScale != timeDilation || LastTopForeverTimeScale != num)
		{
			LastSetTimeScale = timeDilation;
			LastTopForeverTimeScale = num;
			BulletInfo.Actor.CustomTimeDilation = CurrentTimeScaleValue;
			BulletStaticFunction.SetBulletEffectTimeScale(BulletInfo.EffectInfo, timeDilation, ignoreGlobalTimeScale: true);
			EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, BulletInfo.EffectInfo.Effect, num);
		}
	}

	public override void Clear()
	{
		base.Clear();
		CurrentTimeScaleValue = 0f;
		BulletAttackerTimeScaleComponent = null;
		LastSetTimeScale = 0f;
		LastTopForeverTimeScale = 0f;
	}
}
