using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Typing;
using Google.Protobuf;
using UnrealEngine;

public class BulletMoveSystem : BulletSystemBase
{
	private const float MIN_HEIGHT_FOLLOW_TARGET = 1200f;

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStat = Stat.Create("BulletMoveTick", "", "");

	private float DeltaTime;

	public override void OnTick(float delta)
	{
		OrderedDictionary<int, BulletEntity> bulletEntityMap = BulletModel.Instance.GetBulletEntityMap();
		double num = 0.0;
		int count = bulletEntityMap.Count;
		for (int i = 0; i < count; i++)
		{
			BulletEntity value = bulletEntityMap.GetAt(i).Value;
			if (PerformanceController.Instance.IsEntityTickPerformanceTest)
			{
				num = KuroTime.GetMilliseconds64();
			}
			BulletInfo bulletInfo = value.GetBulletInfo();
			float num2 = bulletInfo.Actor.CustomTimeDilation * ((Entity)bulletInfo.Entity).TimeDilation;
			DeltaTime = (float)((double)delta * TimeUtil.Instance.Millisecond * (double)num2);
			if (!bulletInfo.NeedDestroy && bulletInfo.IsInit && !bulletInfo.IsFrozen)
			{
				if (!BulletUtil.CheckBulletAttackerExist(bulletInfo))
				{
					BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
					continue;
				}
				try
				{
					UpdateLiveTime(bulletInfo, delta);
					if (!bulletInfo.BulletDataMain.Execution.MovementReplaced)
					{
						UpdateAdditiveAccelerate(bulletInfo);
						UpdateCompTurn(bulletInfo);
						OnTickMove(bulletInfo);
						OnTickAttachBulletRotator(bulletInfo);
						bulletInfo.ApplyCacheLocationAndRotation();
					}
					else
					{
						bulletInfo.ActionLogicComponent.ActionTickMovement(delta);
					}
					bulletInfo.MoveInfo.LastFramePosition.FromUeVector(bulletInfo.ActorComponent.ActorLocationProxy);
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("BulletEntityId", bulletInfo.BulletEntityId);
					buffer[1] = ("BulletRowName", bulletInfo.BulletRowName);
					buffer[2] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)72, (ELogAuthor)17, "BulletMoveTick Error", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			if (PerformanceController.Instance.IsEntityTickPerformanceTest)
			{
				PerformanceController.Instance.CollectTickPerformanceInfo("Bullet", true, KuroTime.GetMilliseconds64() - num, (EMeasureMode)1, bulletInfo.BornFrameCount);
			}
		}
	}

	private void UpdateLiveTime(BulletInfo bulletInfo, float delta)
	{
		if (bulletInfo.CreateFrame == 0 || bulletInfo.CreateFrame == Time.Instance.Frame)
		{
			return;
		}
		AActor actor = bulletInfo.Actor;
		float timeDilation = ((Entity)bulletInfo.Entity).TimeDilation;
		float num = bulletInfo.LiveTime;
		float liveTimeRatio = bulletInfo.LiveTimeRatio;
		if (liveTimeRatio > 0f)
		{
			num = ((actor != null && ((UnrealObject)actor).IsValid()) ? (num + delta * actor.CustomTimeDilation * timeDilation * liveTimeRatio) : (num + delta * timeDilation * liveTimeRatio));
		}
		if (bulletInfo.Duration >= 0f)
		{
			float num2 = bulletInfo.Duration * (float)TimeUtil.Instance.InverseMillisecond;
			if (num > num2)
			{
				num = num2;
			}
		}
		bulletInfo.LiveTimeAddDelta = num;
	}

	private void UpdateAdditiveAccelerate(BulletInfo bulletInfo)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		if (moveInfo.BaseAdditiveAccelerate.IsZero() && moveInfo.AdditiveAccelerateCurve != null)
		{
			FVector val = BulletStaticFunction.CompCurveVector(bulletInfo.LiveTime / (float)TimeUtil.Instance.InverseMillisecond, bulletInfo.Duration, moveInfo.AdditiveAccelerateCurve);
			moveInfo.AdditiveAccelerate.Set(moveInfo.BaseAdditiveAccelerate.X * (double)val.X, moveInfo.BaseAdditiveAccelerate.Y * (double)val.Y, moveInfo.BaseAdditiveAccelerate.Z * (double)val.Z);
		}
	}

