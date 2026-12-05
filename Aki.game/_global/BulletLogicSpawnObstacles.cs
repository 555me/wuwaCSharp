using AkiClient.Game.Aki.TypeScript.Game.NewWorld.Bullet.LogicDataClass;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using UnrealEngine;

public class BulletLogicSpawnObstacles : BulletLogicController<LogicDataSpawnObstacles, object>
{
	private AActor? Actor;

	public BulletLogicSpawnObstacles(LogicDataSpawnObstacles data, Entity entity)
		: base(data, entity)
	{
	}

	public override void OnInit()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		LogicDataSpawnObstacles logicController = LogicController;
		FTransformDouble defaultTransformDouble = MathUtils.Instance.DefaultTransformDouble;
		Actor = ActorSystem.Instance.Get(AActor.StaticClass(), defaultTransformDouble, (AActor)null, true);
		EBulletLogicObstacles model = logicController.Model;
		UPrimitiveComponent val = null;
		BulletInfo bulletInfo = Bullet.GetBulletInfo();
		switch (model)
		{
		case EBulletLogicObstacles.圆柱:
		{
			UActorComponent val3 = Actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, true, default(FName));
			UActorComponent obj = ((val3 is UStaticMeshComponent) ? val3 : null);
			((UStaticMeshComponent)obj).SetStaticMesh(logicController.Mesh);
			val = (UPrimitiveComponent)(object)obj;
			break;
		}
		case EBulletLogicObstacles.长方体:
		{
			UActorComponent val2 = Actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, true, default(FName));
			val = (UPrimitiveComponent)(object)((val2 is UBoxComponent) ? val2 : null);
			break;
		}
		}
		if (val != null)
		{
			val.SetCollisionProfileName(logicController.ProfileName, false);
			val.bCanCharacterStandOn = logicController.CanStandOn;
			Actor.Tags.Add(CharacterNameDefines.Instance.NO_SLIDE);
			val.SetGenerateOverlapEvents(false);
			((UActorComponent)val).CreationMethod = (EComponentCreationMethod)3;
			((USceneComponent)val).SetVisibility(logicController.ShowModel, false);
			Actor.FinishAddComponent((UActorComponent)(object)val, false, ref MathUtils.Instance.DefaultTransform);
			if (logicController.NeedAttach)
			{
				EAttachmentRule val4 = (EAttachmentRule)2;
				Actor.K2_AttachToActor(bulletInfo.Actor, FNameUtil.NONE, val4, val4, (EAttachmentRule)1, false, true);
			}
			else
			{
				FHitResult val5 = null;
				AActor? actor = Actor;
				FTransformDouble val6 = bulletInfo.Actor.D_GetTransform();
				actor.D_K2_SetActorTransform(ref val6, false, ref val5, true);
			}
			switch (model)
			{
			case EBulletLogicObstacles.圆柱:
			{
				Vector val7 = BulletPool.CreateVector();
				FVector size = logicController.Size;
				val7.FromUeVector(ref size);
				val7.MultiplyEqual(0.019999999552965164);
				((USceneComponent)val).D_SetRelativeScale3D(val7.ToUeVector(false));
				BulletPool.RecycleVector(val7);
				break;
			}
			case EBulletLogicObstacles.长方体:
				((UBoxComponent)((val is UBoxComponent) ? val : null)).D_SetBoxExtent(UKismetMathLibrary.Conv_VectorToVectorDouble(logicController.Size), true);
				break;
			}
		}
		if (logicController.IsAirWall)
		{
			Actor.Tags.Add(RefCompAirWallController.AIR_WALL);
		}
	}

	public override void OnBulletDestroy()
	{
		if (LogicController.NeedAttach)
		{
			Actor.K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		ActorSystem.Instance.Put("BulletLogicSpawnObstacles.OnBulletDestroy", Actor, (TClearFunction)null);
	}
}
