using System;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalCoreHoldAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate) : PlayerElementalCoreFollowAbilityBase(Type, TickPhase, TickOrder, NeedTickActivate)
{
	private readonly Vector TargetLocation = Vector.Create();

	private readonly Rotator TargetRotation = Rotator.Create();

	private readonly Vector CurrentLocation = Vector.Create();

	private readonly Rotator CurrentRotation = Rotator.Create();

	private int HoldAudioHandle;

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>().ElementalCoreState == EPlayerElementalCoreState.Holding;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>().ElementalCoreState != EPlayerElementalCoreState.Holding;
	}

	public override void OnActivated(Entity entity)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		AActor elementalCoreActor = component.GetElementalCoreActor();
		if (elementalCoreActor != null && ((UnrealObject)elementalCoreActor).IsValid())
		{
			Vector currentLocation = CurrentLocation;
			FVectorDouble val = elementalCoreActor.D_K2_GetActorLocation();
			currentLocation.FromUeVector(ref val);
			Rotator currentRotation = CurrentRotation;
			FRotator val2 = elementalCoreActor.K2_GetActorRotation();
			currentRotation.FromUeRotator(ref val2);
			string coreLoopAudio = component.GetCoreLoopAudio();
			if (coreLoopAudio != null)
			{
				HoldAudioHandle = AudioSystem.Instance.PostEvent(coreLoopAudio, elementalCoreActor, (Nullable)null);
			}
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		TargetLocation.Reset();
		TargetRotation.Reset();
		CurrentLocation.Reset();
		CurrentRotation.Reset();
		if (HoldAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(HoldAudioHandle, (EAudioActionType)0, (Nullable)null);
			HoldAudioHandle = 0;
		}
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		ElementalCoreConfig coreConfig = component.Config.CoreConfig;
		if (coreConfig == null)
		{
			return;
		}
		AActor elementalCoreActor = component.GetElementalCoreActor();
		if (elementalCoreActor != null && ((UnrealObject)elementalCoreActor).IsValid() && GetTargetLocationAndRotation(coreConfig, TargetLocation, TargetRotation))
		{
			if (Vector.DistSquared(CurrentLocation, TargetLocation) > (double)(coreConfig.InterpDistanceThreshold * coreConfig.InterpDistanceThreshold))
			{
				CurrentLocation.Set(TargetLocation.X, TargetLocation.Y, TargetLocation.Z);
				CurrentRotation.Set(TargetRotation.Pitch, TargetRotation.Yaw, TargetRotation.Roll);
			}
			else
			{
				double num = (double)deltaMilliseconds * 0.001;
				double num2 = 1.0 - Math.Exp((double)(0f - coreConfig.LocationInterpSpeed) * num);
				double num3 = 1.0 - Math.Exp((double)(0f - coreConfig.RotationInterpSpeed) * num);
				Vector.Lerp(CurrentLocation, TargetLocation, num2, CurrentLocation);
				Rotator.Lerp(CurrentRotation, TargetRotation, (float)num3, CurrentRotation);
			}
			elementalCoreActor.D_K2_SetActorLocationAndRotation(CurrentLocation.ToUeVector(false), CurrentRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		}
	}
}
