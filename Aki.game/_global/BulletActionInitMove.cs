using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BulletActionInitMove : BulletActionBase
{
	private const float DEFAULT_GRAVITY = -1000f;

	private const float DEFAULT_UP_DISTANCE = 500f;

	private const string PROFILE_AIMED_TOWARD = "BulletMoveAimedToward";

	private const string PROFILE_STICK_GROUND = "BulletMoveStickGround";

	private const string PROFILE_STICK_WATER = "BulletMoveStickWater";

	private const float MAX_CLAMPED_DIST = 15000f;

	[StaticVariableRuleIgnore]
	private static readonly Stat BulletInitMoveBase = Stat.Create("BulletInitMoveBase", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BulletInitMoveSpecial = Stat.Create("BulletInitMoveSpecial", "", "");

	private BulletDataMain? Data;

	private bool AttackerMeshCompInit;

	private USkeletalMeshComponent? AttackerMeshCompInternal;

	private BaseActorComponent? AttackerActorCompInternal;

	private bool BaseLocationOutLimit;

	private bool BeginSpeedRotatorPending;

	private USkeletalMeshComponent? AttackerMeshComp
	{
		get
		{
			if (!AttackerMeshCompInit)
			{
				AttackerMeshCompInit = true;
				AttackerMeshCompInternal = FindSkeletalMeshComponent(AttackerActorComp, Data.Move.SkeletonComponentName);
			}
			return AttackerMeshCompInternal;
		}
	}

	private BaseActorComponent? AttackerActorComp
	{
		get
		{
			if (AttackerActorCompInternal == null)
			{
				AttackerActorCompInternal = BulletInfo.AttackerActorComp;
			}
			return AttackerActorCompInternal;
		}
		set
		{
			if (AttackerActorCompInternal != value)
			{
				AttackerActorCompInternal = value;
				AttackerMeshCompInit = false;
				AttackerMeshCompInternal = null;
			}
		}
	}

	public BulletActionInitMove(EBulletAction type)
		: base(type)
	{
	}

	public override void Clear()
	{
		base.Clear();
		Data = null;
		AttackerMeshCompInit = false;
		AttackerMeshCompInternal = null;
		AttackerActorCompInternal = null;
		BaseLocationOutLimit = false;
		BeginSpeedRotatorPending = false;
	}

	protected override void OnExecute()
	{
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		BulletInitParams bulletInitParams = BulletInfo.BulletInitParams;
		BulletDataMain bulletDataMain = (Data = BulletInfo.BulletDataMain);
		BulletDataMove move = bulletDataMain.Move;
		BulletDataObstacle obstacle = bulletDataMain.Obstacle;
		BulletMoveInfo moveInfo = BulletInfo.MoveInfo;
		if (move.TrackTarget == EBulletTarget.外部传入坐标 && !bulletInitParams.InitTargetLocation.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", BulletInfo.BulletEntityId);
			buffer[1] = ("BulletRowName", BulletInfo.BulletRowName);
			buffer[2] = ("Attacker", BulletInfo.AttackerActorComp?.Owner);
			instance.Error((ELogModule)74, (ELogAuthor)21, "子弹追踪目标为外部传入坐标, 但是没有传入目标坐标", (ReadOnlySpan<(string, object)>)buffer);
			BulletController.Instance.DestroyBullet(BulletInfo.BulletEntityId, summonChild: false);
			return;
		}
		moveInfo.BulletSpeedRatio = 1f;
		BaseSkillComponent attackerSkillComp = BulletInfo.AttackerSkillComp;
		BaseActorComponent? targetActorComp = BulletInfo.TargetActorComp;
		if (targetActorComp != null && ((EntityComponent)targetActorComp).Valid && attackerSkillComp != null && ((EntityComponent)attackerSkillComp).Valid && (BulletInfo.BulletInitParams.CreateSource == EBulletCreateSource.Skill || attackerSkillComp.CurrentSkill != null) && attackerSkillComp.SkillTargetSocket != "")
		{
			BulletInfo.SkillBoneName = FNameUtil.GetDynamicFName(attackerSkillComp.SkillTargetSocket);
		}
		moveInfo.BulletSpeed = move.Speed;
		moveInfo.ObstaclesOffset.FromUeVector(obstacle.Center);
		OnStartBaseLocation();
		OnStartSpeedRotator();
		BulletDataBase bulletDataBase = bulletDataMain.Base;
		BulletDataAimed aimed = bulletDataMain.Aimed;
		if (!bulletDataBase.StickGround && aimed.AimedCtrlDir)
		{
			if (bulletInitParams.FromRemote)
			{
				Rotator beginSpeedRotator = moveInfo.BeginSpeedRotator;
				FTransformDouble value = bulletInitParams.InitialTransform.Value;
				FRotator val = value.Rotator();
				beginSpeedRotator.FromUeRotator(ref val);
			}
			else
			{
				BulletAimedToward(moveInfo.BeginSpeedRotator);
			}
			BulletInfo.SetActorRotation(moveInfo.BeginSpeedRotator);
		}
		CharacterMoveComponent? attackerMoveComp = BulletInfo.AttackerMoveComp;
		int num;
		if (attackerMoveComp == null)
		{
			num = 1;
		}
		else
		{
			num = (attackerMoveComp.IsStandardGravity ? 1 : 0);
			if (num == 0)
			{
				OnStartStickGround();
				goto IL_024d;
			}
		}
		OnStartStickGroundStandard();
		goto IL_024d;
		IL_024d:
		OnStartAround();
		if (num != 0)
		{
			OnStartParabolaStandard();
		}
		else
		{
			OnStartParabola();
		}
		OnStartMovingPlatform();
		if (move.TrackParams.Length != 0)
		{
			Vector val2 = move.TrackParams[0];
			moveInfo.MinFollowHeight = val2.Y;
			moveInfo.SpeedFollowTarget = val2.X;
			if (val2.Z > 0.0)
			{
				moveInfo.FollowTargetBottom = false;
			}
		}
		moveInfo.LastFramePosition.FromUeVector(BulletInfo.GetActorLocation());
		moveInfo.FollowBoneBulletRotator.FromUeRotator(BulletInfo.GetActorRotation());
		BulletInfo.ApplyCacheLocationAndRotation();
	}

	private USkeletalMeshComponent? FindSkeletalMeshComponent(BaseActorComponent characterActor, string nameComponent)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (nameComponent != "None")
		{
			AActor? owner = characterActor.Owner;
			TArray<UActorComponent> val = ((owner != null) ? owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
			int num = val?.Num() ?? 0;
			for (int i = 0; i < num; i++)
			{
				UActorComponent val2 = val.Get(i);
				if (val2 != null && ((UnrealObject)val2).IsValid() && ((UnrealUObject)val2).GetName() == nameComponent)
				{
					return (USkeletalMeshComponent?)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
				}
			}
		}
		return characterActor.SkeletalMesh;
	}

	private void OnStartAttachToBone(BaseActorComponent target)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMove move = Data.Move;
		if (move.FollowType == EBulletFollowType.跟随骨骼)
		{
			BulletInfo bulletInfo = BulletInfo;
			USkeletalMeshComponent parent = FindSkeletalMeshComponent((target != null && ((EntityComponent)target).Valid) ? target : bulletInfo.AttackerActorComp, move.SkeletonComponentName);
			if (move.IsLockScale)
			{
				bulletInfo.Actor.RootComponent.SetAbsolute(false, false, true);
			}
			bulletInfo.ApplyCacheLocationAndRotation();
			bulletInfo.ActorComponent.SetAttachToComponent((USceneComponent?)(object)parent, move.BoneName, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: true);
			bulletInfo.InitPosition.FromUeVector(bulletInfo.ActorComponent.ActorLocationProxy);
		}
		else if (move.FollowType == EBulletFollowType.跟随骨骼位置旋转)
		{
			BulletInfo bulletInfo2 = BulletInfo;
			USkeletalMeshComponent parent2 = FindSkeletalMeshComponent((target != null && ((EntityComponent)target).Valid) ? target : bulletInfo2.AttackerActorComp, move.SkeletonComponentName);
			if (move.IsLockScale)
			{
				bulletInfo2.Actor.RootComponent.SetAbsolute(false, false, true);
			}
			bulletInfo2.ApplyCacheLocationAndRotation();
			bulletInfo2.ActorComponent.SetAttachToComponent((USceneComponent?)(object)parent2, move.BoneName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: true);
			FHitResult val = new FHitResult();
			bulletInfo2.Actor.D_K2_SetActorRelativeLocation(bulletInfo2.BornLocationOffset.ToUeVector(false), false, ref val, false);
			FHitResult val2 = new FHitResult();
			bulletInfo2.Actor.K2_SetActorRelativeRotation(Rotator.ZeroRotator, false, ref val2, true);
			bulletInfo2.InitPosition.FromUeVector(bulletInfo2.ActorComponent.ActorLocationProxy);
		}
	}

	private void OnStartBaseLocation()
	{
		BulletInfo bulletInfo = BulletInfo;
		switch (Data.Base.BornPositionStandard)
		{
		case EPositionStandard.发射者位置:
			OnStartBaseLocationOwner(bulletInfo.AttackerActorComp);
			break;
		case EPositionStandard.技能目标位置:
		{
			EntityHandle? baseTransformEntity2 = bulletInfo.BaseTransformEntity;
			object actorComp2;
			if (baseTransformEntity2 == null)
			{
				actorComp2 = null;
			}
			else
			{
				WorldEntity? entity2 = baseTransformEntity2.Entity;
				actorComp2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
			}
			OnStartBaseLocationSkillTarget((BaseActorComponent?)actorComp2, baseOnTargetActor: false);
			break;
		}
		case EPositionStandard.技能目标位置和朝向:
		{
			EntityHandle? baseTransformEntity = bulletInfo.BaseTransformEntity;
			object actorComp;
			if (baseTransformEntity == null)
			{
				actorComp = null;
			}
			else
			{
				WorldEntity? entity = baseTransformEntity.Entity;
				actorComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			}
			OnStartBaseLocationSkillTarget((BaseActorComponent?)actorComp, baseOnTargetActor: true);
			break;
		}
		case EPositionStandard.攻击者锁定目标位置:
		case EPositionStandard.自定义目标:
		case EPositionStandard.父子弹受击者:
		case EPositionStandard.父子弹目标:
		case EPositionStandard.前台角色锁定目标:
		case EPositionStandard.伴生物:
			OnStartBaseLocationByEntity(bulletInfo.BaseTransformEntity);
			break;
		case EPositionStandard.伴生物位置和朝向:
			OnStartBaseLocationByEntity(bulletInfo.BaseTransformEntity, baseOnTarget: true);
			break;
		case EPositionStandard.父子弹或外部位置:
			OnStartBaseLocationParent(bulletInfo);
			break;
		case EPositionStandard.世界位置:
			OnStartStandardLocation(MathUtils.Instance.DefaultTransformProxy);
			break;
		case EPositionStandard.队伍角色:
			OnStartBaseLocationCurrentRole();
			break;
		}
		if (BulletConstant.Instance.OpenMoveLog)
		{
			BulletInfo? bulletInfo2 = BulletInfo;
			(string, object) reference = ("Location", BulletInfo?.GetActorLocation());
			BulletLog.Info(gasDebug: false, (ELogAuthor)21, null, "BulletActionInitMove OnStartBaseLocation", bulletInfo2, new ReadOnlySpan<(string, object)>(in reference));
		}
	}

	private void OnStartBaseLocationOwner(BaseActorComponent attackerActorComp)
	{
		OnStartStandardLocation(null);
		OnStartAttachToBone(attackerActorComp);
	}

	private void OnStartBaseLocationSkillTarget(BaseActorComponent? actorComp, bool baseOnTargetActor)
	{
		Transform tempTransform = BulletMoveInfo.TempTransform1;
		InitPositionTarget(actorComp, tempTransform, baseOnTarget: false, baseOnTargetActor);
		OnStartStandardLocation(tempTransform);
		if (actorComp?.Owner is ABaseCharacter)
		{
			OnStartAttachToBone(actorComp);
		}
	}

	private void OnStartBaseLocationByEntity(EntityHandle? baseTransformEntity, bool baseOnTarget = false)
	{
		Transform tempTransform = BulletMoveInfo.TempTransform1;
		object obj;
		if (baseTransformEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = baseTransformEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
		if (baseActorComponent?.Owner is ABaseCharacter)
		{
			InitPositionTarget(baseActorComponent, tempTransform, baseOnTarget);
			AttackerActorComp = baseActorComponent;
			if (baseOnTarget)
			{
				OnStartStandardLocationBaseOnTarget(tempTransform);
			}
			else
			{
				OnStartStandardLocation(tempTransform);
			}
			OnStartAttachToBone(baseActorComponent);
		}
		else
		{
			InitPositionTarget(baseActorComponent, tempTransform);
			OnStartStandardLocation(tempTransform);
		}
	}

	private void OnStartBaseLocationParent(BulletInfo bulletInfo)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (Data.Move.FollowType == EBulletFollowType.跟随父子弹特效骨骼)
		{
			OnAttachParentEffectSkeleton(bulletInfo);
			return;
		}
		Transform tempTransform = BulletMoveInfo.TempTransform1;
		BulletInitParams bulletInitParams = bulletInfo.BulletInitParams;
		BulletDataBase bulletDataBase = Data.Base;
		Vector val = BulletPool.CreateVector();
		FTransformDouble value = bulletInitParams.InitialTransform.Value;
		tempTransform.FromUeTransform(ref value);
		val.FromUeVector(tempTransform.GetLocation());
		if (val.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			OnStartStandardLocation(tempTransform);
		}
		else
		{
			if (!bulletInfo.BulletInitParams.FromRemote)
			{
				Vector bornPositionRandom = bulletDataBase.BornPositionRandom;
				Vector val2 = BulletPool.CreateVector(needReset: true);
				if (!bornPositionRandom.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
				{
					val2.X = GetRandom((float)bornPositionRandom.X);
					val2.Y = GetRandom((float)bornPositionRandom.Y);
					val2.Z = GetRandom((float)bornPositionRandom.Z);
				}
				if (!bulletInfo.BornLocationOffset.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
				{
					val2.AdditionEqual(bulletInfo.BornLocationOffset);
				}
				if (!val2.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
				{
					tempTransform.TransformPosition(val2, val);
				}
				BulletPool.RecycleVector(val2);
			}
			bulletInfo.SetActorLocation(val);
			bulletInfo.InitPosition.FromUeVector(val);
		}
		BulletPool.RecycleVector(val);
	}

	private void OnAttachParentEffectSkeleton(BulletInfo bulletInfo)
	{
		BulletEntity bulletEntityById = BulletModel.Instance.GetBulletEntityById(bulletInfo.ParentEntityId);
		if (bulletEntityById == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", bulletInfo.BulletEntityId);
			buffer[1] = ("BulletRowName", bulletInfo.BulletRowName);
			buffer[2] = ("ParentEntityId", bulletInfo.ParentEntityId);
			instance.Warn((ELogModule)4, (ELogAuthor)17, "子弹为跟随父子弹特效骨骼，但是找不到父子弹", (ReadOnlySpan<(string, object)>)buffer);
			OnStartStandardLocation(null);
			return;
		}
		BulletInfo bulletInfo2 = bulletEntityById.GetBulletInfo();
		bulletInfo.ParentEffect = bulletInfo2.EffectInfo.Effect;
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(bulletInfo.ParentEffect);
		if (sureEffectActor != null)
		{
			if (BulletUtil.AttachParentEffectSkeleton(bulletInfo, sureEffectActor, bulletInfo.ParentEffect))
			{
				bulletInfo.InitPosition.FromUeVector(bulletInfo.ActorComponent.ActorLocationProxy);
			}
		}
		else
		{
			Vector lastFramePosition = bulletInfo2.MoveInfo.LastFramePosition;
			bulletInfo.SetActorLocation(lastFramePosition);
			bulletInfo.InitPosition.FromUeVector(lastFramePosition);
			BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.Child);
		}
	}

	private void OnStartBaseLocationCurrentRole()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent currentRole = BulletUtil.GetCurrentRole(BulletInfo);
		Transform tempTransform = BulletMoveInfo.TempTransform1;
		FTransformDouble actorTransform = currentRole.ActorTransform;
		tempTransform.FromUeTransform(ref actorTransform);
		AttackerActorComp = currentRole;
		OnStartStandardLocation(tempTransform);
		OnStartAttachToBone(currentRole);
	}

	private void OnStartStandardLocationBaseOnTarget(Transform standardTransform)
	{
		BulletInfo bulletInfo = BulletInfo;
		BulletDataBase bulletDataBase = Data.Base;
		Vector val = BulletPool.CreateVector();
		Vector bornPositionRandom = bulletDataBase.BornPositionRandom;
		if (bornPositionRandom.Equality(Vector.ZeroVectorProxy))
		{
			val.FromUeVector(bulletInfo.BornLocationOffset);
		}
		else
		{
			if (bulletInfo.BulletInitParams.FromRemote)
			{
				val.FromUeVector(bulletInfo.RandomPosOffset);
			}
			else
			{
				val.X = GetRandom((float)bornPositionRandom.X);
				val.Y = GetRandom((float)bornPositionRandom.Y);
				val.Z = GetRandom((float)bornPositionRandom.Z);
				bulletInfo.RandomPosOffset.FromUeVector(val);
			}
			val.AdditionEqual(bulletInfo.BornLocationOffset);
		}
		Vector val2 = BulletPool.CreateVector();
		standardTransform.TransformPosition(val, val2);
		bulletInfo.SetActorLocation(val2);
		bulletInfo.InitPosition.FromUeVector(val2);
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val2);
	}

	private void OnStartStandardLocation(Transform? standardTransform)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		BulletDataBase bulletDataBase = Data.Base;
		BulletDataMove move = Data.Move;
		Vector bornPositionRandom = bulletDataBase.BornPositionRandom;
		BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
		Vector val = BulletPool.CreateVector();
		if (bornPositionRandom.Equality(Vector.ZeroVectorProxy))
		{
			val.FromUeVector(bulletInfo.BornLocationOffset);
		}
		else
		{
			if (bulletInfo.BulletInitParams.FromRemote)
			{
				val.FromUeVector(bulletInfo.RandomPosOffset);
			}
			else
			{
				val.X = GetRandom((float)bornPositionRandom.X);
				val.Y = GetRandom((float)bornPositionRandom.Y);
				val.Z = GetRandom((float)bornPositionRandom.Z);
				bulletInfo.RandomPosOffset.FromUeVector(val);
			}
			val.AdditionEqual(bulletInfo.BornLocationOffset);
		}
		Vector val2 = BulletPool.CreateVector();
		Vector val3 = BulletPool.CreateVector();
		if (FNameUtil.IsNothing(move.BoneName) || AttackerMeshComp == null)
		{
			if (bulletDataBase.BornPositionStandard == EPositionStandard.发射者位置)
			{
				val.Z -= (double)attackerActorComp.ScaledHalfHeight;
			}
			if (standardTransform == null)
			{
				Transform tempTransform = BulletMoveInfo.TempTransform1;
				tempTransform.SetRotation((IQuat)(object)attackerActorComp.ActorQuatProxy);
				tempTransform.SetLocation((IVector)(object)attackerActorComp.ActorLocationProxy);
				tempTransform.SetScale3D((IVector)(object)attackerActorComp.ActorScaleProxy);
				tempTransform.TransformPosition(val, val2);
			}
			else
			{
				standardTransform.TransformPosition(val, val2);
			}
		}
		else
		{
			Transform socketTransform = moveInfo.SocketTransform;
			FTransformDouble val4 = ((USceneComponent)AttackerMeshComp).D_GetSocketTransform(move.BoneName, (ERelativeTransformSpace)0);
			socketTransform.FromUeTransform(ref val4);
			val2.FromUeVector(moveInfo.SocketTransform.GetLocation());
			attackerActorComp.ActorQuatProxy.RotateVector(val, val3);
			val2.AdditionEqual(val3);
		}
		bulletInfo.SetActorLocation(val2);
		bulletInfo.InitPosition.FromUeVector(val2);
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val2);
		BulletPool.RecycleVector(val3);
	}

	private void InitPositionTarget(BaseActorComponent? target, Transform outTransform, bool baseOnTarget = false, bool baseOnTargetActor = false)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
		if (target != null && ((EntityComponent)target).Valid)
		{
			if (baseOnTargetActor)
			{
				FTransformDouble actorTransform = target.ActorTransform;
				outTransform.FromUeTransform(ref actorTransform);
			}
			else
			{
				FTransformDouble socketTransform = target.GetSocketTransform(bulletInfo.SkillBoneName ?? FName.NAME_None);
				outTransform.SetRotation((IQuat)(object)socketTransform.GetRotation());
				outTransform.SetLocation((IVector)(object)socketTransform.GetLocation());
				outTransform.SetScale3D((IVector)(object)Vector.OneVectorProxy);
			}
			Vector val = BulletPool.CreateVector();
			val.FromUeVector(outTransform.GetLocation());
			ClampDistance(val, hasValidTarget: true);
			outTransform.SetLocation((IVector)(object)val);
			BulletPool.RecycleVector(val);
		}
		else
		{
			if (baseOnTarget)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "出生位置需要完全基于目标, 但是目标不存在", new ReadOnlySpan<(string, object)>(("子弹ID", (object)bulletInfo.BulletRowName)));
			}
			outTransform.Reset();
			Vector val2 = BulletPool.CreateVector();
			FVectorDouble actorLocation = attackerActorComp.ActorLocation;
			val2.FromUeVector(ref actorLocation);
			ClampDistance(val2, hasValidTarget: false);
			outTransform.SetLocation((IVector)(object)val2);
			BulletPool.RecycleVector(val2);
		}
		if (!baseOnTarget && !baseOnTargetActor)
		{
			outTransform.SetRotation((IQuat)(object)attackerActorComp.ActorQuatProxy);
		}
	}

	private void ClampDistance(Vector standardLocation, bool hasValidTarget)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletDataBase bulletDataBase = bulletInfo.BulletDataMain.Base;
		BaseLocationOutLimit = false;
		double num = bulletDataBase.BornDistLimit.Y;
		if (num <= 0.0)
		{
			num = 15000.0;
		}
		Vector actorLocationProxy = bulletInfo.AttackerActorComp.ActorLocationProxy;
		Vector val = BulletPool.CreateVector();
		val.FromUeVector(standardLocation);
		double num2 = Vector.Dist(val, actorLocationProxy);
		if (num2 > num)
		{
			BaseLocationOutLimit = true;
			val.SubtractionEqual(actorLocationProxy);
			val.Normalize(9.99999993922529E-09);
			val.MultiplyEqual(num);
			val.Addition(actorLocationProxy, standardLocation);
		}
		else
		{
			double x = bulletDataBase.BornDistLimit.X;
			if (hasValidTarget)
			{
				if (num2 < x)
				{
					BaseLocationOutLimit = true;
					val.SubtractionEqual(actorLocationProxy);
					val.Normalize(9.99999993922529E-09);
					val.MultiplyEqual(x);
					val.Addition(actorLocationProxy, standardLocation);
				}
			}
			else
			{
				double z = bulletDataBase.BornDistLimit.Z;
				if (z > 0.0)
				{
					BaseLocationOutLimit = true;
					FVectorDouble actorForward = bulletInfo.AttackerActorComp.ActorForward;
					val.FromUeVector(ref actorForward);
					val.MultiplyEqual(z);
					val.Addition(actorLocationProxy, standardLocation);
				}
			}
		}
		BulletPool.RecycleVector(val);
	}

	private void BulletAimedToward(Rotator outRotator)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletDataAimed aimed = BulletInfo.BulletDataMain.Aimed;
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		Vector val = BulletPool.CreateVector();
		Vector val2 = BulletPool.CreateVector();
		Vector val3 = BulletPool.CreateVector();
		Vector val4 = BulletPool.CreateVector();
		FVectorDouble val5 = characterCameraManager.D_GetCameraLocation();
		val.FromUeVector(ref val5);
		FVector actorForwardVector = ((AActor)characterCameraManager).GetActorForwardVector();
		val2.FromUeVector(ref actorForwardVector);
		val2.MultiplyEqual((double)aimed.DistLimit);
		val2.AdditionEqual(val);
		if (bulletInfo.MoveInfo.AimedLineTraceElement == null)
		{
			bulletInfo.MoveInfo.AimedLineTraceElement = BulletTraceElementPool.GetTraceLineElement(BulletModel.Instance.ObjectTypeTakeAim, bulletInfo.AttackerId, bulletInfo.CollisionInfo.IgnoreQueries);
		}
		UTraceLineElement aimedLineTraceElement = bulletInfo.MoveInfo.AimedLineTraceElement;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)aimedLineTraceElement, (IVector)(object)val.ToUeVectorOld());
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)aimedLineTraceElement, (IVector)(object)val2);
		bool flag = TraceElementCommon.Instance.LineTrace(aimedLineTraceElement, "BulletMoveAimedToward");
		int num = -1;
		if (flag)
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)aimedLineTraceElement).HitResult;
			int hitCount = hitResult.GetHitCount();
			Vector val6 = BulletPool.CreateVector();
			Vector val7 = BulletPool.CreateVector();
			actorForwardVector = ((AActor)characterCameraManager).GetActorForwardVector();
			val7.FromUeVector(ref actorForwardVector);
			for (int i = 0; i < hitCount; i++)
			{
				if (BulletConstant.Instance.OpenMoveLog)
				{
					hitResult.Actors.Get(i);
				}
				TWeakObjectPtr<UPrimitiveComponent> val8 = hitResult.Components.Get(i);
				UPrimitiveComponent val9 = val8.Get();
				FName val10 = (FName)((val9 != null && ((UnrealObject)val9).IsValid()) ? val8.Get().GetCollisionProfileName() : new FName());
				if (!(BulletConstant.Instance.ProfileNameWater != val10))
				{
					continue;
				}
				TraceElementCommon.Instance.GetHitLocation(hitResult, i, (IVector)(object)val3);
				val6.FromUeVector(val3);
				val6.SubtractionEqual(bulletInfo.GetActorLocation());
				val6.Normalize(9.99999993922529E-09);
				if (!(Vector.DotProduct(val7, val6) > 0.0))
				{
					continue;
				}
				Nullable val11 = hitResult.Actors?.Get(i);
				if (val11.HasValue && val11.GetValueOrDefault().IsValid(false, false))
				{
					Nullable val12 = val11;
					EntityHandle? entityByActor = ActorUtils.GetEntityByActor(val12.HasValue ? TWeakObjectPtr<AActor>.op_Implicit(val12.GetValueOrDefault()) : null, showLog: false);
					object obj;
					if (entityByActor == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity = entityByActor.Entity;
						obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
					}
					CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
					if (characterActorComponent == null || BulletUtil.AttackedCondition(bulletInfo, characterActorComponent))
					{
						num = i;
						break;
					}
				}
			}
			BulletPool.RecycleVector(val6);
			BulletPool.RecycleVector(val7);
		}
		if (BulletConstant.Instance.OpenMoveLog)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, (num < 0) ? val2.ToUeVector(false) : val3.ToUeVector(false), 10f, 10, (Nullable)ColorUtils.LinearGreen, 10f, 0f);
		}
		val4.FromUeVector(bulletInfo.GetActorLocation());
		Vector val13 = ((num < 0) ? val2 : val3);
		val4.SubtractionEqual(val13);
		val4.MultiplyEqual(-1.0);
		actorForwardVector = bulletInfo.GetActorLocation().ToUeVectorOld();
		FVector val14 = val13.ToUeVectorOld();
		FRotator val15 = UKismetMathLibrary.FindLookAtRotation(ref actorForwardVector, ref val14);
		outRotator.FromUeRotator(ref val15);
		Vector val16 = bulletInfo.AttackerActorComp?.ActorForwardProxy;
		if (val16 != null)
		{
			val16.Normalize(9.999999747378752E-05);
		}
		val4.Normalize(9.999999747378752E-05);
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val2);
		BulletPool.RecycleVector(val3);
		BulletPool.RecycleVector(val4);
	}

	private void OnStartSpeedRotator()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		BeginSpeedRotatorPending = false;
		BulletDataAimed aimed = Data.Aimed;
		BulletDataMove move = Data.Move;
		if (!aimed.AimedCtrlDir && move.FollowType != EBulletFollowType.跟随骨骼位置旋转 && move.Trajectory != EMoveTrajectory.角度限制抛物线子弹 && move.Trajectory != EMoveTrajectory.时间限制抛物线子弹)
		{
			BulletInfo? bulletInfo = BulletInfo;
			BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
			BulletDataBase bulletDataBase = Data.Base;
			GetBeginSpeedRotator(moveInfo.BeginSpeedRotator);
			Rotator val = BulletPool.CreateRotator();
			if (!move.InitVelocityRot.IsNearlyZero())
			{
				val.FromUeRotator(moveInfo.BeginSpeedRotator);
				MathUtils.Instance.ComposeRotator(move.InitVelocityRot, val, (object)moveInfo.BeginSpeedRotator);
			}
			Nullable beginRotatorOffset = bulletInfo.BulletInitParams.BeginRotatorOffset;
			if (beginRotatorOffset.HasValue)
			{
				Rotator val2 = BulletPool.CreateRotator();
				FRotator value = beginRotatorOffset.Value;
				val2.FromUeRotator(ref value);
				val.FromUeRotator(moveInfo.BeginSpeedRotator);
				MathUtils.Instance.ComposeRotator(val2, val, (object)moveInfo.BeginSpeedRotator);
				BulletPool.RecycleRotator(val2);
			}
			if (bulletDataBase.StickGround && !bulletDataBase.IgnoreGradient)
			{
				BeginSpeedRotatorPending = true;
				BulletPool.RecycleRotator(val);
			}
			else
			{
				BulletPool.RecycleRotator(val);
				ApplyBeginSpeedRotator();
			}
		}
	}

	private void ApplyBeginSpeedRotator()
	{
		BeginSpeedRotatorPending = false;
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		BulletDataBase bulletDataBase = Data.Base;
		BulletDataMove move = Data.Move;
		if (!bulletDataBase.Rotator.IsNearlyZero())
		{
			bulletInfo.IsCollisionRelativeRotationModify = true;
		}
		if (!move.InitVelocityDirRandom.IsZero())
		{
			RandomBeginSpeedRotator(moveInfo.BeginSpeedRotator, move.InitVelocityDirRandom);
		}
		BulletUtil.ClampBeginRotator(bulletInfo);
		bulletInfo.SetActorRotation(moveInfo.BeginSpeedRotator);
		if (BulletConstant.Instance.OpenMoveLog)
		{
			BulletLog.Info(false, (ELogAuthor)21, null, "BulletActionInitMove OnStartSpeedRotator", BulletInfo, ("Rot", (object)bulletInfo.GetActorRotation()));
		}
	}

	private bool IsStickGroundAngleOverLimit(Vector groundNormal, Vector up)
	{
		float stickGroundAngleLimit = Data.Base.StickGroundAngleLimit;
		if (stickGroundAngleLimit <= 0f || stickGroundAngleLimit >= 180f)
		{
			return false;
		}
		return groundNormal.DotProduct(up) < Math.Cos(stickGroundAngleLimit * ((float)Math.PI / 180f));
	}

	private void RandomBeginSpeedRotator(Rotator beginRotator, Vector randomConfig)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (randomConfig.X > 0.0)
		{
			Vector val = BulletPool.CreateVector();
			if (BulletInfo.BulletInitParams.FromRemote)
			{
				val.FromUeVector(BulletInfo.RandomInitSpeedOffset);
			}
			else
			{
				FVector val2 = UKismetMathLibrary.RandomUnitVectorInConeInDegrees(Vector.ForwardVector, (float)randomConfig.X);
				val.FromUeVector(ref val2);
				BulletInfo.RandomInitSpeedOffset.FromUeVector(val);
			}
			beginRotator.Quaternion((Quat)null).RotateVector(val, val);
			MathUtils.Instance.VectorToRotator((IVector)(object)val, (IRotator)(object)beginRotator);
			BulletPool.RecycleVector(val);
		}
		else if (randomConfig.Y > 0.0 || randomConfig.Z > 0.0)
		{
			Rotator val3 = BulletPool.CreateRotator();
			BulletInfo? bulletInfo = BulletInfo;
			if (bulletInfo != null && bulletInfo.BulletInitParams.FromRemote)
			{
				val3.Set((float)BulletInfo.RandomInitSpeedOffset.Y, (float)BulletInfo.RandomInitSpeedOffset.Z, 0f);
			}
			else
			{
				float random = GetRandom((float)randomConfig.Y);
				float random2 = GetRandom((float)randomConfig.Z);
				val3.Set(random, random2, 0f);
				BulletInfo.RandomInitSpeedOffset.Set(0.0, (double)random, (double)random2);
			}
			Rotator val4 = BulletPool.CreateRotator();
			val4.FromUeRotator(beginRotator);
			MathUtils.Instance.ComposeRotator(val3, val4, (object)beginRotator);
			BulletPool.RecycleRotator(val3);
			BulletPool.RecycleRotator(val4);
		}
	}

	private float GetRandom(float inValue)
	{
		if (inValue == 0f)
		{
			return 0f;
		}
		return (float)(new Random().NextDouble() * (double)inValue);
	}

	private void GetBeginSpeedRotator(Rotator outRotator)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		BulletDataMove move = Data.Move;
		string initVelocityDirParam = move.InitVelocityDirParam;
		FTransformDouble value;
		switch (move.InitVelocityDirStandard)
		{
		case EInitialVelocityDirection.默认:
		{
			if (FNameUtil.IsEmpty((Nullable)move.BoneName) || move.FollowType == EBulletFollowType.跟随骨骼)
			{
				outRotator.FromUeRotator(bulletInfo.AttackerActorComp.ActorRotationProxy);
				return;
			}
			moveInfo.SocketTransform.GetRotation().Rotator(outRotator);
			Vector followSkeletonRotLimit = move.FollowSkeletonRotLimit;
			Rotator actorRotation2 = bulletInfo.GetActorRotation();
			if (followSkeletonRotLimit.X >= 1.0)
			{
				outRotator.Roll = actorRotation2.Roll;
			}
			if (followSkeletonRotLimit.Y >= 1.0)
			{
				outRotator.Pitch = actorRotation2.Pitch;
			}
			if (followSkeletonRotLimit.Z >= 1.0)
			{
				outRotator.Yaw = bulletInfo.AttackerActorComp.ActorRotationProxy.Yaw;
			}
			return;
		}
		case EInitialVelocityDirection.父子弹方向:
		{
			value = bulletInfo.TransformCreate.Value;
			FRotator val2 = value.Rotator();
			if (!Rotator.ZeroRotatorProxy.Equals2((IRotator)(object)val2, 0.0001f))
			{
				outRotator.FromUeRotator(ref val2);
				return;
			}
			break;
		}
		case EInitialVelocityDirection.面向发射者:
		{
			BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
			if (attackerActorComp != null)
			{
				val = attackerActorComp.GetSocketLocation(FNameUtil.GetDynamicFName(initVelocityDirParam) ?? FName.NAME_None);
				CharacterMoveComponent? attackerMoveComp3 = bulletInfo.AttackerMoveComp;
				FRotator val4;
				if (attackerMoveComp3 != null && !attackerMoveComp3.IsStandardGravity)
				{
					Vector actorLocation2 = bulletInfo.GetActorLocation();
					FVectorDouble value3 = val.Value;
					bool initVelocityKeepUp2 = move.InitVelocityKeepUp;
					CharacterMoveComponent? attackerMoveComp4 = bulletInfo.AttackerMoveComp;
					val4 = BulletUtil.FindLookAtRotDouble(actorLocation2, value3, initVelocityKeepUp2, (attackerMoveComp4 != null) ? attackerMoveComp4.GravityUp.ToUeVector(false) : Vector.UpVectorDouble);
				}
				else
				{
					val4 = BulletUtil.FindLookAtRotDoubleStandard(bulletInfo.GetActorLocation(), val.Value, move.InitVelocityKeepUp);
				}
				FRotator actorRotation = val4;
				outRotator.FromUeRotator(ref actorRotation);
				return;
			}
			break;
		}
		case EInitialVelocityDirection.面向目标:
		{
			val = BulletUtil.GetTargetLocation(bulletInfo.TargetActorComp, StringUtils.IsNothing(initVelocityDirParam) ? (bulletInfo.SkillBoneName ?? FName.NAME_None) : (FNameUtil.GetDynamicFName(initVelocityDirParam) ?? FName.NAME_None), bulletInfo);
			if (!val.HasValue)
			{
				outRotator.FromUeRotator(bulletInfo.AttackerActorComp.ActorRotationProxy);
				return;
			}
			CharacterMoveComponent? attackerMoveComp7 = bulletInfo.AttackerMoveComp;
			FRotator val6;
			if (attackerMoveComp7 != null && !attackerMoveComp7.IsStandardGravity)
			{
				Vector actorLocation4 = bulletInfo.GetActorLocation();
				FVectorDouble value5 = val.Value;
				bool initVelocityKeepUp4 = move.InitVelocityKeepUp;
				CharacterMoveComponent? attackerMoveComp8 = bulletInfo.AttackerMoveComp;
				val6 = BulletUtil.FindLookAtRotDouble(actorLocation4, value5, initVelocityKeepUp4, (attackerMoveComp8 != null) ? attackerMoveComp8.GravityUp.ToUeVector(false) : Vector.UpVectorDouble);
			}
			else
			{
				val6 = BulletUtil.FindLookAtRotDoubleStandard(bulletInfo.GetActorLocation(), val.Value, move.InitVelocityKeepUp);
			}
			FRotator actorRotation = val6;
			outRotator.FromUeRotator(ref actorRotation);
			return;
		}
		case EInitialVelocityDirection.跟随骨骼默认朝向:
			outRotator.FromUeRotator(bulletInfo.GetActorRotation());
			return;
		case EInitialVelocityDirection.面向发射者锁定目标:
		case EInitialVelocityDirection.面向自定义目标:
		case EInitialVelocityDirection.父子弹受击者:
		case EInitialVelocityDirection.父子弹目标:
		case EInitialVelocityDirection.前台角色锁定目标:
		case EInitialVelocityDirection.伴生物:
		case EInitialVelocityDirection.面向父子弹位置:
		{
			BaseActorComponent baseVelocityTarget2 = bulletInfo.GetBaseVelocityTarget();
			if (baseVelocityTarget2 != null && ((EntityComponent)baseVelocityTarget2).Valid)
			{
				val = baseVelocityTarget2.GetSocketLocation(FNameUtil.GetDynamicFName(initVelocityDirParam) ?? FName.NAME_None);
				CharacterMoveComponent? attackerMoveComp5 = bulletInfo.AttackerMoveComp;
				FRotator val5;
				if (attackerMoveComp5 != null && !attackerMoveComp5.IsStandardGravity)
				{
					Vector actorLocation3 = bulletInfo.GetActorLocation();
					FVectorDouble value4 = val.Value;
					bool initVelocityKeepUp3 = move.InitVelocityKeepUp;
					CharacterMoveComponent? attackerMoveComp6 = bulletInfo.AttackerMoveComp;
					val5 = BulletUtil.FindLookAtRotDouble(actorLocation3, value4, initVelocityKeepUp3, (attackerMoveComp6 != null) ? attackerMoveComp6.GravityUp.ToUeVector(false) : Vector.UpVectorDouble);
				}
				else
				{
					val5 = BulletUtil.FindLookAtRotDoubleStandard(bulletInfo.GetActorLocation(), val.Value, move.InitVelocityKeepUp);
				}
				FRotator actorRotation = val5;
				outRotator.FromUeRotator(ref actorRotation);
			}
			else
			{
				outRotator.FromUeRotator(bulletInfo.AttackerActorComp.ActorRotationProxy);
			}
			return;
		}
		case EInitialVelocityDirection.伴生物朝向:
		{
			BaseActorComponent baseVelocityTarget3 = bulletInfo.GetBaseVelocityTarget();
			if (baseVelocityTarget3 != null && ((EntityComponent)baseVelocityTarget3).Valid)
			{
				outRotator.FromUeRotator(baseVelocityTarget3.ActorRotationProxy);
			}
			else
			{
				outRotator.FromUeRotator(bulletInfo.AttackerActorComp.ActorRotationProxy);
			}
			return;
		}
		case EInitialVelocityDirection.队伍角色:
		{
			CharacterActorComponent currentRole = BulletUtil.GetCurrentRole(BulletInfo);
			if (currentRole != null && ((EntityComponent)currentRole).Valid)
			{
				val = currentRole.GetSocketLocation(FNameUtil.GetDynamicFName(initVelocityDirParam) ?? FName.NAME_None);
				CharacterMoveComponent? attackerMoveComp = bulletInfo.AttackerMoveComp;
				FRotator val3;
				if (attackerMoveComp != null && !attackerMoveComp.IsStandardGravity)
				{
					Vector actorLocation = bulletInfo.GetActorLocation();
					FVectorDouble value2 = val.Value;
					bool initVelocityKeepUp = move.InitVelocityKeepUp;
					CharacterMoveComponent? attackerMoveComp2 = bulletInfo.AttackerMoveComp;
					val3 = BulletUtil.FindLookAtRotDouble(actorLocation, value2, initVelocityKeepUp, (attackerMoveComp2 != null) ? attackerMoveComp2.GravityUp.ToUeVector(false) : Vector.UpVectorDouble);
				}
				else
				{
					val3 = BulletUtil.FindLookAtRotDoubleStandard(bulletInfo.GetActorLocation(), val.Value, move.InitVelocityKeepUp);
				}
				FRotator actorRotation = val3;
				outRotator.FromUeRotator(ref actorRotation);
			}
			else
			{
				outRotator.FromUeRotator(bulletInfo.AttackerActorComp.ActorRotationProxy);
			}
			return;
		}
		case EInitialVelocityDirection.世界旋转:
			if (bulletInfo.TransformCreate.HasValue)
			{
				value = bulletInfo.TransformCreate.Value;
				FRotator actorRotation = value.Rotator();
				outRotator.FromUeRotator(ref actorRotation);
				return;
			}
			break;
		case EInitialVelocityDirection.跟随技能目标旋转:
		{
			BaseActorComponent baseVelocityTarget = bulletInfo.GetBaseVelocityTarget();
			if (baseVelocityTarget != null && ((EntityComponent)baseVelocityTarget).Valid)
			{
				FRotator actorRotation = baseVelocityTarget.ActorRotation;
				outRotator.FromUeRotator(ref actorRotation);
				return;
			}
			break;
		}
		}
		outRotator.FromUeRotator(Rotator.ZeroRotatorProxy);
	}

	private void OnStartAround()
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		BulletDataMove move = bulletInfo.BulletDataMain.Move;
		if (move.Trajectory != EMoveTrajectory.围绕中心旋转)
		{
			return;
		}
		Vector[] trackParams = move.TrackParams;
		int num = trackParams.Length;
		Vector val = trackParams[0];
		Vector val2 = ((num > 1) ? trackParams[1] : null);
		Vector val3 = BulletPool.CreateVector();
		float num2 = 0f;
		bool flag = bulletInfo.AttackerMoveComp?.IsStandardGravity ?? true;
		if (move.TrackTarget == EBulletTarget.空 || move.TrackTarget == EBulletTarget.外部传入坐标)
		{
			CharacterActorComponent currentRole = BulletUtil.GetCurrentRole(bulletInfo);
			if (currentRole == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", bulletInfo.BulletEntityId);
				buffer[1] = ("Attacker", bulletInfo.AttackerActorComp.Owner);
				instance.Error((ELogModule)74, (ELogAuthor)21, "围绕中心旋转子弹获取不到当前玩家控制的角色", (ReadOnlySpan<(string, object)>)buffer);
				BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
				BulletPool.RecycleVector(val3);
				return;
			}
			moveInfo.RoundCenter.FromUeVector(bulletInfo.InitPosition);
			if (val2 != null)
			{
				BulletUtil.AroundBulletAxisAndBeginVector(val, val2, moveInfo.RoundOnceAxis, val3, currentRole, flag ? null : bulletInfo.AttackerMoveComp.GravityUp);
			}
			else
			{
				num2 = currentRole.ActorRotation.Yaw;
				val3.FromUeVector(Vector.ForwardVectorProxy);
			}
		}
		else
		{
			BaseActorComponent targetActorComp = bulletInfo.TargetActorComp;
			if (targetActorComp != null && ((EntityComponent)targetActorComp).Valid)
			{
				RoundBulletInitTarget(targetActorComp);
				if (val2 != null)
				{
					BulletUtil.AroundBulletAxisAndBeginVector(val, val2, moveInfo.RoundOnceAxis, val3, targetActorComp, flag ? null : bulletInfo.AttackerMoveComp.GravityUp);
				}
				else
				{
					num2 = targetActorComp.ActorRotation.Yaw;
					FVectorDouble actorForward = targetActorComp.ActorForward;
					val3.FromUeVector(ref actorForward);
				}
			}
			else
			{
				moveInfo.RoundCenter.FromUeVector(bulletInfo.InitPosition);
				if (val2 != null)
				{
					BulletUtil.AroundBulletAxisAndBeginVector(val, val2, moveInfo.RoundOnceAxis, val3, null, flag ? null : bulletInfo.AttackerMoveComp.GravityUp);
				}
				else
				{
					val3.FromUeVector(Vector.ForwardVectorProxy);
				}
			}
		}
		Vector val4 = BulletPool.CreateVector();
		if (num > 1)
		{
			val3.RotateAngleAxis(val.Y, moveInfo.RoundOnceAxis, val4);
			val4.MultiplyEqual(val.X);
			val4.AdditionEqual(moveInfo.RoundCenter);
			bulletInfo.SetActorLocation(val4);
		}
		else
		{
			CharacterMoveComponent? attackerMoveComp = bulletInfo.AttackerMoveComp;
			if (attackerMoveComp == null || attackerMoveComp.IsStandardGravity)
			{
				val3.RotateAngleAxis(val.Y, Vector.UpVectorProxy, val4);
				double num3 = val.Z * 0.01745329238474369;
				val4.Z = (0f - MathF.Sin((float)(((double)num2 + val.Y) * 0.01745329238474369))) * MathF.Tan((float)num3);
				val4.Normalize(9.99999993922529E-09);
				val4.MultiplyEqual(val.X);
				val4.AdditionEqual(moveInfo.RoundCenter);
				bulletInfo.SetActorLocation(val4);
				moveInfo.RoundOnceAxis.Set(0.0, (double)MathF.Sin((float)num3), (double)MathF.Cos((float)num3));
			}
			else
			{
				Vector gravityUp = bulletInfo.AttackerMoveComp.GravityUp;
				val3.RotateAngleAxis(val.Y, gravityUp, val4);
				val4.Normalize(9.99999993922529E-09);
				val4.MultiplyEqual(val.X);
				val4.AdditionEqual(moveInfo.RoundCenter);
				bulletInfo.SetActorLocation(val4);
				Vector val5 = BulletPool.CreateVector();
				Vector.CrossProduct(gravityUp, Vector.ForwardVectorProxy, val5);
				Vector.Lerp(gravityUp, val5, (double)(float)(MathUtils.Instance.Clamp(val.Z, 0.0, 90.0) / 90.0), moveInfo.RoundOnceAxis);
				BulletPool.RecycleVector(val5);
			}
		}
		moveInfo.AroundAngle = (float)val.Y;
		BulletPool.RecycleVector(val3);
		BulletPool.RecycleVector(val4);
	}

	private void RoundBulletInitTarget(BaseActorComponent target)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		bulletInfo.ClearCacheLocationAndRotation();
		bulletInfo.ActorComponent.SetActorTransform(target.ActorTransform);
		Vector roundCenter = moveInfo.RoundCenter;
		FTransformDouble actorTransform = target.ActorTransform;
		FVectorDouble val = bulletInfo.BornLocationOffset.ToUeVector(false);
		FVectorDouble val2 = actorTransform.TransformPosition(ref val);
		roundCenter.FromUeVector(ref val2);
		Vector roundCenterLastLocation = moveInfo.RoundCenterLastLocation;
		val = target.ActorLocation;
		roundCenterLastLocation.FromUeVector(ref val);
	}

	private void OnStartParabola()
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMove move = Data.Move;
		EMoveTrajectory trajectory = move.Trajectory;
		bool flag = trajectory == EMoveTrajectory.时间限制抛物线子弹;
		bool flag2 = trajectory == EMoveTrajectory.角度限制抛物线子弹;
		if (!flag && !flag2)
		{
			return;
		}
		Vector[] trackParams = move.TrackParams;
		if (trackParams == null || trackParams.Length < 2)
		{
			return;
		}
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		double num = 0.0;
		bool flag3 = false;
		double num2 = 0.0;
		Vector val = null;
		double num3 = 0.0;
		if (flag)
		{
			int num4 = 2;
			int num5 = 3;
			Vector val2 = ((trackParams.Length > num4) ? trackParams[num4] : null);
			val = ((trackParams.Length > num5) ? trackParams[num5] : null);
			num3 = trackParams[0].X;
			if (val2 != null)
			{
				num = val2.X;
				flag3 = val2.Z > 0.0;
				num2 = val2.Y;
			}
		}
		else
		{
			int num6 = 1;
			int num7 = 2;
			Vector val3 = ((trackParams.Length > num6) ? trackParams[num6] : null);
			val = ((trackParams.Length > num7) ? trackParams[num7] : null);
			if (val3 != null)
			{
				num = val3.Y;
			}
			num3 = val?.Y ?? trackParams[0].X;
		}
		moveInfo.GravityMoveRotator.Reset();
		BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
		BaseActorComponent? targetActorComp = bulletInfo.TargetActorComp;
		BaseActorComponent baseActorComponent = ((targetActorComp != null && ((EntityComponent)targetActorComp).Valid) ? bulletInfo.TargetActorComp : null);
		Vector val4 = BulletPool.CreateVector();
		Nullable dynamicFName = FNameUtil.GetDynamicFName(move.TrackTargetBlackboardKey);
		Nullable targetLocation = BulletUtil.GetTargetLocation(baseActorComponent, (!FNameUtil.IsNothing(dynamicFName)) ? dynamicFName.Value : (bulletInfo.SkillBoneName ?? FName.NAME_None), bulletInfo);
		Vector val5 = bulletInfo.AttackerMoveComp?.GravityUp ?? Vector.UpVectorProxy;
		if (targetLocation.HasValue)
		{
			if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid && baseActorComponent is CharacterActorComponent)
			{
				FVectorDouble value = targetLocation.Value;
				val4.FromUeVector(ref value);
				double num8 = 0.0;
				if (num != 0.0)
				{
					num8 = (double)((ACharacter)((CharacterActorComponent)baseActorComponent).Actor).CapsuleComponent.CapsuleHalfHeight * num;
				}
				if (flag3)
				{
					Entity entity = ((EntityComponent)baseActorComponent).Entity;
					CharacterMoveComponent characterMoveComponent = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
					if (characterMoveComponent != null)
					{
						num8 -= (double)characterMoveComponent.GetHeightAboveGround();
					}
				}
				Entity? target = bulletInfo.Target;
				BaseMoveComponent baseMoveComponent = ((target != null) ? target.GetComponent<BaseMoveComponent>() : null);
				Vector val6 = BulletPool.CreateVector();
				val6.FromUeVector(baseMoveComponent?.GravityUp ?? Vector.UpVectorProxy);
				val6.MultiplyEqual(num8);
				val4.AdditionEqual(val6);
				BulletPool.RecycleVector(val6);
			}
			else
			{
				FVectorDouble value = targetLocation.Value;
				val4.FromUeVector(ref value);
			}
			Vector val7 = BulletPool.CreateVector();
			switch (move.DestOffsetForward)
			{
			case EBulletDestOffset.发射者朝向:
				val7.FromUeVector(bulletInfo.AttackerActorComp.ActorForwardProxy);
				break;
			case EBulletDestOffset.发射者向目标点:
			{
				Vector val8 = BulletPool.CreateVector();
				val4.Subtraction(bulletInfo.AttackerActorComp.ActorLocationProxy, val8);
				val8.Normalize(9.99999993922529E-09);
				Vector.VectorPlaneProject(val8, val5, val7);
				BulletPool.RecycleVector(val8);
				val7.Normalize(9.99999993922529E-09);
				break;
			}
			case EBulletDestOffset.目标朝向:
				val7.FromUeVector(baseActorComponent.ActorForwardProxy);
				break;
			}
			Vector val9 = BulletPool.CreateVector(needReset: true);
			double x = move.DestOffset.X;
			double y = move.DestOffset.Y;
			double z = move.DestOffset.Z;
			if (y != 0.0)
			{
				Vector val10 = BulletPool.CreateVector();
				Vector.CrossProduct(val5, val7, val10);
				val10.MultiplyEqual(y);
				val9.AdditionEqual(val10);
				BulletPool.RecycleVector(val10);
			}
			if (x != 0.0)
			{
				val7.MultiplyEqual(x);
				val9.AdditionEqual(val7);
			}
			if (z != 0.0)
			{
				Vector val11 = BulletPool.CreateVector();
				val11.FromUeVector(val5);
				val11.MultiplyEqual(z);
				val9.AdditionEqual(val11);
				BulletPool.RecycleVector(val11);
			}
			val4.AdditionEqual(val9);
			BulletPool.RecycleVector(val9);
			BulletPool.RecycleVector(val7);
		}
		else
		{
			val4.FromUeVector(attackerActorComp.ActorForwardProxy);
			val4.MultiplyEqual(num3);
			val4.AdditionEqual(attackerActorComp.ActorLocationProxy);
		}
		Vector val12 = BulletPool.CreateVector();
		val4.Subtraction(bulletInfo.GetActorLocation(), val12);
		val12.Normalize(9.99999993922529E-09);
		Rotator gravityMoveRotator = moveInfo.GravityMoveRotator;
		Vector.VectorPlaneProject(val12, val5, bulletInfo.MoveInfo.GravityMoveForward);
		MathUtils.Instance.LookRotationUpFirst(bulletInfo.MoveInfo.GravityMoveForward, val5, (object)gravityMoveRotator);
		BulletPool.RecycleVector(val12);
		Vector val13 = trackParams[0];
		if (flag)
		{
			Vector val14 = trackParams[1];
			double num9 = ((val14.Z > 0.0) ? val14.Z : 1.0);
			moveInfo.Gravity = ((val13.Z != 0.0) ? ((float)val13.Z) : (-1000f));
			Vector val15 = BulletPool.CreateVector();
			val4.Subtraction(bulletInfo.GetActorLocation(), val15);
			double num10 = Vector.DotProduct(val15, bulletInfo.MoveInfo.GravityMoveForward);
			num10 += num2;
			num10 = Math.Max(num10, val13.X);
			num10 = Math.Min(num10, val13.Y);
			moveInfo.BulletSpeed2D = (float)(num10 / num9);
			double val16 = Vector.DotProduct(val15, val5);
			val16 = Math.Max(val16, val14.X);
			val16 = Math.Min(val16, val14.Y);
			BulletPool.RecycleVector(val15);
			moveInfo.BulletSpeedZ = (float)(val16 / num9 - 0.5 * (double)moveInfo.Gravity * num9);
			moveInfo.BulletSpeed = MathF.Sqrt(MathF.Pow(moveInfo.BulletSpeed2D, 2f) + MathF.Pow(moveInfo.BulletSpeedZ, 2f));
		}
		else
		{
			double x2 = trackParams[1].X;
			moveInfo.Gravity = ((val13.Z != 0.0) ? ((float)val13.Z) : (-1000f));
			Vector val17 = BulletPool.CreateVector();
			val4.Subtraction(bulletInfo.GetActorLocation(), val17);
			double num11 = Vector.DotProduct(val17, bulletInfo.MoveInfo.GravityMoveForward);
			double num12 = Vector.DotProduct(val17, val5);
			BulletPool.RecycleVector(val17);
			moveInfo.BulletSpeed2D = MathF.Sqrt(MathF.Abs((float)(num11 * num11 * (double)moveInfo.Gravity / (2.0 * num12 - 2.0 * Math.Tan(x2 * 0.01745329238474369) * num11))));
			moveInfo.BulletSpeedZ = (float)(Math.Tan(x2 * 0.01745329238474369) * (double)moveInfo.BulletSpeed2D);
			moveInfo.BulletSpeed = MathF.Sqrt(MathF.Pow(moveInfo.BulletSpeed2D, 2f) + MathF.Pow(moveInfo.BulletSpeedZ, 2f));
			moveInfo.BulletSpeed = Math.Max((float)val13.X, moveInfo.BulletSpeed);
			moveInfo.BulletSpeed = Math.Min((float)val13.Y, moveInfo.BulletSpeed);
			moveInfo.BulletSpeedZ = (float)(Math.Sin(x2 * 0.01745329238474369) * (double)moveInfo.BulletSpeed);
			moveInfo.BulletSpeed2D = (float)(Math.Cos(x2 * 0.01745329238474369) * (double)moveInfo.BulletSpeed);
		}
		if (!move.InitVelocityRot.IsNearlyZero())
		{
			Rotator val18 = BulletPool.CreateRotator();
			val18.FromUeRotator(gravityMoveRotator);
			MathUtils.Instance.ComposeRotator(move.InitVelocityRot, val18, (object)gravityMoveRotator);
			BulletPool.RecycleRotator(val18);
		}
		if (val != null && (val.X == 1.0 || val.X == 2.0))
		{
			bulletInfo.SetActorRotation(gravityMoveRotator);
			moveInfo.ActorRotateParabola = val.X == 2.0;
		}
		BulletPool.RecycleVector(val4);
	}

	private void OnStartParabolaStandard()
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMove move = Data.Move;
		EMoveTrajectory trajectory = move.Trajectory;
		bool flag = trajectory == EMoveTrajectory.时间限制抛物线子弹;
		bool flag2 = trajectory == EMoveTrajectory.角度限制抛物线子弹;
		if (!flag && !flag2)
		{
			return;
		}
		Vector[] trackParams = move.TrackParams;
		if (trackParams == null || trackParams.Length < 2)
		{
			return;
		}
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		double num = 0.0;
		bool flag3 = false;
		double num2 = 0.0;
		Vector val = null;
		double num3 = 0.0;
		if (flag)
		{
			int num4 = 2;
			int num5 = 3;
			Vector val2 = ((trackParams.Length > num4) ? trackParams[num4] : null);
			val = ((trackParams.Length > num5) ? trackParams[num5] : null);
			num3 = trackParams[0].X;
			if (val2 != null)
			{
				num = val2.X;
				flag3 = val2.Z > 0.0;
				num2 = val2.Y;
			}
		}
		else
		{
			int num6 = 1;
			int num7 = 2;
			Vector val3 = ((trackParams.Length > num6) ? trackParams[num6] : null);
			val = ((trackParams.Length > num7) ? trackParams[num7] : null);
			if (val != null)
			{
				num3 = val.Y;
			}
			if (num3 <= 0.0)
			{
				num3 = trackParams[0].X;
			}
			if (val3 != null)
			{
				num = val3.Y;
			}
		}
		moveInfo.GravityMoveRotator.Reset();
		BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
		BaseActorComponent? targetActorComp = bulletInfo.TargetActorComp;
		BaseActorComponent baseActorComponent = ((targetActorComp != null && ((EntityComponent)targetActorComp).Valid) ? bulletInfo.TargetActorComp : null);
		Vector val4 = BulletPool.CreateVector();
		Nullable dynamicFName = FNameUtil.GetDynamicFName(move.TrackTargetBlackboardKey);
		Nullable targetLocation = BulletUtil.GetTargetLocation(baseActorComponent, (!FNameUtil.IsNothing(dynamicFName)) ? dynamicFName.Value : (bulletInfo.SkillBoneName ?? FName.NAME_None), bulletInfo);
		if (targetLocation.HasValue)
		{
			if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid && baseActorComponent is CharacterActorComponent)
			{
				FVectorDouble value = targetLocation.Value;
				val4.FromUeVector(ref value);
				if (num != 0.0)
				{
					val4.Z += (double)((ACharacter)((CharacterActorComponent)baseActorComponent).Actor).CapsuleComponent.CapsuleHalfHeight * num;
				}
				if (flag3)
				{
					Entity entity = ((EntityComponent)baseActorComponent).Entity;
					CharacterMoveComponent characterMoveComponent = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
					if (characterMoveComponent != null)
					{
						val4.Z -= (double)characterMoveComponent.GetHeightAboveGround();
					}
				}
			}
			else
			{
				FVectorDouble value = targetLocation.Value;
				val4.FromUeVector(ref value);
			}
			Vector val5 = BulletPool.CreateVector(needReset: true);
			Vector val6 = BulletPool.CreateVector();
			switch (move.DestOffsetForward)
			{
			case EBulletDestOffset.发射者朝向:
				val6.FromUeVector(bulletInfo.AttackerActorComp.ActorForwardProxy);
				break;
			case EBulletDestOffset.发射者向目标点:
				val4.Subtraction(bulletInfo.AttackerActorComp.ActorLocationProxy, val6);
				val6.Z = 0.0;
				val6.Normalize(9.99999993922529E-09);
				break;
			case EBulletDestOffset.目标朝向:
				val6.FromUeVector(baseActorComponent.ActorForwardProxy);
				break;
			}
			double x = move.DestOffset.X;
			double y = move.DestOffset.Y;
			double z = move.DestOffset.Z;
			if (y != 0.0)
			{
				Vector val7 = BulletPool.CreateVector();
				Vector.CrossProduct(Vector.UpVectorProxy, val6, val7);
				val7.MultiplyEqual(y);
				val5.AdditionEqual(val7);
				BulletPool.RecycleVector(val7);
			}
			if (x != 0.0)
			{
				val6.MultiplyEqual(x);
				val5.AdditionEqual(val6);
			}
			if (z != 0.0)
			{
				Vector val8 = BulletPool.CreateVector();
				val8.FromUeVector(Vector.UpVectorProxy);
				val8.MultiplyEqual(z);
				val5.AdditionEqual(val8);
				BulletPool.RecycleVector(val8);
			}
			val4.AdditionEqual(val5);
			BulletPool.RecycleVector(val5);
			BulletPool.RecycleVector(val6);
		}
		else
		{
			val4.FromUeVector(attackerActorComp.ActorForwardProxy);
			val4.MultiplyEqual(num3);
			val4.AdditionEqual(attackerActorComp.ActorLocationProxy);
		}
		double num8 = 0.0;
		Vector val9 = trackParams[0];
		if (flag)
		{
			Vector val10 = trackParams[1];
			double num9 = ((val10.Z > 0.0) ? val10.Z : 1.0);
			moveInfo.Gravity = ((val9.Z != 0.0) ? ((float)val9.Z) : (-1000f));
			double num10 = Vector.Dist2D(val4, bulletInfo.GetActorLocation());
			num10 += num2;
			num10 = Math.Max(num10, val9.X);
			num10 = Math.Min(num10, val9.Y);
			moveInfo.BulletSpeed2D = (float)(num10 / num9);
			double val11 = val4.Z - bulletInfo.GetActorLocation().Z;
			val11 = Math.Max(val11, val10.X);
			val11 = Math.Min(val11, val10.Y);
			moveInfo.BulletSpeedZ = (float)(val11 / num9 - 0.5 * (double)moveInfo.Gravity * num9);
			moveInfo.BulletSpeed = MathF.Sqrt(MathF.Pow(moveInfo.BulletSpeed2D, 2f) + MathF.Pow(moveInfo.BulletSpeedZ, 2f));
			num8 = Math.Atan(moveInfo.BulletSpeedZ / moveInfo.BulletSpeed2D) * 57.295780181884766;
		}
		else
		{
			num8 = trackParams[1].X;
			moveInfo.Gravity = ((val9.Z != 0.0) ? ((float)val9.Z) : (-1000f));
			double num11 = Vector.Dist2D(val4, bulletInfo.GetActorLocation());
			double num12 = val4.Z - bulletInfo.GetActorLocation().Z;
			moveInfo.BulletSpeed2D = MathF.Sqrt(MathF.Abs((float)(num11 * num11 * (double)moveInfo.Gravity / (2.0 * num12 - 2.0 * Math.Tan(num8 * 0.01745329238474369) * num11))));
			moveInfo.BulletSpeedZ = (float)(Math.Tan(num8 * 0.01745329238474369) * (double)moveInfo.BulletSpeed2D);
			moveInfo.BulletSpeed = MathF.Sqrt(MathF.Pow(moveInfo.BulletSpeed2D, 2f) + MathF.Pow(moveInfo.BulletSpeedZ, 2f));
			moveInfo.BulletSpeed = Math.Max((float)val9.X, moveInfo.BulletSpeed);
			moveInfo.BulletSpeed = Math.Min((float)val9.Y, moveInfo.BulletSpeed);
			moveInfo.BulletSpeedZ = (float)(Math.Sin(num8 * 0.01745329238474369) * (double)moveInfo.BulletSpeed);
			moveInfo.BulletSpeed2D = (float)(Math.Cos(num8 * 0.01745329238474369) * (double)moveInfo.BulletSpeed);
		}
		Rotator gravityMoveRotator = moveInfo.GravityMoveRotator;
		Vector val12 = BulletPool.CreateVector();
		val4.Subtraction(bulletInfo.GetActorLocation(), val12);
		val12.Normalize(9.99999993922529E-09);
		MathUtils.Instance.LookRotationUpFirst(val12, Vector.UpVectorProxy, (object)gravityMoveRotator);
		BulletPool.RecycleVector(val12);
		gravityMoveRotator.Pitch = (float)num8;
		if (!move.InitVelocityRot.IsNearlyZero())
		{
			Rotator val13 = BulletPool.CreateRotator();
			val13.FromUeRotator(gravityMoveRotator);
			MathUtils.Instance.ComposeRotator(move.InitVelocityRot, val13, (object)gravityMoveRotator);
			BulletPool.RecycleRotator(val13);
		}
		if (val != null && (val.X == 1.0 || val.X == 2.0))
		{
			bulletInfo.SetActorRotation(gravityMoveRotator);
			moveInfo.ActorRotateParabola = val.X == 2.0;
		}
		BulletPool.RecycleVector(val4);
	}

	private void OnStartMovingPlatform()
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		CharacterMoveComponent attackerMoveComp = bulletInfo.AttackerMoveComp;
		BulletDataMove move = Data.Move;
		EBulletFollowType followType = move.FollowType;
		if (followType == EBulletFollowType.跟随骨骼 || followType == EBulletFollowType.跟随骨骼位置旋转)
		{
			bulletInfo.ActorComponent.NeedDetach = true;
			if (BulletConstant.Instance.OpenMoveLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Bullet", BulletInfo.BulletRowName);
				buffer[1] = ("followType", followType.ToString());
				buffer[2] = ("NeedDetach", BulletInfo.ActorComponent.NeedDetach);
				instance.Info((ELogModule)74, (ELogAuthor)21, "BulletActionInitMove OnStartMovingPlatform", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (attackerMoveComp == null || !attackerMoveComp.HasBaseMovement || Data.Base.NotFollowMovePlatform)
		{
			return;
		}
		if (move.Speed == 0f)
		{
			if (bulletInfo.ActorComponent.NeedDetach)
			{
				return;
			}
			bulletInfo.ApplyCacheLocationAndRotation();
			AActor? obj = bulletInfo.AttackerActorComp?.Owner;
			ABaseCharacter val = (ABaseCharacter)(object)((obj is ABaseCharacter) ? obj : null);
			if (val != null)
			{
				bulletInfo.ActorComponent.SetAttachToComponent((USceneComponent?)(object)((ACharacter)val).BasedMovement.MovementBase, FNameUtil.NONE, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
				if (!bulletInfo.ActorComponent.NeedDetach)
				{
					bulletInfo.ActorComponent.NeedDetachForBaseMovement = true;
				}
				bulletInfo.ActorComponent.NeedDetach = true;
				if (BulletConstant.Instance.OpenMoveLog)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Bullet", BulletInfo.BulletRowName);
					buffer2[1] = ("BaseMovement", ((ACharacter)val).BasedMovement.MovementBase);
					buffer2[2] = ("NeedDetach", BulletInfo.ActorComponent.NeedDetach);
					instance2.Info((ELogModule)74, (ELogAuthor)21, "BulletActionInitMove OnStartMovingPlatform", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
		}
		else
		{
			moveInfo.IsOnBaseMovement = true;
			Nullable deltaBaseMovementSpeed = attackerMoveComp.DeltaBaseMovementSpeed;
			if (deltaBaseMovementSpeed.HasValue)
			{
				Vector lastBaseMovementSpeed = moveInfo.LastBaseMovementSpeed;
				FVectorDouble value = deltaBaseMovementSpeed.Value;
				lastBaseMovementSpeed.FromUeVector(ref value);
			}
		}
	}

	private void OnStartStickGround()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletDataBase bulletDataBase = Data.Base;
		if (!bulletDataBase.StickGround)
		{
			return;
		}
		Vector val = BulletPool.CreateVector();
		Vector val2 = BulletPool.CreateVector();
		bool flag = !bulletDataBase.IgnoreGradient;
		if (BulletMoveInfo.StickGroundLineTrace == null)
		{
			BulletMoveInfo.StickGroundLineTrace = BulletTraceElementPool.NewTraceElementByTraceChannel<UTraceLineElement>(KuroTraceTypeQuery.IkGround, false);
		}
		UTraceLineElement stickGroundLineTrace = BulletMoveInfo.StickGroundLineTrace;
		EntityHandle? baseTransformEntity = bulletInfo.BaseTransformEntity;
		object obj;
		if (baseTransformEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = baseTransformEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		val2.FromUeVector(bulletInfo.GetActorLocation());
		bool num = characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && !BaseLocationOutLimit;
		Vector val3 = BulletPool.CreateVector();
		Vector val4 = bulletInfo.AttackerMoveComp?.GravityUp ?? Vector.UpVectorProxy;
		Vector val5 = BulletPool.CreateVector();
		if (!num)
		{
			val4.Multiply(500.0, val5);
			val2.AdditionEqual(val5);
			val3.FromUeVector(bulletInfo.GetActorLocation());
		}
		else
		{
			FVectorDouble socketLocation = characterActorComponent.GetSocketLocation(bulletInfo.SkillBoneName ?? FName.NAME_None);
			val3.FromUeVector(ref socketLocation);
		}
		double x = val2.X;
		double y = val2.Y;
		double z = val2.Z;
		((UTraceBaseElement)stickGroundLineTrace).SetStartLocation(x, y, z);
		val4.Multiply((double)(bulletDataBase.StickTraceLen + 500f), val5);
		val2.SubtractionEqual(val5);
		double x2 = val2.X;
		double y2 = val2.Y;
		double z2 = val2.Z;
		BulletPool.RecycleVector(val2);
		((UTraceBaseElement)stickGroundLineTrace).SetEndLocation(x2, y2, z2);
		bool flag2 = TraceElementCommon.Instance.LineTrace(stickGroundLineTrace, "BulletMoveStickGround");
		UKuroHitResult hitResult = ((UTraceBaseElement)stickGroundLineTrace).HitResult;
		bool flag3 = false;
		double num2 = double.MaxValue;
		Vector val6 = BulletPool.CreateVector();
		if (flag2)
		{
			int hitCount = hitResult.GetHitCount();
			if (hitCount > 0)
			{
				TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)val6);
				num2 = Vector.DistSquared(val6, val3);
				int num3 = 0;
				flag3 = true;
				for (int i = 1; i < hitCount; i++)
				{
					TraceElementCommon.Instance.GetHitLocation(hitResult, i, (IVector)(object)val6);
					double num4 = Vector.DistSquared(val6, val3);
					if (num2 > num4)
					{
						num2 = num4;
						num3 = i;
					}
				}
				TraceElementCommon.Instance.GetHitLocation(hitResult, num3, (IVector)(object)val);
				bulletInfo.SetActorLocation(val);
				if (flag)
				{
					TraceElementCommon.Instance.GetImpactNormal(hitResult, num3, (IVector)(object)val);
				}
			}
		}
		if (bulletDataBase.StickWater)
		{
			if (BulletMoveInfo.StickWaterLineTrace == null)
			{
				BulletMoveInfo.StickWaterLineTrace = BulletTraceElementPool.NewTraceElementByTraceChannel<UTraceLineElement>(KuroTraceTypeQuery.Water, false);
			}
			UTraceLineElement stickWaterLineTrace = BulletMoveInfo.StickWaterLineTrace;
			((UTraceBaseElement)stickWaterLineTrace).SetStartLocation(x, y, z);
			((UTraceBaseElement)stickWaterLineTrace).SetEndLocation(x2, y2, z2);
			if (TraceElementCommon.Instance.LineTrace(stickWaterLineTrace, "BulletMoveStickWater"))
			{
				UKuroHitResult hitResult2 = ((UTraceBaseElement)stickWaterLineTrace).HitResult;
				int hitCount2 = hitResult2.GetHitCount();
				if (hitCount2 > 0)
				{
					int num5 = -1;
					flag3 = true;
					for (int j = 0; j < hitCount2; j++)
					{
						TraceElementCommon.Instance.GetHitLocation(hitResult2, j, (IVector)(object)val6);
						double num6 = Vector.DistSquared(val6, val3);
						if (num2 > num6)
						{
							num2 = num6;
							num5 = j;
						}
					}
					if (num5 > -1)
					{
						TraceElementCommon.Instance.GetHitLocation(hitResult2, num5, (IVector)(object)val);
						bulletInfo.SetActorLocation(val);
						if (flag)
						{
							TraceElementCommon.Instance.GetImpactNormal(hitResult2, num5, (IVector)(object)val);
						}
					}
				}
			}
		}
		BulletPool.RecycleVector(val3);
		BulletPool.RecycleVector(val6);
		if (flag3)
		{
			if (flag && IsStickGroundAngleOverLimit(val, val4))
			{
				flag = false;
			}
			if (!flag)
			{
				val.FromUeVector(val4);
			}
		}
		else
		{
			val5.FromUeVector(val4);
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				val5.MultiplyEqual((double)characterActorComponent.ScaledHalfHeight);
				characterActorComponent.ActorLocationProxy.Subtraction(val5, val);
			}
			else
			{
				val5.MultiplyEqual(bulletInfo.Size.Z);
				bulletInfo.GetActorLocation().Subtraction(val5, val);
			}
			bulletInfo.SetActorLocation(val);
			val.FromUeVector(val4);
		}
		if (flag)
		{
			Rotator val7 = BulletPool.CreateRotator();
			MathUtils.Instance.LookRotationUpFirst(Vector.ForwardVectorProxy, val, (object)val7);
			bulletInfo.SetActorRotation(val7);
			if (bulletInfo.AttackerActorComp.ActorRotationProxy.Yaw != 0f)
			{
				val7.Set(0f, bulletInfo.AttackerActorComp.ActorRotationProxy.Yaw, 0f);
				bulletInfo.AddBulletLocalRotator(val7.ToUeRotator());
			}
			BulletPool.RecycleRotator(val7);
		}
		else if (BeginSpeedRotatorPending)
		{
			ApplyBeginSpeedRotator();
		}
		BulletPool.RecycleVector(val5);
		BulletPool.RecycleVector(val);
	}

	private void OnStartStickGroundStandard()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletDataBase bulletDataBase = Data.Base;
		if (!bulletDataBase.StickGround)
		{
			return;
		}
		Vector val = BulletPool.CreateVector();
		Vector val2 = BulletPool.CreateVector();
		bool flag = !bulletDataBase.IgnoreGradient;
		if (BulletMoveInfo.StickGroundLineTrace == null)
		{
			BulletMoveInfo.StickGroundLineTrace = BulletTraceElementPool.NewTraceElementByTraceChannel<UTraceLineElement>(KuroTraceTypeQuery.IkGround, false);
		}
		UTraceLineElement stickGroundLineTrace = BulletMoveInfo.StickGroundLineTrace;
		EntityHandle? baseTransformEntity = bulletInfo.BaseTransformEntity;
		object obj;
		if (baseTransformEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = baseTransformEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		val2.FromUeVector(bulletInfo.GetActorLocation());
		bool num = characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && !BaseLocationOutLimit;
		double num2 = 0.0;
		if (!num)
		{
			val2.Z += 500.0;
			num2 = bulletInfo.GetActorLocation().Z;
		}
		else
		{
			num2 = characterActorComponent.GetSocketLocation(bulletInfo.SkillBoneName ?? FName.NAME_None).Z;
		}
		double x = val2.X;
		double y = val2.Y;
		double z = val2.Z;
		((UTraceBaseElement)stickGroundLineTrace).SetStartLocation(x, y, z);
		val2.Z -= (double)(bulletDataBase.StickTraceLen + 500f);
		double x2 = val2.X;
		double y2 = val2.Y;
		double z2 = val2.Z;
		((UTraceBaseElement)stickGroundLineTrace).SetEndLocation(x2, y2, z2);
		bool flag2 = TraceElementCommon.Instance.LineTrace(stickGroundLineTrace, "BulletMoveStickGround");
		UKuroHitResult hitResult = ((UTraceBaseElement)stickGroundLineTrace).HitResult;
		bool flag3 = false;
		double num3 = double.MaxValue;
		if (flag2)
		{
			int hitCount = hitResult.GetHitCount();
			if (hitCount > 0)
			{
				num3 = Math.Abs((double)hitResult.LocationZ_Array.Get(0) - num2);
				int num4 = 0;
				flag3 = true;
				for (int i = 1; i < hitCount; i++)
				{
					double num5 = Math.Abs((double)hitResult.LocationZ_Array.Get(i) - num2);
					if (num3 > num5)
					{
						num3 = num5;
						num4 = i;
					}
				}
				TraceElementCommon.Instance.GetHitLocation(hitResult, num4, (IVector)(object)val);
				bulletInfo.SetActorLocation(val);
				if (flag)
				{
					TraceElementCommon.Instance.GetImpactNormal(hitResult, num4, (IVector)(object)val);
				}
			}
		}
		if (bulletDataBase.StickWater)
		{
			if (BulletMoveInfo.StickWaterLineTrace == null)
			{
				BulletMoveInfo.StickWaterLineTrace = BulletTraceElementPool.NewTraceElementByTraceChannel<UTraceLineElement>(KuroTraceTypeQuery.Water, false);
			}
			UTraceLineElement stickWaterLineTrace = BulletMoveInfo.StickWaterLineTrace;
			((UTraceBaseElement)stickWaterLineTrace).SetStartLocation(x, y, z);
			((UTraceBaseElement)stickWaterLineTrace).SetEndLocation(x2, y2, z2);
			if (TraceElementCommon.Instance.LineTrace(stickWaterLineTrace, "BulletMoveStickWater"))
			{
				UKuroHitResult hitResult2 = ((UTraceBaseElement)stickWaterLineTrace).HitResult;
				int hitCount2 = hitResult2.GetHitCount();
				if (hitCount2 > 0)
				{
					int num6 = -1;
					flag3 = true;
					for (int j = 0; j < hitCount2; j++)
					{
						double num7 = Math.Abs((double)hitResult2.LocationZ_Array.Get(j) - num2);
						if (num3 > num7)
						{
							num3 = num7;
							num6 = j;
						}
					}
					if (num6 > -1)
					{
						TraceElementCommon.Instance.GetHitLocation(hitResult2, num6, (IVector)(object)val);
						bulletInfo.SetActorLocation(val);
						if (flag)
						{
							TraceElementCommon.Instance.GetImpactNormal(hitResult2, num6, (IVector)(object)val);
						}
					}
				}
			}
		}
		if (flag3)
		{
			if (flag && IsStickGroundAngleOverLimit(val, Vector.UpVectorProxy))
			{
				flag = false;
			}
			if (!flag)
			{
				val.FromUeVector(Vector.UpVectorProxy);
			}
		}
		else
		{
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				val.FromUeVector(characterActorComponent.ActorLocationProxy);
				val.Z -= (double)characterActorComponent.ScaledHalfHeight;
			}
			else
			{
				val.FromUeVector(bulletInfo.GetActorLocation());
				val.Z -= bulletInfo.Size.Z;
			}
			bulletInfo.SetActorLocation(val);
			val.FromUeVector(Vector.UpVectorProxy);
		}
		Rotator val3 = BulletPool.CreateRotator();
		if (flag)
		{
			MathUtils.Instance.LookRotationUpFirst(Vector.ForwardVectorProxy, val, (object)val3);
			bulletInfo.SetActorRotation(val3);
			if (bulletInfo.AttackerActorComp.ActorRotationProxy.Yaw != 0f)
			{
				val3.Set(0f, bulletInfo.AttackerActorComp.ActorRotationProxy.Yaw, 0f);
				bulletInfo.AddBulletLocalRotator(val3.ToUeRotator());
			}
		}
		else if (BeginSpeedRotatorPending)
		{
			ApplyBeginSpeedRotator();
		}
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val2);
		BulletPool.RecycleRotator(val3);
	}
}
