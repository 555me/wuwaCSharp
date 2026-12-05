using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class CharacterTimeScaleComponent : PawnTimeScaleComponent
{
	private const float AUDIO_SCALE_ENABLE_THRESHOLD = 0.8f;

	private const float AUDIO_SCALE_PAUSE_THRESHOLD = 0.0625f;

	public float LastAkTimeScale = 1f;

	public float LastAkCompTimeScale = 1f;

	private float MoveSyncTimeScale = 1f;

	public HashSet<EntityHandle> TimeStopEntitySet = new HashSet<EntityHandle>();

	private bool IsInSpecialMap;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		IsInSpecialMap = EffectAudioController.Instance.CheckInSpecialInstanceDungeon();
		return true;
	}

	protected override bool IsTimescaleValid(TimeScale timescale, float currentTime)
	{
		GameModeModel instance = GameModeModel.Instance;
		if (instance != null && instance.IsMulti)
		{
			ETimeScaleSourceType sourceType = timescale.SourceType;
			if ((uint)(sourceType - 3) > 4u)
			{
				return false;
			}
		}
		return base.IsTimescaleValid(timescale, currentTime);
	}

	protected override void OnTick(float delta)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		ETimeScaleSourceType p = ETimeScaleSourceType.DefaultTimeScale;
		float num2 = 1f;
		while (!TimeScaleList.Empty)
		{
			TimeScale top = TimeScaleList.Top;
			if (top == null)
			{
				break;
			}
			if (IsTimescaleValid(top, delta))
			{
				num = top.CalculateTimeScale();
				p = top.SourceType;
				num2 = ((top.EndTime - top.StartTime >= 0.800000011920929) ? num : LastAkCompTimeScale);
				break;
			}
			TimeScaleMap.Remove(top.Id);
			TimeScaleList.Pop();
		}
		BaseDeathComponent component = ((EntityComponent)this).Entity.GetComponent<BaseDeathComponent>();
		if (ActorComp != null && !ActorComp.IsMoveAutonomousProxy && (component == null || !component.IsDead()))
		{
			num = MoveSyncTimeScale;
			num2 = MoveSyncTimeScale;
		}
		FreezeTimeScaleInternal = num;
		float topForeverTimeScale = GetTopForeverTimeScale();
		num *= topForeverTimeScale;
		float num3 = num2 * ((EntityComponent)this).Entity.TimeDilation * CharacterModel.Instance.SelfCenteredTimeDilation * topForeverTimeScale;
		if (num3 != LastAkTimeScale)
		{
			AActor val = ActorComp?.Owner;
			if (val != null)
			{
				if (!IsInSpecialMap)
				{
					AudioSystem.Instance.SetRtpcValue("entity_time_scale_combat", num3, (Nullable)new SetRtpcValueArgs
					{
						Actor = val
					});
				}
				if (num3 < 0.0625f && LastAkTimeScale >= 0.0625f)
				{
					AudioSystem.Instance.PostEvent("time_scale_pause", val, (Nullable)null);
				}
				else if (num3 >= 0.0625f && LastAkTimeScale < 0.0625f)
				{
					AudioSystem.Instance.PostEvent("time_scale_resume", val, (Nullable)null);
				}
			}
		}
		LastAkTimeScale = num3;
		LastAkCompTimeScale = num2;
		if (num != TimeScaleInternal)
		{
			TimeScaleInternal = num;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharBeHitTimeScale, num, p);
			((EntityComponent)this).Entity.SetTimeDilation(((EntityComponent)this).TimeDilation);
		}
	}

	public void SetMoveSyncTimeScale(float scale)
	{
		MoveSyncTimeScale = scale;
	}

	public override int SetTimeScale(int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, bool needAddSceneItemTag = false, bool immuneSelfCenter = false)
	{
		return (((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>()?.BuffEffectManager?.FilterFirstById<SyncTimeScaleEffect>(EExtraEffectId.SyncTimeScaleEffect))?.SetTimeScale(priority, timeDilation, curve, duration, sourceType, needAddSceneItemTag, immuneSelfCenter) ?? base.SetTimeScale(priority, timeDilation, curve, duration, sourceType, needAddSceneItemTag, immuneSelfCenter);
	}

	public override void RemoveTimeScale(int id)
	{
		SyncTimeScaleEffect syncTimeScaleEffect = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>()?.BuffEffectManager?.FilterFirstById<SyncTimeScaleEffect>(EExtraEffectId.SyncTimeScaleEffect);
		if (syncTimeScaleEffect != null)
		{
			syncTimeScaleEffect.RemoveTimeScale(id);
		}
		else
		{
			base.RemoveTimeScale(id);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterTimeScaleComponent characterTimeScaleComponent = (CharacterTimeScaleComponent)(object)componentTemplate;
		LastAkTimeScale = characterTimeScaleComponent.LastAkTimeScale;
		LastAkCompTimeScale = characterTimeScaleComponent.LastAkCompTimeScale;
		MoveSyncTimeScale = characterTimeScaleComponent.MoveSyncTimeScale;
		if (characterTimeScaleComponent.TimeStopEntitySet == null)
		{
			TimeStopEntitySet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EntityHandle>(TimeStopEntitySet), "TimeStopEntitySet"))
		{
			return false;
		}
		IsInSpecialMap = characterTimeScaleComponent.IsInSpecialMap;
		return true;
	}
}
