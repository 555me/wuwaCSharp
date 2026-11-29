using System;
using System.Collections.Generic;
using UnrealEngine;

public static class BulletActorPool
{
	private const int SIZE_POOL = 30;

	private const int PRE_ADD_COUNT = 5;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EBulletShape, List<AKuroEntityActor>> ActorPool = new Dictionary<EBulletShape, List<AKuroEntityActor>>();

	public static AKuroEntityActor Get(EBulletShape shape)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		AKuroEntityActor val = null;
		if (ActorPool.ContainsKey(shape))
		{
			List<AKuroEntityActor> list = ActorPool[shape];
			while (val == null && list.Count > 0)
			{
				val = list[list.Count - 1];
				list.RemoveAt(list.Count - 1);
				if (val == null || !((UnrealObject)val).IsValid())
				{
					val = null;
				}
			}
		}
		if (val == null)
		{
			AActor val2 = ActorSystem.Instance.Get(AKuroEntityActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
			val = (AKuroEntityActor)(object)((val2 is AKuroEntityActor) ? val2 : null);
			if (((val != null) ? ((AActor)val).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass())) : null) == null)
			{
				((AActor)val).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			}
			((AActor)val).bAutoDestroyWhenFinished = false;
			((AActor)val).SetActorEnableCollision(false);
		}
		return val;
	}

	public static void Recycle(AKuroEntityActor actor, EBulletShape shape, bool needDetach = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		((AActor)actor).SetActorHiddenInGame(true);
		((AActor)actor).SetActorEnableCollision(false);
		if (needDetach)
		{
			((AActor)actor).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			((AActor)actor).D_SetActorScale3D(Vector.OneVectorDouble);
		}
		if (BulletConstant.Instance.OpenActorRecycleCheck)
		{
			if (((AActor)actor).D_GetActorScale3D() != Vector.OneVectorDouble)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "bullet actor scale invalid", default(ReadOnlySpan<(string, object)>));
			}
			UActorComponent componentByClass = ((AActor)actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UShapeComponent.StaticClass()));
			UShapeComponent val = (UShapeComponent)(object)((componentByClass is UShapeComponent) ? componentByClass : null);
			if (val != null && ((USceneComponent)val).RelativeScale3D != Vector.OneVector)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "bullet collisionComp scale invalid", default(ReadOnlySpan<(string, object)>));
			}
		}
		if (!ActorPool.TryGetValue(shape, out List<AKuroEntityActor> value))
		{
			value = new List<AKuroEntityActor>();
			ActorPool.Add(shape, value);
		}
		if (value.Count > 30)
		{
			ActorSystem.Instance.Put("BulletActorPool.Recycle", (AActor)(object)actor, (TClearFunction)null);
		}
		else
		{
			value.Add(actor);
		}
	}

	public static void Preload()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		PreloadByShape(EBulletShape.Cube, UBoxComponent.StaticClass());
		PreloadByShape(EBulletShape.Sphere, USphereComponent.StaticClass());
		PreloadByShape(EBulletShape.Cylinder, UBoxComponent.StaticClass());
		PreloadByShape(EBulletShape.Ray, default);
	}

	private static void PreloadByShape(EBulletShape shape, UClassStackOnlyPtr compClass)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (!ActorPool.TryGetValue(shape, out List<AKuroEntityActor> value))
		{
			value = new List<AKuroEntityActor>();
			ActorPool.Add(shape, value);
		}
		for (int i = value.Count; i < 5; i++)
		{
			AActor val = ActorSystem.Instance.Get(AKuroEntityActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
			AKuroEntityActor val2 = (AKuroEntityActor)(object)((val is AKuroEntityActor) ? val : null);
			if (((val2 != null) ? ((AActor)val2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass())) : null) == null)
			{
				((AActor)val2).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			}
			((AActor)val2).bAutoDestroyWhenFinished = false;
			((AActor)val2).SetActorHiddenInGame(true);
			((AActor)val2).SetActorEnableCollision(false);
			if (compClass.IsValid())
			{
				if (GlobalData.IsPlayInEditor && BulletConstant.Instance.CollisionCompVisibleInEditor)
				{
					UActorComponent val3 = ((AActor)val2).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(compClass), false, ref MathUtils.Instance.DefaultTransform, true, default(FName));
					val3.CreationMethod = (EComponentCreationMethod)3;
					((AActor)val2).FinishAddComponent(val3, false, ref MathUtils.Instance.DefaultTransform);
				}
				else
				{
					((AActor)val2).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(compClass), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
				}
			}
			value.Add(val2);
		}
	}

	public static void Clear()
	{
		foreach (List<AKuroEntityActor> value in ActorPool.Values)
		{
			foreach (AKuroEntityActor item in value)
			{
				ActorSystem.Instance.Put("BulletActorPool.Clear", (AActor)(object)item, (TClearFunction)null);
			}
		}
		ActorPool.Clear();
	}
}
