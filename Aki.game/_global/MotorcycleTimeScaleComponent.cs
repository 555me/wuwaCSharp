using System;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class MotorcycleTimeScaleComponent : PawnTimeScaleComponent
{
	private float LastAkTimeScale = 1f;

	private float LastAkCompTimeScale = 1f;

	protected VehiclePerformComponent? VehiclePerformComp;

	private bool IsInSpecialMap;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		IsInSpecialMap = EffectAudioController.Instance.CheckInSpecialInstanceDungeon();
		VehiclePerformComp = ((EntityComponent)this).Entity.GetComponent<VehiclePerformComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		return true;
	}

	protected override bool IsTimescaleValid(TimeScale timescale, float currentTime)
	{
		if (GameModeModel.Instance != null && GameModeModel.Instance.IsMulti)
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
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		VehiclePerformComponent? vehiclePerformComp = VehiclePerformComp;
		object obj;
		if (vehiclePerformComp == null)
		{
			obj = null;
		}
		else
		{
			Entity? driver = vehiclePerformComp.Driver;
			obj = ((driver != null) ? driver.GetComponent<CharacterTimeScaleComponent>() : null);
		}
		CharacterTimeScaleComponent characterTimeScaleComponent = (CharacterTimeScaleComponent)obj;
		if (characterTimeScaleComponent != null)
		{
			FreezeTimeScaleInternal = characterTimeScaleComponent.FreezeTimeScale;
			num = characterTimeScaleComponent.CurrentTimeScale;
			num2 = characterTimeScaleComponent.LastAkCompTimeScale;
		}
		else
		{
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
					_ = top.SourceType;
					num2 = ((top.EndTime - top.StartTime >= 0.800000011920929) ? num : LastAkCompTimeScale);
					break;
				}
				TimeScaleMap.Remove(top.Id);
				TimeScaleList.Pop();
			}
			float topForeverTimeScale = GetTopForeverTimeScale();
			FreezeTimeScaleInternal = num;
			num *= topForeverTimeScale;
			num3 = num2 * ((EntityComponent)this).Entity.TimeDilation * CharacterModel.Instance.SelfCenteredTimeDilation * topForeverTimeScale;
		}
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
			((EntityComponent)this).Entity.SetTimeDilation(((EntityComponent)this).TimeDilation);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleTimeScaleComponent motorcycleTimeScaleComponent = (MotorcycleTimeScaleComponent)(object)componentTemplate;
		LastAkTimeScale = motorcycleTimeScaleComponent.LastAkTimeScale;
		LastAkCompTimeScale = motorcycleTimeScaleComponent.LastAkCompTimeScale;
		if (motorcycleTimeScaleComponent.VehiclePerformComp == null)
		{
			VehiclePerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehiclePerformComp), "VehiclePerformComp"))
		{
			return false;
		}
		IsInSpecialMap = motorcycleTimeScaleComponent.IsInSpecialMap;
		return true;
	}
}
