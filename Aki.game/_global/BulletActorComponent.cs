using System;
using System.Collections.Generic;
using UnrealEngine;

public class BulletActorComponent : BaseActorComponent
{
	private EBulletShape? Shape;

	public bool NeedDetach;

	public bool NeedDetachForBaseMovement;

	public List<AActor> ChildrenAttached = new List<AActor>();

	private bool IsLockScale;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		BulletInfo bulletInfo = (((EntityComponent)this).Entity as BulletEntity)?.GetBulletInfo();
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		Shape = bulletDataMain.Base.Shape;
		IsLockScale = bulletDataMain.Move.IsLockScale;
		AKuroEntityActor val = BulletActorPool.Get(Shape.Value);
		val.EntityId = ((ObjectBase)((EntityComponent)this).Entity).Id;
		bulletInfo.Actor = (AActor?)(object)val;
		ActorInternal = bulletInfo.Actor;
		bulletInfo.ActorComponent = this;
		return base.OnStart();
	}

	protected override void OnActivate()
	{
		ActorInternal.Kuro_SetRole((EKuroNetRole)2);
		LastActorLocation.DeepCopy(ActorLocationProxy);
	}

	protected override bool OnClear()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		if (ActorInternal != null)
		{
			if (IsLockScale)
			{
				ActorInternal.RootComponent.SetAbsolute(false, false, false);
			}
			if (ChildrenAttached.Count > 0)
			{
				foreach (AActor item in ChildrenAttached)
				{
					if (item != null && ((UnrealObject)item).IsValid() && item.GetParentActor() == ActorInternal)
					{
						item.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
					}
				}
			}
			BulletInfo bulletInfo = (((EntityComponent)this).Entity as BulletEntity)?.GetBulletInfo();
			if (bulletInfo != null && bulletInfo.DeferredConcurrentUpdateTransform)
			{
				ActorInternal.K2_SetDeferedConcurrentUpdateTransform(false);
			}
			UPrimitiveComponent val = bulletInfo?.CollisionInfo?.CollisionComponent;
			if (val != null)
			{
				if (!bulletInfo.IsCollisionRelativeLocationZero)
				{
					((USceneComponent)val).D_K2_SetRelativeLocation(Vector.ZeroVectorDouble, false, ref WorldGlobal.SweepHitResult, true);
				}
				if (bulletInfo.IsCollisionRelativeRotationModify)
				{
					((USceneComponent)val).K2_SetRelativeRotation(Rotator.ZeroRotator, false, ref WorldGlobal.SweepHitResult, true);
				}
				if (!((USceneComponent)val).bHiddenInGame)
				{
					((USceneComponent)val).SetHiddenInGame(true, false);
					Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "子弹碰撞盒显隐被修改", new ReadOnlySpan<(string, object)>(("Bullet", (object)bulletInfo.BulletRowName)));
				}
			}
			UKuroRegionShapeComponent val2 = bulletInfo?.CollisionInfo?.RegionComponent;
			if (val2 != null)
			{
				if (!bulletInfo.IsCollisionRelativeLocationZero)
				{
					((USceneComponent)val2).D_K2_SetRelativeLocation(Vector.ZeroVectorDouble, false, ref WorldGlobal.SweepHitResult, true);
				}
				if (bulletInfo.IsCollisionRelativeRotationModify)
				{
					((USceneComponent)val2).K2_SetRelativeRotation(Rotator.ZeroRotator, false, ref WorldGlobal.SweepHitResult, true);
				}
			}
			if (GlobalData.IsPlayInEditor)
			{
				if (!NeedDetach)
				{
					FVectorDouble val3 = ActorInternal.D_GetActorScale3D();
					if (!Vector.OneVectorDouble.Equals(ref val3, 9.999999747378752E-05))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("EntityId", ((ObjectBase)(((EntityComponent)this).Entity?)).Id);
						buffer[1] = ("BulletRowName", bulletInfo?.BulletRowName);
						instance.Error((ELogModule)74, (ELogAuthor)17, "子弹回收时发现子弹缩放值异常", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
				if (!NeedDetach && ActorInternal.GetAttachParentActor() != null)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("EntityId", ((ObjectBase)(((EntityComponent)this).Entity?)).Id);
					buffer2[1] = ("BulletRowName", bulletInfo?.BulletRowName);
					instance2.Error((ELogModule)74, (ELogAuthor)17, "子弹回收时发现子弹仍Attach在别的实体上", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
			AActor? actorInternal = ActorInternal;
			BulletActorPool.Recycle((AKuroEntityActor)(object)((actorInternal is AKuroEntityActor) ? actorInternal : null), Shape.Value, NeedDetach);
		}
		Shape = null;
		ChildrenAttached.Clear();
		NeedDetach = false;
		NeedDetachForBaseMovement = false;
		return base.OnClear();
	}

	public void SetAttachToComponent(USceneComponent? parent, FName socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ActorInternal.K2_AttachToComponent(parent, socketName, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, true);
		NeedDetach = true;
		ResetAllCachedTime();
	}

	public void AddBulletLocalRotator(FRotator newRotator)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ActorInternal.K2_AddActorLocalRotation(newRotator, true, ref WorldGlobal.SweepHitResult, false);
		ResetAllCachedTime();
	}

	public void SetBulletCustomTimeDilation(float timeSize)
	{
		ActorInternal.CustomTimeDilation = timeSize;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		BulletActorComponent bulletActorComponent = (BulletActorComponent)(object)componentTemplate;
		Shape = bulletActorComponent.Shape;
		NeedDetach = bulletActorComponent.NeedDetach;
		NeedDetachForBaseMovement = bulletActorComponent.NeedDetachForBaseMovement;
		if (bulletActorComponent.ChildrenAttached == null)
		{
			ChildrenAttached = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChildrenAttached), "ChildrenAttached"))
		{
			return false;
		}
		IsLockScale = bulletActorComponent.IsLockScale;
		return true;
	}
}