	private void UpdateCompTurn(BulletInfo bulletInfo)
	{
		switch (bulletInfo.BulletDataMain.Move.Trajectory)
		{
		case EMoveTrajectory.限时命中子弹:
			TrackingBulletTimeLimit(bulletInfo);
			break;
		case EMoveTrajectory.追踪子弹:
			TrackingBullet(bulletInfo);
			break;
		case EMoveTrajectory.围绕中心旋转:
			RoundBullet(bulletInfo);
			break;
		case EMoveTrajectory.时间限制抛物线子弹:
		case EMoveTrajectory.角度限制抛物线子弹:
		{
			CharacterMoveComponent? attackerMoveComp = bulletInfo.AttackerMoveComp;
			if (attackerMoveComp == null || attackerMoveComp.IsStandardGravity)
			{
				GravityMoveStandard(bulletInfo);
			}
			else
			{
				GravityMove(bulletInfo);
			}
			break;
		}
		case EMoveTrajectory.默认:
			break;
		}
	}

	private BaseActorComponent? FindTarget(BulletInfo bulletInfo)
	{
		BaseActorComponent baseActorComponent = null;
		switch (bulletInfo.BulletDataMain.Move.TrackTarget)
		{
		case EBulletTarget.技能目标:
		case EBulletTarget.攻击者锁定目标静态:
		case EBulletTarget.自定义目标:
		case EBulletTarget.子弹发射者:
		case EBulletTarget.父子弹受击者:
		case EBulletTarget.父子弹目标:
		case EBulletTarget.前台角色锁定目标:
		{
			Entity? target2 = bulletInfo.Target;
			baseActorComponent = ((target2 != null && ((ObjectBase)target2).Valid) ? bulletInfo.TargetActorComp : null);
			break;
		}
		case EBulletTarget.父子弹位置:
		{
			Entity? target = bulletInfo.Target;
			baseActorComponent = ((target != null && ((ObjectBase)target).Valid) ? bulletInfo.TargetActorComp : null);
			if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid)
			{
				bulletInfo.ParentBulletLastLocation.FromUeVector(baseActorComponent.ActorLocationProxy);
				bulletInfo.HasParentBulletLastLocation = true;
			}
			break;
		}
		case EBulletTarget.队伍角色:
			baseActorComponent = BulletUtil.GetCurrentRole(bulletInfo);
			break;
		case EBulletTarget.攻击者锁定目标动态:
			if (bulletInfo.BulletInitParams.FromRemote)
			{
				return bulletInfo.TargetActorComp;
			}
			baseActorComponent = bulletInfo.GetLockOnTargetDynamic();
			OnChangeTargetRequest(bulletInfo, ((baseActorComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)baseActorComponent).Entity?)).Id) ?? (-1));
			break;
		case EBulletTarget.技能目标前台:
			baseActorComponent = FindSkillTargetRoleControl(bulletInfo);
			break;
		}
		return baseActorComponent;
	}

	private BaseActorComponent? FindSkillTargetRoleControl(BulletInfo bulletInfo)
	{
		Entity target = bulletInfo.Target;
		if (target == null || !((ObjectBase)target).Valid)
		{
			return null;
		}
		CreatureDataComponent component = target.GetComponent<CreatureDataComponent>();
		if (component == null || !component.IsRole())
		{
			return bulletInfo.TargetActorComp;
		}
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(component.GetPlayerId(), new GetTeamItemOptions
		{
			ParamType = ETeamParamType.PlayerId,
			IsControl = true
		});
		if (teamItem != null)
		{
			EntityHandle? entityHandle = teamItem.EntityHandle;
			if (entityHandle != null && entityHandle.Valid)
			{
				bulletInfo.SetTargetById(teamItem.EntityHandle.Id);
				return bulletInfo.TargetActorComp;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("TeamItem", teamItem == null);
		buffer[1] = ("TeamItemValid", teamItem?.EntityHandle?.Valid);
		instance.Error((ELogModule)72, (ELogAuthor)21, "找不到技能目标的主控角色", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	private void FollowTargetBullet(BulletInfo bulletInfo)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		BaseActorComponent baseActorComponent = FindTarget(bulletInfo);
		if (moveInfo.FollowTargetBottom && (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid))
		{
			return;
		}
		Vector val = BulletPool.CreateVector();
		if (moveInfo.FollowTargetBottom)
		{
			CharacterMoveComponent component = ((EntityComponent)baseActorComponent).Entity.GetComponent<CharacterMoveComponent>();
			FVectorDouble actorLocation = component.ActorComp.ActorLocation;
			float num = Math.Min((float)moveInfo.MinFollowHeight, 1200f);
			float heightAboveGround = component.GetHeightAboveGround(num);
			val.Set(actorLocation.X, actorLocation.Y, actorLocation.Z - (double)Math.Min(heightAboveGround, num) - (double)component.ActorComp.HalfHeight);
		}
		else
		{
			string text = bulletInfo.BulletDataMain?.Move.TrackTargetBone;
			Nullable targetLocation = BulletUtil.GetTargetLocation(baseActorComponent, FNameUtil.GetDynamicFName(text) ?? FNameUtil.EMPTY, bulletInfo);
			if (!targetLocation.HasValue)
			{
				BulletPool.RecycleVector(val);
				return;
			}
			FVectorDouble value = targetLocation.Value;
			val.FromUeVector(ref value);
		}
		if (moveInfo.SpeedFollowTarget < 1.0)
		{
			Vector.Lerp(bulletInfo.ActorComponent.ActorLocationProxy, val, moveInfo.SpeedFollowTarget, moveInfo.LocationFollowTarget);
			bulletInfo.SetActorLocation(moveInfo.LocationFollowTarget);
		}
		else
		{
			bulletInfo.SetActorLocation(val);
		}
		BulletPool.RecycleVector(val);
	}

	private void TrackingBulletTimeLimit(BulletInfo bulletInfo)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable targetLocation = BulletUtil.GetTargetLocation(FindTarget(bulletInfo), bulletInfo.SkillBoneName.Value, bulletInfo);
		if (targetLocation.HasValue)
		{
			Rotator val = Rotator.Create();
			FVectorDouble actorLocation = bulletInfo.ActorComponent.ActorLocation;
			FVectorDouble value = targetLocation.Value;
			FRotator val2 = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref value);
			val.FromUeRotator(ref val2);
			bulletInfo.SetActorRotation(val);
		}
	}

	private void TrackingBullet(BulletInfo bulletInfo)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMove move = bulletInfo.BulletDataMain.Move;
		int num = move.TrackParams.Length;
		if (num < 1)
		{
			return;
		}
		BaseActorComponent baseActorComponent = FindTarget(bulletInfo);
		Nullable val = null;
		if (num > 1)
		{
			object obj;
			if (baseActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)baseActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
			}
			CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
			if (characterMoveComponent == null || !((EntityComponent)characterMoveComponent).Valid)
			{
				return;
			}
			Vector val2 = BulletPool.CreateVector();
			Vector val3 = BulletPool.CreateVector();
			Vector val4 = move.TrackParams[1];
			val2.FromUeVector(val4);
			double z = val2.Z;
			val2.Z = 0.0;
			CharacterActorComponent actorComp = characterMoveComponent.ActorComp;
			MathUtils.Instance.TransformPosition(actorComp.ActorLocationProxy, actorComp.ActorRotationProxy, actorComp.ActorScaleProxy, val2, val3);
			float heightAboveGround = characterMoveComponent.GetHeightAboveGround(4000f);
			actorComp.ActorUpProxy.Multiply((double)(heightAboveGround + actorComp.ScaledHalfHeight) - z, val2);
			val3.SubtractionEqual(val2);
			val = val3.ToUeVector(false);
			BulletPool.RecycleVector(val2);
			BulletPool.RecycleVector(val3);
		}
		else
		{
			string text = bulletInfo.BulletDataMain?.Move.TrackTargetBone;
			val = BulletUtil.GetTargetLocation(baseActorComponent, StringUtils.IsNothing(text) ? bulletInfo.SkillBoneName.Value : FNameUtil.GetDynamicFName(text).Value, bulletInfo);
		}
		if (val.HasValue)
		{
			if (((baseActorComponent == null) ? ((bool?)null) : ((EntityComponent)baseActorComponent).Entity.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"])) == true)
			{
				bulletInfo.OnTargetInValid();
			}
			else if (move.TrackParams[0].X != 0.0)
			{
				TrackingBulletRotatorBySingleAngle(bulletInfo, val.Value);
			}
			else if (move.TrackParams[0].Y != 0.0 || move.TrackParams[0].Z != 0.0)
			{
				TrackingBulletRotatorByTwoAngle(bulletInfo, val.Value);
			}
		}
	}

	private void TrackingBulletRotatorBySingleAngle(BulletInfo bulletInfo, FVectorDouble targetLocation)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		Vector val = BulletPool.CreateVector();
		val.FromUeVector(ref targetLocation);
		val.SubtractionEqual(bulletInfo.ActorComponent.ActorLocationProxy);
		val.Normalize(9.999999747378752E-05);
		double num = Vector.DotProduct(val, bulletInfo.ActorComponent.ActorForwardProxy);
		double num2 = MathUtils.Instance.ClampedAcos(num) * 57.295780181884766;
		BulletPool.RecycleVector(val);
		double num3 = num2;
		if (!(num2 <= 0.0))
		{
			BulletDataMove move = bulletInfo.BulletDataMain.Move;
			double x = move.TrackParams[0].X;
			float num4 = 0f;
			num4 = ((move.TrackCurves.Length == 0) ? ((float)x * DeltaTime) : ((float)((double)(BulletStaticFunction.CompCurveVector(bulletInfo.LiveTime / (float)TimeUtil.Instance.InverseMillisecond, bulletInfo.Duration, move.TrackCurves[0]).X * DeltaTime) * x)));
			num3 = Math.Min((float)num2, num4);
			FVectorDouble actorLocation = bulletInfo.ActorComponent.ActorLocation;
			FRotator val2 = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref targetLocation);
			BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
			moveInfo.TraceRotator.Set(val2.Pitch, val2.Yaw, bulletInfo.ActorComponent.ActorRotation.Roll);
			num2 = (MathUtils.Instance.IsNearlyZero(num2, (double?)9.999999747378752E-05) ? 9.999999747378752E-05 : num2);
			Rotator val3 = Rotator.Create();
			Rotator.Lerp(bulletInfo.ActorComponent.ActorRotationProxy, moveInfo.TraceRotator, (float)(num3 / num2), val3);
			bulletInfo.SetActorRotation(val3);
		}
	}

	private void TrackingBulletRotatorByTwoAngle(BulletInfo bulletInfo, FVectorDouble targetLocation)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMove move = bulletInfo.BulletDataMain.Move;
		double y = move.TrackParams[0].Y;
		double z = move.TrackParams[0].Z;
		BulletActorComponent actorComponent = bulletInfo.ActorComponent;
		FVectorDouble actorLocation = actorComponent.ActorLocation;
		FRotator val = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref targetLocation);
		float num = val.Pitch - actorComponent.ActorRotationProxy.Pitch;
		float num2 = val.Yaw - actorComponent.ActorRotationProxy.Yaw;
		if (Math.Abs(num2) > 180f)
		{
			num2 = (360f - Math.Abs(num2)) * (float)Math.Sign(num2) * -1f;
		}
		float num3 = 0f;
		float num4 = 0f;
		num4 = ((!((double)Math.Abs(num2) > z * (double)DeltaTime)) ? num2 : ((float)(z * (double)DeltaTime * (double)Math.Sign(num2))));
		if (move.TrackCurves.Length != 0)
		{
			FVector val2 = BulletStaticFunction.CompCurveVector(bulletInfo.LiveTime / (float)TimeUtil.Instance.InverseMillisecond, bulletInfo.Duration, move.TrackCurves[0]);
			num4 = (float)((double)(val2.Z * DeltaTime) * z * (double)Math.Sign(num2));
			num3 = (float)((double)(val2.Y * DeltaTime) * y * (double)Math.Sign(num));
		}
		num3 = ((!((double)Math.Abs(num) > y * (double)DeltaTime)) ? num : ((float)(y * (double)DeltaTime * (double)Math.Sign(num))));
		if (Math.Abs(num4) > Math.Abs(num2))
		{
			num4 = num2;
		}
		if (Math.Abs(num3) > Math.Abs(num))
		{
			num3 = num;
		}
		Rotator actorRotationProxy = actorComponent.ActorRotationProxy;
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		moveInfo.TraceRotator.Set(actorRotationProxy.Pitch + num3, actorRotationProxy.Yaw + num4, actorRotationProxy.Roll);
		bulletInfo.SetActorRotation(moveInfo.TraceRotator);
	}

	private void RoundBullet(BulletInfo bulletInfo)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		BulletDataMove move = bulletInfo.BulletDataMain.Move;
		double num = move.TrackParams[0].X;
		bool flag = move.TrackCurves.Length != 0;
		if (flag)
		{
			float x = BulletStaticFunction.CompCurveVector(bulletInfo.LiveTime / (float)TimeUtil.Instance.InverseMillisecond, bulletInfo.Duration, move.TrackCurves[0]).X;
			num *= (double)(1f + x);
			if (num < 0.0)
			{
				num = 0.0;
			}
		}
		if (num <= 9.999999747378752E-05)
		{
			Vector val = BulletPool.CreateVector();
			val.FromUeVector(moveInfo.RoundCenter);
			if (move.TrackTarget != EBulletTarget.空 && move.TrackTarget != EBulletTarget.外部传入坐标)
			{
				BaseActorComponent? baseActorComponent = FindTarget(bulletInfo);
				Entity val2 = ((baseActorComponent != null) ? ((EntityComponent)baseActorComponent).Entity : null);
				if (val2 != null)
				{
					Vector val3 = BulletPool.CreateVector();
					bulletInfo.SetTargetById(((ObjectBase)val2).Id);
					UpdateRoundTarget(bulletInfo, bulletInfo.TargetActorComp, val3);
					val.AdditionEqual(val3);
					moveInfo.RoundCenter.AdditionEqual(val3);
					BulletPool.RecycleVector(val3);
				}
			}
			bulletInfo.SetActorLocation(val);
			BulletPool.RecycleVector(val);
			return;
		}
		Vector val4 = BulletPool.CreateVector();
		double num2 = (double)(move.Speed * DeltaTime * 57.29578f) / num;
		Vector val5 = BulletPool.CreateVector();
		val5.FromUeVector(moveInfo.RoundCenter);
		Vector val6 = BulletPool.CreateVector();
		Vector val7 = ((move.TrackParams.Length > 1) ? move.TrackParams[1] : null);
		bool flag2 = bulletInfo.AttackerMoveComp?.IsStandardGravity ?? true;
		if (val7 != null)
		{
			Vector traceParam = move.TrackParams[0];
			if (move.TrackTarget == EBulletTarget.空 || move.TrackTarget == EBulletTarget.外部传入坐标)
			{
				CharacterActorComponent currentRole = BulletUtil.GetCurrentRole(bulletInfo);
				if (currentRole != null && ((EntityComponent)currentRole).Valid)
				{
					BulletUtil.AroundBulletAxisAndBeginVector(traceParam, val7, moveInfo.RoundOnceAxis, val4, currentRole, flag2 ? null : bulletInfo.AttackerMoveComp.GravityUp);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Id", bulletInfo.BulletRowName);
					buffer[1] = ("Attacker", bulletInfo.AttackerActorComp?.Owner);
					instance.Error((ELogModule)72, (ELogAuthor)21, "围绕中心旋转子弹获取不到当前玩家控制的角色", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			else
			{
				BaseActorComponent baseActorComponent2 = FindTarget(bulletInfo);
				if (baseActorComponent2 != null && ((EntityComponent)baseActorComponent2).Valid)
				{
					BulletUtil.AroundBulletAxisAndBeginVector(traceParam, val7, moveInfo.RoundOnceAxis, val4, baseActorComponent2, flag2 ? null : bulletInfo.AttackerMoveComp.GravityUp);
				}
				else
				{
					BulletUtil.AroundBulletAxisAndBeginVector(traceParam, val7, moveInfo.RoundOnceAxis, val4, null, flag2 ? null : bulletInfo.AttackerMoveComp.GravityUp);
				}
			}
			moveInfo.AroundAngle += (float)num2;
			val4.RotateAngleAxis((double)moveInfo.AroundAngle, moveInfo.RoundOnceAxis, val6);
			val6.MultiplyEqual(num);
			val5.AdditionEqual(val6);
			val4.RotateAngleAxis((double)(moveInfo.AroundAngle + 90f), moveInfo.RoundOnceAxis, val6);
			Rotator val8 = BulletPool.CreateRotator();
			MathUtils.Instance.LookRotationUpFirst(val6, moveInfo.RoundOnceAxis, (object)val8);
			bulletInfo.SetActorRotation(val8);
			BulletPool.RecycleRotator(val8);
		}
		else
		{
			val4.FromUeVector(bulletInfo.ActorComponent.ActorLocationProxy);
			val4.SubtractionEqual(moveInfo.RoundCenter);
			if (flag)
			{
				val4.Normalize(9.99999993922529E-09);
				val4.MultiplyEqual(num);
			}
			val4.RotateAngleAxis((double)(float)num2, moveInfo.RoundOnceAxis, val6);
			val5.AdditionEqual(val6);
			CharacterMoveComponent? attackerMoveComp = bulletInfo.AttackerMoveComp;
			if (attackerMoveComp == null || attackerMoveComp.IsStandardGravity)
			{
				Rotator val9 = Rotator.Create();
				FVectorDouble actorLocation = bulletInfo.ActorComponent.ActorLocation;
				FVectorDouble val10 = val5.ToUeVector(false);
				FRotator val11 = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref val10);
				val9.FromUeRotator(ref val11);
				bulletInfo.SetActorRotation(val9);
			}
			else
			{
				Vector val12 = BulletPool.CreateVector();
				val12.FromUeVector(bulletInfo.GetActorLocation());
				val12.SubtractionEqual(moveInfo.RoundCenter);
				val12.Normalize(9.99999993922529E-09);
				Rotator val13 = BulletPool.CreateRotator();
				MathUtils.Instance.LookRotationUpFirst(val12, moveInfo.RoundOnceAxis, (object)val13);
				bulletInfo.SetActorRotation(val13);
				BulletPool.RecycleRotator(val13);
				BulletPool.RecycleVector(val12);
			}
		}
		if (move.TrackTarget != EBulletTarget.空 && move.TrackTarget != EBulletTarget.外部传入坐标)
		{
			BaseActorComponent? baseActorComponent3 = FindTarget(bulletInfo);
			Entity val14 = ((baseActorComponent3 != null) ? ((EntityComponent)baseActorComponent3).Entity : null);
			if (val14 != null)
			{
				Vector val15 = BulletPool.CreateVector();
				bulletInfo.SetTargetById(((ObjectBase)val14).Id);
				UpdateRoundTarget(bulletInfo, bulletInfo.TargetActorComp, val15);
				val5.AdditionEqual(val15);
				moveInfo.RoundCenter.AdditionEqual(val15);
				BulletPool.RecycleVector(val15);
			}
		}
		bulletInfo.SetActorLocation(val5);
		BulletPool.RecycleVector(val4);
		BulletPool.RecycleVector(val5);
		BulletPool.RecycleVector(val6);
	}

	private void UpdateRoundTarget(BulletInfo bulletInfo, BaseActorComponent target, Vector outVector)
	{
		Vector actorLocationProxy = target.ActorLocationProxy;
		outVector.FromUeVector(actorLocationProxy);
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		outVector.SubtractionEqual(moveInfo.RoundCenterLastLocation);
		moveInfo.RoundCenterLastLocation.FromUeVector(actorLocationProxy);
	}

	private void GravityMove(BulletInfo bulletInfo)
	{
		Vector[] trackParams = bulletInfo.BulletDataMain.Move.TrackParams;
		if (trackParams != null && trackParams.Length >= 2)
		{
			BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
			moveInfo.BulletSpeedZ += moveInfo.Gravity * DeltaTime * moveInfo.BulletSpeedRatio;
			moveInfo.BulletSpeed = MathF.Sqrt(MathF.Pow(moveInfo.BulletSpeed2D, 2f) + MathF.Pow(moveInfo.BulletSpeedZ, 2f));
			Vector val = BulletPool.CreateVector();
			Vector val2 = BulletPool.CreateVector();
			moveInfo.GravityMoveForward.Multiply((double)moveInfo.BulletSpeed2D, val);
			(bulletInfo.AttackerMoveComp?.GravityUp ?? Vector.UpVectorProxy).Multiply((double)moveInfo.BulletSpeedZ, val2);
			val.AdditionEqual(val2);
			val.Normalize(9.99999993922529E-09);
			Rotator gravityMoveRotator = moveInfo.GravityMoveRotator;
			val.Rotation((IRotator)(object)gravityMoveRotator);
			BulletDataMove move = bulletInfo.BulletDataMain.Move;
			if (!move.InitVelocityRot.IsNearlyZero())
			{
				Rotator val3 = BulletPool.CreateRotator();
				val3.FromUeRotator(gravityMoveRotator);
				MathUtils.Instance.ComposeRotator(move.InitVelocityRot, val3, (object)gravityMoveRotator);
				BulletPool.RecycleRotator(val3);
			}
			BulletPool.RecycleVector(val);
			BulletPool.RecycleVector(val2);
			if (moveInfo.ActorRotateParabola)
			{
				bulletInfo.SetActorRotation(moveInfo.GravityMoveRotator);
			}
		}
	}

	private void GravityMoveStandard(BulletInfo bulletInfo)
	{
		Vector[] trackParams = bulletInfo.BulletDataMain.Move.TrackParams;
		if (trackParams == null || trackParams.Length >= 2)
		{
			BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
			moveInfo.BulletSpeedZ += moveInfo.Gravity * DeltaTime * moveInfo.BulletSpeedRatio;
			moveInfo.BulletSpeed = MathF.Sqrt(MathF.Pow(moveInfo.BulletSpeed2D, 2f) + MathF.Pow(moveInfo.BulletSpeedZ, 2f));
			Rotator gravityMoveRotator = moveInfo.GravityMoveRotator;
			gravityMoveRotator.Set((float)(Math.Atan(moveInfo.BulletSpeedZ / moveInfo.BulletSpeed2D) * 57.295780181884766), gravityMoveRotator.Yaw, gravityMoveRotator.Roll);
			if (moveInfo.ActorRotateParabola)
			{
				bulletInfo.SetActorRotation(gravityMoveRotator);
			}
		}
	}

	private void OnTickMove(BulletInfo bulletInfo)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		BulletDataMove move = bulletInfo.BulletDataMain.Move;
		float num = 0f;
		num = ((move.SpeedCurve == null) ? moveInfo.BulletSpeed : (BulletStaticFunction.CompCurveFloat(bulletInfo.LiveTime * 0.001f, bulletInfo.Duration, move.SpeedCurve) * moveInfo.BulletSpeed));
		float num2 = bulletInfo.Duration;
		Vector val = BulletPool.CreateVector();
		switch (move.Trajectory)
		{
		case EMoveTrajectory.限时命中子弹:
		{
			if (move.TrackParams.Length != 0 && move.TrackParams[0].X > 0.0)
			{
				num2 = (float)move.TrackParams[0].X;
			}
			Nullable targetLocation = BulletUtil.GetTargetLocation(bulletInfo.TargetActorComp, bulletInfo.SkillBoneName.Value, bulletInfo);
			if (targetLocation.HasValue)
			{
				double num3 = (double)num2 - (Time.Instance.WorldTime - (double)bulletInfo.GenerateTime) / (double)TimeUtil.Instance.InverseMillisecond;
				double num4 = (MathUtils.Instance.IsNearlyZero(num3, (double?)9.999999747378752E-05) ? 9.999999747378752E-05 : num3);
				Vector val2 = BulletPool.CreateVector();
				FVectorDouble value = targetLocation.Value;
				val2.FromUeVector(ref value);
				num = (float)(Vector.Dist(bulletInfo.ActorComponent.ActorLocationProxy, val2) / num4);
				BulletPool.RecycleVector(val2);
				if (num < move.Speed)
				{
					num = move.Speed;
				}
				moveInfo.UpdateDirVector.Set((double)(num * DeltaTime), 0.0, 0.0);
				bulletInfo.ActorRotateVector(moveInfo.UpdateDirVector, val);
			}
			else
			{
				num = moveInfo.BulletSpeed;
				moveInfo.BeginSpeedRotator.Vector(val);
				val.MultiplyEqual((double)(num * DeltaTime));
			}
			break;
		}
		case EMoveTrajectory.时间限制抛物线子弹:
		case EMoveTrajectory.角度限制抛物线子弹:
			moveInfo.GravityMoveRotator.Quaternion((Quat)null).RotateVector(Vector.ForwardVectorProxy, val);
			val.MultiplyEqual((double)(num * DeltaTime));
			break;
		case EMoveTrajectory.追踪子弹:
			bulletInfo.GetActorForward(val);
			val.MultiplyEqual((double)(num * DeltaTime));
			break;
		case EMoveTrajectory.围绕中心旋转:
			BulletPool.RecycleVector(val);
			return;
		case EMoveTrajectory.跟随目标:
			FollowTargetBullet(bulletInfo);
			BulletPool.RecycleVector(val);
			return;
		default:
			moveInfo.BeginSpeedRotator.Vector(val);
			val.MultiplyEqual((double)(num * DeltaTime));
			break;
		}
		val.MultiplyEqual((double)moveInfo.BulletSpeedRatio);
		if (!moveInfo.BaseAdditiveAccelerate.IsZero())
		{
			Vector val3 = BulletPool.CreateVector();
			moveInfo.V0.Multiply((double)DeltaTime, val3);
			Vector val4 = BulletPool.CreateVector();
			moveInfo.AdditiveAccelerate.Multiply((double)(0.5f * DeltaTime * DeltaTime), val4);
			val3.AdditionEqual(val4);
			val.AdditionEqual(val3);
			Vector val5 = BulletPool.CreateVector();
			moveInfo.AdditiveAccelerate.Multiply((double)DeltaTime, val5);
			moveInfo.V0.AdditionEqual(val5);
			BulletPool.RecycleVector(val3);
			BulletPool.RecycleVector(val4);
			BulletPool.RecycleVector(val5);
		}
		moveInfo.BulletSpeedDir.FromUeVector(val);
		AddWorldOffset(bulletInfo, val);
		if (BulletConstant.Instance.OpenMoveLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Bullet", bulletInfo.BulletRowName);
			buffer[1] = ("finalDirMove", val);
			buffer[2] = ("Location", bulletInfo.GetActorLocation());
			instance.Info((ELogModule)72, (ELogAuthor)21, "OnTickMove", (ReadOnlySpan<(string, object)>)buffer);
		}
		BulletPool.RecycleVector(val);
		OnTickIfReached(bulletInfo, moveInfo, move.TrackTarget);
	}

	private void OnTickIfReached(BulletInfo bulletInfo, BulletMoveInfo moveInfo, EBulletTarget trackTarget)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (trackTarget != EBulletTarget.外部传入坐标)
		{
			return;
		}
		EMoveTrajectory trajectory = bulletInfo.BulletDataMain.Move.Trajectory;
		if (trajectory != EMoveTrajectory.角度限制抛物线子弹 && trajectory != EMoveTrajectory.时间限制抛物线子弹)
		{
			Vector val = BulletPool.CreateVector();
			FVectorDouble value = bulletInfo.BulletInitParams.InitTargetLocation.Value;
			val.FromUeVector(ref value);
			double num = moveInfo.BulletSpeedDir.SizeSquared();
			if (Vector.DistSquared(bulletInfo.GetActorLocation(), val) < num)
			{
				bulletInfo.IsTimeNotEnough = true;
				bulletInfo?.SetActorLocation(val);
				BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
			}
			BulletPool.RecycleVector(val);
		}
	}

	private void AddWorldOffset(BulletInfo bulletInfo, Vector dirMove)
	{
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		if (moveInfo.IsOnBaseMovement)
		{
			Vector val = BulletPool.CreateVector();
			val.FromUeVector(moveInfo.LastBaseMovementSpeed);
			val.MultiplyEqual((double)DeltaTime);
			dirMove.AdditionEqual(val);
			BulletPool.RecycleVector(val);
		}
		if (!dirMove.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			Vector val2 = BulletPool.CreateVector();
			bulletInfo.ActorComponent.ActorLocationProxy.Addition(dirMove, val2);
			bulletInfo.SetActorLocation(val2);
			BulletPool.RecycleVector(val2);
		}
	}

	private void OnTickAttachBulletRotator(BulletInfo bulletInfo)
	{
		BulletDataMove move = bulletInfo.BulletDataMain.Move;
		EBulletFollowType followType = move.FollowType;
		if (followType != EBulletFollowType.跟随骨骼 && followType != EBulletFollowType.跟随骨骼位置旋转)
		{
			return;
		}
		Vector val = BulletPool.CreateVector();
		val.FromUeVector(move.FollowSkeletonRotLimit);
		if (val.IsZero())
		{
			BulletPool.RecycleVector(val);
			return;
		}
		BulletMoveInfo moveInfo = bulletInfo.MoveInfo;
		Rotator actorRotationProxy = bulletInfo.ActorComponent.ActorRotationProxy;
		if (val.X < 1.0)
		{
			moveInfo.FollowBoneBulletRotator.Roll = actorRotationProxy.Roll;
		}
		else
		{
			moveInfo.FollowBoneBulletRotator.Roll = 0f;
		}
		if (val.Y < 1.0)
		{
			moveInfo.FollowBoneBulletRotator.Pitch = actorRotationProxy.Pitch;
		}
		else
		{
			moveInfo.FollowBoneBulletRotator.Pitch = 0f;
		}
		if (val.Z < 1.0)
		{
			moveInfo.FollowBoneBulletRotator.Yaw = actorRotationProxy.Yaw;
		}
		else
		{
			moveInfo.FollowBoneBulletRotator.Yaw = bulletInfo.AttackerActorComp.ActorRotationProxy.Yaw;
		}
		BulletPool.RecycleVector(val);
		bulletInfo.SetActorRotation(moveInfo.FollowBoneBulletRotator);
	}

	public void OnChangeTargetRequest(BulletInfo bulletInfo, int targetId)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		if (bulletInfo.TargetIdLast == targetId)
		{
			return;
		}
		bulletInfo.SetTargetById(targetId);
		if (GameModeModel.Instance.IsMulti && !bulletInfo.BulletInitParams.FromRemote)
		{
			if (bulletInfo.BulletDataMain.Base.SyncType != EBulletSyncTypeTs.Remote)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("BulletId", bulletInfo.BulletRowName);
				buffer[1] = ("Attacker", bulletInfo.AttackerActorComp?.Owner);
				instance.Error((ELogModule)72, (ELogAuthor)21, "动态改变目标的子弹必须设置 基础设置.网络同步类型 为 网络同步子弹", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			ActiveBulletHandle bulletHandleById = BulletModel.Instance.GetBulletHandleById(bulletInfo.BulletEntityId);
			long creatureDataId = CreatureModel.Instance.GetCreatureDataId(targetId);
			ModifyBulletParamsPush val = ModifyBulletParamsPush.Create();
			val.ModifyBulletParams = new ModifyBulletParams
			{
				CombatCommon = null,
				Handle = bulletHandleById,
				TargetId = creatureDataId
			};
			CombatNet.Instance.Send((EPushMessageId)16856, bulletInfo.Attacker, (IMessage)(object)val);
			_ = BulletConstant.Instance.OpenMoveLog;
			bulletInfo.TargetIdLast = targetId;
		}
	}
}
