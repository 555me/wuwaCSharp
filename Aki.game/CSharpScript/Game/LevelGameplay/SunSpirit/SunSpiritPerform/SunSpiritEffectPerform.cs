using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;

public class SunSpiritEffectPerform : SunSpiritBasePerform, ISunSpiritScenePerform
{
	private AActor? EffectOwner;

	private int FlyingEffectHandle;

	private string? EffectPath;

	private readonly Transform InitTransform = Transform.Create();

	private readonly Transform TempTransform = Transform.Create();

	public SunSpiritEffectPerform(SunSpiritData sunSpiritData, Transform initTransform)
		: base(sunSpiritData)
	{
		InitTransform.Set((IVector)(object)initTransform.GetLocation(), (IQuat)(object)initTransform.GetRotation(), (IVector)(object)initTransform.GetScale3D());
	}

	protected override bool OnInit()
	{
		EffectPath = SunSpiritModel.Instance?.GetSunSpiritConfig().FlyingEffectDaPath;
		if (GenerateSunSpiritEffectOwner(InitTransform))
		{
			return GenerateSunSpiritEffect();
		}
		return false;
	}

	protected override void OnDestroy()
	{
		DestroySunSpiritEffect("SunSpiritEffectPerform.OnDestroy");
		DestroySunSpiritEffectOwner("SunSpiritEffectPerform.OnDestroy");
	}

