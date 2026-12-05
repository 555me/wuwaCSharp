using System;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalCoreDrawAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate) : PlayerElementalCoreFollowAbilityBase(Type, TickPhase, TickOrder, NeedTickActivate)
{
	private float Timer;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Quat StartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TargetLocation = Vector.Create();

	private readonly Rotator TargetRotation = Rotator.Create();

	private readonly Vector TempStartLocation = Vector.Create();

	private readonly Quat TargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>().ElementalCoreState == EPlayerElementalCoreState.Drawing;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>().ElementalCoreState != EPlayerElementalCoreState.Drawing;
	}

	public override void OnActivated(Entity entity)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		AActor elementalCoreActor = component.GetElementalCoreActor();
		if (elementalCoreActor != null && ((UnrealObject)elementalCoreActor).IsValid())
		{
			Timer = 0f;
			Vector startLocation = StartLocation;
			FVectorDouble val = elementalCoreActor.D_K2_GetActorLocation();
			startLocation.FromUeVector(ref val);
			StartQuat.FromUeQuat(elementalCoreActor.K2_GetActorQuaternion());
			string coreWhooshAudio = component.GetCoreWhooshAudio();
			if (coreWhooshAudio != null)
			{
				AudioSystem.Instance.PostEvent(coreWhooshAudio, elementalCoreActor, (Nullable)null);
			}
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		Timer = 0f;
		StartLocation.Reset();
		StartQuat.Reset();
		TargetLocation.Reset();
		TargetRotation.Reset();
		TempStartLocation.Reset();
		TargetQuat.Reset();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		ElementalCoreConfig coreConfig = component.Config.CoreConfig;
		if (coreConfig == null)
		{
			return;
		}
		AActor elementalCoreActor = component.GetElementalCoreActor();
		if (elementalCoreActor == null || !((UnrealObject)elementalCoreActor).IsValid() || !GetTargetLocationAndRotation(coreConfig, TargetLocation, TargetRotation))
		{
			return;
		}
		Timer += deltaMilliseconds / 1000f;
		if (Timer >= coreConfig.DrawTime)
		{
			elementalCoreActor.D_K2_SetActorLocationAndRotation(TargetLocation.ToUeVector(false), TargetRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
			component.OnDrawAnimationFinished();
			return;
		}
		float num = 1f;
		if (Timer < coreConfig.DrawAlignTime)
		{
			num = MathUtils.Instance.Clamp(Timer / coreConfig.DrawAlignTime, 0f, 1f);
			num = UKismetMathLibrary.Ease(0f, 1f, num, (EEasingFunc)5, 2f, 2);
		}
		TempStartLocation.Set(StartLocation.X, StartLocation.Y, StartLocation.Z + (double)(coreConfig.DrawTractionHeight * num));
		float num2 = MathUtils.Instance.Clamp((Timer - coreConfig.DrawDelay) / (coreConfig.DrawTime - coreConfig.DrawDelay), 0f, 1f);
		num2 = UKismetMathLibrary.Ease(0f, 1f, num2, (EEasingFunc)7, 2f, 2);
		if (num2 < 1f)
		{
			Vector.Lerp(TempStartLocation, TargetLocation, (double)num2, TargetLocation);
			TargetRotation.Quaternion(TargetQuat);
			Quat.Slerp(StartQuat, TargetQuat, num2, TargetQuat);
			TargetQuat.Rotator(TargetRotation);
		}
		elementalCoreActor.D_K2_SetActorLocationAndRotation(TargetLocation.ToUeVector(false), TargetRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
	}
}
