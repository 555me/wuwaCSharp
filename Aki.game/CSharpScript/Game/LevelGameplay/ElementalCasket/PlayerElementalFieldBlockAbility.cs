using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalFieldBlockAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate) : LevelEntityAbilityBase(Type, TickPhase, TickOrder, NeedTickActivate)
{
	private const string COUNT_OVERLAP_PROFILE_KEY = "PlayerElementalFieldBlockAbility.CountOverlappingTargets";

	private UPrimitiveComponent? FireFieldBlockDetector;

	private int FireFieldBlockHandledRequestCount;

	private Nullable FireDetectorOriginResponse;

	private readonly HashSet<UPrimitiveComponent> FireFieldBlockTargetOverlapSet = new HashSet<UPrimitiveComponent>();

	private UPrimitiveComponent? CurrentPrimitiveComponent;

	private Nullable OriginResponse;

	private bool CachedPlayerElementalCasketFireFieldOpened;

	public override bool NeedTickInternal => true;

	public override void OnActivated(Entity entity)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		FireFieldBlockTargetOverlapSet.Clear();
		UPrimitiveComponent targetPrimComp = GetTargetPrimComp();
		if (targetPrimComp != null && ((UnrealObject)targetPrimComp).IsValid())
		{
			CurrentPrimitiveComponent = targetPrimComp;
			OriginResponse = TEnumAsByte<ECollisionResponse>.op_Implicit(targetPrimComp.GetCollisionResponseToChannel(ElementalCasketModel.Instance.FireElementalFieldBlockTarget.TargetChannel));
			if (!(CurrentPrimitiveComponent.GetCollisionResponseToChannel(ElementalCasketModel.Instance.FireElementalFieldBlockTarget.TargetChannel) == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)1)))
			{
				CurrentPrimitiveComponent.SetCollisionResponseToChannel(ElementalCasketModel.Instance.FireElementalFieldBlockTarget.TargetChannel, (ECollisionResponse)1);
				EnsureOverlapDetector();
			}
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		DetachDetector();
		if (CachedPlayerElementalCasketFireFieldOpened)
		{
			CachedPlayerElementalCasketFireFieldOpened = false;
			ElementalCasketModel.Instance.ReleaseFireFieldBlock();
		}
		FireFieldBlockHandledRequestCount = 0;
		FireFieldBlockTargetOverlapSet.Clear();
		RestorePrim();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		CheckPlayerElementalCasket();
		EnsureOverlapDetector();
		int fireFieldBlockRequestCount = ElementalCasketModel.Instance.FireFieldBlockRequestCount;
		UPrimitiveComponent targetPrimComp = GetTargetPrimComp();
		if (targetPrimComp != null && ((UnrealObject)targetPrimComp).IsValid() && (fireFieldBlockRequestCount != FireFieldBlockHandledRequestCount || targetPrimComp != CurrentPrimitiveComponent))
		{
			if (targetPrimComp != CurrentPrimitiveComponent)
			{
				RestorePrim();
				CurrentPrimitiveComponent = targetPrimComp;
				OriginResponse = TEnumAsByte<ECollisionResponse>.op_Implicit(targetPrimComp.GetCollisionResponseToChannel(ElementalCasketModel.Instance.FireElementalFieldBlockTarget.TargetChannel));
			}
			FireFieldBlockHandledRequestCount = fireFieldBlockRequestCount;
			ApplyResponse();
		}
	}

	private void CheckPlayerElementalCasket()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		PlayerElementalCasketComponent playerElementalCasketComponent = ElementalCasketController.Instance.GetPlayerElementalCasketComponent();
		if (playerElementalCasketComponent == null)
		{
			return;
		}
		if (playerElementalCasketComponent.FieldElementType == (Nullable)0)
		{
			if (playerElementalCasketComponent.FieldOpened != CachedPlayerElementalCasketFireFieldOpened)
			{
				CachedPlayerElementalCasketFireFieldOpened = playerElementalCasketComponent.FieldOpened;
				if (CachedPlayerElementalCasketFireFieldOpened)
				{
					ElementalCasketModel.Instance.RequestFireFieldBlock();
				}
				else
				{
					ElementalCasketModel.Instance.ReleaseFireFieldBlock();
				}
			}
		}
		else if (CachedPlayerElementalCasketFireFieldOpened)
		{
			CachedPlayerElementalCasketFireFieldOpened = false;
			ElementalCasketModel.Instance.ReleaseFireFieldBlock();
		}
	}

	private void RestorePrim()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent? currentPrimitiveComponent = CurrentPrimitiveComponent;
		if (currentPrimitiveComponent != null && ((UnrealObject)currentPrimitiveComponent).IsValid() && OriginResponse.HasValue)
		{
			CurrentPrimitiveComponent.SetCollisionResponseToChannel(ElementalCasketModel.Instance.FireElementalFieldBlockTarget.TargetChannel, OriginResponse.Value);
		}
		CurrentPrimitiveComponent = null;
		OriginResponse = null;
	}

	private UPrimitiveComponent? GetTargetPrimComp()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !characterActorComponent.IsRoleAndCtrlByMe)
		{
			return null;
		}
		TsBaseCharacter actor = characterActorComponent.Actor;
		UCapsuleComponent val = ((actor != null) ? ((ACharacter)actor).CapsuleComponent : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)73, "PlayerElementalFieldBlockAbility.SetResponse: Capsule is invalid", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return (UPrimitiveComponent?)(object)val;
	}

	private void EnsureOverlapDetector()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent targetPrimComp = GetTargetPrimComp();
		if (targetPrimComp != null && ((UnrealObject)targetPrimComp).IsValid() && FireFieldBlockDetector != targetPrimComp)
		{
			DetachDetector();
			ElementalCasketModel instance = ElementalCasketModel.Instance;
			TEnumAsByte<ECollisionResponse> collisionResponseToChannel = targetPrimComp.GetCollisionResponseToChannel(instance.FireElementalFieldBlockTarget.TargetChannel);
			if (collisionResponseToChannel == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)0))
			{
				FireDetectorOriginResponse = TEnumAsByte<ECollisionResponse>.op_Implicit(collisionResponseToChannel);
				targetPrimComp.SetCollisionResponseToChannel(instance.FireElementalFieldBlockTarget.TargetChannel, (ECollisionResponse)1);
			}
			targetPrimComp.OnComponentBeginOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnDetectorBeginOverlap);
			targetPrimComp.OnComponentEndOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnDetectorEndOverlap);
			FireFieldBlockDetector = targetPrimComp;
			CountOverlappingTargets(targetPrimComp);
		}
	}

	private void DetachDetector()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		ElementalCasketModel instance = ElementalCasketModel.Instance;
		UPrimitiveComponent fireFieldBlockDetector = FireFieldBlockDetector;
		if (fireFieldBlockDetector != null && ((UnrealObject)fireFieldBlockDetector).IsValid())
		{
			fireFieldBlockDetector.OnComponentBeginOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnDetectorBeginOverlap);
			fireFieldBlockDetector.OnComponentEndOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnDetectorEndOverlap);
			if (FireDetectorOriginResponse.HasValue)
			{
				fireFieldBlockDetector.SetCollisionResponseToChannel(instance.FireElementalFieldBlockTarget.TargetChannel, FireDetectorOriginResponse.Value);
			}
		}
		FireFieldBlockDetector = null;
		FireFieldBlockTargetOverlapSet.Clear();
		FireDetectorOriginResponse = null;
	}

	private void CountOverlappingTargets(UPrimitiveComponent prim)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		FireFieldBlockTargetOverlapSet.Clear();
		UCapsuleComponent val = (UCapsuleComponent)(object)((prim is UCapsuleComponent) ? prim : null);
		if (val.GetScaledCapsuleRadius() == 0f)
		{
			return;
		}
		TraceElementModel instance = TraceElementModel.Instance;
		if (instance == null)
		{
			return;
		}
		UTraceCapsuleElement objectTypeElement = instance.GetObjectTypeElement<UTraceCapsuleElement>(KuroObjectTypeQuery.WorldStaticIgnoreBullet, (UObject)(object)GlobalData.World, false, true);
		((UTraceBaseElement)objectTypeElement).ActorsToIgnore.Empty(true);
		objectTypeElement.Radius = val.GetScaledCapsuleRadius();
		objectTypeElement.HalfHeight = val.GetScaledCapsuleHalfHeight();
		FVectorDouble val2 = ((USceneComponent)val).D_K2_GetComponentLocation();
		FRotator val3 = ((USceneComponent)val).K2_GetComponentRotation();
		((UTraceBaseElement)objectTypeElement).SetStartLocation(val2.X, val2.Y, val2.Z);
		((UTraceBaseElement)objectTypeElement).SetEndLocation(val2.X, val2.Y, val2.Z);
		objectTypeElement.SetCapsuleOrientation(val3.Pitch, val3.Yaw, val3.Roll);
		TraceElementCommon.Instance.CapsuleTrace(objectTypeElement, "PlayerElementalFieldBlockAbility.CountOverlappingTargets");
		UKuroHitResult hitResult = ((UTraceBaseElement)objectTypeElement).HitResult;
		if (hitResult == null || !hitResult.bBlockingHit)
		{
			((UTraceBaseElement)objectTypeElement).ClearCacheData(false);
			return;
		}
		int num = hitResult.Components.Num();
		for (int i = 0; i < num; i++)
		{
			UPrimitiveComponent val4 = hitResult.Components.Get(i).Get();
			if (val4 != null && ((UnrealObject)val4).IsValid() && ElementalCasketModel.Instance.FireElementalFieldBlockTarget.IsBlockTarget(val4))
			{
				FireFieldBlockTargetOverlapSet.Add(val4);
			}
		}
		((UTraceBaseElement)objectTypeElement).ClearCacheData(false);
	}

	private void OnDetectorBeginOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex, bool bFromSweep, FHitResult sweepResult)
	{
		if (ElementalCasketModel.Instance.FireElementalFieldBlockTarget.IsBlockTarget(otherComp) && ElementalCasketModel.Instance != null && otherComp != null && ((UnrealObject)otherComp).IsValid())
		{
			FireFieldBlockTargetOverlapSet.Add(otherComp);
			ApplyResponse();
		}
	}

	private void OnDetectorEndOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex)
	{
		if (ElementalCasketModel.Instance.FireElementalFieldBlockTarget.IsBlockTarget(otherComp) && ElementalCasketModel.Instance != null && otherComp != null && ((UnrealObject)otherComp).IsValid())
		{
			FireFieldBlockTargetOverlapSet.Remove(otherComp);
			ApplyResponse();
		}
	}

	private void ApplyResponse()
	{
		ElementalCasketModel instance = ElementalCasketModel.Instance;
		bool block = FireFieldBlockHandledRequestCount > 0 && FireFieldBlockTargetOverlapSet.Count == 0;
		SetResponse(instance, block);
	}

	private void SetResponse(ElementalCasketModel model, bool block)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent targetPrimComp = GetTargetPrimComp();
		if (targetPrimComp != null && ((UnrealObject)targetPrimComp).IsValid())
		{
			targetPrimComp.SetCollisionResponseToChannel(model.FireElementalFieldBlockTarget.TargetChannel, (ECollisionResponse)((!block) ? 1 : 2));
			if (!block)
			{
				RefreshCurrentFloor();
			}
		}
	}

	private void RefreshCurrentFloor()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			characterActorComponent.RefreshCurrentFloor();
		}
	}
}
