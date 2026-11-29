using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Core;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BulletCollisionUtil : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly Vector CollisionLocalLocation;

	private static Dictionary<FName, EHitEffectType>? _onHitEffectMap;

	[StaticVariableRuleIgnore]
	private static readonly Stat PlayHitEffectStat;

	[StaticVariableRuleIgnore]
	private static readonly Transform HitEffectTransform;

	[StaticVariableRuleIgnore]
	private static readonly Vector PartPos;

	[StaticVariableRuleIgnore]
	private static readonly Vector PartToBullet;

	[StaticVariableRuleIgnore]
	private static readonly Vector ProjectToBullet;

	[StaticVariableRuleIgnore]
	private static readonly Transform TransformPart;

	[StaticVariableRuleIgnore]
	private static readonly Vector RayStartLocal;

	[StaticVariableRuleIgnore]
	private static readonly Vector RayDir;

	[StaticVariableRuleIgnore]
	private static readonly Vector OutPosLocal;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatGetHitPointBoxComp;

	private static Dictionary<FName, EHitEffectType> OnHitEffectMap => _onHitEffectMap;

	static BulletCollisionUtil()
	{
		CollisionLocalLocation = Vector.Create();
		PlayHitEffectStat = Stat.Create("PlayHitEffect", "", "");
		HitEffectTransform = Transform.Create();
		PartPos = Vector.Create();
		PartToBullet = Vector.Create();
		ProjectToBullet = Vector.Create();
		TransformPart = Transform.Create();
		RayStartLocal = Vector.Create();
		RayDir = Vector.Create();
		OutPosLocal = Vector.Create();
		StatGetHitPointBoxComp = Stat.Create("GetHitPointBoxComp", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void UpdateCollisionExtend(EBulletShape shape, UPrimitiveComponent collisionComponent, Vector size, Vector centerLocalLocation, Rotator compRotator)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		switch (shape)
		{
		case EBulletShape.Cube:
			((UBoxComponent)((collisionComponent is UBoxComponent) ? collisionComponent : null)).D_SetBoxExtent(size.ToUeVector(false), true);
			break;
		case EBulletShape.Sphere:
			((USphereComponent)((collisionComponent is USphereComponent) ? collisionComponent : null)).SetSphereRadius((float)size.X, true);
			break;
		case EBulletShape.Sector:
		{
			Vector sectorExtent = GetSectorExtent(size, centerLocalLocation);
			UPrimitiveComponent obj = ((collisionComponent is UBoxComponent) ? collisionComponent : null);
			Vector val = BulletPool.CreateVector();
			compRotator.Quaternion((Quat)null).RotateVector(CollisionLocalLocation, val);
			((USceneComponent)obj).D_K2_SetRelativeLocation(val.ToUeVector(false), false, ref GlobalRefCache.Instance.HitResult, true);
			BulletPool.RecycleVector(val);
			((UBoxComponent)obj).D_SetBoxExtent(sectorExtent.ToUeVector(false), true);
			break;
		}
		case EBulletShape.Cylinder:
			((UBoxComponent)((collisionComponent is UBoxComponent) ? collisionComponent : null)).D_SetBoxExtent(new FVectorDouble(size.X, size.X, size.Z), true);
			break;
		}
	}

	public static void UpdateRegionExtend(EBulletShape shape, UKuroRegionShapeComponent regionComponent, Vector size)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		switch (shape)
		{
		case EBulletShape.BigCube:
			((UKuroRegionBoxComponent)((regionComponent is UKuroRegionBoxComponent) ? regionComponent : null)).BoxExtent = size.ToUeVectorOld();
			break;
		case EBulletShape.BigSphere:
			((UKuroRegionSphereComponent)((regionComponent is UKuroRegionSphereComponent) ? regionComponent : null)).Radius = (float)size.X;
			break;
		case EBulletShape.BigSector:
		{
			UKuroRegionShapeComponent obj2 = ((regionComponent is UKuroRegionSectorComponent) ? regionComponent : null);
			((UKuroRegionSectorComponent)obj2).Radius = (float)size.X;
			((UKuroRegionSectorComponent)obj2).HalfHeight = (float)size.Z;
			((UKuroRegionSectorComponent)obj2).Angle = (float)size.Y;
			break;
		}
		case EBulletShape.BigCylinder:
		{
			UKuroRegionShapeComponent obj = ((regionComponent is UKuroRegionCylinderComponent) ? regionComponent : null);
			((UKuroRegionCylinderComponent)obj).Radius = (float)size.X;
			((UKuroRegionCylinderComponent)obj).HalfHeight = (float)size.Z;
			break;
		}
		}
	}

	public static Vector GetSectorExtent(Vector size, Vector centerLocalLocation)
	{
		CollisionLocalLocation.FromUeVector(centerLocalLocation);
		Vector val = Vector.Create();
		if (size.Y < 180.0)
		{
			Vector collisionLocalLocation = CollisionLocalLocation;
			collisionLocalLocation.X += size.X * 0.5;
			val.Set(size.X * 0.5, Math.Sin(size.Y * 0.5 * 0.01745329238474369) * size.X, size.Z);
		}
		else
		{
			double num = Math.Cos(size.Y * 0.5 * 0.01745329238474369);
			Vector collisionLocalLocation2 = CollisionLocalLocation;
			collisionLocalLocation2.X += size.X * (1.0 + num) * 0.5;
			val.Set(size.X * (1.0 - num) * 0.5, size.X, size.Z);
		}
		return val;
	}

	public static void ShowBulletDeBugDraw(BulletInfo bulletInfo)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.GameInstance, bulletInfo.ActorComponent.ActorLocation, 10f, 12, (Nullable)ColorUtils.LinearRed, 0f, 0f);
		if (bulletInfo.Size.IsZero())
		{
			return;
		}
		EBulletShape shape = bulletInfo.BulletDataMain.Base.Shape;
		UPrimitiveComponent collisionComponent = bulletInfo.CollisionInfo.CollisionComponent;
		switch (shape)
		{
		case EBulletShape.Cylinder:
		{
			float boundsScale3 = ((collisionComponent is UBoxComponent) ? collisionComponent : null).BoundsScale;
			BulletStaticFunction.DebugDrawRing((float)(bulletInfo.Size.Z * (double)boundsScale3), (float)((double)boundsScale3 * bulletInfo.Size.Y), (float)(bulletInfo.Size.X * (double)boundsScale3), bulletInfo.CenterLocation, bulletInfo.ActorComponent.ActorUpProxy);
			BulletDataMain? bulletDataMain6 = bulletInfo.BulletDataMain;
			if (bulletDataMain6 != null && bulletDataMain6.Base.DebugShowProgress)
			{
				Vector val17 = BulletPool.CreateVector();
				val17.FromUeVector(bulletInfo.CenterLocation);
				val17.Z -= bulletInfo.Size.Z * (double)boundsScale3;
				float num10 = bulletInfo.LiveTime * 0.001f;
				float num11 = MathUtils.Instance.Lerp((float)((double)boundsScale3 * bulletInfo.Size.Y), (float)(bulletInfo.Size.X * (double)boundsScale3), num10 / bulletInfo.Duration);
				BP_MainGameInstance_C? gameInstance2 = GlobalData.GameInstance;
				FVectorDouble val18 = val17.ToUeVector(false);
				float num12 = num11;
				Nullable val19 = ColorUtils.LinearRed;
				float num13 = bulletInfo.Duration - num10;
				AActor? actor3 = bulletInfo.Actor;
				Nullable val20 = ((actor3 != null) ? new Nullable(actor3.D_GetActorRightVector()) : ((Nullable)null));
				AActor? actor4 = bulletInfo.Actor;
				UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)gameInstance2, val18, num12, 36, val19, num13, 3f, val20, (actor4 != null) ? new Nullable(actor4.D_GetActorForwardVector()) : ((Nullable)null), false);
				BulletPool.RecycleVector(val17);
			}
			break;
		}
		case EBulletShape.Sector:
		{
			float boundsScale = ((collisionComponent is UBoxComponent) ? collisionComponent : null).BoundsScale;
			Rotator val5 = BulletPool.CreateRotator();
			FRotator collisionRotator = bulletInfo.CollisionRotator;
			val5.FromUeRotator(ref collisionRotator);
			BulletStaticFunction.DebugDrawSector((float)(bulletInfo.Size.Z * (double)boundsScale), (float)(bulletInfo.Size.X * (double)boundsScale), (float)bulletInfo.Size.Y, val5.Quaternion((Quat)null), bulletInfo.CenterLocation, bulletInfo.ActorComponent.ActorUpProxy);
			BulletDataMain? bulletDataMain2 = bulletInfo.BulletDataMain;
			if (bulletDataMain2 != null && bulletDataMain2.Base.DebugShowProgress)
			{
				float num3 = bulletInfo.LiveTime * 0.001f;
				float num4 = MathUtils.Instance.Lerp(0f, (float)bulletInfo.Size.Y, num3 / bulletInfo.Duration);
				Vector val6 = BulletPool.CreateVector();
				val6.FromUeVector(bulletInfo.CenterLocation);
				val6.Z -= bulletInfo.Size.Z * (double)boundsScale;
				BulletStaticFunction.DebugDrawSector(1.0, (float)(bulletInfo.Size.X * (double)boundsScale), num4, val5.Quaternion((Quat)null), val6, bulletInfo.ActorComponent.ActorUpProxy, ColorUtils.LinearRed, bulletInfo.Duration - num3);
				BulletPool.RecycleVector(val6);
			}
			BulletPool.RecycleRotator(val5);
			break;
		}
		case EBulletShape.Cube:
		{
			float boundsScale2 = ((collisionComponent is UBoxComponent) ? collisionComponent : null).BoundsScale;
			Vector val7 = BulletPool.CreateVector();
			FVector boxExtent = ((UBoxComponent)((collisionComponent is UBoxComponent) ? collisionComponent : null)).BoxExtent;
			val7.FromUeVector(ref boxExtent);
			val7.MultiplyEqual((double)boundsScale2);
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.GameInstance, ((USceneComponent)collisionComponent).D_K2_GetComponentLocation(), val7.ToUeVector(false), ColorUtils.LinearYellow, ((USceneComponent)collisionComponent).K2_GetComponentRotation(), 0f, 1f);
			BulletDataMain? bulletDataMain3 = bulletInfo.BulletDataMain;
			if (bulletDataMain3 != null && bulletDataMain3.Base.DebugShowProgress)
			{
				Vector val8 = BulletPool.CreateVector();
				float num5 = bulletInfo.LiveTime * 0.001f;
				Vector.Lerp(Vector.ZeroVectorProxy, val7, (double)(num5 / bulletInfo.Duration), val8);
				val8.Z = 4.0;
				Vector val9 = BulletPool.CreateVector();
				FVectorDouble val10 = ((USceneComponent)collisionComponent).D_K2_GetComponentLocation();
				val9.FromUeVector(ref val10);
				val9.Z -= val7.Z + 2.0;
				UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.GameInstance, val9.ToUeVector(false), val8.ToUeVector(false), ColorUtils.LinearRed, ((USceneComponent)collisionComponent).K2_GetComponentRotation(), bulletInfo.Duration - num5, 2f);
				BulletPool.RecycleVector(val8);
				BulletPool.RecycleVector(val9);
			}
			BulletPool.RecycleVector(val7);
			break;
		}
		case EBulletShape.Sphere:
		{
			float scaledSphereRadius = ((USphereComponent)((collisionComponent is USphereComponent) ? collisionComponent : null)).GetScaledSphereRadius();
			Vector val21 = BulletPool.CreateVector();
			FVectorDouble val10 = ((USceneComponent)collisionComponent).D_K2_GetComponentLocation();
			val21.FromUeVector(ref val10);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.GameInstance, val21.ToUeVector(false), scaledSphereRadius, 12, (Nullable)ColorUtils.LinearGreen, 0f, 0f);
			BulletDataMain? bulletDataMain7 = bulletInfo.BulletDataMain;
			if (bulletDataMain7 != null && bulletDataMain7.Base.DebugShowProgress)
			{
				float num14 = bulletInfo.LiveTime * 0.001f;
				float num15 = MathUtils.Instance.Lerp(0f, scaledSphereRadius, num14 / bulletInfo.Duration);
				BP_MainGameInstance_C? gameInstance3 = GlobalData.GameInstance;
				FVectorDouble val22 = val21.ToUeVector(false);
				Nullable val23 = ColorUtils.LinearRed;
				float num16 = bulletInfo.Duration - num14;
				AActor? actor5 = bulletInfo.Actor;
				Nullable val24 = ((actor5 != null) ? new Nullable(actor5.D_GetActorRightVector()) : ((Nullable)null));
				AActor? actor6 = bulletInfo.Actor;
				UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)gameInstance3, val22, num15, 36, val23, num16, 3f, val24, (actor6 != null) ? new Nullable(actor6.D_GetActorForwardVector()) : ((Nullable)null), false);
			}
			BulletPool.RecycleVector(val21);
			break;
		}
		case EBulletShape.BigCube:
		{
			UKuroRegionShapeComponent? regionComponent3 = bulletInfo.CollisionInfo.RegionComponent;
			UKuroRegionBoxComponent val11 = (UKuroRegionBoxComponent)(object)((regionComponent3 is UKuroRegionBoxComponent) ? regionComponent3 : null);
			Vector val12 = BulletPool.CreateVector();
			FVector boxExtent = val11.BoxExtent;
			val12.FromUeVector(ref boxExtent);
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.GameInstance, ((USceneComponent)val11).D_K2_GetComponentLocation(), val12.ToUeVector(false), ColorUtils.LinearYellow, ((USceneComponent)val11).K2_GetComponentRotation(), 0f, 1f);
			BulletDataMain? bulletDataMain4 = bulletInfo.BulletDataMain;
			if (bulletDataMain4 != null && bulletDataMain4.Base.DebugShowProgress)
			{
				Vector val13 = BulletPool.CreateVector();
				float num6 = bulletInfo.LiveTime * 0.001f;
				Vector.Lerp(Vector.ZeroVectorProxy, val12, (double)(num6 / bulletInfo.Duration), val13);
				val13.Z = 4.0;
				Vector val14 = BulletPool.CreateVector();
				FVectorDouble val10 = ((USceneComponent)val11).D_K2_GetComponentLocation();
				val14.FromUeVector(ref val10);
				val14.Z -= val12.Z + 2.0;
				UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.GameInstance, val14.ToUeVector(false), val13.ToUeVector(false), ColorUtils.LinearRed, ((USceneComponent)val11).K2_GetComponentRotation(), bulletInfo.Duration - num6, 2f);
				BulletPool.RecycleVector(val13);
				BulletPool.RecycleVector(val14);
			}
			BulletPool.RecycleVector(val12);
			break;
		}
		case EBulletShape.BigSphere:
		{
			double x = bulletInfo.Size.X;
			FVectorDouble actorLocation = bulletInfo.ActorComponent.ActorLocation;
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.GameInstance, actorLocation, (float)x, 12, (Nullable)ColorUtils.LinearGreen, 0f, 0f);
			BulletDataMain? bulletDataMain5 = bulletInfo.BulletDataMain;
			if (bulletDataMain5 != null && bulletDataMain5.Base.DebugShowProgress)
			{
				float num7 = bulletInfo.LiveTime * 0.001f;
				float num8 = MathUtils.Instance.Lerp(0f, (float)x, num7 / bulletInfo.Duration);
				BP_MainGameInstance_C? gameInstance = GlobalData.GameInstance;
				Nullable val15 = ColorUtils.LinearRed;
				float num9 = bulletInfo.Duration - num7;
				AActor? actor = bulletInfo.Actor;
				Nullable val16 = ((actor != null) ? new Nullable(actor.D_GetActorRightVector()) : ((Nullable)null));
				AActor? actor2 = bulletInfo.Actor;
				UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)gameInstance, actorLocation, num8, 36, val15, num9, 3f, val16, (actor2 != null) ? new Nullable(actor2.D_GetActorForwardVector()) : ((Nullable)null), false);
			}
			break;
		}
		case EBulletShape.BigSector:
		{
			UKuroRegionShapeComponent? regionComponent2 = bulletInfo.CollisionInfo.RegionComponent;
			UKuroRegionSectorComponent val2 = (UKuroRegionSectorComponent)(object)((regionComponent2 is UKuroRegionSectorComponent) ? regionComponent2 : null);
			Rotator val3 = BulletPool.CreateRotator();
			FRotator collisionRotator = bulletInfo.CollisionRotator;
			val3.FromUeRotator(ref collisionRotator);
			BulletStaticFunction.DebugDrawSector(val2.HalfHeight, val2.Radius, val2.Angle, val3.Quaternion((Quat)null), bulletInfo.CenterLocation, bulletInfo.ActorComponent.ActorUpProxy);
			BulletDataMain? bulletDataMain = bulletInfo.BulletDataMain;
			if (bulletDataMain != null && bulletDataMain.Base.DebugShowProgress)
			{
				float num = bulletInfo.LiveTime * 0.001f;
				float num2 = MathUtils.Instance.Lerp(0f, (float)bulletInfo.Size.Y, num / bulletInfo.Duration);
				Vector val4 = BulletPool.CreateVector();
				val4.FromUeVector(bulletInfo.CenterLocation);
				val4.Z -= (double)val2.HalfHeight;
				BulletStaticFunction.DebugDrawSector(1.0, val2.Radius, num2, val3.Quaternion((Quat)null), val4, bulletInfo.ActorComponent.ActorUpProxy, ColorUtils.LinearRed, bulletInfo.Duration - num);
				BulletPool.RecycleVector(val4);
			}
			BulletPool.RecycleRotator(val3);
			break;
		}
		case EBulletShape.BigCylinder:
		{
			UKuroRegionShapeComponent? regionComponent = bulletInfo.CollisionInfo.RegionComponent;
			UKuroRegionCylinderComponent val = (UKuroRegionCylinderComponent)(object)((regionComponent is UKuroRegionCylinderComponent) ? regionComponent : null);
			BulletStaticFunction.DebugDrawRingWithRotation(val.HalfHeight, 0.0, val.Radius, bulletInfo.CenterLocation, bulletInfo.ActorComponent.ActorQuat);
			break;
		}
		}
	}

	public static void EntityLeave(BulletInfo bulletInfo, BulletHitActorData hitActorData)
	{
		EntityHandle entityHandle = hitActorData.EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			return;
		}
		WorldEntity entity = entityHandle.Entity;
		int[] tagIdOnVictimEnter = bulletInfo.BulletDataMain.Execution.TagIdOnVictimEnter;
		if (tagIdOnVictimEnter != null)
		{
			BaseTagComponent component = ((Entity)entity).GetComponent<BaseTagComponent>();
			int num = tagIdOnVictimEnter.Length;
			if (num > 0 && component != null && ((EntityComponent)component).Valid)
			{
				for (int i = 0; i < num; i++)
				{
					int value = tagIdOnVictimEnter[i];
					component.RemoveTag(value);
				}
			}
		}
		if (hitActorData.Type == EBulletHitActorType.Character)
		{
			BulletCollisionInfo collisionInfo = bulletInfo.CollisionInfo;
			if (!collisionInfo.CharacterEntityMap.TryGetValue((Entity)(object)entity, out var value2))
			{
				return;
			}
			CharacterActorComponent component2 = ((Entity)entity).GetComponent<CharacterActorComponent>();
			if (component2 != null)
			{
				CharacterLeaveBulletUseBuff(bulletInfo, (Entity)(object)entity, component2.IsRoleAndCtrlByMe);
				if (value2 > 0)
				{
					((Entity)entity).GetComponent<PawnTimeScaleComponent>()?.RemoveTimeScale(value2);
				}
			}
			collisionInfo.CharacterEntityMap.Remove((Entity)(object)entity);
			if (bulletInfo.CollisionInfo.IntervalMs <= 0f)
			{
				collisionInfo.ObjectsHitCurrent.Remove(((ObjectBase)entity).Id);
			}
			if (collisionInfo.CharacterEntityMap.Count == 0)
			{
				collisionInfo.HaveCharacterInBullet = false;
			}
		}
		else
		{
			if (hitActorData.Type != EBulletHitActorType.Bullet)
			{
				return;
			}
			BulletEntity bulletEntityById = BulletModel.Instance.GetBulletEntityById(hitActorData.BulletEntityId);
			if (bulletEntityById == null)
			{
				return;
			}
			BulletCollisionInfo collisionInfo2 = bulletInfo.CollisionInfo;
			if (collisionInfo2.BulletEntityMap.TryGetValue((Entity)(object)bulletEntityById, out var value3))
			{
				if (value3 > 0)
				{
					BulletUtil.RemoveTimeScale(bulletInfo, value3);
				}
				collisionInfo2.BulletEntityMap.Remove((Entity)(object)bulletEntityById);
			}
		}
	}

	public static void EntityEnter(BulletInfo bulletInfo, Entity entity)
	{
		int[] tagIdOnVictimEnter = bulletInfo.BulletDataMain.Execution.TagIdOnVictimEnter;
		if (tagIdOnVictimEnter == null)
		{
			return;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		int num = tagIdOnVictimEnter.Length;
		if (num <= 0 || component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = tagIdOnVictimEnter[i];
			if (!component.HasTag(num2))
			{
				component.AddTag(num2);
			}
		}
	}

	private static void CharacterLeaveBulletUseBuff(BulletInfo bulletInfo, Entity entity, bool isRoleAndCtrlByMe)
	{
		bool num = entity.GetComponent<CreatureDataComponent>()?.IsRole() == true && !isRoleAndCtrlByMe;
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		if (num || bulletDataMain.Execution.GeIdApplyToVictim == null)
		{
			return;
		}
		BaseBuffComponent component = entity.GetComponent<BaseBuffComponent>();
		if (component == null)
		{
			return;
		}
		long[] geIdApplyToVictim = bulletDataMain.Execution.GeIdApplyToVictim;
		foreach (long buffId in geIdApplyToVictim)
		{
			BaseBuffComponent buffApplyTarget = component.GetBuffApplyTarget(buffId, bulletInfo.AttackerCreatureDataComp.GetCreatureDataId());
			if (buffApplyTarget != null)
			{
				buffApplyTarget.RemoveBuffRefEntityId(buffId, ((ObjectBase)entity).Id);
				if (buffApplyTarget.HasBuffRefEntityId(buffId))
				{
					continue;
				}
			}
			component.RemoveBuff(buffId, -1, "BulletCollisionUtil.CharacterLeaveBulletUseBuff");
		}
	}

	public static Dictionary<FName, EHitEffectType> GetHitEffects(CharacterActorComponent victimActorComp, BulletDataRender renderConf, bool isWeakness, string? boneName, bool hasDamageId, bool enablePartHitAudio, CharacterHitComponent? victimHitComp = null, BaseTagComponent? victimTagComp = null, Entity? attackEntity = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		OnHitEffectMap.Clear();
		if (victimTagComp != null && victimTagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.不接受命中特效"]))
		{
			return OnHitEffectMap;
		}
		FName value;
		Nullable val;
		if (!hasDamageId)
		{
			val = GetSrcEffectOnHitPath(renderConf, isWeakness, victimTagComp, attackEntity);
			if (val.HasValue)
			{
				value = val.Value;
				if (!value.IsNone())
				{
					OnHitEffectMap[val.Value] = EHitEffectType.NeedAudio;
				}
			}
			return OnHitEffectMap;
		}
		BP_ReplaceHitEffect_C bP_ReplaceHitEffect_C = victimHitComp?.GetHitEffectReplaced();
		val = null;
		if (victimActorComp.IsPartHit && boneName != null)
		{
			SPartHitEffect partHitConf = victimActorComp.GetPartHitConf(boneName);
			if ((UnrealScriptStructProxy)(object)partHitConf != (UnrealScriptStructProxy)null)
			{
				bool replaceBulletHitEffect = partHitConf.ReplaceBulletHitEffect;
				val = ((FSoftObjectPtr)partHitConf.Effect).GetAssetPathName();
				bool isIgnore = (victimHitComp?.GetHitEffectReplacedIgnoreBones())?.Contains(boneName) ?? false;
				val = ReplacePartHitEffect(val, (bP_ReplaceHitEffect_C != null) ? new Nullable(((FSoftObjectPtr)bP_ReplaceHitEffect_C.受击特效).GetAssetPathName()) : ((Nullable)null), isIgnore);
				if (val.HasValue)
				{
					value = val.Value;
					if (!value.IsNone())
					{
						EffectAudioController instance = EffectAudioController.Instance;
						value = val.Value;
						bool flag = instance.CheckSpecialInstanceDungeonEvent(((object)value/*cast due to constrained. prefix*/).ToString());
						_ = BulletConstant.Instance.OpenHitActorLog;
						if (!flag)
						{
							OnHitEffectMap[val.Value] = EHitEffectType.OnHitEffect;
						}
					}
				}
				if (enablePartHitAudio)
				{
					val = ((FSoftObjectPtr)partHitConf.Audio).GetAssetPathName();
					val = ReplacePartHitEffect(val, (bP_ReplaceHitEffect_C != null) ? new Nullable(((FSoftObjectPtr)bP_ReplaceHitEffect_C.受击音效).GetAssetPathName()) : ((Nullable)null), isIgnore);
					if (val.HasValue)
					{
						value = val.Value;
						if (!value.IsNone())
						{
							EffectAudioController instance2 = EffectAudioController.Instance;
							value = val.Value;
							bool flag2 = instance2.CheckSpecialInstanceDungeonEvent(((object)value/*cast due to constrained. prefix*/).ToString());
							_ = BulletConstant.Instance.OpenHitActorLog;
							if (!flag2)
							{
								OnHitEffectMap[val.Value] = EHitEffectType.OnHitAudio;
							}
						}
					}
				}
				if (replaceBulletHitEffect)
				{
					return OnHitEffectMap;
				}
			}
		}
		val = GetSrcEffectOnHitPath(renderConf, isWeakness, victimTagComp, attackEntity);
		val = ReplaceBulletHitEffect(val, FName.op_Implicit((bP_ReplaceHitEffect_C != null) ? ((FSoftObjectPtr)bP_ReplaceHitEffect_C.命中特效).ToAssetPathName() : null));
		if (val.HasValue)
		{
			value = val.Value;
			if (!value.IsNone())
			{
				OnHitEffectMap[val.Value] = EHitEffectType.NeedAudio;
			}
		}
		return OnHitEffectMap;
	}

	private static FName GetSrcEffectOnHitPath(BulletDataRender renderConf, bool isWeakness, BaseTagComponent? victimTagComp = null, Entity? attackEntity = null)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (renderConf.EffectOnHit.TryGetValue(EBulletHitEffect.碰撞无敌单位触发, out var value) && !value.IsNone() && victimTagComp != null && victimTagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌.通用无敌"]))
		{
			return value;
		}
		if (renderConf.EffectOnHit.TryGetValue(EBulletHitEffect.特殊命中特效, out var value2) && !value2.IsNone() && attackEntity != null && attackEntity.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.特殊子弹命中特效"]) == true)
		{
			return value2;
		}
		if (isWeakness && renderConf.EffectOnHit.TryGetValue(EBulletHitEffect.触发弱点打击特效, out var value3))
		{
			return value3;
		}
		return renderConf.EffectOnHit.GetValueOrDefault(EBulletHitEffect.碰撞单位触发, default);
	}

	private static Nullable ReplaceBulletHitEffect(Nullable srcPath, Nullable replacePath)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (srcPath.HasValue)
		{
			FName value = srcPath.Value;
			if (!value.IsNone())
			{
				if (replacePath.HasValue)
				{
					value = replacePath.Value;
					if (!value.IsNone())
					{
						return replacePath;
					}
				}
				return srcPath;
			}
		}
		return null;
	}

	private static Nullable ReplacePartHitEffect(Nullable srcPath, Nullable replacePath, bool isIgnore)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FName value;
		if (!isIgnore && replacePath.HasValue)
		{
			value = replacePath.Value;
			if (!value.IsNone())
			{
				return replacePath;
			}
		}
		if (srcPath.HasValue)
		{
			value = srcPath.Value;
			if (!value.IsNone())
			{
				return srcPath;
			}
		}
		return null;
	}

	public static void PlayHitEffect(BulletInfo bulletInfo, CharacterActorComponent victimActorComp, string boneName, bool isWeakness, Vector impactPoint, Rotator hitRotator, CharacterHitComponent? victimHitComp = null)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		BulletDataRender render = bulletDataMain.Render;
		bool hasDamageId = bulletInfo.CollisionInfo.DamageId > 0;
		BaseTagComponent component = ((EntityComponent)victimActorComp).Entity.GetComponent<BaseTagComponent>();
		Dictionary<FName, EHitEffectType> hitEffects = GetHitEffects(victimActorComp, render, isWeakness, boneName, hasDamageId, bulletDataMain.Base.EnablePartHitAudio, victimHitComp, component, bulletInfo.Attacker);
		ERoleAudioPriorityType fromPrimaryRole;
		string audioOnHit;
		if (hitEffects.Count > 0)
		{
			Vector val;
			if (render.EffectOnHitConf.TryGetValue(EBulletEffectOnHitType.HitCharacter, out BulletHitEffectConf value) && value != null)
			{
				if (value.EnableHighLimit)
				{
					ClampImpactPointHigh(bulletInfo, value.HighLimit, impactPoint);
				}
				val = value.Scale;
			}
			else
			{
				val = Vector.OneVectorProxy;
			}
			HitEffectTransform.Set((IVector)(object)impactPoint, (IQuat)(object)hitRotator.Quaternion((Quat)null), (IVector)(object)val);
			_ = BulletConstant.Instance.OpenHitActorLog;
			Entity? attacker = bulletInfo.Attacker;
			Dictionary<string, Queue<int>> dictionary = ((attacker == null) ? null : attacker.GetComponent<CharacterHitComponent>()?.HitEffectMap);
			Entity? attacker2 = bulletInfo.Attacker;
			BaseActorComponent baseActorComponent = ((attacker2 != null) ? attacker2.GetComponent<BaseActorComponent>() : null);
			Entity? attacker3 = bulletInfo.Attacker;
			CharacterAudioComponent characterAudioComponent = ((attacker3 != null) ? attacker3.GetComponent<CharacterAudioComponent>() : null);
			fromPrimaryRole = ERoleAudioPriorityType.OtherControl;
			if (characterAudioComponent != null && characterAudioComponent.IsCharacterAudioEnabled())
			{
				fromPrimaryRole = characterAudioComponent.CurrentPriority;
			}
			EffectContext effectContext = HitStaticFunction.CreateEffectContext(bulletInfo.Attacker, bulletInfo.EffectInfo.DisablePostProcess);
			audioOnHit = render.AudioOnHit;
			{
				foreach (KeyValuePair<FName, EHitEffectType> item in hitEffects)
				{
					string text = ((object)item.Key/*cast due to constrained. prefix*/).ToString();
					EHitEffectType value2 = item.Value;
					int num = 0;
					string text2 = baseActorComponent?.GetReplaceEffect(text) ?? text;
					if (effectContext != null && (value2 == EHitEffectType.OnHitAudio || value2 == EHitEffectType.OnHitEffect))
					{
						effectContext.HitEffectType = value2;
					}
					Queue<int> value3 = null;
					dictionary?.TryGetValue(text2, out value3);
					if (value3 != null && value3.Size >= 3)
					{
						num = value3.Pop();
						if (EffectSystem.Instance.IsValid(num))
						{
							EffectSystem.Instance.ReplayEffect(num, "ReUseHitEffect", new Nullable(HitEffectTransform.ToUeTransform()));
							EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, num, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
							value3.Push(num);
							if (value2 == EHitEffectType.NeedAudio)
							{
								HitStaticFunction.PlayHitAudio(ELoadEffectResult.Success, num, audioOnHit, fromPrimaryRole);
							}
							continue;
						}
					}
					num = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(HitEffectTransform.ToUeTransform()), text2, "[BulletCollisionUtil.ProcessHitEffect]", effectContext, EEffectType.Fight, null, (value2 == EHitEffectType.NeedAudio) ? new Action<ELoadEffectResult, int>(OnEffectSpawnFinish) : null);
					EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, num, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
					if (dictionary != null)
					{
						if (!dictionary.TryGetValue(text2, out value3))
						{
							value3 = (dictionary[text2] = new Queue<int>(4));
						}
						value3.Push(num);
					}
				}
				return;
			}
		}
		Entity? attacker4 = bulletInfo.Attacker;
		if (attacker4 != null && attacker4.GetComponent<CharacterHitComponent>()?.ShouldOptimize == true)
		{
			CharacterAudioComponent component2 = bulletInfo.Attacker.GetComponent<CharacterAudioComponent>();
			ERoleAudioPriorityType fromPrimaryRole2 = ERoleAudioPriorityType.OtherControl;
			if (component2 != null && component2.IsCharacterAudioEnabled())
			{
				fromPrimaryRole2 = component2.CurrentPriority;
			}
			HitStaticFunction.PlayHitAudioByActor((AActor?)(object)victimActorComp.Actor, render.AudioOnHit, fromPrimaryRole2);
		}
		void OnEffectSpawnFinish(ELoadEffectResult result, int handle)
		{
			HitStaticFunction.PlayHitAudio(result, handle, audioOnHit, fromPrimaryRole);
		}
	}

	public static void PlayHitMesh(BulletInfo bulletInfo, Entity hitEntity, Nullable hitPart, Vector impactPoint, Rotator hitRotator)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		FName valueOrDefault = bulletInfo.BulletDataMain.Render.EffectOnHit.GetValueOrDefault(EBulletHitEffect.命中处插箭, default);
		if (!valueOrDefault.IsNone() && hitEntity.GetComponent<CharacterActorComponent>()?.Owner is TsBaseCharacter tsBaseCharacter)
		{
			tsBaseCharacter.CharRenderingComponent?.AddHitMeshInfoByPath(((object)valueOrDefault/*cast due to constrained. prefix*/).ToString(), hitPart, impactPoint, hitRotator);
		}
	}

	private static void ClampImpactPointHigh(BulletInfo bulletInfo, Vector2D limit, Vector impactPoint)
	{
		CharacterMoveComponent? attackerMoveComp = bulletInfo.AttackerMoveComp;
		if (attackerMoveComp == null || attackerMoveComp.IsStandardGravity)
		{
			double z = bulletInfo.GetActorLocation().Z;
			impactPoint.Z = MathUtils.Instance.Clamp(impactPoint.Z, z + limit.X, z + limit.Y);
			return;
		}
		Vector actorLocation = bulletInfo.GetActorLocation();
		Vector val = BulletPool.CreateVector();
		impactPoint.Subtraction(actorLocation, val);
		Vector val2 = bulletInfo.AttackerMoveComp?.GravityUp ?? Vector.UpVectorProxy;
		double num = val.DotProduct(val2);
		if (num > limit.Y)
		{
			val.FromUeVector(val2);
			val.MultiplyEqual(num - limit.Y);
			impactPoint.SubtractionEqual(val);
		}
		if (num < limit.X)
		{
			val.FromUeVector(val2);
			val.MultiplyEqual(limit.X - num);
			impactPoint.AdditionEqual(val);
		}
		BulletPool.RecycleVector(val);
	}

	public static void PlaySceneItemHitEffect(Entity attacker, string effect, FTransformDouble transform, string audioOnHit, bool disablePostProcess)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, Queue<int>> dictionary = ((attacker == null) ? null : attacker.GetComponent<CharacterHitComponent>()?.HitEffectMap);
		int num = 0;
		Queue<int> value = null;
		dictionary?.TryGetValue(effect, out value);
		CharacterAudioComponent characterAudioComponent = ((attacker != null) ? attacker.GetComponent<CharacterAudioComponent>() : null);
		ERoleAudioPriorityType fromPrimaryRole = ERoleAudioPriorityType.OtherControl;
		if (characterAudioComponent != null && characterAudioComponent.IsCharacterAudioEnabled())
		{
			fromPrimaryRole = characterAudioComponent.CurrentPriority;
		}
		if (value != null && value.Size >= 3)
		{
			num = value.Pop();
			if (EffectSystem.Instance.IsValid(num))
			{
				EffectSystem.Instance.ReplayEffect(num, "ReUseHitEffect", new Nullable(transform));
				EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, num, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
				value.Push(num);
				HitStaticFunction.PlayHitAudio(ELoadEffectResult.Success, num, audioOnHit, fromPrimaryRole);
				return;
			}
		}
		EffectContext context = HitStaticFunction.CreateEffectContext(attacker, disablePostProcess);
		num = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(transform), effect, "[BulletCollisionUtil.ProcessHitEffect]", context, EEffectType.Scene, null, (ELoadEffectResult result, int handle) =>
		{
			HitStaticFunction.PlayHitAudio(result, handle, audioOnHit, fromPrimaryRole);
		});
		EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, num, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		if (dictionary != null)
		{
			if (!dictionary.TryGetValue(effect, out value))
			{
				value = (dictionary[effect] = new Queue<int>(4));
			}
			value.Push(num);
		}
	}

	public static void PlayVehicleHitEffect(BulletInfo bulletInfo, Vector impactPoint, Rotator hitRotator)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		BulletDataRender render = bulletInfo.BulletDataMain.Render;
		FName srcEffectOnHitPath = GetSrcEffectOnHitPath(render, isWeakness: false, null, bulletInfo.Attacker);
		if (srcEffectOnHitPath.IsNone())
		{
			return;
		}
		Vector val;
		if (render.EffectOnHitConf.TryGetValue(EBulletEffectOnHitType.HitCharacter, out BulletHitEffectConf value) && value != null)
		{
			if (value.EnableHighLimit)
			{
				ClampImpactPointHigh(bulletInfo, value.HighLimit, impactPoint);
			}
			val = value.Scale;
		}
		else
		{
			val = Vector.OneVectorProxy;
		}
		HitEffectTransform.Set((IVector)(object)impactPoint, (IQuat)(object)hitRotator.Quaternion((Quat)null), (IVector)(object)val);
		Entity? attacker = bulletInfo.Attacker;
		Dictionary<string, Queue<int>> dictionary = ((attacker == null) ? null : attacker.GetComponent<CharacterHitComponent>()?.HitEffectMap);
		Entity? attacker2 = bulletInfo.Attacker;
		BaseActorComponent obj = ((attacker2 != null) ? attacker2.GetComponent<BaseActorComponent>() : null);
		Entity? attacker3 = bulletInfo.Attacker;
		CharacterAudioComponent characterAudioComponent = ((attacker3 != null) ? attacker3.GetComponent<CharacterAudioComponent>() : null);
		ERoleAudioPriorityType fromPrimaryRole = ERoleAudioPriorityType.OtherControl;
		if (characterAudioComponent != null && characterAudioComponent.IsCharacterAudioEnabled())
		{
			fromPrimaryRole = characterAudioComponent.CurrentPriority;
		}
		EffectContext context = HitStaticFunction.CreateEffectContext(bulletInfo.Attacker, bulletInfo.EffectInfo.DisablePostProcess);
		string audioOnHit = render.AudioOnHit;
		int num = 0;
		string text = ((object)srcEffectOnHitPath/*cast due to constrained. prefix*/).ToString();
		string text2 = obj?.GetReplaceEffect(text) ?? text;
		Queue<int> value2 = null;
		dictionary?.TryGetValue(text2, out value2);
		if (value2 != null && value2.Size >= 3)
		{
			num = value2.Pop();
			if (EffectSystem.Instance.IsValid(num))
			{
				EffectSystem.Instance.ReplayEffect(num, "ReUseHitEffect", new Nullable(HitEffectTransform.ToUeTransform()));
				EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, num, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
				value2.Push(num);
				HitStaticFunction.PlayHitAudio(ELoadEffectResult.Success, num, audioOnHit, fromPrimaryRole);
				return;
			}
		}
		num = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(HitEffectTransform.ToUeTransform()), text2, "[BulletCollisionUtil.ProcessHitEffect]", context, EEffectType.Scene, null, OnEffectSpawnFinish);
		EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, num, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		if (dictionary != null)
		{
			if (!dictionary.TryGetValue(text2, out value2))
			{
				value2 = (dictionary[text2] = new Queue<int>(4));
			}
			value2.Push(num);
		}
		void OnEffectSpawnFinish(ELoadEffectResult result, int handle)
		{
			HitStaticFunction.PlayHitAudio(result, handle, audioOnHit, fromPrimaryRole);
		}
	}

	public static float CalcPartDistance(UPrimitiveComponent partComp, BulletInfo bulletInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Vector val = BulletPool.CreateVector();
		FVectorDouble val2 = ((USceneComponent)partComp).D_K2_GetComponentLocation();
		val.FromUeVector(ref val2);
		Vector val3 = BulletPool.CreateVector();
		val.Subtraction(bulletInfo.CenterLocation, val3);
		val3.Normalize(9.99999993922529E-09);
		double num = Vector.DistSquared(val, bulletInfo.GetActorLocation());
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val3);
		return (float)num;
	}

	public static void GetImpactPointCharacter(UPrimitiveComponent partComp, BulletInfo bulletInfo, Vector outPoint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		UCapsuleComponent val = (UCapsuleComponent)(object)((partComp is UCapsuleComponent) ? partComp : null);
		if (val != null)
		{
			Vector actorLocation = bulletInfo.GetActorLocation();
			FVectorDouble val2 = ((USceneComponent)partComp).D_GetUpVector();
			outPoint.FromUeVector(ref val2);
			Vector partPos = PartPos;
			val2 = ((USceneComponent)partComp).D_K2_GetComponentLocation();
			partPos.FromUeVector(ref val2);
			actorLocation.Subtraction(PartPos, PartToBullet);
			double num = Vector.DotProduct(PartToBullet, outPoint);
			int num2 = MathF.Sign((float)num);
			num = Math.Min(val2: Math.Abs(num), val1: val.CapsuleHalfHeight) * (double)num2;
			outPoint.MultiplyEqual(num);
			outPoint.AdditionEqual(PartPos);
			if (BulletModel.Instance.ShowBulletCollision(((ObjectBase)bulletInfo.Attacker).Id))
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, outPoint.ToUeVector(false), 4f, 8, (Nullable)ColorUtils.LinearBlue, 2f, 3f);
			}
			actorLocation.Subtraction(outPoint, ProjectToBullet);
			ProjectToBullet.Normalize(9.99999993922529E-09);
			ProjectToBullet.MultiplyEqual((double)val.CapsuleRadius);
			outPoint.AdditionEqual(ProjectToBullet);
			if (BulletModel.Instance.ShowBulletCollision(((ObjectBase)bulletInfo.Attacker).Id))
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, outPoint.ToUeVector(false), 4f, 8, (Nullable)ColorUtils.LinearYellow, 2f, 3f);
			}
			_ = BulletConstant.Instance.OpenHitActorLog;
		}
		else
		{
			UBoxComponent val3 = (UBoxComponent)(object)((partComp is UBoxComponent) ? partComp : null);
			if (val3 != null)
			{
				GetHitPointBoxComp(val3, bulletInfo, outPoint);
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("boneName", partComp);
			buffer[1] = ("actorName", (partComp != null) ? ((UActorComponent)partComp).GetOwner() : null);
			instance.Warn((ELogModule)74, (ELogAuthor)21, "击中了其它形状组件作为部位碰撞体", (ReadOnlySpan<(string, object)>)buffer);
			outPoint.FromUeVector(bulletInfo.GetActorLocation());
		}
	}

	public static void GetHitPointBoxComp(UBoxComponent comp, BulletInfo bulletInfo, Vector outPoint, Vector? startLocation = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		Transform transformPart = TransformPart;
		FTransformDouble val = ((USceneComponent)comp).D_K2_GetComponentToWorld();
		transformPart.FromUeTransform(ref val);
		Vector val2 = startLocation ?? bulletInfo.GetActorLocation();
		TransformPart.InverseTransformPosition(val2, RayStartLocal);
		RayDir.FromUeVector(RayStartLocal);
		RayDir.MultiplyEqual(-1.0);
		FVector boxExtent = comp.BoxExtent;
		float x = boxExtent.X;
		float y = boxExtent.Y;
		float z = boxExtent.Z;
		int hitPointRayWithAabb = GetHitPointRayWithAabb(RayStartLocal, RayDir, new float[3]
		{
			0f - x,
			0f - y,
			0f - z
		}, new float[3] { x, y, z }, OutPosLocal);
		TransformPart.TransformPosition(OutPosLocal, outPoint);
		if (hitPointRayWithAabb != 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Bullet", bulletInfo.BulletRowName);
			buffer[1] = ("Part", comp);
			buffer[2] = ("Victim", ((UActorComponent)comp).GetOwner());
			instance.Warn((ELogModule)74, (ELogAuthor)21, "理论上必须有一个碰撞点才对", (ReadOnlySpan<(string, object)>)buffer);
		}
		_ = BulletConstant.Instance.OpenHitActorLog;
		if (BulletModel.Instance.ShowBulletCollision(((ObjectBase)bulletInfo.Attacker).Id))
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, outPoint.ToUeVector(false), 4f, 8, (Nullable)ColorUtils.LinearYellow, 2f, 3f);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val2.ToUeVector(false), TransformPart.GetLocation().ToUeVector(false), ColorUtils.LinearBlue, 2f, 3f);
		}
	}

	private static int GetHitPointRayWithAabb(Vector p, Vector d, float[] min, float[] max, Vector q)
	{
		float num = 0f;
		float num2 = float.MaxValue;
		for (int i = 0; i < 3; i++)
		{
			if (Math.Abs(d[i]) < 2.2250738585072014E-308)
			{
				if (p[i] < (double)min[i] || p[i] > (double)max[i])
				{
					return 0;
				}
				continue;
			}
			double num3 = 1.0 / d[i];
			double num4 = ((double)min[i] - p[i]) * num3;
			double num5 = ((double)max[i] - p[i]) * num3;
			if (num4 > num5)
			{
				double num6 = num4;
				num4 = num5;
				num5 = num6;
			}
			if (num4 > (double)num)
			{
				num = (float)num4;
			}
			if (num5 > (double)num2)
			{
				num2 = (float)num5;
			}
			if (num > num2)
			{
				return 0;
			}
		}
		d.Multiply((double)num, q);
		q.AdditionEqual(p);
		return 1;
	}

	public static void GetImpactPointSceneItem(UPrimitiveComponent collision, BulletInfo bulletInfo, Vector outPoint)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		Vector val = BulletPool.CreateVector();
		FVectorDouble val2 = ((USceneComponent)collision).D_K2_GetComponentLocation();
		val.FromUeVector(ref val2);
		Vector val3 = BulletPool.CreateVector();
		float sphereRadius = ((USceneComponent)collision).D_GetComponentBounds().SphereRadius;
		if ((double)Math.Abs(bulletInfo.MoveInfo.BulletSpeed) < 1E-08)
		{
			UBoxComponent val4 = (UBoxComponent)(object)((collision is UBoxComponent) ? collision : null);
			if (val4 != null)
			{
				GetHitPointBoxComp(val4, bulletInfo, outPoint, bulletInfo.AttackerActorComp.ActorLocationProxy);
			}
			else
			{
				bulletInfo.AttackerActorComp.ActorLocationProxy.Subtraction(val, val3);
				val3.Normalize(9.99999993922529E-09);
				val3.MultiplyEqual((double)sphereRadius);
				val3.Addition(val, outPoint);
			}
		}
		else
		{
			outPoint.FromUeVector(bulletInfo.CollisionInfo.LastFramePosition);
		}
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val3);
		_ = BulletConstant.Instance.OpenHitActorLog;
		if (BulletModel.Instance.ShowBulletTrace(((ObjectBase)bulletInfo.Attacker).Id))
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val.ToUeVector(false), 4f, 8, (Nullable)ColorUtils.LinearBlue, 2f, 3f);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, outPoint.ToUeVector(false), 4f, 8, (Nullable)ColorUtils.LinearYellow, 2f, 3f);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_onHitEffectMap = new Dictionary<FName, EHitEffectType>();
	}

	public static void ResetStaticDefaultValue()
	{
		_onHitEffectMap = null;
	}
}
