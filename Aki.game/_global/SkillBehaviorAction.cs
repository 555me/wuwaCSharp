using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using UnrealEngine;

public class SkillBehaviorAction
{
	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnCalculateLocation = Stat.Create("[SkillBehaviorAction]CalculateLocation", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnCalculateRotation = Stat.Create("[SkillBehaviorAction]CalculateRotation", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnSetLocation = Stat.Create("[SkillBehaviorAction]SetLocation", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnSetRotation = Stat.Create("[SkillBehaviorAction]SetRotation", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnPlayEffect = Stat.Create("[SkillBehaviorAction]PlayEffect", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnCreateBullet = Stat.Create("[SkillBehaviorAction]CreateBullet", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnCamera = Stat.Create("[SkillBehaviorAction]Camera", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnBatchCreate = Stat.Create("[SkillBehaviorAction]BatchCreate", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Rotator TmpRotator = Rotator.Create();

	public static void BeginGroup(TArray<SSkillBehaviorAction> skillBehaviorActionGroup, IBeginSkillBehaviorActionParam param)
	{
		if (param.Entity.GetComponent<CharacterActorComponent>().IsAutonomousProxy)
		{
			for (int i = 0; i < skillBehaviorActionGroup.Num(); i++)
			{
				Begin(skillBehaviorActionGroup.Get(i), param);
			}
		}
	}

	public static void Begin(SSkillBehaviorAction skillBehaviorAction, IBeginSkillBehaviorActionParam param)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = param.Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("技能Id", param.Skill.SkillId);
		buffer[1] = ("技能名", param.Skill.SkillName);
		buffer[2] = ("技能行为", skillBehaviorAction.ActionType);
		SkillUtils.Log(CombatLog.ELogType.Debug, ESkillLogType.SkillBehavior, entity, "SkillBehaviorAction.Begin", buffer);
		try
		{
			switch (TEnumAsByte<ESkillBehaviorActionType>.op_Implicit(skillBehaviorAction.ActionType))
			{
			case ESkillBehaviorActionType.设置位置:
				SetLocation(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.设置朝向:
				SetRotation(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.播放特效:
				PlayEffect(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.创建子弹:
				CreateBullet(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.镜头效果:
				CameraModify(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.特写镜头:
				CameraSequence(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.设置移动状态:
				SetMovementMode(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.设置碰撞:
				SetCollision(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.伴生物使用技能:
				UseSummonSkill(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.Buff增删:
				Buff(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.Tag增删:
				Tag(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.退出脆弱:
				ExitWeakTime(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.播放蒙太奇:
				PlaySkillMontage(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.更新自定义数据:
				UpdateCustomValue(skillBehaviorAction, param);
				break;
			case ESkillBehaviorActionType.批量生成子弹:
				BatchCreate(param.Entity, skillBehaviorAction.CommonConf, param.Skill.SkillId);
				break;
			case ESkillBehaviorActionType.召唤或遣散伴生物:
				SummonOrDismissSummonedEntity(skillBehaviorAction, param);
				break;
			}
		}
		catch (Exception e)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity2 = param.Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("技能Id", param.Skill.SkillId);
			buffer2[1] = ("技能名", param.Skill.SkillName);
			instance.ErrorWithStack(CombatLog.EDebugModule.Skill, entity2, "SkillBehaviorAction.Begin异常", e, buffer2);
		}
	}

	private static void BatchCreate(Entity owner, TSoftObjectPtr<UPrimaryDataAsset> conf, int skillId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SkillBehaviorBatchBulletTask.Create(owner, conf, skillId).StartAsync();
	}

	public static void End(Skill skill)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		if (!SkillBehaviorMisc.ParamMap.TryGetValue(skill, out List<EndSkillBehaviorParam> value) || value == null)
		{
			return;
		}
		foreach (EndSkillBehaviorParam item in value)
		{
			Entity entity = item.Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("技能Id", skill.SkillId);
			buffer[1] = ("技能名", skill.SkillName);
			buffer[2] = ("技能行为", item.ActionType);
			SkillUtils.Log(CombatLog.ELogType.Debug, ESkillLogType.SkillBehavior, entity, "SkillBehaviorAction.End", buffer);
			try
			{
				switch (item.ActionType)
				{
				case ESkillBehaviorActionType.播放特效:
				{
					CharacterGameplayCueComponent component = item.Entity.GetComponent<CharacterGameplayCueComponent>();
					if (item.GameplayCue.HasValue)
					{
						component.RemoveCueByHandle(item.GameplayCue.Value);
					}
					break;
				}
				case ESkillBehaviorActionType.设置移动状态:
				{
					CharacterActorComponent component2 = item.Entity.GetComponent<CharacterActorComponent>();
					if (item.MovementMode.HasValue)
					{
						component2.Actor.KuroSetMovementMode(new SetMovementModeInfo
						{
							Mode = item.MovementMode.Value,
							Context = "[SkillBehaviorAction.End]"
						});
					}
					break;
				}
				case ESkillBehaviorActionType.设置碰撞:
				{
					UCapsuleComponent capsuleComponent = ((ACharacter)item.Entity.GetComponent<CharacterActorComponent>().Actor).CapsuleComponent;
					if (capsuleComponent != null && item.CollisionChannel.HasValue && item.CollisionResponse.HasValue)
					{
						((UPrimitiveComponent)capsuleComponent).SetCollisionResponseToChannel(item.CollisionChannel.Value, item.CollisionResponse.Value);
					}
					break;
				}
				case ESkillBehaviorActionType.伴生物使用技能:
					if (item.SummonSkillComponent != null && item.SummonSkillId.HasValue)
					{
						item.SummonSkillComponent.EndSkill(item.SummonSkillId.Value, "SkillBehaviorAction.End");
					}
					break;
				case ESkillBehaviorActionType.创建子弹:
				case ESkillBehaviorActionType.镜头效果:
				case ESkillBehaviorActionType.特写镜头:
					break;
				}
			}
			catch (Exception e)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity2 = item.Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("技能Id", skill.SkillId);
				buffer2[1] = ("技能名", skill.SkillName);
				buffer2[2] = ("技能行为", item.ActionType);
				instance.ErrorWithStack(CombatLog.EDebugModule.Skill, entity2, "SkillBehaviorAction.End异常", e, buffer2);
			}
		}
		SkillBehaviorMisc.ParamMap.Remove(skill);
	}

	public static FVectorDouble CalculateLocation(SSkillBehaviorAction action, ISkillBehaviorTransformParam param)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2b: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = param.Entity.GetComponent<CharacterActorComponent>();
		Vector val = Vector.Create((IVector)(object)component.ActorLocation);
		Vector val2 = Vector.Create((IVector)(object)component.ActorForward);
		FVectorDouble result = Vector.ZeroVectorDouble;
		ESkillBehaviorLocationType eSkillBehaviorLocationType = TEnumAsByte<ESkillBehaviorLocationType>.op_Implicit(action.LocationType);
		ESkillBehaviorBestSpotType eSkillBehaviorBestSpotType = TEnumAsByte<ESkillBehaviorBestSpotType>.op_Implicit(action.Strategy);
		FVectorDouble val3;
		FQuat rotation;
		FVector forwardVector;
		switch (eSkillBehaviorLocationType)
		{
		case ESkillBehaviorLocationType.技能施法者:
			if (!FNameUtil.IsNothing(action.BoneName))
			{
				FTransformDouble socketTransform2 = component.GetSocketTransform(action.BoneName);
				val3 = socketTransform2.GetLocation();
				val.FromUeVector(ref val3);
				rotation = socketTransform2.GetRotation();
				forwardVector = rotation.GetForwardVector();
				val2.FromUeVector(ref forwardVector);
			}
			break;
		case ESkillBehaviorLocationType.技能目标锁定点:
			if (param.SkillComponent.SkillTarget != null)
			{
				WorldEntity? entity4 = param.SkillComponent.SkillTarget.Entity;
				AActor val7 = ((entity4 == null) ? null : ((Entity)entity4).GetComponent<BaseActorComponent>()?.Owner);
				if (val7 != null)
				{
					(FVectorDouble, FVectorDouble) locationAndDirection5 = SkillBehaviorMisc.GetLocationAndDirection(val7);
					val.FromUeVector(ref locationAndDirection5.Item1);
					val2.FromUeVector(ref locationAndDirection5.Item2);
				}
				FTransformDouble targetTransform = param.SkillComponent.GetTargetTransform();
				FVectorDouble location = targetTransform.GetLocation();
				(UKuroHitResult, Vector)? tuple = SkillBehaviorMisc.TraceWall(component, Vector.Create((IVector)(object)val), Vector.Create((IVector)(object)location), action.DebugTrace);
				if (tuple.HasValue && tuple.Value.Item1 != null)
				{
					Entity entity5 = param.Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("技能Id", param.Skill?.SkillId);
					buffer[1] = ("技能名", param.Skill?.SkillName);
					SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity5, "SkillBehaviorAction.SetLocation技能目标胶囊体中心和技能目标锁定点之间有阻挡，设置位置失败", buffer);
				}
				else
				{
					val.FromUeVector(ref location);
				}
			}
			break;
		case ESkillBehaviorLocationType.当前小队锁定目标:
		{
			SceneTeamModel instance2 = SceneTeamModel.Instance;
			object obj4;
			if (instance2 == null)
			{
				obj4 = null;
			}
			else
			{
				EntityHandle? getCurrentEntity = instance2.GetCurrentEntity;
				if (getCurrentEntity == null)
				{
					obj4 = null;
				}
				else
				{
					WorldEntity? entity6 = getCurrentEntity.Entity;
					obj4 = ((entity6 == null) ? null : ((Entity)entity6).GetComponent<CharacterLockOnComponent>()?.GetCurrentTarget());
				}
			}
			object obj5;
			if (obj4 == null)
			{
				obj5 = null;
			}
			else
			{
				WorldEntity? entity7 = ((EntityHandle)obj4).Entity;
				obj5 = ((entity7 == null) ? null : ((Entity)entity7).GetComponent<BaseActorComponent>()?.Owner);
			}
			AActor val8 = (AActor)obj5;
			if (val8 != null)
			{
				(FVectorDouble, FVectorDouble) locationAndDirection6 = SkillBehaviorMisc.GetLocationAndDirection(val8);
				val.FromUeVector(ref locationAndDirection6.Item1);
				val2.FromUeVector(ref locationAndDirection6.Item2);
			}
			break;
		}
		case ESkillBehaviorLocationType.小队当前角色:
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null)
			{
				(FVectorDouble, FVectorDouble) locationAndDirection7 = SkillBehaviorMisc.GetLocationAndDirection((AActor)(object)baseCharacter);
				val.FromUeVector(ref locationAndDirection7.Item1);
				val2.FromUeVector(ref locationAndDirection7.Item2);
			}
			break;
		}
		case ESkillBehaviorLocationType.召唤者_伴生物专用_:
		{
			EntityHandle? entity2 = CreatureModel.Instance.GetEntity(param.Entity.GetComponent<CreatureDataComponent>().GetSummonerId());
			object obj3;
			if (entity2 == null)
			{
				obj3 = null;
			}
			else
			{
				WorldEntity? entity3 = entity2.Entity;
				obj3 = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent2 = (BaseActorComponent)obj3;
			if (baseActorComponent2 != null)
			{
				(FVectorDouble, FVectorDouble) locationAndDirection3 = SkillBehaviorMisc.GetLocationAndDirection(baseActorComponent2.Owner);
				val.FromUeVector(ref locationAndDirection3.Item1);
				val2.FromUeVector(ref locationAndDirection3.Item2);
			}
			break;
		}
		case ESkillBehaviorLocationType.当前小队摄像机:
		{
			CameraModel instance = CameraModel.Instance;
			object obj2;
			if (instance == null)
			{
				obj2 = null;
			}
			else
			{
				FightCamera? fightCamera = instance.MainModel.FightCamera;
				obj2 = ((fightCamera == null) ? null : ((Entity)fightCamera).GetComponent<FightCameraDisplayComponent>()?.CameraActor);
			}
			ACameraActor val4 = (ACameraActor)obj2;
			if (val4 != null)
			{
				(FVectorDouble, FVectorDouble) locationAndDirection2 = SkillBehaviorMisc.GetLocationAndDirection((AActor)(object)val4);
				val.FromUeVector(ref locationAndDirection2.Item1);
				val2.FromUeVector(ref locationAndDirection2.Item2);
			}
			break;
		}
		case ESkillBehaviorLocationType.黑板位置:
		{
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)param.Entity).Id, action.BlackboardKey);
			val3 = WorldGlobal.ToUeVector((IVector?)(object)vectorValueByEntity);
			val.FromUeVector(ref val3);
			break;
		}
		case ESkillBehaviorLocationType.子弹位置:
		{
			int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)param.Entity).Id, action.BlackboardKey);
			if (!intValueByEntity.HasValue)
			{
				break;
			}
			Entity val5 = EntitySystem.Instance.Get(intValueByEntity.Value);
			if (val5 != null && ((ObjectBase)val5).Valid)
			{
				AActor val6 = val5.GetComponent<BulletActorComponent>()?.Owner;
				if (val6 != null)
				{
					(FVectorDouble, FVectorDouble) locationAndDirection4 = SkillBehaviorMisc.GetLocationAndDirection(val6);
					val.FromUeVector(ref locationAndDirection4.Item1);
					val2.FromUeVector(ref locationAndDirection4.Item2);
				}
			}
			break;
		}
		case ESkillBehaviorLocationType.伴生物位置:
		{
			EntityHandle? summonedEntity = PhantomUtil.GetSummonedEntity(param.Entity, (ESummonType)2, action.FollowIndex);
			object obj;
			if (summonedEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = summonedEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
			if (baseActorComponent != null)
			{
				if (!FNameUtil.IsNothing(action.BoneName))
				{
					FTransformDouble socketTransform = baseActorComponent.GetSocketTransform(action.BoneName);
					val3 = socketTransform.GetLocation();
					val.FromUeVector(ref val3);
					rotation = socketTransform.GetRotation();
					forwardVector = rotation.GetForwardVector();
					val2.FromUeVector(ref forwardVector);
				}
				else
				{
					(FVectorDouble, FVectorDouble) locationAndDirection = SkillBehaviorMisc.GetLocationAndDirection(baseActorComponent.Owner);
					val.FromUeVector(ref locationAndDirection.Item1);
					val2.FromUeVector(ref locationAndDirection.Item2);
				}
			}
			break;
		}
		}
		switch (TEnumAsByte<ESkillBehaviorLocationForwardType>.op_Implicit(action.LocationForwardType))
		{
		case ESkillBehaviorLocationForwardType.技能施法者正方向:
			val3 = ((AActor)component.Actor).D_GetActorForwardVector();
			val2.FromUeVector(ref val3);
			break;
		case ESkillBehaviorLocationForwardType.水平面上基准目标朝向技能施法者的方向:
		{
			Vector val10 = Vector.Create();
			component.ActorLocationProxy.Subtraction(val, val10);
			val2.Set(val10.X, val10.Y, 0.0);
			break;
		}
		case ESkillBehaviorLocationForwardType.镜头方向:
		{
			Vector val9 = Vector.Create();
			val.Subtraction(Vector.Create((IVector)(object)Global.CharacterCameraManager.D_GetCameraLocation()), val9);
			val2.Set(val9.X, val9.Y, 0.0);
			break;
		}
		case ESkillBehaviorLocationForwardType.水平面上基准目标朝向前台角色的方向:
		{
			TsBaseCharacter baseCharacter2 = Global.BaseCharacter;
			if (baseCharacter2 != null)
			{
				val3 = ((AActor)baseCharacter2).D_K2_GetActorLocation();
				val2.FromUeVector(ref val3);
				val2.SubtractionEqual(val);
				val2.Set(val2.X, val2.Y, 0.0);
			}
			break;
		}
		}
		if (action.BestSpot && eSkillBehaviorBestSpotType == ESkillBehaviorBestSpotType.编队位置)
		{
			List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities();
			EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(param.Entity);
			int num = teamEntities.IndexOf(handleByEntity);
			if (num + 1 > action.AngleOffsets.Num())
			{
				Entity entity8 = param.Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("技能Id", param.Skill?.SkillId);
				buffer2[1] = ("技能名", param.Skill?.SkillName);
				buffer2[2] = ("index", num);
				SkillUtils.Log(CombatLog.ELogType.Error, ESkillLogType.SkillBehavior, entity8, "SkillBehaviorAction.SetLocation当前施法者所处编队位置大于配置数组", buffer2);
			}
			else
			{
				float num2 = action.AngleOffsets.Get(num);
				val2.RotateAngleAxis((double)num2, Vector.UpVectorProxy, val2);
			}
		}
		Vector val11 = Vector.Create((IVector)(object)val);
		val3 = val2.ToUeVector(false);
		FRotator val12 = val3.Rotation();
		val3 = val.ToUeVector(false);
		forwardVector = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble val13 = new FTransformDouble(ref val12, ref val3, ref forwardVector);
		FVectorDouble val14 = UKismetMathLibrary.Conv_VectorToVectorDouble(action.LocationOffset);
		val3 = val13.TransformPositionNoScale(ref val14);
		val.FromUeVector(ref val3);
		if (action.Restrict)
		{
			Vector val15 = Vector.Create((IVector)(object)component.ActorLocation);
			switch (TEnumAsByte<ESkillBehaviorRestrictType>.op_Implicit(action.RestrictType))
			{
			case ESkillBehaviorRestrictType.小队前台角色当前位置:
			{
				TsBaseCharacter baseCharacter3 = Global.BaseCharacter;
				if (baseCharacter3 != null)
				{
					val3 = ((AActor)baseCharacter3).D_K2_GetActorLocation();
					val15.FromUeVector(ref val3);
				}
				break;
			}
			case ESkillBehaviorRestrictType.技能施法者出生位置_怪物专用_:
				if (param.Entity.GetComponent<CreatureDataComponent>().IsMonster())
				{
					Vector initLocation = component.GetInitLocation();
					if (initLocation != null)
					{
						val15.Set((double)initLocation.X, (double)initLocation.Y, (double)initLocation.Z);
					}
				}
				break;
			}
			double num3 = Vector.Dist2D(val, val15);
			if (num3 > (double)action.RestrictDistance)
			{
				double num4 = (double)action.RestrictDistance / num3;
				FVectorDouble val16 = val15.ToUeVector(false);
				FVectorDouble val17 = val.ToUeVector(false);
				MathUtils.Instance.LerpVector(val16, val17, (float)num4, ref val17);
				val.FromUeVector(ref val17);
			}
		}
		Vector val18 = Vector.Create((IVector)(object)val);
		if (action.BestSpot)
		{
			if (eSkillBehaviorBestSpotType == ESkillBehaviorBestSpotType.四向查询_前台角色不穿墙_QTE专用_)
			{
				TsBaseCharacter baseCharacter4 = Global.BaseCharacter;
				if (baseCharacter4 != null)
				{
					result = ((AActor)baseCharacter4).D_K2_GetActorLocation();
				}
			}
			if (!val11.Equals(val18, 9.999999747378752E-05))
			{
				switch (eSkillBehaviorBestSpotType)
				{
				case ESkillBehaviorBestSpotType.撞墙停止:
				case ESkillBehaviorBestSpotType.撞墙停止_技能施法者不穿墙:
				case ESkillBehaviorBestSpotType.编队位置:
				{
					(UKuroHitResult, Vector)? tuple3 = SkillBehaviorMisc.TraceWall(component, val11, val18, action.DebugTrace);
					if (!tuple3.HasValue)
					{
						Entity entity11 = param.Entity;
						_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
						buffer5[0] = ("技能Id", param.Skill?.SkillId);
						buffer5[1] = ("技能名", param.Skill?.SkillName);
						SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity11, "SkillBehaviorAction.SetLocation撞墙停止射线起点和终点位置相同，设置位置失败", buffer5);
						return result;
					}
					val18 = tuple3.Value.Item2;
					break;
				}
				case ESkillBehaviorBestSpotType.四向查询:
				case ESkillBehaviorBestSpotType.四向查询_技能施法者不穿墙:
				case ESkillBehaviorBestSpotType.四向查询_前台角色不穿墙_QTE专用_:
				{
					bool flag = false;
					Vector val19 = Vector.Create();
					Vector val20 = Vector.Create();
					val18.Subtraction(val11, val19);
					int[] angles = SkillBehaviorMisc.Angles;
					foreach (int num5 in angles)
					{
						val19.RotateAngleAxis((double)num5, Vector.UpVectorProxy, val20);
						val11.Addition(val20, val18);
						(UKuroHitResult, Vector)? tuple2 = SkillBehaviorMisc.TraceWall(component, val11, val18, action.DebugTrace);
						if (!tuple2.HasValue)
						{
							Entity entity9 = param.Entity;
							_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
							buffer3[0] = ("技能Id", param.Skill?.SkillId);
							buffer3[1] = ("技能名", param.Skill?.SkillName);
							SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity9, "SkillBehaviorAction.SetLocation四向查询射线起点和终点位置相同，设置位置失败", buffer3);
							return result;
						}
						if (tuple2.Value.Item1 == null)
						{
							flag = true;
							val18 = tuple2.Value.Item2;
							break;
						}
					}
					if (!flag)
					{
						Entity entity10 = param.Entity;
						_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
						buffer4[0] = ("技能Id", param.Skill?.SkillId);
						buffer4[1] = ("技能名", param.Skill?.SkillName);
						SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity10, "SkillBehaviorAction.SetLocation四个方向都撞墙了，设置位置失败", buffer4);
						return result;
					}
					break;
				}
				}
			}
			Vector val21 = null;
			switch (eSkillBehaviorBestSpotType)
			{
			case ESkillBehaviorBestSpotType.撞墙停止_技能施法者不穿墙:
			case ESkillBehaviorBestSpotType.四向查询_技能施法者不穿墙:
				if (eSkillBehaviorLocationType != ESkillBehaviorLocationType.技能施法者)
				{
					val21 = Vector.Create((IVector)(object)component.ActorLocation);
				}
				break;
			case ESkillBehaviorBestSpotType.四向查询_前台角色不穿墙_QTE专用_:
			{
				TsBaseCharacter baseCharacter5 = Global.BaseCharacter;
				if (baseCharacter5 != null)
				{
					val21 = Vector.Create((IVector)(object)((AActor)baseCharacter5).D_K2_GetActorLocation());
				}
				break;
			}
			}
			if (val21 != null)
			{
				Vector end = Vector.Create((IVector)(object)val18);
				(UKuroHitResult, Vector)? tuple4 = SkillBehaviorMisc.TraceWall(component, val21, end, action.DebugTrace);
				if (!tuple4.HasValue)
				{
					Entity entity12 = param.Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
					buffer6[0] = ("技能Id", param.Skill?.SkillId);
					buffer6[1] = ("技能名", param.Skill?.SkillName);
					SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity12, "SkillBehaviorAction.SetLocation检测空气墙射线起点和终点位置相同，设置位置失败", buffer6);
					return result;
				}
				UKuroHitResult item = tuple4.Value.Item1;
				if (item != null)
				{
					int hitCount = item.GetHitCount();
					for (int j = 0; j < hitCount; j++)
					{
						AActor val22 = item.Actors.Get(j).Get();
						if (val22 != null && ((UnrealObject)val22).IsValid() && val22.Tags.FindIndex(ref RefCompAirWallController.AIR_WALL) != -1)
						{
							Entity entity13 = param.Entity;
							_003C_003Ey__InlineArray2<(string, object)> buffer7 = default;
							buffer7[0] = ("技能Id", param.Skill?.SkillId);
							buffer7[1] = ("技能名", param.Skill?.SkillName);
							SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity13, "SkillBehaviorAction.SetLocation检测到空气墙", buffer7);
							val18 = tuple4.Value.Item2;
							break;
						}
					}
				}
			}
			if (action.OnGround)
			{
				(bool, Vector) tuple5 = SkillBehaviorMisc.TraceGroundWithGravity(component, val18, action.DebugTrace);
				if (!tuple5.Item1 || tuple5.Item2 == null)
				{
					Entity entity14 = param.Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer8 = default;
					buffer8[0] = ("技能Id", param.Skill?.SkillId);
					buffer8[1] = ("技能名", param.Skill?.SkillName);
					SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity14, "SkillBehaviorAction.SetLocation贴地没有找到合法的落脚点，设置位置失败", buffer8);
					return result;
				}
				val18 = tuple5.Item2;
				Vector val23 = val18;
				val23.Z += (double)action.GroundOffset;
			}
		}
		val3 = val18.ToUeVector(false);
		val.FromUeVector(ref val3);
		int navigation = action.Navigation;
		if (navigation > 0)
		{
			CharacterMoveComponent component2 = param.Entity.GetComponent<CharacterMoveComponent>();
			Vector val24 = Vector.Create();
			component2.GravityUp.Multiply((double)navigation, val24);
			FVectorDouble val25 = default;
			UWorld? world = GlobalData.World;
			val3 = val.ToUeVector(false);
			if (!UNavigationSystemV1.D_K2_ProjectPointToNavigation((UObject)(object)world, ref val3, ref val25, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>), val24.ToUeVector(false), (double)navigation))
			{
				Entity entity15 = param.Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer9 = default;
				buffer9[0] = ("技能Id", param.Skill?.SkillId);
				buffer9[1] = ("技能名", param.Skill?.SkillName);
				SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, entity15, "SkillBehaviorAction.SetLocation没有找到合法的导航网格落点，设置位置失败", buffer9);
				return result;
			}
			val.FromUeVector(ref val25);
		}
		return val.ToUeVector(false);
	}

	private static void SetLocation(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble value = CalculateLocation(action, param);
		if (!value.Equals(ref Vector.ZeroVectorDouble, 9.999999747378752E-05))
		{
			CharacterActorComponent component = param.Entity.GetComponent<CharacterActorComponent>();
			SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, param.Entity, "SkillBehaviorAction.SetLocation最终点", ("位置", (object)((object)value/*cast due to constrained. prefix*/).ToString()));
			component.SetActorLocation(value, "SkillBehaviorAction.SetLocation.Final", sweep: false);
		}
	}

