using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Pawn.Controllers;

public class PawnChairController(CreatureDataComponent creatureDataComp) : SubEntityInteractLogicController(creatureDataComp)
{
	private readonly int SitPointOffset = 40;

	private SceneItemActorComponent? RealSceneItemActorComp;

	public override bool Possess(Entity masterEntity, bool force = false)
	{
		MasterEntity = masterEntity;
		return true;
	}

	public override bool UnPossess(Entity masterEntity)
	{
		MasterEntity = null;
		return true;
	}

	public Vector GetSitLocation()
	{
		Vector tmpVector = SubEntityInteractLogicController.TmpVector;
		tmpVector.Reset();
		Vector tmpVector2 = SubEntityInteractLogicController.TmpVector2;
		BaseActorComponent component = Entity.GetComponent<BaseActorComponent>();
		tmpVector2.DeepCopy(component.ActorLocationProxy);
		BaseCharacterComponent component2 = MasterEntity.GetComponent<BaseCharacterComponent>();
		float scaledHalfHeight = component2.ScaledHalfHeight;
		Vector actorLocationProxy = component2.ActorLocationProxy;
		((RealSceneItemActorComp != null) ? RealSceneItemActorComp.ActorRightProxy : component.ActorRightProxy).Multiply((double)SitPointOffset, tmpVector);
		tmpVector2.Z = ((RealSceneItemActorComp != null) ? (RealSceneItemActorComp.ActorLocationProxy.Z + (double)scaledHalfHeight) : actorLocationProxy.Z);
		tmpVector.AdditionEqual(tmpVector2);
		return tmpVector;
	}

	public Vector GetForwardDirection()
	{
		return Entity.GetComponent<BaseActorComponent>().ActorRightProxy;
	}

	private void IgnoreChairActorsCollision(bool bCollision)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		if (RealSceneItemActorComp == null || MasterEntity == null || !RealSceneItemActorComp.GetIsSceneInteractionLoadCompleted())
		{
			return;
		}
		ECollisionResponse val = (ECollisionResponse)((!bCollision) ? 2 : 0);
		BaseCharacterComponent component = MasterEntity.GetComponent<BaseCharacterComponent>();
		TArray<AActor> val2 = new TArray<AActor>();
		RealSceneItemActorComp.Owner.GetAttachedActors(ref val2, true);
		int num = val2.Num();
		if (num == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("itemPbDataId", CreatureDataComp.GetPbDataId());
			buffer[1] = ("OwnerPbDataId", RealSceneItemActorComp.CreatureData.GetPbDataId());
			instance.Warn((ELogModule)95, (ELogAuthor)51, "[PawnChairController.IgnoreChairActorsCollision] 场景交互物体未加载完全", (ReadOnlySpan<(string, object)>)buffer);
		}
		for (int i = 0; i < num; i++)
		{
			AActor val3 = val2.Get(i);
			TArray<AActor> val4 = new TArray<AActor>();
			val3.GetAttachedActors(ref val4, true);
			int num2 = val4.Num();
			for (int j = 0; j < num2; j++)
			{
				AActor val5 = val4.Get(j);
				if (!((UnrealObject)val5).IsValid())
				{
					continue;
				}
				((AActor)component.Actor).IgnoreActorWhenMoving(val4.Get(j), bCollision, true);
				AStaticMeshActor val6 = (AStaticMeshActor)(object)((val5 is AStaticMeshActor) ? val5 : null);
				if (val6 != null && ((UnrealObject)val6).IsValid())
				{
					UActorComponent componentByClass = ((AActor)val6).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
					UActorComponent obj = ((componentByClass is UStaticMeshComponent) ? componentByClass : null);
					if (obj != null)
					{
						((UPrimitiveComponent)obj).SetCollisionResponseToChannel((ECollisionChannel)2, val);
					}
				}
			}
		}
	}

	public void ResetCollision()
	{
		if (Entity.GetComponent<SceneItemActorComponent>() != null)
		{
			IgnoreChairActorsCollision(bCollision: false);
		}
	}

	public void IgnoreCollision()
	{
		if (Entity.GetComponent<SceneItemActorComponent>() != null)
		{
			IgnoreChairActorsCollision(bCollision: true);
		}
	}

	public bool IsSceneInteractionLoadCompleted()
	{
		SceneItemActorComponent component = Entity.GetComponent<SceneItemActorComponent>();
		if (component == null || !component.GetIsSceneInteractionLoadCompleted())
		{
			return false;
		}
		int pbDataId = CreatureDataComp.GetPbDataId();
		int? ownerEntity = CreatureModel.Instance.GetOwnerEntity(pbDataId);
		if (!ownerEntity.HasValue)
		{
			RealSceneItemActorComp = component;
			return true;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(ownerEntity.Value);
		if (entityByPbDataId == null || !entityByPbDataId.Valid)
		{
			return false;
		}
		RealSceneItemActorComp = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>();
		if (RealSceneItemActorComp == null)
		{
			return false;
		}
		if (!RealSceneItemActorComp.GetIsSceneInteractionLoadCompleted())
		{
			return false;
		}
		return true;
	}
}
