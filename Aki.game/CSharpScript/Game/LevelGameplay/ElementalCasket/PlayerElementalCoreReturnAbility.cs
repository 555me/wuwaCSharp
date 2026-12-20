using System;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalCoreReturnAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate) : PlayerElementalCoreFollowAbilityBase(Type, TickPhase, TickOrder, NeedTickActivate)
{
	private float Timer;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Quat StartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TargetLocation = Vector.Create();

	private readonly Rotator TargetRotation = Rotator.Create();

	private readonly Quat TargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TempTargetLocation = Vector.Create();

	private readonly Vector TempLocation = Vector.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator TempRotation = Rotator.Create();

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>().ElementalCoreState == EPlayerElementalCoreState.Returning;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>().ElementalCoreState != EPlayerElementalCoreState.Returning;
	}

	public override void OnActivated(Entity entity)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		AActor elementalCoreActor = component.GetElementalCoreActor();
		if (elementalCoreActor == null || !((UnrealObject)elementalCoreActor).IsValid())
		{
			return;
		}
		Nullable landedFoundationCoreTransform = component.GetLandedFoundationCoreTransform();
		if (!landedFoundationCoreTransform.HasValue)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)49, "归还核心时取不到目标底座核心位姿，进行重置", default(ReadOnlySpan<(string, object)>));
			component.ResetElementalCore();
			return;
		}
		Timer = 0f;
		Vector startLocation = StartLocation;
		FVectorDouble val = elementalCoreActor.D_K2_GetActorLocation();
		startLocation.FromUeVector(ref val);
		StartQuat.FromUeQuat(elementalCoreActor.K2_GetActorQuaternion());
		Vector targetLocation = TargetLocation;
		FTransformDouble value = landedFoundationCoreTransform.Value;
		val = value.GetLocation();
		targetLocation.FromUeVector(ref val);
		Rotator targetRotation = TargetRotation;
		value = landedFoundationCoreTransform.Value;
		FRotator val2 = value.Rotator();
		targetRotation.FromUeRotator(ref val2);
		TargetRotation.Quaternion(TargetQuat);
		string coreWhooshAudio = component.GetCoreWhooshAudio();
		if (coreWhooshAudio != null)
		{
			AudioSystem.Instance.PostEvent(coreWhooshAudio, elementalCoreActor, (Nullable)null);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		Timer = 0f;
		StartLocation.Reset();
		StartQuat.Reset();
		TargetLocation.Reset();
		TargetRotation.Reset();
		TargetQuat.Reset();
		TempTargetLocation.Reset();
		TempLocation.Reset();
		TempQuat.Reset();
		TempRotation.Reset();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		ElementalCoreConfig coreConfig = component.Config.CoreConfig;
		if (coreConfig == null)
		{
			return;
		}
		AActor elementalCoreActor = component.GetElementalCoreActor();
		if (elementalCoreActor == null || !((UnrealObject)elementalCoreActor).IsValid())
		{
			return;
		}
		Timer += deltaMilliseconds / 1000f;
		if (Timer >= coreConfig.ReturnTime)
		{
			elementalCoreActor.D_K2_SetActorLocationAndRotation(TargetLocation.ToUeVector(false), TargetRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
			component.DestroyElementalCore();
			return;
		}
		float num = 1f;
		float num2 = coreConfig.ReturnTime - coreConfig.ReturnAlignTime;
		if (Timer > num2)
		{
			num = MathUtils.Instance.Clamp((coreConfig.ReturnTime - Timer) / coreConfig.ReturnAlignTime, 0f, 1f);
			num = UKismetMathLibrary.Ease(0f, 1f, num, (EEasingFunc)6, 2f, 2);
		}
		TempTargetLocation.Set(TargetLocation.X, TargetLocation.Y, TargetLocation.Z + (double)(coreConfig.ReturnTractionHeight * num));
		float num3 = MathUtils.Instance.Clamp(Timer / (coreConfig.ReturnTime - coreConfig.ReturnDelay), 0f, 1f);
		num3 = UKismetMathLibrary.Ease(0f, 1f, num3, (EEasingFunc)7, 2f, 2);
		Vector.Lerp(StartLocation, TempTargetLocation, (double)num3, TempLocation);
		Quat.Slerp(StartQuat, TargetQuat, num3, TempQuat);
		TempQuat.Rotator(TempRotation);
		elementalCoreActor.D_K2_SetActorLocationAndRotation(TempLocation.ToUeVector(false), TempRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
	}
}
