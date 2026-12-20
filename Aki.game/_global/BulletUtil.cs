using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Google.Protobuf;
using UnrealEngine;

public class BulletUtil
{
	private const float QUARTER_PI_DEGREE = 45f;

	[StaticVariableRuleIgnore]
	protected static Rotator TmpRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	protected static Rotator TmpRotator2 = Rotator.Create();

	[StaticVariableRuleIgnore]
	protected static Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	protected static Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	protected static Vector TmpVector = Vector.Create();

	private static readonly int DyingTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"];

	private static readonly int IgnoreBulletTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不被子弹命中"];

	private static readonly int IgnoreEnemyBulletTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不被敌方子弹命中"];

	[StaticVariableRuleIgnore]
	private static readonly Vector TempClampVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator TempClampRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, int> PatternIdMap = new Dictionary<string, int>();

	public static Nullable GetTargetLocation(BaseActorComponent? target, FName boneName, BulletInfo bulletInfo)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (bulletInfo.BulletDataMain.Move.TrackTarget == EBulletTarget.外部传入坐标)
		{
			return bulletInfo.BulletInitParams.InitTargetLocation;
		}
		if (target == null || !((EntityComponent)target).Valid)
		{
			if (bulletInfo.BulletDataMain.Move.TrackTarget == EBulletTarget.父子弹位置 && bulletInfo.HasParentBulletLastLocation)
			{
				return bulletInfo.ParentBulletLastLocation.ToUeVector(false);
			}
			return null;
		}
		return target.GetSocketLocation(bulletInfo.BulletInitParams.TrackTargetSocketName ?? boneName);
	}

	public static bool VictimInValid(Entity? victim)
	{
		if (victim != null && ((ObjectBase)victim).Valid)
		{
			return DoesEntityContainsAnyTag(victim, DyingTagId, IgnoreBulletTagId);
		}
		return true;
	}

	public static bool AttackedCondition(BulletInfo bulletInfo, BaseActorComponent victim, bool checkVictimValid = true)
	{
		if (checkVictimValid && VictimInValid((victim != null) ? ((EntityComponent)victim).Entity : null))
		{
			LogVictimInValid(bulletInfo, (victim != null) ? ((EntityComponent)victim).Entity : null);
			return false;
		}
		return AttackedCampCondition(bulletInfo, victim);
	}

	public static void LogVictimInValid(BulletInfo bulletInfo, Entity? victim)
	{
		_ = BulletConstant.Instance.OpenHitActorLog;
	}

	public static bool AttackedCampCondition(BulletInfo bulletInfo, BaseActorComponent victim)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		CreatureDataComponent component = ((EntityComponent)victim).Entity.GetComponent<CreatureDataComponent>();
		if (bulletInfo.BulletCamp == 11)
		{
			if ((int)component.GetEntityType() == 7)
			{
				return component.GetPlayerId() == bulletInfo.AttackerPlayerId;
			}
			int num = (GameModeModel.Instance.IsMulti ? SceneTeamModel.Instance.GetTeamItem(bulletInfo.AttackerPlayerId, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.PlayerId,
				IsControl = true
			}).EntityHandle.Id : Global.BaseCharacter.GetEntityIdNoBlueprint());
			if (CharacterModel.Instance.IsValid(num))
			{
				return num == ((ObjectBase)((EntityComponent)victim).Entity).Id;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", bulletInfo.BulletRowName);
			buffer[1] = ("Attacker", bulletInfo.AttackerActorComp?.Owner);
			buffer[2] = ("CurrentEntityId", num);
			instance.Error((ELogModule)74, (ELogAuthor)21, "子弹对小队攻击，找不到当前控制玩家", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ECamp attackerCamp = bulletInfo.AttackerCamp;
		ECamp targetCamp = ECamp.Player;
		if ((int)component.GetEntityType() != 0)
		{
			targetCamp = component.GetEntityCamp();
		}
		EBulletCamp eBulletCamp = (EBulletCamp)(2 * (int)CampUtils.GetCampRelationship(attackerCamp, targetCamp));
		BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
		if (victim == attackerActorComp)
		{
			if ((bulletInfo.BulletCamp & 1) != 0)
			{
				return true;
			}
			_ = BulletConstant.Instance.OpenHitActorLog;
			return false;
		}
		if (((uint)bulletInfo.BulletCamp & (uint)eBulletCamp) == 0)
		{
			_ = BulletConstant.Instance.OpenHitActorLog;
			return false;
		}
		if (eBulletCamp == EBulletCamp.Enemy && DoesEntityContainsTag(((EntityComponent)victim).Entity, IgnoreEnemyBulletTagId))
		{
			_ = BulletConstant.Instance.OpenHitActorLog;
			return false;
		}
		return true;
	}

	public static bool DoesEntityContainsAnyTag(Entity? entity, int gameplayTagIdA, int gameplayTagIdB)
	{
		if (entity == null)
		{
			return false;
		}
		LevelTagComponent component = entity.GetComponent<LevelTagComponent>();
		if (component != null && (component.HasTag(gameplayTagIdA) || component.HasTag(gameplayTagIdB)))
		{
			return true;
		}
		BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
		if (component2 != null)
		{
			if (!component2.HasTag(gameplayTagIdA))
			{
				return component2.HasTag(gameplayTagIdB);
			}
			return true;
		}
		return false;
	}

	public static bool DoesEntityContainsTag(Entity? entity, int gameplayTagId)
	{
		if (entity == null)
		{
			return false;
		}
		LevelTagComponent component = entity.GetComponent<LevelTagComponent>();
		if (component != null && component.HasTag(gameplayTagId))
		{
			return true;
		}
		return entity.GetComponent<BaseTagComponent>()?.HasTag(gameplayTagId) ?? false;
	}

	public static CharacterActorComponent? GetCurrentRole(BulletInfo bulletInfo)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			EntityHandle? entityHandle = SceneTeamModel.Instance.GetTeamItem(bulletInfo.AttackerPlayerId, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.PlayerId,
				IsControl = true
			}).EntityHandle;
			if (entityHandle == null)
			{
				return null;
			}
			WorldEntity? entity = entityHandle.Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<CharacterActorComponent>();
		}
		return Global.BaseCharacter?.CharacterActorComponent;
	}

	public static bool ShakeTest(BulletInfo bulletInfo, BaseActorComponent victim)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (!CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(bulletInfo.AttackerHandle))
		{
			return false;
		}
		BaseTagComponent component = ((EntityComponent)victim).Entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.不接受命中特效"]))
		{
			return false;
		}
		bool flag = false;
		BulletDataRender render = bulletInfo.BulletDataMain.Render;
		if (victim is CharacterActorComponent { IsRoleAndCtrlByMe: not false } && render.VictimCameraShakeOnHit != FName.NAME_None && render.CameraShakeCountMax > bulletInfo.ShakeNumbers && !CameraUtility.CheckIsAiControlRole(((EntityComponent)victim).Entity))
		{
			flag = true;
		}
		if (bulletInfo.Attacker != null && bulletInfo.IsAutonomousProxy && (render.AttackerCameraShakeOnHit != FName.NAME_None || render.AttackerCameraShakeOnHitWeakPoint != FName.NAME_None) && render.CameraShakeCountMax > bulletInfo.ShakeNumbers && IsPlayerOrSummons(bulletInfo) && CheckAttackerAiControlEffective(bulletInfo))
		{
			flag = true;
		}
		if (flag)
		{
			bulletInfo.ShakeNumbers++;
		}
		return flag;
	}

	public static bool CheckAttackerAiControlEffective(BulletInfo bulletInfo)
	{
		BulletDataMain? bulletDataMain = bulletInfo.BulletDataMain;
		if (bulletDataMain != null && bulletDataMain.Render.AiControlEffective)
		{
			return true;
		}
		return !CameraUtility.CheckIsAiControlRole((Entity?)(object)bulletInfo.AttackerHandle?.Entity);
	}

	public static bool IsPlayerOrSummons(BulletInfo bulletInfo)
	{
		if (bulletInfo.AttackerActorComp.IsRoleAndCtrlByMe)
		{
			return true;
		}
		if (!bulletInfo.AttackerActorComp.IsAutonomousProxy)
		{
			return false;
		}
		CreatureDataComponent attackerCreatureDataComp = bulletInfo.AttackerCreatureDataComp;
		int summonerPlayerId = attackerCreatureDataComp.GetSummonerPlayerId();
		if (summonerPlayerId != 0 && summonerPlayerId == PlayerInfoModel.Instance.GetId())
		{
			if (bulletInfo.BulletDataMain.Render.CameraShakeToSummonOwner)
			{
				return true;
			}
			if (FollowUtils.IsFollowingPlayer(attackerCreatureDataComp.GetCreatureDataId(), summonerPlayerId))
			{
				return true;
			}
		}
		return false;
	}

	public static void SummonBullet(BulletInfo bulletInfo, EBulletChildrenType childrenType, Entity victim, bool isStayInCharacter, Vector? impactPoint = null, Vector? lastFramePosition = null, bool createOnAuthority = true)
	{
		if (!bulletInfo.NeedDestroy)
		{
			BulletActionInfoSummonBullet bulletActionInfoSummonBullet = BulletController.Instance.GetActionCenter().CreateBulletActionInfo(EBulletAction.SummonBullet) as BulletActionInfoSummonBullet;
			bulletActionInfoSummonBullet.ChildrenType = childrenType;
			bulletActionInfoSummonBullet.Victim = victim;
			bulletActionInfoSummonBullet.IsStayInCharacter = isStayInCharacter;
			bulletActionInfoSummonBullet.CreateOnAuthority = createOnAuthority;
			if (impactPoint != null)
			{
				bulletActionInfoSummonBullet.ParentImpactPoint = Vector.Create((IVector)(object)impactPoint);
			}
			if (lastFramePosition != null)
			{
				bulletActionInfoSummonBullet.ParentLastPosition = Vector.Create((IVector)(object)lastFramePosition);
			}
			BulletController.Instance.GetActionRunner().AddAction(bulletInfo, bulletActionInfoSummonBullet);
		}
	}

	public static bool CheckSupport(BulletInfo bulletInfo, ECamp otherBulletCamp)
	{
		List<ECamp> supportCamp = bulletInfo.BulletDataMain.Execution.SupportCamp;
		if (supportCamp != null && supportCamp.Count > 0)
		{
			foreach (ECamp item in supportCamp)
			{
				if (item == otherBulletCamp)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void ProcessHandOverEffectToSon(BulletInfo bulletInfo, Entity? sonBulletEntity)
	{
		if (sonBulletEntity != null && ((ObjectBase)sonBulletEntity).Valid)
		{
			BulletInfo bulletInfo2 = (sonBulletEntity as BulletEntity).GetBulletInfo();
			if (bulletInfo2.BulletDataMain.Render.HandOverParentEffect)
			{
				BulletStaticFunction.HandOverEffects(bulletInfo, bulletInfo2);
			}
		}
	}

	public static void FrozenBulletTime(BulletInfo bulletInfo, float time)
	{
		bulletInfo.FrozenTime = time * (float)TimeUtil.Instance.InverseMillisecond;
		BulletFrozen(bulletInfo);
	}

	public static void BulletFrozen(BulletInfo bulletInfo)
	{
		bulletInfo.IsFrozen = true;
		BulletActorComponent actorComponent = bulletInfo.ActorComponent;
		if (actorComponent != null)
		{
			actorComponent.SetBulletCustomTimeDilation(0f);
			BulletStaticFunction.SetBulletEffectTimeScale(bulletInfo.EffectInfo, 0.0);
		}
	}

	public static void BulletUnfrozen(BulletInfo bulletInfo)
	{
		bulletInfo.IsFrozen = false;
		BulletActorComponent? actorComponent = bulletInfo.ActorComponent;
		Entity? attacker = bulletInfo.Attacker;
		float bulletCustomTimeDilation = ((attacker == null) ? ((float?)null) : attacker.GetComponent<PawnTimeScaleComponent>()?.GetTopForeverTimeScale(ESourceEffectGroup.LogicAndView)) ?? CharacterModel.Instance.InverseSelfCenteredTimeDilation;
		actorComponent.SetBulletCustomTimeDilation(bulletCustomTimeDilation);
		BulletStaticFunction.SetBulletEffectTimeScale(bulletInfo.EffectInfo, 1.0);
	}

	public static void FrozenCharacterBullet(int entityId, string? bulletRowName = null, float time = 0f)
	{
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(entityId);
		if (bulletSetByAttacker == null)
		{
			return;
		}
		foreach (BulletEntity item in bulletSetByAttacker)
		{
			BulletInfo bulletInfo = item.GetBulletInfo();
			if (StringUtils.IsEmpty(bulletRowName) || bulletInfo.BulletDataMain.BulletName == bulletRowName)
			{
				FrozenBulletTime(bulletInfo, time);
			}
		}
	}

	public static void UnFrozenCharacterBullet(int entityId, string? bulletRowName = null)
	{
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(entityId);
		if (bulletSetByAttacker == null)
		{
			return;
		}
		foreach (BulletEntity item in bulletSetByAttacker)
		{
			BulletInfo bulletInfo = item.GetBulletInfo();
			if (StringUtils.IsEmpty(bulletRowName) || bulletInfo.BulletDataMain.BulletName == bulletRowName)
			{
				BulletUnfrozen(bulletInfo);
			}
		}
	}

	public static void SetCharacterBulletTimeScale(int entityId, float timeScale, Dictionary<int, int> handleMap, ETimeScaleSourceType sourceType = ETimeScaleSourceType.InnerPauseLock)
	{
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(entityId);
		if (bulletSetByAttacker == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (BulletEntity item in bulletSetByAttacker)
		{
			BulletInfo bulletInfo = item.GetBulletInfo();
			int id = ((ObjectBase)item).Id;
			hashSet.Add(id);
			if (!bulletInfo.IsFrozen && !handleMap.ContainsKey(id) && bulletInfo.TimeScaleList != null && bulletInfo.TimeScaleMap != null)
			{
				int num = SetTimeScale(bulletInfo, int.MaxValue, timeScale, null, float.PositiveInfinity, sourceType);
				if (num > 0)
				{
					handleMap[id] = num;
				}
			}
		}
		List<int> list = new List<int>();
		foreach (int key in handleMap.Keys)
		{
			if (!hashSet.Contains(key))
			{
				list.Add(key);
			}
		}
		foreach (int item2 in list)
		{
			handleMap.Remove(item2);
		}
	}

	public static void RemoveCharacterBulletTimeScale(int entityId, Dictionary<int, int> handleMap)
	{
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(entityId);
		if (bulletSetByAttacker != null)
		{
			foreach (BulletEntity item in bulletSetByAttacker)
			{
				BulletInfo bulletInfo = item.GetBulletInfo();
				int id = ((ObjectBase)item).Id;
				if (handleMap.TryGetValue(id, out var value) && bulletInfo.TimeScaleMap != null)
				{
					RemoveTimeScale(bulletInfo, value);
				}
			}
		}
		handleMap.Clear();
	}

	public static int SetTimeScale(BulletInfo bulletInfo, int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, double elapsedTime = 0.0, int timeScaleId = 0)
	{
		if (duration <= 0f || bulletInfo.BulletDataMain.TimeScale.TimeScaleWithAttacker)
		{
			return 0;
		}
		if (elapsedTime > 0.0 && elapsedTime >= (double)duration)
		{
			return 0;
		}
		double num = Time.Instance.WorldTimeSeconds - elapsedTime;
		double endTime = num + (double)duration;
		int num2 = timeScaleId;
		if (timeScaleId >= 0)
		{
			bulletInfo.TimeScaleId++;
			num2 = bulletInfo.TimeScaleId;
		}
		TimeScale timeScale = new TimeScale(num, endTime, priority, timeDilation, curve, duration, num2, sourceType, PawnTimeScaleComponent.getSourceGroup(sourceType));
		bulletInfo.TimeScaleList.Push(timeScale);
		bulletInfo.TimeScaleMap[num2] = timeScale;
		return num2;
	}

	public static void RemoveTimeScale(BulletInfo bulletInfo, int id)
	{
		if (bulletInfo.TimeScaleMap.TryGetValue(id, out TimeScale value))
		{
			value.MarkDelete = true;
		}
	}

	public static void SetVictimTimeScale(int bulletEntityId, int victimEntityId, PawnTimeScaleComponent victimTimeScaleComp, int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, bool removeHitTimeScaleOnDestroy, bool needAddSceneItemTag = false)
	{
		if (duration <= 0f)
		{
			return;
		}
		int num = victimTimeScaleComp.SetTimeScale(priority, timeDilation, curve, duration, sourceType, needAddSceneItemTag, immuneSelfCenter: true);
		if (removeHitTimeScaleOnDestroy && num > 0)
		{
			BulletCollisionInfo bulletCollisionInfo = EntitySystem.Instance.Get<BulletEntity>(bulletEntityId)?.GetBulletInfo().CollisionInfo;
			if (bulletCollisionInfo != null)
			{
				bulletCollisionInfo.HitTimeScaleEntityMap[victimEntityId] = num;
			}
		}
	}

	public static bool GetHitRotator(BulletInfo bulletInfo, BaseActorComponent victimActorComp, Rotator outRotator)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		outRotator.FromUeRotator(victimActorComp.ActorRotationProxy);
		EBulletRelativeDir relativeDirection = bulletInfo.BulletDataMain.Base.RelativeDirection;
		if (relativeDirection == EBulletRelativeDir.None)
		{
			return false;
		}
		if (victimActorComp is CharacterActorComponent characterActorComponent)
		{
			BaseTagComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseTagComponent>();
			if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]))
			{
				return false;
			}
			if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"]))
			{
				return false;
			}
		}
		BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
		Vector val = Vector.Create();
		switch (relativeDirection)
		{
		case EBulletRelativeDir.Owner:
			val.FromUeVector(attackerActorComp.ActorLocationProxy);
			val.SubtractionEqual(victimActorComp.ActorLocationProxy);
			MathUtils.Instance.LookRotationUpFirst(val, victimActorComp.ActorUpProxy, (object)outRotator);
			break;
		case EBulletRelativeDir.BulletCenter:
			val.FromUeVector(bulletInfo.ActorComponent.ActorLocationProxy);
			val.SubtractionEqual(victimActorComp.ActorLocationProxy);
			MathUtils.Instance.LookRotationUpFirst(val, victimActorComp.ActorUpProxy, (object)outRotator);
			break;
		case EBulletRelativeDir.BulletForward:
		{
			bool flag = bulletInfo.AttackerMoveComp?.IsStandardGravity ?? true;
			if (bulletInfo.MoveInfo.BulletSpeedDir.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
			{
				if (flag)
				{
					FVectorDouble actorForward = bulletInfo.ActorComponent.ActorForward;
					val.FromUeVector(ref actorForward);
					val.Z = 0.0;
					val.MultiplyEqual(-1.0);
				}
				else
				{
					Vector.VectorPlaneProject(bulletInfo.ActorComponent.ActorForwardProxy, bulletInfo.AttackerMoveComp.GravityUp, val);
					val.MultiplyEqual(-1.0);
				}
				MathUtils.Instance.LookRotationUpFirst(val, victimActorComp.ActorUpProxy, (object)outRotator);
			}
			else
			{
				if (flag)
				{
					val.Set(0.0 - bulletInfo.MoveInfo.BulletSpeedDir.X, 0.0 - bulletInfo.MoveInfo.BulletSpeedDir.Y, 0.0);
				}
				else
				{
					Vector.VectorPlaneProject(bulletInfo.MoveInfo.BulletSpeedDir, bulletInfo.AttackerMoveComp.GravityUp, val);
					val.MultiplyEqual(-1.0);
				}
				MathUtils.Instance.LookRotationUpFirst(val, victimActorComp.ActorUpProxy, (object)outRotator);
			}
			break;
		}
		case EBulletRelativeDir.BulletCenterRelative:
			if (SpaceUtils.IsLocationInSideBullet(bulletInfo, victimActorComp.ActorLocationProxy))
			{
				val.FromUeVector(victimActorComp.ActorLocationProxy);
				val.SubtractionEqual(bulletInfo.ActorComponent.ActorLocationProxy);
				MathUtils.Instance.LookRotationUpFirst(val, victimActorComp.ActorUpProxy, (object)outRotator);
			}
			else
			{
				val.FromUeVector(bulletInfo.ActorComponent.ActorLocationProxy);
				val.SubtractionEqual(victimActorComp.ActorLocationProxy);
				MathUtils.Instance.LookRotationUpFirst(val, victimActorComp.ActorUpProxy, (object)outRotator);
			}
			break;
		}
		return true;
	}

	public static FRotator SetHitRotator(BulletInfo bulletInfo, BaseActorComponent victimActorComp, float yawOffset)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (!GetHitRotator(bulletInfo, victimActorComp, TmpRotator))
		{
			return TmpRotator.ToUeRotator();
		}
		BaseTagComponent component = ((EntityComponent)victimActorComp).Entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.霸体"]))
		{
			return TmpRotator.ToUeRotator();
		}
		TmpRotator2.Set(0f, yawOffset, 0f);
		TmpRotator.Quaternion(TmpQuat);
		TmpRotator2.Quaternion(TmpQuat2);
		TmpQuat.Multiply(TmpQuat2, TmpQuat);
		TmpQuat.Rotator(TmpRotator);
		victimActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "BulletUtil", sweep: false);
		if (victimActorComp is CharacterActorComponent characterActorComponent)
		{
			characterActorComponent.SetInputRotator((IRotator)(object)TmpRotator);
		}
		return TmpRotator.ToUeRotator();
	}

	public static EHitAnim? GetOverrideHitAnimByAngle(BaseActorComponent victimActorComp, EHitAnim? origHitAnim, float damageFromYaw)
	{
		EHitAnim? result = origHitAnim;
		bool flag = victimActorComp is SceneItemActorComponent;
		BulletModel instance = BulletModel.Instance;
		bool flag2 = result.HasValue && instance.SelfAdaptBeHitAnim.Contains(result.Value);
		if (flag2 | flag)
		{
			float yaw = victimActorComp.ActorRotationProxy.Yaw;
			int num = (int)Math.Floor(((damageFromYaw - 180f - yaw + 45f) % 360f + 360f) % 360f / 90f);
			if (flag2)
			{
				result = ((!instance.HeavyHitAnim.Contains(result.Value)) ? new EHitAnim?(instance.Index2LightHitAnimMap[num]) : new EHitAnim?(instance.Index2HeavyHitAnimMap[num]));
			}
			else if (flag)
			{
				result = instance.Index2HeavyHitAnimMap[num];
			}
		}
		return result;
	}

	public static bool CheckBulletAttackerExist(BulletInfo bulletInfo)
	{
		EntityHandle? attackerHandle = bulletInfo.AttackerHandle;
		if (attackerHandle == null || !attackerHandle.Valid)
		{
			return false;
		}
		long? num = bulletInfo.AttackerCreatureDataComp?.GetCreatureDataId();
		if (num.HasValue && num == BulletModel.Instance?.SceneBulletOwnerId)
		{
			return true;
		}
		return bulletInfo.AttackerActorComp?.Owner != null;
	}

	public static FRotator FindLookAtRotDouble(Vector start, FVectorDouble end, bool keepUp, FVectorDouble upVector)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Vector val = BulletPool.CreateVector();
		val.FromUeVector(ref end);
		Vector val2 = BulletPool.CreateVector();
		val2.FromUeVector(start);
		val.SubtractionEqual(val2);
		FVectorDouble val3;
		if (keepUp)
		{
			val3 = val.ToUeVector(false);
			FRotator result = UKismetMathLibrary.D_MakeRotFromZX(ref upVector, ref val3);
			BulletPool.RecycleVector(val);
			BulletPool.RecycleVector(val2);
			return result;
		}
		val.Normalize(9.99999993922529E-09);
		Vector val4 = BulletPool.CreateVector();
		Vector val5 = BulletPool.CreateVector();
		val4.FromUeVector(ref upVector);
		Vector.CrossProduct(val4, val, val5);
		val5.Normalize(9.99999993922529E-09);
		Vector.CrossProduct(val, val5, val4);
		val3 = val4.ToUeVector(false);
		FVectorDouble val6 = val.ToUeVector(false);
		FRotator result2 = UKismetMathLibrary.D_MakeRotFromZX(ref val3, ref val6);
		BulletPool.RecycleVector(val4);
		BulletPool.RecycleVector(val5);
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val2);
		return result2;
	}

	public static FRotator FindLookAtRotDoubleStandard(Vector start, FVectorDouble end, bool keepUp)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val3;
		if (keepUp)
		{
			Vector val = BulletPool.CreateVector();
			val.FromUeVector(ref end);
			Vector val2 = BulletPool.CreateVector();
			val2.FromUeVector(start);
			val.SubtractionEqual(val2);
			val3 = val.ToUeVector(false);
			FRotator result = UKismetMathLibrary.D_MakeRotFromZX(ref Vector.UpVectorDouble, ref val3);
			BulletPool.RecycleVector(val);
			BulletPool.RecycleVector(val2);
			return result;
		}
		val3 = start.ToUeVector(false);
		return UKismetMathLibrary.D_FindLookAtRotation(ref val3, ref end);
	}

	public static void ClampBeginRotator(BulletInfo bulletInfo)
	{
		Dictionary<EBulletBeginVelocityLimit, float> beginVelocityLimitMap = bulletInfo.BulletDataMain.Move.BeginVelocityLimitMap;
		if (beginVelocityLimitMap.Count > 0)
		{
			CharacterMoveComponent? attackerMoveComp = bulletInfo.AttackerMoveComp;
			if (attackerMoveComp == null || attackerMoveComp.IsStandardGravity)
			{
				ClampBeginRotatorStandard(bulletInfo);
				return;
			}
			bulletInfo.MoveInfo.BeginSpeedRotator.Vector(TempClampVector);
			bulletInfo.AttackerActorComp.ActorQuatProxy.UnRotateVector(TempClampVector, TempClampVector);
			TempClampVector.Rotation((IRotator)(object)TempClampRotator);
			float num = -1f * beginVelocityLimitMap.GetValueOrDefault(EBulletBeginVelocityLimit.下角度范围, 90f);
			float valueOrDefault = beginVelocityLimitMap.GetValueOrDefault(EBulletBeginVelocityLimit.上角度范围, 90f);
			TempClampRotator.Pitch = (float)MathUtils.Instance.ClampAngle((double)TempClampRotator.Pitch, (double)num, (double)valueOrDefault);
			float num2 = -1f * beginVelocityLimitMap.GetValueOrDefault(EBulletBeginVelocityLimit.左角度范围, 90f);
			float valueOrDefault2 = beginVelocityLimitMap.GetValueOrDefault(EBulletBeginVelocityLimit.右下角度范围, 90f);
			TempClampRotator.Yaw = (float)MathUtils.Instance.ClampAngle((double)TempClampRotator.Yaw, (double)num2, (double)valueOrDefault2);
			TempClampRotator.Vector(TempClampVector);
			bulletInfo.AttackerActorComp.ActorQuatProxy.RotateVector(TempClampVector, TempClampVector);
			TempClampVector.Rotation((IRotator)(object)bulletInfo.MoveInfo.BeginSpeedRotator);
		}
	}

	private static void ClampBeginRotatorStandard(BulletInfo bulletInfo)
	{
		Dictionary<EBulletBeginVelocityLimit, float> beginVelocityLimitMap = bulletInfo.BulletDataMain.Move.BeginVelocityLimitMap;
		if (beginVelocityLimitMap.Count > 0)
		{
			Rotator val = BulletPool.CreateRotator();
			val.FromUeRotator(bulletInfo.AttackerActorComp.ActorRotationProxy);
			Rotator val2 = BulletPool.CreateRotator();
			val2.FromUeRotator(bulletInfo.MoveInfo.BeginSpeedRotator);
			float num = 0.1f;
			if (!beginVelocityLimitMap.TryGetValue(EBulletBeginVelocityLimit.上角度范围, out var value))
			{
				value = 180f - num;
			}
			if (!beginVelocityLimitMap.TryGetValue(EBulletBeginVelocityLimit.下角度范围, out var value2))
			{
				value2 = 180f - num;
			}
			bulletInfo.MoveInfo.BeginSpeedRotator.Pitch = (float)MathUtils.Instance.ClampAngle((double)val2.Pitch, (double)(val.Pitch - value2), (double)(val.Pitch + value));
			if (!beginVelocityLimitMap.TryGetValue(EBulletBeginVelocityLimit.右下角度范围, out var value3))
			{
				value3 = 180f - num;
			}
			if (!beginVelocityLimitMap.TryGetValue(EBulletBeginVelocityLimit.左角度范围, out var value4))
			{
				value4 = 180f - num;
			}
			bulletInfo.MoveInfo.BeginSpeedRotator.Yaw = (float)MathUtils.Instance.ClampAngle((double)val2.Yaw, (double)(val.Yaw - value4), (double)(val.Yaw + value3));
			_ = BulletConstant.Instance.OpenMoveLog;
			bulletInfo.MoveInfo.BeginSpeedRotator.Roll = 0f;
			BulletPool.RecycleRotator(val);
			BulletPool.RecycleRotator(val2);
		}
	}

	public static long? GetSkillContextId(Entity? owner, int skillId)
	{
		BaseSkillComponent baseSkillComponent = ((owner != null) ? owner.GetComponent<BaseSkillComponent>() : null);
		if (baseSkillComponent == null)
		{
			return null;
		}
		long? result = baseSkillComponent?.GetSkill(skillId)?.CombatMessageId;
		if (!result.HasValue && baseSkillComponent != null)
		{
			Entity entity = ((EntityComponent)baseSkillComponent).Entity;
			if (entity != null)
			{
				_ = ((ObjectBase)entity).Id;
				if (true)
				{
					long summonerId = EntitySystem.Instance.GetComponent<CreatureDataComponent>(((baseSkillComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)baseSkillComponent).Entity?)).Id).GetValueOrDefault()).GetSummonerId();
					if (summonerId > 0)
					{
						WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(summonerId)?.Entity;
						result = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseSkillComponent>() : null)?.GetSkill(skillId)?.CombatMessageId;
					}
					else
					{
						WorldEntity? worldEntity2 = PhantomUtil.GetSummonedEntity((baseSkillComponent != null) ? ((EntityComponent)baseSkillComponent).Entity : null, (ESummonType)2)?.Entity;
						result = ((worldEntity2 != null) ? ((Entity)worldEntity2).GetComponent<BaseSkillComponent>() : null)?.GetSkill(skillId)?.CombatMessageId;
					}
				}
			}
		}
		return result;
	}

	public static int CreateBulletFromAN(Entity owner, string bulletRowName, Nullable initialTransform, int skillId, bool needSync, long? preContextId, Nullable targetLocation = null, Nullable locationOffset = null, Nullable beginRotatorOffset = null)
	{
		return CreateBulletFromANInternal(owner, bulletRowName, initialTransform, skillId, needSync, preContextId, targetLocation, locationOffset, beginRotatorOffset);
	}

	public static int CreateBulletFromAN(TsBaseCharacter owner, string bulletRowName, Nullable initialTransform, int skillId, bool needSync, long? preContextId, Nullable targetLocation = null, Nullable locationOffset = null, Nullable beginRotatorOffset = null)
	{
		return CreateBulletFromANInternal(owner.GetEntityNoBlueprint(), bulletRowName, initialTransform, skillId, needSync, preContextId, targetLocation, locationOffset, beginRotatorOffset);
	}

	private static int CreateBulletFromANInternal(Entity owner, string bulletRowName, Nullable initialTransform, int skillId, bool needSync, long? preContextId, Nullable targetLocation = null, Nullable locationOffset = null, Nullable beginRotatorOffset = null)
	{
		long? skillContextId = GetSkillContextId(owner, skillId);
		BulletController.BulletCreateParams bulletCreateParams = new BulletController.BulletCreateParams
		{
			SkillId = skillId,
			SkillContextId = skillContextId.GetValueOrDefault(),
			SyncType = (needSync ? EBulletSyncType.SyncCreate : EBulletSyncType.Local),
			InitTargetLocation = targetLocation,
			LocationOffset = locationOffset,
			BeginRotatorOffset = beginRotatorOffset,
			BattleContext = ((owner == null) ? null : owner.GetComponent<BaseSkillComponent>()?.GetSkill(skillId)?.BattleContext)
		};
		return ((ObjectBase)(BulletController.Instance.CreateBulletCustomTarget(owner, bulletRowName, initialTransform, bulletCreateParams, preContextId, EBulletCreateSource.Skill)?)).Id ?? 0;
	}

	public static int SpawnPatternFromAN(Entity ownerEntity, UKuroBulletPatternDataAsset patternData, int skillId, long? preContextId, string assetPath)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		FWorldEntityBulletParam val = new FWorldEntityBulletParam();
		if (preContextId.HasValue)
		{
			int num = ++BulletModel.Instance.PatternHandleIdGen;
			if (!PatternIdMap.TryGetValue(assetPath, out var value))
			{
				value = UGASBPLibrary.FnvHash(assetPath);
				PatternIdMap[assetPath] = value;
			}
			long num2 = CombatMessageModel.Instance.GenMessageId();
			BulletPatternPush val2 = BulletPatternPush.Create();
			val2.BulletPatternHandleId = num;
			val2.BulletPatternId = value;
			CombatNet.Instance.Send((EPushMessageId)29391, ownerEntity, (IMessage)(object)val2, preContextId.Value, num2);
			val.MessageId = num2;
		}
		else
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "SpawnPatternFromAN 缺少上下文", default(ReadOnlySpan<(string, object)>));
		}
		val.SkillId = skillId;
		long? skillContextId = GetSkillContextId(ownerEntity, skillId);
		if (skillContextId.HasValue)
		{
			val.SkillMessageId = skillContextId.Value;
		}
		return BulletController.Instance.SpawnPattern(ownerEntity, patternData, val);
	}

	public static void DestroyPatternById(int patternId)
	{
		BulletController.Instance.DestroyPatternById(patternId);
	}

	public static bool AttachParentEffectSkeleton(BulletInfo bulletInfo, AActor effectActor, int effectId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMove move = bulletInfo.BulletDataMain.Move;
		if (move.IsLockScale)
		{
			bulletInfo.Actor.RootComponent.SetAbsolute(false, false, true);
		}
		bulletInfo.ClearCacheLocationAndRotation();
		bulletInfo.ActorComponent.ResetAllCachedTime();
		bulletInfo.ActorComponent.NeedDetach = true;
		EffectSystem.Instance.AttachToEffectSkeletalMesh(effectId, bulletInfo.Actor, new Nullable(move.BoneName), (EAttachmentRule)0);
		if (BulletConstant.Instance.OpenMoveLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Bullet", bulletInfo.BulletRowName);
			buffer[1] = ("NeedDetach", bulletInfo.ActorComponent.NeedDetach);
			instance.Info((ELogModule)74, (ELogAuthor)21, "BulletUtil.AttachParentEffectSkeleton", (ReadOnlySpan<(string, object)>)buffer);
		}
		FHitResult val = null;
		bulletInfo.Actor.D_K2_SetActorRelativeLocation(bulletInfo.BornLocationOffset.ToUeVector(false), false, ref val, false);
		FHitResult val2 = null;
		bulletInfo.Actor.K2_SetActorRelativeRotation(Rotator.ZeroRotator, false, ref val2, true);
		return true;
	}

	public static void AroundBulletAxisAndBeginVector(Vector traceParam0, Vector traceParam1, Vector roundAxis, Vector beginVector, BaseActorComponent? actorComp = null, Vector? gravityUp = null)
	{
		if (actorComp != null)
		{
			Vector val = BulletPool.CreateVector();
			if (traceParam1.X > 0.0)
			{
				val.Set(Math.Cos(traceParam0.Z * 0.01745329238474369), 0.0, Math.Sin(traceParam0.Z * 0.01745329238474369));
				actorComp.ActorQuatProxy.RotateVector(val, roundAxis);
				beginVector.FromUeVector(actorComp.ActorRightProxy);
			}
			else if (traceParam1.Y > 0.0)
			{
				val.Set(Math.Sin(traceParam0.Z * 0.01745329238474369), Math.Cos(traceParam0.Z * 0.01745329238474369), 0.0);
				actorComp.ActorQuatProxy.RotateVector(val, roundAxis);
				beginVector.FromUeVector(actorComp.ActorUpProxy);
			}
			else
			{
				val.Set(0.0, Math.Sin(traceParam0.Z * 0.01745329238474369), Math.Cos(traceParam0.Z * 0.01745329238474369));
				actorComp.ActorQuatProxy.RotateVector(val, roundAxis);
				beginVector.FromUeVector(actorComp.ActorForwardProxy);
			}
			BulletPool.RecycleVector(val);
		}
		else if (gravityUp != null)
		{
			double z = traceParam0.Z;
			if (traceParam1.X > 0.0)
			{
				Vector.Lerp(Vector.ForwardVectorProxy, gravityUp, (double)(float)MathUtils.Instance.Clamp(z, 0.0, 180.0), roundAxis);
				gravityUp.CrossProduct(Vector.ForwardVectorProxy, beginVector);
			}
			else if (traceParam1.Y > 0.0)
			{
				Vector val2 = BulletPool.CreateVector();
				gravityUp.CrossProduct(Vector.ForwardVectorProxy, val2);
				Vector.Lerp(val2, Vector.ForwardVectorProxy, (double)(float)MathUtils.Instance.Clamp(z, 0.0, 180.0), roundAxis);
				BulletPool.RecycleVector(val2);
				beginVector.FromUeVector(gravityUp);
			}
			else
			{
				Vector val3 = BulletPool.CreateVector();
				gravityUp.CrossProduct(Vector.ForwardVectorProxy, val3);
				Vector.Lerp(gravityUp, val3, (double)(float)MathUtils.Instance.Clamp(z, 0.0, 180.0), roundAxis);
				BulletPool.RecycleVector(val3);
				beginVector.FromUeVector(Vector.ForwardVectorProxy);
			}
		}
		else if (traceParam1.X > 0.0)
		{
			roundAxis.Set(Math.Cos(traceParam0.Z * 0.01745329238474369), 0.0, Math.Sin(traceParam0.Z * 0.01745329238474369));
			beginVector.FromUeVector(Vector.RightVectorProxy);
		}
		else if (traceParam1.Y > 0.0)
		{
			roundAxis.Set(Math.Sin(traceParam0.Z * 0.01745329238474369), Math.Cos(traceParam0.Z * 0.01745329238474369), 0.0);
			beginVector.FromUeVector(Vector.UpVectorProxy);
		}
		else
		{
			roundAxis.Set(0.0, Math.Sin(traceParam0.Z * 0.01745329238474369), Math.Cos(traceParam0.Z * 0.01745329238474369));
			beginVector.FromUeVector(Vector.ForwardVectorProxy);
		}
	}

	public static bool TagStackCountCondition(int stackCount, string stackCountConditionConf)
	{
		string[] array = stackCountConditionConf.Split('#');
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].Trim();
		}
		if (array2.Length != 2)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "子弹数组Tag条件 格式错误! 参数需要2个!", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!int.TryParse(array2[1], out var result))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "子弹数组Tag条件 格式错误! 参数需要是数字!", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		switch (array2[0])
		{
		case ">":
			return stackCount > result;
		case ">=":
			return stackCount >= result;
		case "<":
			return stackCount < result;
		case "<=":
			return stackCount <= result;
		case "==":
			return stackCount == result;
		case "!=":
			return stackCount != result;
		default:
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "子弹数组Tag条件 格式错误! 不支持的操作符!", default(ReadOnlySpan<(string, object)>));
			return false;
		}
	}

	public static HashSet<string>? CollectParentsId(BulletInfo bulletInfo)
	{
		return null;
	}
}