	public static FRotator CalculateRotation(SSkillBehaviorAction action, ISkillBehaviorTransformParam param)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		Vector val = null;
		EntityHandle entityHandle = null;
		Vector val2 = null;
		switch (TEnumAsByte<ESkillBehaviorRotationType>.op_Implicit(action.RotationType))
		{
		case ESkillBehaviorRotationType.技能目标:
			entityHandle = param.SkillComponent.SkillTarget;
			break;
		case ESkillBehaviorRotationType.小队当前角色:
			entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
			break;
		case ESkillBehaviorRotationType.召唤者_伴生物专用_:
		{
			CreatureDataComponent component2 = param.Entity.GetComponent<CreatureDataComponent>();
			entityHandle = CreatureModel.Instance.GetEntity(component2.GetSummonerId());
			break;
		}
		case ESkillBehaviorRotationType.当前小队摄像机_玩家专用_:
		{
			CameraModel instance = CameraModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				FightCamera? fightCamera = instance.MainModel.FightCamera;
				obj = ((fightCamera == null) ? null : ((Entity)fightCamera).GetComponent<FightCameraDisplayComponent>()?.CameraActor);
			}
			ACameraActor val3 = (ACameraActor)obj;
			if (val3 != null)
			{
				val = TmpVector;
				Vector val4 = val;
				FVectorDouble val5 = ((AActor)val3).D_K2_GetActorLocation();
				val4.FromUeVector(ref val5);
			}
			break;
		}
		case ESkillBehaviorRotationType.技能目标玩家摄像机_怪物专用_:
			if (param.SkillComponent.SkillTarget == SceneTeamModel.Instance?.GetCurrentEntity)
			{
				CameraModel instance2 = CameraModel.Instance;
				object obj2;
				if (instance2 == null)
				{
					obj2 = null;
				}
				else
				{
					FightCamera? fightCamera2 = instance2.MainModel.FightCamera;
					obj2 = ((fightCamera2 == null) ? null : ((Entity)fightCamera2).GetComponent<FightCameraDisplayComponent>()?.CameraActor);
				}
				ACameraActor val6 = (ACameraActor)obj2;
				if (val6 != null)
				{
					val = TmpVector;
					Vector val7 = val;
					FVectorDouble val5 = ((AActor)val6).D_K2_GetActorLocation();
					val7.FromUeVector(ref val5);
				}
			}
			else
			{
				entityHandle = param.SkillComponent.SkillTarget;
			}
			break;
		case ESkillBehaviorRotationType.输入朝向_玩家专用_:
		{
			CharacterActorComponent component = param.Entity.GetComponent<CharacterActorComponent>();
			if (component != null && component.IsAutonomousProxy)
			{
				val2 = component.InputDirectProxy;
			}
			break;
		}
		default:
			entityHandle = CharacterModel.Instance.GetHandleByEntity(param.Entity);
			break;
		case ESkillBehaviorRotationType.技能施法者朝向:
			break;
		}
		if (entityHandle?.Entity != null && (object)entityHandle.Entity != param.Entity)
		{
			val = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy;
		}
		CharacterActorComponent component3 = param.Entity.GetComponent<CharacterActorComponent>();
		if (val != null)
		{
			val.Subtraction(component3.ActorLocationProxy, TmpVector);
			MathUtils.Instance.LookRotationUpFirst(TmpVector, component3.MoveComp.GravityUp, (object)TmpQuat);
		}
		else if (val2 != null)
		{
			MathUtils.Instance.LookRotationUpFirst(val2, component3.MoveComp.GravityUp, (object)TmpQuat);
		}
		else
		{
			TmpQuat.DeepCopy(component3.ActorQuatProxy);
		}
		if (action.DirectionOffset != 0f)
		{
			TmpRotator.Set(0f, action.DirectionOffset, 0f);
			TmpQuat.Multiply(TmpRotator.Quaternion((Quat)null), TmpQuat);
			TmpQuat.Rotator(TmpRotator);
		}
		else
		{
			TmpQuat.Rotator(TmpRotator);
		}
		return TmpRotator.ToUeRotator();
	}

	private static void SetRotation(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = param.Entity.GetComponent<CharacterActorComponent>();
		FRotator val = CalculateRotation(action, param);
		SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.SkillBehavior, param.Entity, "SkillBehaviorAction.SetRotation", ("朝向", (object)val));
		component.SetActorRotation(val, "SkillBehaviorAction.SetDirection", sweep: false);
	}

	private static void PlayEffect(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		CharacterGameplayCueComponent component = param.Entity.GetComponent<CharacterGameplayCueComponent>();
		for (int i = 0; i < action.Cues.Num(); i++)
		{
			SSkillBehaviorCue sSkillBehaviorCue = action.Cues.Get(i);
			int num = component.AddCue(sSkillBehaviorCue.CueId, new GameplayCueParam
			{
				Sync = true
			});
			if (sSkillBehaviorCue.Stop)
			{
				SkillBehaviorMisc.GetEndSkillBehaviorParamList(param.Skill).Add(new EndSkillBehaviorParam
				{
					Entity = param.Entity,
					ActionType = TEnumAsByte<ESkillBehaviorActionType>.op_Implicit(action.ActionType),
					GameplayCue = num
				});
			}
		}
	}

	private static void CreateBullet(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < action.Bullets.Num(); i++)
		{
			SSkillBehaviorBullet sSkillBehaviorBullet = action.Bullets.Get(i);
			for (int j = 0; j < sSkillBehaviorBullet.bulletCount; j++)
			{
				int value = -1;
				if (param.Skill.SkillBehaviorAnimNotifyMessageId.HasValue)
				{
					TsBaseCharacter actor = param.Entity.GetComponent<CharacterActorComponent>().Actor;
					if (actor != null)
					{
						TsBaseCharacter owner = actor;
						value = BulletUtil.CreateBulletFromAN(owner, sSkillBehaviorBullet.bulletRowName, param.Entity.GetComponent<CharacterActorComponent>().ActorTransform, param.Skill.SkillId, needSync: true, param.Skill.SkillBehaviorAnimNotifyMessageId.Value, param.Skill.ExtraTargetLocation);
					}
				}
				else
				{
					BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(param.Entity, sSkillBehaviorBullet.bulletRowName, param.Entity.GetComponent<CharacterActorComponent>().ActorTransform, new BulletController.BulletCreateParams
					{
						SkillId = param.Skill.SkillId,
						SkillContextId = param.Skill.CombatMessageId.GetValueOrDefault(),
						SyncType = EBulletSyncType.SyncCreate,
						BattleContext = param.Skill.BattleContext,
						InitTargetLocation = param.Skill.ExtraTargetLocation
					}, param.Skill.CombatMessageId);
					if (bulletEntity != null)
					{
						value = ((ObjectBase)bulletEntity).Id;
					}
				}
				if (!string.IsNullOrEmpty(sSkillBehaviorBullet.BlackboardKey))
				{
					BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)param.Entity).Id, sSkillBehaviorBullet.BlackboardKey, value);
				}
			}
		}
	}

	private static void CameraModify(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (CameraUtility.CheckApplyCameraModifyCondition(CreatureModel.Instance.GetEntityById(((ObjectBase)param.Entity).Id), action.CameraModifierSettings, TEnumAsByte<ECameraAnsEffectiveClientType>.op_Implicit(action.CameraEffectiveClientType), action.CameraModifierConditions))
		{
			CameraController.Instance.MainModel.FightCamera.LogicComponent.ApplyCameraModify(action.Tag, action.Duration, action.BlendInTime, action.BlendOutTime, action.CameraModifierSettings, null, action.BreakBlendOutTime, action.BlendInCurve, action.BlendOutCurve, default, ((object)action.CameraAttachSocket/*cast due to constrained. prefix*/).ToString());
		}
	}

	private static void CameraSequence(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.SequenceCamera.PlayerComponent.PlayCameraSequence(action.CameraSequenceSettings, action.ResetLockOnCamera, action.AdditiveRotation, param.Entity.GetComponent<CharacterActorComponent>().Actor, action.CameraAttachSocket, action.CameraDetectSocket, action.ExtraSphereLocation, action.ExtraDetectSphereRadius, action.IsShowExtraSphere, ignoreCharacterCollision: false, disableMovementInput: true, disableLookAtInput: true, disableMotionBlur: false, isIgnoreInitialSphereDetect: false, null, ((ObjectBase)param.Entity).Id, param.Skill.SkillId);
	}

	private static void SetMovementMode(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		param.Entity.GetComponent<CharacterActorComponent>().Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = TEnumAsByte<EMovementMode>.op_Implicit(action.BeginMovementMode),
			Context = "[SkillBehaviorAction.SetMovementMode]"
		});
		SkillBehaviorMisc.GetEndSkillBehaviorParamList(param.Skill).Add(new EndSkillBehaviorParam
		{
			Entity = param.Entity,
			ActionType = TEnumAsByte<ESkillBehaviorActionType>.op_Implicit(action.ActionType),
			MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(action.EndMovementMode)
		});
	}

	private static void SetCollision(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		UCapsuleComponent capsuleComponent = ((ACharacter)param.Entity.GetComponent<CharacterActorComponent>().Actor).CapsuleComponent;
		if (capsuleComponent != null)
		{
			if (action.CollisionRestore)
			{
				SkillBehaviorMisc.GetEndSkillBehaviorParamList(param.Skill).Add(new EndSkillBehaviorParam
				{
					Entity = param.Entity,
					ActionType = TEnumAsByte<ESkillBehaviorActionType>.op_Implicit(action.ActionType),
					CollisionChannel = TEnumAsByte<ECollisionChannel>.op_Implicit(action.CollisionChannel),
					CollisionResponse = TEnumAsByte<ECollisionResponse>.op_Implicit(((UPrimitiveComponent)capsuleComponent).GetCollisionResponseToChannel(TEnumAsByte<ECollisionChannel>.op_Implicit(action.CollisionChannel)))
				});
			}
			((UPrimitiveComponent)capsuleComponent).SetCollisionResponseToChannel(TEnumAsByte<ECollisionChannel>.op_Implicit(action.CollisionChannel), TEnumAsByte<ECollisionResponse>.op_Implicit(action.CollisionResponse));
		}
	}

	private static void UseSummonSkill(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(param.Entity, (ESummonType)2, action.FollowIndex);
		if (summonedEntity != null)
		{
			BaseSkillComponent component = ((Entity)summonedEntity.Entity).GetComponent<BaseSkillComponent>();
			if (action.StopSummonSkill)
			{
				SkillBehaviorMisc.GetEndSkillBehaviorParamList(param.Skill).Add(new EndSkillBehaviorParam
				{
					Entity = param.Entity,
					ActionType = TEnumAsByte<ESkillBehaviorActionType>.op_Implicit(action.ActionType),
					SummonSkillComponent = component,
					SummonSkillId = action.SummonSkillId
				});
			}
			component.BeginSkill(action.SummonSkillId, new SkillParam
			{
				Target = (Entity?)(object)param.SkillComponent.SkillTarget?.Entity,
				Reason = "SkillBehaviorAction.UseSummonSkill"
			});
		}
	}

	private static void SummonOrDismissSummonedEntity(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity worldEntity = PhantomUtil.GetSummonedEntity(param.Entity, (ESummonType)2, action.FollowIndex)?.Entity;
		if (worldEntity == null)
		{
			return;
		}
		BattleBubbleComponent component = ((Entity)worldEntity).GetComponent<BattleBubbleComponent>();
		if (!action.Add)
		{
			if (component != null)
			{
				component.SetBubbleEnable(enable: false);
			}
			else
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: false, "SkillBehaviorAction.DismissSummonedEntity", sync: true);
			}
			return;
		}
		CharacterActorComponent component2 = param.Entity.GetComponent<CharacterActorComponent>();
		FQuat actorQuat = component2.ActorQuat;
		FVector locationOffset = action.LocationOffset;
		FVectorDouble val = FVectorDouble.op_Implicit(ref locationOffset);
		FVectorDouble val2 = actorQuat.RotateVectorDouble(ref val);
		val = component2.ActorLocation;
		val2 = (ref val2) + (ref val);
		((Entity)worldEntity).GetComponent<BaseActorComponent>()?.SetActorLocation(val2, "SkillBehaviorAction.SummonSummonedEntity", sweep: false);
		if (component != null)
		{
			component.SetBubbleEnable(enable: true);
		}
		else
		{
			CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: true, "SkillBehaviorAction.SummonSummonedEntity", sync: true);
		}
	}

	private static void Buff(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		CharacterBuffComponent characterBuffComponent = null;
		switch (TEnumAsByte<ESkillBehaviorBuffTargetType>.op_Implicit(action.BuffTarget))
		{
		case ESkillBehaviorBuffTargetType.施法者:
			characterBuffComponent = param.Entity.GetComponent<CharacterBuffComponent>();
			break;
		case ESkillBehaviorBuffTargetType.技能目标:
		{
			EntityHandle? skillTarget = param.SkillComponent.SkillTarget;
			object obj;
			if (skillTarget == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = skillTarget.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
			}
			characterBuffComponent = (CharacterBuffComponent)obj;
			break;
		}
		}
		if (characterBuffComponent != null)
		{
			if (action.Add)
			{
				long? preMessageId = param.Skill.SkillBehaviorAnimNotifyMessageId ?? param.Skill.CombatMessageId;
				AddBuffParam buffParams = new AddBuffParam
				{
					InstigatorId = CreatureModel.Instance.GetCreatureDataId(((ObjectBase)param.Entity).Id),
					Reason = "从技能行为添加Buff",
					PreMessageId = preMessageId
				};
				characterBuffComponent.AddBuff(action.BuffId, buffParams);
			}
			else
			{
				characterBuffComponent.RemoveBuff(action.BuffId, -1, "从技能行为移除Buff");
			}
		}
	}

	private static void Tag(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(((ObjectBase)param.Entity).Id);
		if (component != null && ((EntityComponent)component).Valid && action.Tag.TagName != FName.op_Implicit("None"))
		{
			if (action.Add)
			{
				component.AddTag(GameplayTagExtensions.TagId(action.Tag));
			}
			else
			{
				component.RemoveTag(GameplayTagExtensions.TagId(action.Tag));
			}
		}
	}

	private static void ExitWeakTime(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		BaseDamageComponent component = EntitySystem.Instance.GetComponent<BaseDamageComponent>(((ObjectBase)param.Entity).Id);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.TryExitWeakTime();
		}
	}

	private static void PlaySkillMontage(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(((ObjectBase)param.Entity).Id);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.PlaySkillMontageWithEndAbility(param.Skill, action.MontageIndex, action.StartSection, action.StartTime);
		}
	}

	private static void UpdateCustomValue(SSkillBehaviorAction action, IBeginSkillBehaviorActionParam param)
	{
		CharacterCustomValueComponent component = EntitySystem.Instance.GetComponent<CharacterCustomValueComponent>(((ObjectBase)param.Entity).Id);
		if (component != null && ((EntityComponent)component).Valid)
		{
			TArray<string> valueName = action.UpdateCustomValue.ValueName;
			int num = valueName.Num();
			for (int i = 0; i < num; i++)
			{
				string key = valueName.Get(i);
				component.UpdateCustomValue(key);
			}
		}
	}
}
