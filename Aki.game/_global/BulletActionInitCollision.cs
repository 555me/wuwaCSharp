using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BulletActionInitCollision : BulletActionBase
{
	protected BulletCollisionInfo? CollisionInfo;

	public BulletActionInitCollision(EBulletAction type)
		: base(type)
	{
	}

	public override void Clear()
	{
		base.Clear();
		CollisionInfo = null;
	}

	protected override void OnExecute()
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected Obj, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		CollisionInfo = BulletInfo.CollisionInfo;
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		CollisionInfo.StageInterval = 1;
		CollisionInfo.AllowedEnergy = true;
		CollisionInfo.AllowedAddEnergyBuff = true;
		float num = bulletDataMain.Base.CollisionActiveDelay * (float)TimeUtil.Instance.InverseMillisecond;
		CollisionInfo.ActiveDelayMs = ((num > 0f) ? num : 0f);
		CollisionInfo.ActiveLengthMs = bulletDataMain.Base.CollisionActiveDuration * (float)TimeUtil.Instance.InverseMillisecond;
		CollisionInfo.IsPassDelay = CollisionInfo.ActiveDelayMs <= 0f;
		CollisionInfo.IntervalMs = bulletDataMain.Base.Interval * (float)TimeUtil.Instance.InverseMillisecond;
		BulletAdditionInfo additionInfo = BulletInfo.AdditionInfo;
		if (additionInfo != null && additionInfo.Valid)
		{
			CollisionInfo.IntervalMs *= additionInfo.IntervalScale;
		}
		CollisionInfo.IsProcessOpen = CollisionInfo.IsPassDelay;
		CollisionInfo.FinalScale.FromUeVector(bulletDataMain.Scale.SizeScale);
		InitPreResolvedDamageIds(bulletDataMain.Base.DamageId, bulletDataMain.Base.MultiDamageId);
		CollisionInfo.SetDamageIdByOriginal(bulletDataMain.Base.DamageId);
		CollisionInfo.BeHitEffect = bulletDataMain.Base.BeHitEffect;
		CollisionInfo.WeaknessBeHitEffect = bulletDataMain.Base.HitEffectWeakness;
		BulletCollisionInfo? collisionInfo = CollisionInfo;
		int needHitObstacles;
		if (!bulletDataMain.Logic.DestroyOnHitObstacle)
		{
			BulletChildInfo? childInfo = BulletInfo.ChildInfo;
			if ((childInfo == null || !childInfo.HaveSpecialChildrenBullet) && !bulletDataMain.Render.EffectOnHit.ContainsKey(EBulletHitEffect.碰撞障碍物触发))
			{
				needHitObstacles = (BulletInfo.ActionLogicComponent.ObstaclesDetect ? 1 : 0);
				goto IL_01e8;
			}
		}
		needHitObstacles = 1;
		goto IL_01e8;
		IL_01e8:
		collisionInfo.NeedHitObstacles = (byte)needHitObstacles != 0;
		InitCollisionByShape(bulletDataMain.Base.Shape, BulletInfo.BaseSize);
		if (!BulletInfo.CloseCollision && bulletDataMain.Base.Shape != EBulletShape.Ray)
		{
			UpdateCollisionLocationAndExtend();
			if (BulletInfo.IsCollisionRelativeRotationModify)
			{
				FHitResult val = new FHitResult();
				if (CollisionInfo.CollisionComponent != null)
				{
					((USceneComponent)CollisionInfo.CollisionComponent).K2_SetRelativeRotation(bulletDataMain.Base.Rotator.ToUeRotator(), false, ref val, true);
				}
				else if (CollisionInfo.RegionComponent != null)
				{
					((USceneComponent)CollisionInfo.RegionComponent).K2_SetRelativeRotation(bulletDataMain.Base.Rotator.ToUeRotator(), false, ref val, true);
				}
			}
			CollisionInfo.HasObstaclesCollision = bulletDataMain.Obstacle.Radius > 0f;
			EnableCollision();
		}
		else
		{
			BulletInfo.IsCollisionRelativeLocationZero = true;
		}
		CollisionInfo.LastFramePosition.FromUeVector(BulletInfo.GetCollisionLocation(checkInAfterTick: false));
		if (BulletConstant.Instance.OpenMoveLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Bullet", BulletInfo?.BulletRowName);
			buffer[1] = ("Location", CollisionInfo.LastFramePosition);
			instance.Info((ELogModule)72, (ELogAuthor)21, "BulletActionInitCollision", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (CollisionInfo.ActiveDelayMs <= 0f)
		{
			CollisionInfo.IsStartup = true;
		}
	}

	private void InitPreResolvedDamageIds(long damageId, long[]? multiDamageId)
	{
		Entity attacker = BulletInfo.Attacker;
		TryRecordPreResolvedDamageId(damageId, attacker);
		if (multiDamageId != null)
		{
			foreach (long damageId2 in multiDamageId)
			{
				TryRecordPreResolvedDamageId(damageId2, attacker);
			}
		}
	}

	private void TryRecordPreResolvedDamageId(long damageId, Entity attacker)
	{
		if (damageId > 0 && ExpressionTreeController.Instance.ShouldPreResolveDamageIdByExecutionTiming(damageId))
		{
			long effectDamageId = ExpressionTreeController.Instance.GetEffectDamageId(damageId, attacker);
			CollisionInfo.RecordPreResolvedDamageId(damageId, effectDamageId);
		}
	}

	private void InitCollisionByShape(EBulletShape shape, Vector size)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		switch (shape)
		{
		case EBulletShape.Cube:
			InitCollisionCube();
			break;
		case EBulletShape.Sphere:
			InitCollisionSphere();
			break;
		case EBulletShape.Sector:
			InitCollisionSector();
			break;
		case EBulletShape.Cylinder:
			InitCollisionCylinder();
			break;
		case EBulletShape.Ray:
			InitCollisionRay();
			break;
		case EBulletShape.BigCube:
			InitCollisionBigShape(UKuroRegionBoxComponent.StaticClass());
			BulletInfo.CloseCollision = size.X <= 0.0 || size.Y <= 0.0 || size.Z <= 0.0;
			break;
		case EBulletShape.BigSphere:
			BulletInfo.CloseCollision = size.X <= 0.0;
			break;
		case EBulletShape.BigSector:
			InitCollisionBigShape(UKuroRegionSectorComponent.StaticClass());
			BulletInfo.CloseCollision = size.X <= 0.0 || size.Z <= 0.0;
			break;
		case EBulletShape.BigCylinder:
			InitCollisionBigShape(UKuroRegionCylinderComponent.StaticClass());
			BulletInfo.CloseCollision = size.X <= 0.0 || size.Z <= 0.0;
			break;
		case EBulletShape.Other:
			break;
		}
	}

	private void InitCollisionCube()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		AActor actor = BulletInfo.Actor;
		Vector baseSize = BulletInfo.BaseSize;
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()));
		UActorComponent val = componentByClass ?? actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, true, default(FName));
		BulletInfo.CloseCollision = baseSize.X <= 0.0 || baseSize.Y <= 0.0 || baseSize.Z <= 0.0;
		UBoxComponent val2 = (UBoxComponent)(object)((val is UBoxComponent) ? val : null);
		CollisionInfo.CollisionComponent = (UPrimitiveComponent?)(object)val2;
		if (BulletModel.Instance.ShowBulletCollision(((ObjectBase)BulletInfo.Attacker).Id))
		{
			val2.LineThickness = 5f;
			((UShapeComponent)val2).ShapeColor = ColorUtils.ColorYellow;
		}
		((UPrimitiveComponent)val2).SetCollisionProfileName(bulletDataMain.Logic.ProfileName, true);
		SetCollisionIgnoreChannels((UPrimitiveComponent)(object)val2);
		if (componentByClass == null)
		{
			if (GlobalData.IsPlayInEditor && BulletConstant.Instance.CollisionCompVisibleInEditor)
			{
				((UActorComponent)CollisionInfo.CollisionComponent).CreationMethod = (EComponentCreationMethod)3;
			}
			actor.FinishAddComponent((UActorComponent)(object)val2, false, ref MathUtils.Instance.DefaultTransform);
		}
	}

	private void InitCollisionSphere()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		AActor actor = BulletInfo.Actor;
		Vector baseSize = BulletInfo.BaseSize;
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USphereComponent.StaticClass()));
		UActorComponent val = componentByClass ?? actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USphereComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, true, default(FName));
		BulletInfo.CloseCollision = baseSize.X <= 0.0;
		USphereComponent val2 = (USphereComponent)(object)((val is USphereComponent) ? val : null);
		CollisionInfo.CollisionComponent = (UPrimitiveComponent?)(object)val2;
		((UPrimitiveComponent)val2).SetCollisionProfileName(bulletDataMain.Logic.ProfileName, true);
		SetCollisionIgnoreChannels((UPrimitiveComponent)(object)val2);
		if (componentByClass == null)
		{
			if (GlobalData.IsPlayInEditor && BulletConstant.Instance.CollisionCompVisibleInEditor)
			{
				((UActorComponent)CollisionInfo.CollisionComponent).CreationMethod = (EComponentCreationMethod)3;
			}
			actor.FinishAddComponent((UActorComponent)(object)val2, false, ref MathUtils.Instance.DefaultTransform);
		}
	}

	private void InitCollisionSector()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		AActor actor = BulletInfo.Actor;
		Vector baseSize = BulletInfo.BaseSize;
		BulletInfo.CloseCollision = baseSize.X <= 0.0 || baseSize.Z <= 0.0;
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()));
		UActorComponent val = componentByClass ?? actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, true, default(FName));
		UBoxComponent val2 = (UBoxComponent)(object)((val is UBoxComponent) ? val : null);
		CollisionInfo.CollisionComponent = (UPrimitiveComponent?)(object)val2;
		if (BulletModel.Instance.ShowBulletCollision(((ObjectBase)BulletInfo.Attacker).Id))
		{
			val2.LineThickness = 2f;
			((UShapeComponent)val2).ShapeColor = ColorUtils.ColorYellow;
		}
		((UPrimitiveComponent)val2).SetCollisionProfileName(bulletDataMain.Logic.ProfileName, true);
		SetCollisionIgnoreChannels((UPrimitiveComponent)(object)val2);
		if (componentByClass == null)
		{
			if (GlobalData.IsPlayInEditor && BulletConstant.Instance.CollisionCompVisibleInEditor)
			{
				((UActorComponent)CollisionInfo.CollisionComponent).CreationMethod = (EComponentCreationMethod)3;
			}
			actor.FinishAddComponent((UActorComponent)(object)val2, false, ref MathUtils.Instance.DefaultTransform);
		}
	}

	private void InitCollisionCylinder()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		AActor actor = BulletInfo.Actor;
		Vector baseSize = BulletInfo.BaseSize;
		BulletInfo.CloseCollision = baseSize.X <= 0.0 || baseSize.Z <= 0.0;
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()));
		UActorComponent val = componentByClass ?? actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, true, default(FName));
		UBoxComponent val2 = (UBoxComponent)(object)((val is UBoxComponent) ? val : null);
		CollisionInfo.CollisionComponent = (UPrimitiveComponent?)(object)val2;
		if (BulletModel.Instance.ShowBulletCollision(((ObjectBase)BulletInfo.Attacker).Id))
		{
			val2.LineThickness = 2f;
			((UShapeComponent)val2).ShapeColor = ColorUtils.ColorYellow;
		}
		((UPrimitiveComponent)val2).SetCollisionProfileName(bulletDataMain.Logic.ProfileName, true);
		SetCollisionIgnoreChannels((UPrimitiveComponent)(object)val2);
		if (componentByClass == null)
		{
			if (GlobalData.IsPlayInEditor && BulletConstant.Instance.CollisionCompVisibleInEditor)
			{
				((UActorComponent)CollisionInfo.CollisionComponent).CreationMethod = (EComponentCreationMethod)3;
			}
			actor.FinishAddComponent((UActorComponent)(object)val2, false, ref MathUtils.Instance.DefaultTransform);
		}
	}

	private void InitCollisionRay()
	{
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		BulletRayInfo rayInfo = BulletInfo.RayInfo;
		rayInfo.Speed = (float)(BulletInfo.Size.X / (double)TimeUtil.Instance.InverseMillisecond);
		rayInfo.BlockByCharacter = bulletDataMain.Base.SpecialParams.GetValueOrDefault(EBulletBaseSpecificParam.角色阻挡激光) != "f";
	}

	private void InitCollisionBigShape(UClassStackOnlyPtr regionShapeComponentClass)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		AActor actor = BulletInfo.Actor;
		bool flag = GlobalData.IsPlayInEditor && BulletConstant.Instance.CollisionCompVisibleInEditor;
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroRegionDetectComponent.StaticClass()));
		UKuroRegionDetectComponent val = (UKuroRegionDetectComponent)(object)((componentByClass is UKuroRegionDetectComponent) ? componentByClass : null);
		object obj = val;
		if (obj == null)
		{
			UActorComponent val2 = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroRegionDetectComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, flag, default(FName));
			obj = ((val2 is UKuroRegionDetectComponent) ? val2 : null);
		}
		UKuroRegionDetectComponent val3 = (UKuroRegionDetectComponent)obj;
		CollisionInfo.RegionDetectComponent = val3;
		UActorComponent componentByClass2 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(regionShapeComponentClass));
		UKuroRegionShapeComponent val4 = (UKuroRegionShapeComponent)(object)((componentByClass2 is UKuroRegionShapeComponent) ? componentByClass2 : null);
		object obj2 = val4;
		if (obj2 == null)
		{
			UActorComponent val5 = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(regionShapeComponentClass), false, ref MathUtils.Instance.DefaultTransform, flag, default(FName));
			obj2 = ((val5 is UKuroRegionShapeComponent) ? val5 : null);
		}
		UKuroRegionShapeComponent val6 = (UKuroRegionShapeComponent)obj2;
		CollisionInfo.RegionComponent = val6;
		val3.RegionMap.Add(BulletConstant.Instance.RegionKey, val6);
		if (flag)
		{
			if (val == null)
			{
				((UActorComponent)val3).CreationMethod = (EComponentCreationMethod)3;
				actor.FinishAddComponent((UActorComponent)(object)val3, false, ref MathUtils.Instance.DefaultTransform);
			}
			if (val4 == null)
			{
				((UActorComponent)val6).CreationMethod = (EComponentCreationMethod)3;
				actor.FinishAddComponent((UActorComponent)(object)val6, false, ref MathUtils.Instance.DefaultTransform);
			}
		}
	}

	private void UpdateCollisionLocationAndExtend()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		UPrimitiveComponent collisionComponent = CollisionInfo.CollisionComponent;
		UKuroRegionShapeComponent regionComponent = CollisionInfo.RegionComponent;
		Vector centerLocalLocation = CollisionInfo.CenterLocalLocation;
		centerLocalLocation.FromUeVector(bulletDataMain.Base.CenterOffset);
		if (bulletDataMain.Base.Shape == EBulletShape.BigSphere)
		{
			if (!centerLocalLocation.IsZero())
			{
				Log.Instance.Warn((ELogModule)72, (ELogAuthor)17, "出于性能考虑，大球体的中心位置偏移不会生效", default(ReadOnlySpan<(string, object)>));
				centerLocalLocation.Reset();
			}
			BulletInfo.IsCollisionRelativeLocationZero = true;
			return;
		}
		Vector size = BulletInfo.Size;
		if (bulletDataMain.Base.Shape != EBulletShape.Sector)
		{
			if (!centerLocalLocation.IsZero())
			{
				FHitResult val = new FHitResult();
				if (collisionComponent != null)
				{
					((USceneComponent)collisionComponent).D_K2_SetRelativeLocation(centerLocalLocation.ToUeVector(false), false, ref val, true);
				}
				else if (regionComponent != null)
				{
					((USceneComponent)regionComponent).D_K2_SetRelativeLocation(centerLocalLocation.ToUeVector(false), false, ref val, true);
				}
			}
			else
			{
				BulletInfo.IsCollisionRelativeLocationZero = true;
			}
		}
		else if (size.Y >= 360.0)
		{
			Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "扇形子弹的角度超过360！请使用柱形", new ReadOnlySpan<(string, object)>(("ID", (object)BulletInfo.BulletRowName)));
			size.Y = 360.0;
		}
		else if (size.Y <= 0.0)
		{
			Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "扇形子弹的角度小于0！请检查", new ReadOnlySpan<(string, object)>(("ID", (object)BulletInfo.BulletRowName)));
			size.Y = 90.0;
		}
		if (collisionComponent != null)
		{
			BulletCollisionUtil.UpdateCollisionExtend(bulletDataMain.Base.Shape, collisionComponent, size, centerLocalLocation, bulletDataMain.Base.Rotator);
		}
		else if (regionComponent != null)
		{
			BulletCollisionUtil.UpdateRegionExtend(bulletDataMain.Base.Shape, regionComponent, size);
		}
	}

	private void EnableCollision()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo.Actor.SetActorHiddenInGame(false);
		UPrimitiveComponent val = CollisionInfo?.CollisionComponent;
		if (val != null)
		{
			val.bAsyncOverlap = true;
			val.bKuroOverlapNotify = false;
			val.bReceivedAsyncOverlapResult = false;
			bool needHitObstacles = CollisionInfo.NeedHitObstacles;
			bool isOversizeForTrace = BulletInfo.BulletDataMain.Base.IsOversizeForTrace;
			bool flag = false;
			bool flag2;
			if (CollisionInfo.HasObstaclesCollision)
			{
				flag2 = !isOversizeForTrace && BulletInfo.ActorComponent.NeedDetach && !BulletInfo.ActorComponent.NeedDetachForBaseMovement;
			}
			else
			{
				flag2 = ((!needHitObstacles) ? (!isOversizeForTrace && BulletInfo.ActorComponent.NeedDetach && !BulletInfo.ActorComponent.NeedDetachForBaseMovement) : (!isOversizeForTrace));
			}
			if (flag2)
			{
				val.SetCollisionProfileName(BulletConstant.Instance.ProfileNameOnlyBullet, true);
			}
			BulletInfo.Actor.SetActorEnableCollision(true);
			CheckNeedKuroFastCollision();
		}
	}

	private void CheckNeedKuroFastCollision()
	{
		UKuroFastCollisionAlgorithm kuroFastCollisionAlgorithm = BulletPatternComponent.GetKuroFastCollisionAlgorithm();
		if (kuroFastCollisionAlgorithm == null || BulletInfo.AttackerHandle?.EntityType != 0 || !BulletInfo.BulletDataMain.Logic.CanCounterAttack)
		{
			return;
		}
		BulletKuroFastCollisionInfo bulletKuroFastCollisionInfo = new BulletKuroFastCollisionInfo();
		bulletKuroFastCollisionInfo.RegisterCollision(BulletInfo, kuroFastCollisionAlgorithm);
		BulletInfo.KuroFastCollisionInfo = bulletKuroFastCollisionInfo;
		if (bulletKuroFastCollisionInfo.WorldBulletComponent != null)
		{
			BulletCollisionInfo collisionInfo = BulletInfo.CollisionInfo;
			if (collisionInfo.ActiveDelayMs <= 0f && collisionInfo.ActiveLengthMs <= 0f)
			{
				bulletKuroFastCollisionInfo.SetWorldBulletComponentEnable(value: true);
			}
			else
			{
				BulletController.Instance.AddSimpleAction(BulletInfo, EBulletAction.UpdateKfc);
			}
		}
	}

	protected void SetCollisionIgnoreChannels(UPrimitiveComponent primitiveComponent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (ECollisionChannel ignoreChannel in CollisionInfo.IgnoreChannels)
		{
			primitiveComponent.SetCollisionResponseToChannel(ignoreChannel, (ECollisionResponse)0);
		}
	}
}