	public bool GetTransform(Transform outTransform)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AActor? effectOwner = EffectOwner;
		if (effectOwner == null || !((UnrealObject)effectOwner).IsValid())
		{
			return false;
		}
		FTransformDouble val = EffectOwner.D_GetTransform();
		outTransform.FromUeTransform(ref val);
		return true;
	}

	public bool GetTransformData(Vector? outLocation = null, object? outRotation = null, Vector? outScale = null)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		AActor? effectOwner = EffectOwner;
		if (effectOwner == null || !((UnrealObject)effectOwner).IsValid())
		{
			return false;
		}
		if (outLocation != null)
		{
			FVectorDouble val = EffectOwner.D_K2_GetActorLocation();
			outLocation.FromUeVector(ref val);
		}
		Quat val2 = (Quat)((outRotation is Quat) ? outRotation : null);
		if (val2 != null)
		{
			val2.FromUeQuat(EffectOwner.K2_GetActorQuaternion());
		}
		else
		{
			Rotator val3 = (Rotator)((outRotation is Rotator) ? outRotation : null);
			if (val3 != null)
			{
				FRotator val4 = EffectOwner.K2_GetActorRotation();
				val3.FromUeRotator(ref val4);
			}
		}
		if (outScale != null)
		{
			FVectorDouble val = EffectOwner.D_GetActorScale3D();
			outScale.FromUeVector(ref val);
		}
		return true;
	}

	public bool SetTransform(Transform inTransform)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AActor? effectOwner = EffectOwner;
		if (effectOwner == null || !((UnrealObject)effectOwner).IsValid())
		{
			return false;
		}
		AActor? effectOwner2 = EffectOwner;
		FTransformDouble val = inTransform.ToUeTransform();
		ActorExtensions.D_K2_SetActorTransform(effectOwner2, ref val, false, (FHitResult)null, true);
		return true;
	}

	public bool SetTransformData(Vector? inLocation = null, object? inRotation = null, Vector? inScale = null)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		AActor? effectOwner = EffectOwner;
		if (effectOwner == null || !((UnrealObject)effectOwner).IsValid())
		{
			return false;
		}
		if (inLocation != null && inRotation != null && inScale != null)
		{
			Transform tempTransform = TempTransform;
			Quat val = (Quat)((inRotation is Quat) ? inRotation : null);
			tempTransform.Set((IVector)(object)inLocation, (IQuat)(object)((val != null) ? val : ((Rotator)inRotation).Quaternion(MathUtils.Instance.CommonTempQuat)), (IVector)(object)inScale);
			AActor? effectOwner2 = EffectOwner;
			FTransformDouble val2 = TempTransform.ToUeTransform();
			ActorExtensions.D_K2_SetActorTransform(effectOwner2, ref val2, false, (FHitResult)null, true);
		}
		else if (inLocation != null && inRotation != null)
		{
			AActor? effectOwner3 = EffectOwner;
			FVectorDouble val3 = inLocation.ToUeVector(false);
			Quat val4 = (Quat)((inRotation is Quat) ? inRotation : null);
			effectOwner3.D_K2_SetActorLocationAndRotation(val3, (val4 != null) ? val4.Rotator(MathUtils.Instance.CommonTempRotator).ToUeRotator() : ((Rotator)inRotation).ToUeRotator(), false, ref WorldGlobal.SweepHitResult, true);
		}
		else
		{
			if (inLocation != null)
			{
				EffectOwner.D_K2_SetActorLocation(inLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, true);
			}
			Quat val5 = (Quat)((inRotation is Quat) ? inRotation : null);
			if (val5 != null)
			{
				EffectOwner.K2_SetActorRotation(val5.Rotator(MathUtils.Instance.CommonTempRotator).ToUeRotator(), false);
			}
			else
			{
				Rotator val6 = (Rotator)((inRotation is Rotator) ? inRotation : null);
				if (val6 != null)
				{
					EffectOwner.K2_SetActorRotation(val6.ToUeRotator(), false);
				}
			}
			if (inScale != null)
			{
				EffectOwner.D_SetActorScale3D(inScale.ToUeVector(false));
			}
		}
		return true;
	}

	private bool GenerateSunSpiritEffectOwner(Transform? transform = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		AActor? effectOwner = EffectOwner;
		if (effectOwner != null && ((UnrealObject)effectOwner).IsValid())
		{
			return true;
		}
		AActor val = ActorSystem.Instance.Get(AActor.StaticClass(), (transform != null) ? transform.ToUeTransform() : FTransformDouble.Identity, (AActor)null, true);
		if (val == null)
		{
			return false;
		}
		if (val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass())) == null)
		{
			val.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		}
		if (transform != null)
		{
			FTransformDouble val2 = transform.ToUeTransform();
			ActorExtensions.D_K2_SetActorTransform(val, ref val2, false, (FHitResult)null, true);
		}
		EffectOwner = val;
		return true;
	}

	private void DestroySunSpiritEffectOwner(string reason)
	{
		AActor? effectOwner = EffectOwner;
		if (effectOwner != null && ((UnrealObject)effectOwner).IsValid())
		{
			ActorSystem.Instance.Put(reason, EffectOwner, (TClearFunction)null);
		}
		EffectOwner = null;
	}

	private bool GenerateSunSpiritEffect()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		AActor? effectOwner = EffectOwner;
		if (effectOwner == null || !((UnrealObject)effectOwner).IsValid())
		{
			return false;
		}
		if (EffectPath == null || EffectPath.Length <= 0)
		{
			return false;
		}
		if (FlyingEffectHandle == 0 || !EffectSystem.Instance.IsValid(FlyingEffectHandle))
		{
			FlyingEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), EffectPath, "SunSpiritEffectPerform", new EffectContext(null, (UObject?)(object)EffectOwner));
		}
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(FlyingEffectHandle);
		if (!effectActor.HasValue)
		{
			return false;
		}
		effectActor.K2_AttachToActor(EffectOwner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
		return true;
	}

	private void DestroySunSpiritEffect(string reason)
	{
		if (FlyingEffectHandle != 0 && EffectSystem.Instance.IsValid(FlyingEffectHandle))
		{
			AActor? sureEffectActor = EffectSystem.Instance.GetSureEffectActor(FlyingEffectHandle);
			if (sureEffectActor != null)
			{
				sureEffectActor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
			EffectSystem.Instance.StopEffectById(FlyingEffectHandle, reason, immediately: false);
		}
		FlyingEffectHandle = 0;
	}
}
