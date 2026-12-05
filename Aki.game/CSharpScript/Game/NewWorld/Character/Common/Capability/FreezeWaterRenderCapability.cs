using System;
using AkiClient.Game.Aki.Character.Vehicle.Motor.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Capability;

public class FreezeWaterRenderCapability : WaterDetectedCapability
{
	private const float ICE_MESH_SCALE = 40.96f;

	private AActor? ActorInternal;

	private bool DetectingWater;

	private readonly AActor Invoker;

	public UKuroTrailCollisionAsset? KuroTrailCollisionAsset;

	public AActor? Actor => ActorInternal;

	public FreezeWaterRenderCapability(AActor Invoker, UKuroTrailCollisionAsset KuroTrailCollisionAsset)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		this.Invoker = Invoker;
		this.KuroTrailCollisionAsset = KuroTrailCollisionAsset;
		AActor invoker = this.Invoker;
		if (invoker != null && ((UnrealObject)invoker).IsValid())
		{
			ActorInternal = ActorSystem.Instance.Spawn(AActor.StaticClass(), this.Invoker.D_GetTransform(), this.Invoker);
			AActor? actorInternal = ActorInternal;
			if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
			{
				ActorSystem.Instance.Put("MotorcycleFreezeWaterComponent.CreateFreezeWaterDependency fail", ActorInternal, (TClearFunction)null);
			}
			else
			{
				ActorInternal.D_AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransformDouble, false, default(FName));
			}
		}
	}

	public override void Activate()
	{
		AddWaterInteractionComponent();
	}

	public override void Deactivate()
	{
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			ActorSystem.Instance.Put("MotorcycleFreezeWaterComponent.OnEnd", ActorInternal, (TClearFunction)null);
		}
		ActorInternal = null;
	}

	public override void OnWaterDetectedStart()
	{
		DetectingWater = true;
	}

	public override void OnWaterDetectedEnd()
	{
		DetectingWater = false;
	}

	public override void OnWaterDetectedTick(float deltaTime, Vector impactPoint, Vector impactNormal)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!DetectingWater)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)73, "FreezeWaterRenderCapability 检查BroadcastWaterDetectedTick逻辑, 未调用Start就开始Tick", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FHitResult val = new FHitResult();
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null)
		{
			actorInternal.D_K2_SetActorLocation(impactPoint.ToUeVector(false), false, ref val, false);
		}
	}

	private BP_KuroMotorcycleFreezeWaterComponent_C? AddWaterInteractionComponent()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return null;
		}
		AActor invoker = Invoker;
		if (invoker == null || !((UnrealObject)invoker).IsValid())
		{
			return null;
		}
		if (!(ActorInternal.D_AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(BP_KuroMotorcycleFreezeWaterComponent_C.StaticClass()), false, ref MathUtils.Instance.DefaultTransformDouble, true, default(FName)) is BP_KuroMotorcycleFreezeWaterComponent_C bP_KuroMotorcycleFreezeWaterComponent_C) || !((UnrealObject)bP_KuroMotorcycleFreezeWaterComponent_C).IsValid())
		{
			Log.Instance.Error((ELogModule)308, (ELogAuthor)73, "MotorcycleFreezeWaterComponent.AddWaterInteractionComponent: materialComp is invalid", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		((UKuroWaterInteractionComponent)bP_KuroMotorcycleFreezeWaterComponent_C).Invoker = Invoker;
		ActorInternal.FinishAddComponent((UActorComponent)(object)bP_KuroMotorcycleFreezeWaterComponent_C, false, ref MathUtils.Instance.DefaultTransform);
		((USceneComponent)bP_KuroMotorcycleFreezeWaterComponent_C).SetRelativeScale3D(new FVector(40.96f));
		return bP_KuroMotorcycleFreezeWaterComponent_C;
	}

	public static UKuroEnviInteractionComponent? CheckKuroWaterDetectedInterface(AActor? actor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass()));
		UKuroEnviInteractionComponent val = (UKuroEnviInteractionComponent)(object)((componentByClass is UKuroEnviInteractionComponent) ? componentByClass : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		if (val == null)
		{
			return null;
		}
		return val;
	}
}
