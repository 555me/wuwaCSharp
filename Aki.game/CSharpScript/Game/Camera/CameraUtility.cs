using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.SceneItem.Elevator;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public abstract class CameraUtility : IStaticVariableResetter
{
	private const string PROFILE_KEY = "CameraUtility_CheckCollision_Camera";

	private const float RESET_FOCUS_TIME = 0.6f;

	private const float PITCH_LIMIT_VALUE = 89.9f;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraPosition;

	[StaticVariableRuleIgnore]
	public static readonly FName HitCase;

	[StaticVariableRuleIgnore]
	public static readonly FName Root;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraModeDefault;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraModeLockOn;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraModeWidget;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraModeSequence;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraModeScene;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraModeOrbital;

	[StaticVariableRuleIgnore]
	public static readonly FName CameraModeFree;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempVector;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempVector1;

	[StaticVariableRuleIgnore]
	private static readonly Quat TempQuat;

	[StaticVariableRuleIgnore]
	private static readonly Quat TempQuat2;

	[StaticVariableRuleIgnore]
	private static readonly Rotator TempRotator;

	public static readonly float CapsuleHeightRatio;

	private static UTraceSphereElement? _cameraSphereTrace;

	static CameraUtility()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		CameraPosition = new FName("CameraPosition");
		HitCase = new FName("HitCase");
		Root = new FName("Root");
		CameraModeDefault = new FName("KuroDefault");
		CameraModeLockOn = new FName("KuroLockOn");
		CameraModeWidget = new FName("KuroWidget");
		CameraModeSequence = new FName("KuroSequence");
		CameraModeScene = new FName("KuroScene");
		CameraModeOrbital = new FName("KuroOrbital");
		CameraModeFree = new FName("KuroFree");
		TempVector = Vector.Create();
		TempVector1 = Vector.Create();
		TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		TempQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		TempRotator = Rotator.Create();
		CapsuleHeightRatio = 0.67f;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void GetSocketLocation(AActor? character, Nullable socketName, Vector outVector, EntityHandle? handle = null)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		AActor val;
		EntityHandle entityHandle;
		if (character == null)
		{
			if (handle == null || !handle.Valid)
			{
				outVector.Reset();
				return;
			}
			val = ((Entity)handle.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val == null)
			{
				outVector.Reset();
				return;
			}
			entityHandle = handle;
		}
		else
		{
			val = character;
			entityHandle = ((handle == null || !handle.Valid) ? ActorUtils.GetEntityByActor(character) : handle);
		}
		if (IsTsActor(entityHandle))
		{
			TsBaseCharacter tsBaseCharacter = val as TsBaseCharacter;
			if (((ACharacter)tsBaseCharacter).Mesh != null && (socketName.HasValue ? ((object)socketName.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null) != null)
			{
				FVectorDouble val2 = ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).D_GetSocketLocation(socketName.Value);
				outVector.FromUeVector(ref val2);
			}
			else
			{
				((Entity)entityHandle.Entity).GetComponent<CharacterAnimationComponent>().GetCameraPosition(outVector);
			}
		}
		else if (entityHandle.Valid)
		{
			outVector.DeepCopy(((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy);
		}
	}

	private static bool IsTsActor(EntityHandle? handle)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (handle == null || !handle.Valid)
		{
			return false;
		}
		EEntityType entityType = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>().GetEntityType();
		if (((int)entityType <= 2 || (int)entityType == 7) ? true : false)
		{
			return true;
		}
		return false;
	}

	public static FTransformDouble GetRootTransform(ACharacter? character)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (((character != null) ? character.Mesh : null) == null)
		{
			return new FTransformDouble();
		}
		return ((USceneComponent)character.Mesh).D_GetSocketTransform(Root, (ERelativeTransformSpace)0);
	}

	public static bool TargetCanBeSelect(BaseActorComponent actorComp)
	{
		if (!((EntityComponent)actorComp).Valid || !((EntityComponent)actorComp).Active)
		{
			return false;
		}
		BaseTagComponent component = ((EntityComponent)actorComp).Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return true;
		}
		if (!component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return !component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不可锁定"]);
		}
		return false;
	}

	public static EntityHandle? GetCameraTargetEntityHandle()
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid)
		{
			return null;
		}
		EntityHandle characterEntityHandle = logicComponent.CharacterEntityHandle;
		if (characterEntityHandle == null || !characterEntityHandle.Valid)
		{
			return null;
		}
		return characterEntityHandle;
	}

	public static EntityHandle? GetCameraLockOnTargetEntityHandle()
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid)
		{
			return null;
		}
		EntityHandle targetEntity = logicComponent.TargetEntity;
		if (targetEntity == null || !targetEntity.Valid)
		{
			return null;
		}
		return targetEntity;
	}

	public static void GetCameraCharacterRotation(Rotator outR)
	{
		outR.Reset();
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && ((EntityComponent)fightCameraLogicComponent).Valid && fightCameraLogicComponent.Character?.CharacterActorComponent != null)
		{
			outR.DeepCopy(fightCameraLogicComponent.Character.CharacterActorComponent.ActorRotationProxy);
		}
	}

	public static float GetPlayerTargetAndCameraYawOffset()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && ((EntityComponent)fightCameraLogicComponent).Valid)
		{
			EntityHandle? targetEntity = fightCameraLogicComponent.TargetEntity;
			if (targetEntity != null && targetEntity.Valid && fightCameraLogicComponent.Character?.CharacterActorComponent != null)
			{
				GetSocketLocation(null, fightCameraLogicComponent.TargetSocketName, TempVector, fightCameraLogicComponent.TargetEntity);
				TempVector.SubtractionEqual(fightCameraLogicComponent.Character.CharacterActorComponent.ActorLocationProxy);
				GetVectorInGravity(TempVector, TempVector);
				float num = (float)TempVector.HeadingAngle() * 57.29578f;
				Rotator tempRotator = TempRotator;
				FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
				tempRotator.DeepCopy(ref cameraRotation);
				float yawInGravity = GetYawInGravity(TempRotator);
				return MathUtils.Instance.WrapAngle(num - yawInGravity);
			}
		}
		return 0f;
	}

	public static float GetPlayerAndCameraYawOffset()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return 0f;
		}
		Rotator tempRotator = TempRotator;
		FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
		tempRotator.DeepCopy(ref cameraRotation);
		float yawInGravity = GetYawInGravity(TempRotator);
		return MathUtils.Instance.WrapAngle(fightCameraLogicComponent.PlayerRotatorInGravity.Yaw - yawInGravity);
	}

	public static Rotator GetCameraDefaultFocusRotator()
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("InitialCameraPitch");
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && ((EntityComponent)fightCameraLogicComponent).Valid)
		{
			TsBaseCharacter? character = fightCameraLogicComponent.Character;
			if (character != null && ((UnrealObject)character).IsValid() && fightCameraLogicComponent.Character?.CharacterActorComponent != null)
			{
				BaseTagComponent component = ((EntityComponent)fightCameraLogicComponent.Character.CharacterActorComponent).Entity.GetComponent<BaseTagComponent>();
				if (component == null || !((EntityComponent)component).Valid || component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]))
				{
					TempRotator.Reset();
					SetPitchInGravity(TempRotator, floatConfig.Value, TempRotator);
					return TempRotator;
				}
				if (fightCameraLogicComponent.IsInNormalGravityMode())
				{
					FRotator actorRotation = fightCameraLogicComponent.Character.CharacterActorComponent.ActorRotation;
					FVector val = actorRotation.Euler();
					TempRotator.Pitch = floatConfig.Value;
					TempRotator.Yaw = val.Z;
					TempRotator.Roll = val.X;
				}
				else
				{
					SetPitchInGravity(fightCameraLogicComponent.Character.CharacterActorComponent.ActorRotationProxy, floatConfig.Value, TempRotator);
				}
				return TempRotator;
			}
		}
		TempRotator.Pitch = floatConfig.Value;
		TempRotator.Yaw = 0f;
		TempRotator.Roll = 0f;
		return TempRotator;
	}

	public static FRotator GetCameraDefaultFocusUeRotator()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return GetCameraDefaultFocusRotator().ToUeRotator();
	}

	public static bool CheckCameraShakeCondition(EntityHandle? entityHandle)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			return false;
		}
		return CheckFormationControlState(entityHandle, needLocal: true, needControl: true);
	}

	public static bool CheckCameraSequenceCondition(TsBaseCharacter? owner, ESequenceCameraAnsEffectiveClientType sequenceCameraAnsEffectiveClientType = ESequenceCameraAnsEffectiveClientType.单客户端)
	{
		if (owner == null)
		{
			return false;
		}
		switch (sequenceCameraAnsEffectiveClientType)
		{
		case ESequenceCameraAnsEffectiveClientType.单客户端:
		{
			Entity? entityNoBlueprint3 = owner.GetEntityNoBlueprint();
			CreatureDataComponent creatureDataComponent = ((entityNoBlueprint3 != null) ? entityNoBlueprint3.GetComponent<CreatureDataComponent>() : null);
			if (creatureDataComponent == null || !creatureDataComponent.IsRole())
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ELogModule", (object)(ELogModule)28);
				buffer2[1] = ("ELogAuthor", (object)(ELogAuthor)58);
				instance2.Error((ELogModule)28, (ELogAuthor)58, "SwitchSequenceCamera生效客户端类型`单客户端`只允许在角色身上调用", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
			if (creatureDataComponent.IsCharacterMonster())
			{
				return true;
			}
			if (Global.BaseCharacter != owner)
			{
				return false;
			}
			return true;
		}
		case ESequenceCameraAnsEffectiveClientType.全客户端:
			return true;
		case ESequenceCameraAnsEffectiveClientType.仇恨目标客户端:
		{
			Entity? entityNoBlueprint4 = owner.GetEntityNoBlueprint();
			if (entityNoBlueprint4 == null || entityNoBlueprint4.GetComponent<CreatureDataComponent>()?.IsMonster() != true)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("ELogModule", (object)(ELogModule)28);
				buffer3[1] = ("ELogAuthor", (object)(ELogAuthor)58);
				instance3.Error((ELogModule)28, (ELogAuthor)58, "SwitchSequenceCamera生效客户端类型`仇恨目标客户端`只允许在怪物身上调用", (ReadOnlySpan<(string, object)>)buffer3);
				return false;
			}
			if (!(((APawn)owner).GetController() is TsAiController { AiController: var aiController }))
			{
				return false;
			}
			EntityHandle? entityHandle = aiController?.AiHateList.GetCurrentTarget();
			object obj2;
			if (entityHandle == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj2 = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
			CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj2;
			if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
			{
				return false;
			}
			if (!(characterActorComponent.Owner is TsBaseCharacter) || !characterActorComponent.IsAutonomousProxy || (object)characterActorComponent.Owner != Global.BaseCharacter)
			{
				return false;
			}
			return true;
		}
		case ESequenceCameraAnsEffectiveClientType.技能目标客户端:
		{
			Entity? entityNoBlueprint5 = owner.GetEntityNoBlueprint();
			if (entityNoBlueprint5 == null || entityNoBlueprint5.GetComponent<CreatureDataComponent>()?.IsMonster() != true)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("ELogModule", (object)(ELogModule)28);
				buffer4[1] = ("ELogAuthor", (object)(ELogAuthor)58);
				instance4.Error((ELogModule)28, (ELogAuthor)58, "SwitchSequenceCamera生效客户端类型`技能目标客户端`只允许在怪物身上调用", (ReadOnlySpan<(string, object)>)buffer4);
				return false;
			}
			Entity? entityNoBlueprint6 = owner.GetEntityNoBlueprint();
			CharacterSkillComponent characterSkillComponent = ((entityNoBlueprint6 != null) ? entityNoBlueprint6.GetComponent<CharacterSkillComponent>() : null);
			if (characterSkillComponent == null || !((EntityComponent)characterSkillComponent).Valid)
			{
				return false;
			}
			if (characterSkillComponent.SkillTarget != CharacterModel.Instance.GetHandle(Global.BaseCharacter?.EntityId ?? 0))
			{
				return false;
			}
			return true;
		}
		case ESequenceCameraAnsEffectiveClientType.锁定目标客户端:
		{
			Entity? entityNoBlueprint = owner.GetEntityNoBlueprint();
			if (entityNoBlueprint == null || entityNoBlueprint.GetComponent<CreatureDataComponent>()?.IsMonster() != true)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ELogModule", (object)(ELogModule)28);
				buffer[1] = ("ELogAuthor", (object)(ELogAuthor)58);
				instance.Error((ELogModule)28, (ELogAuthor)58, "SwitchSequenceCamera生效客户端类型`锁定目标客户端`只允许在怪物身上调用", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj;
			if (baseCharacter == null)
			{
				obj = null;
			}
			else
			{
				Entity? entityNoBlueprint2 = baseCharacter.GetEntityNoBlueprint();
				obj = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<CharacterLockOnComponent>() : null);
			}
			CharacterLockOnComponent characterLockOnComponent = (CharacterLockOnComponent)obj;
			if (characterLockOnComponent == null || !((EntityComponent)characterLockOnComponent).Valid)
			{
				return false;
			}
			if (characterLockOnComponent.GetCurrentTarget() != CharacterModel.Instance.GetHandle(owner.EntityId))
			{
				return false;
			}
			return true;
		}
		default:
			return false;
		}
	}

	public static bool CheckApplyCameraModifyCondition(EntityHandle? entityHandle, SCameraModifier_Settings cameraModifySettings, ECameraAnsEffectiveClientType cameraEffectiveClientType = ECameraAnsEffectiveClientType.单客户端_角色为中心_, TArray<SCameraModifier_Condition>? cameraModifierConditions = null)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			return false;
		}
		if (!CheckFormationControlState(entityHandle, needLocal: false, !cameraModifySettings.IsSwitchModifier))
		{
			return false;
		}
		if (!cameraModifySettings.IsAiControlModifier && CheckIsAiControlRole((Entity?)(object)entityHandle.Entity))
		{
			return false;
		}
		if (!CheckCameraEffectiveClientType(entityHandle, cameraEffectiveClientType))
		{
			return false;
		}
		if (cameraModifierConditions != null && !CheckCameraModifierConditions(cameraModifierConditions))
		{
			return false;
		}
		return true;
	}

	public static bool CheckFormationControlState(EntityHandle entityHandle, bool needLocal = false, bool needControl = false)
	{
		if (!entityHandle.Valid)
		{
			return false;
		}
		FollowShooterComponent component = ((Entity)entityHandle.Entity).GetComponent<FollowShooterComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.IsAutonomousProxy;
		}
		BaseVehiclePerformComponent component2 = ((Entity)entityHandle.Entity).GetComponent<BaseVehiclePerformComponent>();
		CreatureDataComponent component3;
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			Entity driver = component2.Driver;
			if (driver != null && ((ObjectBase)driver).Valid)
			{
				component3 = component2.Driver.GetComponent<CreatureDataComponent>();
				goto IL_006b;
			}
		}
		component3 = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>();
		goto IL_006b;
		IL_006b:
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			long param = ((component3.IsVision() || component3.IsMonster()) ? CreatureModel.Instance.GetEntityId(component3.GetSummonerId()) : ((ObjectBase)((EntityComponent)component3).Entity).Id);
			SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(param, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			});
			if (teamItem != null && ((needLocal && !teamItem.IsMyRole()) || (needControl && !teamItem.IsControl())))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckIsAiControlRole(Entity? entity)
	{
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return false;
		}
		BaseVehiclePerformComponent component = entity.GetComponent<BaseVehiclePerformComponent>();
		CreatureDataComponent component2;
		if (component != null && ((EntityComponent)component).Valid)
		{
			Entity driver = component.Driver;
			if (driver != null && ((ObjectBase)driver).Valid)
			{
				component2 = component.Driver.GetComponent<CreatureDataComponent>();
				goto IL_004c;
			}
		}
		component2 = entity.GetComponent<CreatureDataComponent>();
		goto IL_004c;
		IL_004c:
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		int entityId = ((component2.IsVision() || component2.IsMonster()) ? CreatureModel.Instance.GetEntityId(component2.GetSummonerId()) : ((ObjectBase)((EntityComponent)component2).Entity).Id);
		EntityHandle? entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null)
		{
			return false;
		}
		WorldEntity? entity2 = entityById.Entity;
		return ((entity2 == null) ? ((ETeamState?)null) : ((Entity)entity2).GetComponent<RoleTeamComponent>()?.GetTeamState()) == ETeamState.OnStageWithAi;
	}

	public static bool CheckCameraEffectiveClientType(EntityHandle? entityHandle, ECameraAnsEffectiveClientType cameraEffectiveClientType)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		switch (cameraEffectiveClientType)
		{
		case ECameraAnsEffectiveClientType.单客户端_角色为中心_:
		case ECameraAnsEffectiveClientType.单客户端_声骸为中心_:
			if (component.GetPlayerId() == PlayerInfoModel.Instance.GetId())
			{
				if (!component.IsRole())
				{
					return component.IsVision();
				}
				return true;
			}
			return false;
		case ECameraAnsEffectiveClientType.单客户端_载具为中心_:
		{
			BaseVehiclePerformComponent component2 = ((Entity)entityHandle.Entity).GetComponent<BaseVehiclePerformComponent>();
			if (component2 != null && ((EntityComponent)component2).Valid)
			{
				Entity? driver = component2.Driver;
				if (driver != null && ((ObjectBase)driver).Valid)
				{
					CreatureDataComponent component3 = component2.Driver.GetComponent<CreatureDataComponent>();
					if (component3 == null || !((EntityComponent)component3).Valid)
					{
						return false;
					}
					if (component3.GetPlayerId() == PlayerInfoModel.Instance.GetId())
					{
						if (!component3.IsRole())
						{
							return component3.IsVision();
						}
						return true;
					}
					return false;
				}
			}
			return false;
		}
		case ECameraAnsEffectiveClientType.单客户端_伴生物为中心_:
		{
			if (!component.IsConcomitantEntity)
			{
				return false;
			}
			int entityId = CreatureModel.Instance.GetEntityId(component.GetSummonerId());
			SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(entityId, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			});
			if (teamItem != null && teamItem.IsMyRole())
			{
				return teamItem.IsControl();
			}
			return false;
		}
		case ECameraAnsEffectiveClientType.全客户端_角色为中心_:
		case ECameraAnsEffectiveClientType.全客户端_声骸为中心_:
		case ECameraAnsEffectiveClientType.全客户端_载具为中心_:
		case ECameraAnsEffectiveClientType.全客户端_伴生物为中心_:
			return true;
		case ECameraAnsEffectiveClientType.仇恨目标客户端_怪物为中心_:
		case ECameraAnsEffectiveClientType.仇恨目标客户端_角色为中心_:
		{
			if (!component.IsMonster())
			{
				return false;
			}
			AActor? owner = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().Owner;
			AActor? obj2 = ((owner is APawn) ? owner : null);
			if (!(((obj2 != null) ? ((APawn)obj2).GetController() : null) is TsAiController { AiController: var aiController }))
			{
				return false;
			}
			EntityHandle? entityHandle2 = aiController?.AiHateList.GetCurrentTarget();
			object obj3;
			if (entityHandle2 == null)
			{
				obj3 = null;
			}
			else
			{
				WorldEntity? entity = entityHandle2.Entity;
				obj3 = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
			CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj3;
			if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
			{
				return false;
			}
			if (characterActorComponent != null && characterActorComponent.Owner is TsBaseCharacter && characterActorComponent.IsAutonomousProxy && (object)characterActorComponent.Owner == Global.BaseCharacter)
			{
				return true;
			}
			return false;
		}
		case ECameraAnsEffectiveClientType.技能目标客户端_怪物为中心_:
		{
			if (!component.IsMonster())
			{
				return false;
			}
			CharacterSkillComponent component4 = ((Entity)entityHandle.Entity).GetComponent<CharacterSkillComponent>();
			if (component4 != null && ((EntityComponent)component4).Valid)
			{
				return component4.SkillTarget == CharacterModel.Instance.GetHandle(Global.BaseCharacter?.EntityId ?? 0);
			}
			return false;
		}
		case ECameraAnsEffectiveClientType.锁定目标客户端_怪物为中心_:
		case ECameraAnsEffectiveClientType.锁定目标客户端_角色为中心_:
		{
			if (!component.IsMonster())
			{
				return false;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj;
			if (baseCharacter == null)
			{
				obj = null;
			}
			else
			{
				Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
				obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterLockOnComponent>() : null);
			}
			CharacterLockOnComponent characterLockOnComponent = (CharacterLockOnComponent)obj;
			if (characterLockOnComponent != null && ((EntityComponent)characterLockOnComponent).Valid && characterLockOnComponent.ShowTarget == CharacterModel.Instance.GetHandle(entityHandle.Id))
			{
				return true;
			}
			return false;
		}
		case ECameraAnsEffectiveClientType.全客户端_怪物为中心_:
			return component.IsMonster();
		default:
			return false;
		}
	}

	private static bool CheckCameraModifierConditions(TArray<SCameraModifier_Condition>? cameraModifierConditions = null)
	{
		if (cameraModifierConditions == null)
		{
			return true;
		}
		return IsCameraModifyValidation(cameraModifierConditions);
	}

	private static bool IsCameraModifyValidation(TArray<SCameraModifier_Condition> conditionArray)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		int num = conditionArray.Num();
		for (int i = 0; i < num; i++)
		{
			SCameraModifier_Condition sCameraModifier_Condition = conditionArray.Get(i);
			switch (TEnumAsByte<ECameraModifyConditionType>.op_Implicit(sCameraModifier_Condition.ConditionType))
			{
			case ECameraModifyConditionType.角色拥有Tag:
				if (!CheckSelfContainsTag(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.锁定目标拥有Tag:
				if (!CheckTargetContainsTag(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.臂长范围:
				if (!CheckCameraArmLength(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.锁定目标处于镜头左边:
				if (!CheckTargetCameraLeft(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.与锁定目标相对高度:
				if (!CheckTargetHeightDelta(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.与锁定目标的相对Yaw:
				if (!CheckTargetYawDelta(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.当前pitch范围:
				if (!CheckCameraPitch(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.与锁定目标的距离:
				if (!CheckTargetDistance(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.范围阻挡检测:
				if (!CheckTargetCollision(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.相机位于锁定目标连线轴的左侧:
				if (!CheckCameraTargetConnectionLeft(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.相机位于锁定目标连线轴的右侧:
				if (!CheckCameraTargetConnectionRight(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			case ECameraModifyConditionType.与角色的相对Yaw:
				if (!CheckCharacterYawDelta(sCameraModifier_Condition))
				{
					return false;
				}
				break;
			default:
				Log.Instance.Warn((ELogModule)28, (ELogAuthor)58, "未支持的相机 Modify ConditionType", new ReadOnlySpan<(string, object)>(("ConditionType", (object)sCameraModifier_Condition.ConditionType)));
				return false;
			}
		}
		return true;
	}

	private static bool CheckSelfContainsTag(SCameraModifier_Condition condition)
	{
		BaseTagComponent component = Global.BaseCharacter.GetEntityNoBlueprint().GetComponent<BaseTagComponent>();
		bool flag = (condition.AnyTag ? component.HasAnyTag(GameplayTagUtils.ConvertFromUeContainer(condition.TagToCheck)) : component.HasAllTag(GameplayTagUtils.ConvertFromUeContainer(condition.TagToCheck)));
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckTargetContainsTag(SCameraModifier_Condition condition)
	{
		bool flag = false;
		EntityHandle cameraLockOnTargetEntityHandle = GetCameraLockOnTargetEntityHandle();
		if (cameraLockOnTargetEntityHandle != null)
		{
			BaseTagComponent component = ((Entity)cameraLockOnTargetEntityHandle.Entity).GetComponent<BaseTagComponent>();
			flag = (condition.AnyTag ? component.HasAnyTag(GameplayTagUtils.ConvertFromUeContainer(condition.TagToCheck)) : component.HasAllTag(GameplayTagUtils.ConvertFromUeContainer(condition.TagToCheck)));
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckCameraArmLength(SCameraModifier_Condition condition)
	{
		bool flag = false;
		double fightCameraFinalDistance = CameraController.Instance.MainModel.FightCameraFinalDistance;
		if (fightCameraFinalDistance >= (double)condition.ArmLengthMin && fightCameraFinalDistance <= (double)condition.ArmLengthMax)
		{
			flag = true;
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckTargetCameraLeft(SCameraModifier_Condition condition)
	{
		bool flag = false;
		EntityHandle cameraLockOnTargetEntityHandle = GetCameraLockOnTargetEntityHandle();
		if (cameraLockOnTargetEntityHandle != null)
		{
			Vector cameraLocation = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraLocation;
			Vector cameraForward = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraForward;
			((Entity)cameraLockOnTargetEntityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy.Subtraction(cameraLocation, TempVector);
			cameraForward.CrossProduct(TempVector, TempVector);
			if (TempVector.Z < 0.0)
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckTargetHeightDelta(SCameraModifier_Condition condition)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		EntityHandle cameraLockOnTargetEntityHandle = GetCameraLockOnTargetEntityHandle();
		if (cameraLockOnTargetEntityHandle != null)
		{
			FVectorDouble val = ((USceneComponent)Global.BaseCharacter.CharacterActorComponent.SkeletalMesh).D_GetSocketLocation(CharacterNameDefines.Instance.ROOT);
			Vector actorLocationProxy = ((Entity)cameraLockOnTargetEntityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy;
			double num = Math.Abs(val.Z - actorLocationProxy.Z);
			if (num >= (double)condition.LockTargetDeltaZMin && num <= (double)condition.LockTargetDeltaZMax)
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckTargetYawDelta(SCameraModifier_Condition condition)
	{
		bool flag = false;
		if (GetCameraLockOnTargetEntityHandle() != null)
		{
			double num = Math.Abs(GetPlayerTargetAndCameraYawOffset());
			if (num >= (double)condition.LockTargetDeltaYawMin && num <= (double)condition.LockTargetDeltaYawMax)
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckCameraPitch(SCameraModifier_Condition condition)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		Rotator tempRotator = TempRotator;
		FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
		tempRotator.DeepCopy(ref cameraRotation);
		double num = GetPitchInGravity(TempRotator);
		if (num >= (double)condition.LockTargetDeltaPitchMin && num <= (double)condition.LockTargetDeltaPitchMax)
		{
			flag = true;
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckTargetDistance(SCameraModifier_Condition condition)
	{
		bool flag = false;
		EntityHandle cameraLockOnTargetEntityHandle = GetCameraLockOnTargetEntityHandle();
		if (cameraLockOnTargetEntityHandle != null)
		{
			Vector actorLocationProxy = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
			Vector actorLocationProxy2 = ((Entity)cameraLockOnTargetEntityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy;
			GetVectorInGravity(actorLocationProxy, TempVector);
			GetVectorInGravity(actorLocationProxy2, TempVector1);
			double num = Vector.DistSquared2D(TempVector, TempVector1);
			double num2 = condition.MinLockDistance * condition.MinLockDistance;
			double num3 = condition.MaxLockDistance * condition.MaxLockDistance;
			if (num >= num2 && num <= num3)
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckTargetCollision(SCameraModifier_Condition condition)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (condition.CameraTraceRadius > 0f)
		{
			Rotator actorRotationProxy = Global.BaseCharacter.CharacterActorComponent.ActorRotationProxy;
			USkeletalMeshComponent skeletalMesh = Global.BaseCharacter.CharacterActorComponent.SkeletalMesh;
			FVectorDouble val;
			if (((USceneComponent)skeletalMesh).DoesSocketExist(condition.CameraTraceSocket))
			{
				Vector tempVector = TempVector;
				val = ((USceneComponent)skeletalMesh).D_GetSocketLocation(condition.CameraTraceSocket);
				tempVector.DeepCopy(ref val);
			}
			else
			{
				Vector tempVector2 = TempVector;
				val = ((USceneComponent)skeletalMesh).D_GetSocketLocation(CameraPosition);
				tempVector2.DeepCopy(ref val);
			}
			Vector tempVector3 = TempVector1;
			FVector cameraTraceOffset = condition.CameraTraceOffset;
			val = FVectorDouble.op_Implicit(ref cameraTraceOffset);
			tempVector3.DeepCopy(ref val);
			actorRotationProxy.Quaternion((Quat)null).RotateVector(TempVector1, TempVector1);
			TempVector1.AdditionEqual(TempVector);
			if (_cameraSphereTrace == null)
			{
				_cameraSphereTrace = new UTraceSphereElement();
				((UTraceBaseElement)_cameraSphereTrace).bIsSingle = true;
				((UTraceBaseElement)_cameraSphereTrace).bTraceComplex = false;
				((UTraceBaseElement)_cameraSphereTrace).bIgnoreSelf = true;
				((UTraceBaseElement)_cameraSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
				((UTraceBaseElement)_cameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
			}
			_cameraSphereTrace.Radius = condition.CameraTraceRadius;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)_cameraSphereTrace, (IVector)(object)TempVector1);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)_cameraSphereTrace, (IVector)(object)TempVector1);
			flag = !TraceElementCommon.Instance.SphereTrace(_cameraSphereTrace, "CameraUtility_CheckCollision_Camera");
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckCameraTargetConnectionLeft(SCameraModifier_Condition condition)
	{
		bool flag = false;
		EntityHandle cameraTargetEntityHandle = GetCameraTargetEntityHandle();
		EntityHandle cameraLockOnTargetEntityHandle = GetCameraLockOnTargetEntityHandle();
		if (cameraTargetEntityHandle != null && cameraLockOnTargetEntityHandle != null)
		{
			Vector cameraLocation = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraLocation;
			Vector actorLocationProxy = ((Entity)cameraTargetEntityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy;
			((Entity)cameraLockOnTargetEntityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy.Subtraction(actorLocationProxy, TempVector);
			cameraLocation.Subtraction(actorLocationProxy, TempVector1);
			TempVector1.CrossProduct(TempVector, TempVector);
			GetVectorInGravity(TempVector, TempVector);
			if (TempVector.Z > 0.0)
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckCameraTargetConnectionRight(SCameraModifier_Condition condition)
	{
		bool flag = false;
		EntityHandle cameraTargetEntityHandle = GetCameraTargetEntityHandle();
		EntityHandle cameraLockOnTargetEntityHandle = GetCameraLockOnTargetEntityHandle();
		if (cameraTargetEntityHandle != null && cameraLockOnTargetEntityHandle != null)
		{
			Vector cameraLocation = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraLocation;
			Vector actorLocationProxy = ((Entity)cameraTargetEntityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy;
			((Entity)cameraLockOnTargetEntityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy.Subtraction(actorLocationProxy, TempVector);
			cameraLocation.Subtraction(actorLocationProxy, TempVector1);
			TempVector1.CrossProduct(TempVector, TempVector);
			GetVectorInGravity(TempVector, TempVector);
			if (TempVector.Z < 0.0)
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool CheckCharacterYawDelta(SCameraModifier_Condition condition)
	{
		bool flag = false;
		if (GetCameraTargetEntityHandle() != null)
		{
			float playerAndCameraYawOffset = GetPlayerAndCameraYawOffset();
			if (playerAndCameraYawOffset >= condition.CharacterDeltaYawMin && playerAndCameraYawOffset <= condition.CharacterDeltaYawMax)
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	public static bool CharacterMovementBaseIsMoving()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		FightCamera? fightCamera = CameraController.Instance.MainModel.FightCamera;
		object obj;
		if (fightCamera == null)
		{
			obj = null;
		}
		else
		{
			FightCameraLogicComponent? logicComponent = fightCamera.LogicComponent;
			if (logicComponent == null)
			{
				obj = null;
			}
			else
			{
				TsBaseCharacter? character = logicComponent.Character;
				obj = ((character != null) ? ((ACharacter)character).BasedMovement.MovementBase : null);
			}
		}
		UPrimitiveComponent val = (UPrimitiveComponent)obj;
		if (val == null || TEnumAsByte<EComponentMobility>.op_Implicit(((USceneComponent)val).Mobility) != 2)
		{
			return false;
		}
		FVector componentVelocity = ((USceneComponent)val).GetComponentVelocity();
		if (!componentVelocity.IsNearlyZero(0.0001f))
		{
			return true;
		}
		EntityHandle? entityByBaseItem = SceneInteractionModel.Instance.GetEntityByBaseItem(((UActorComponent)val).GetOwner());
		GamePlayElevatorComponent gamePlayElevatorComponent = ((entityByBaseItem != null) ? ((Entity)entityByBaseItem.Entity).GetComponent<GamePlayElevatorComponent>() : null);
		if (gamePlayElevatorComponent != null && gamePlayElevatorComponent.IsMovingOrTeleporting())
		{
			return true;
		}
		return false;
	}

	public static void SetCameraRotationWithString(string rotation)
	{
		List<string> list = new List<string>();
		foreach (Match item in Regex.Matches(rotation, "[+-]?\\d+(?<Decimal>\\.\\d*)?"))
		{
			list.Add(item.Value);
		}
		if (list.Count >= 2)
		{
			SetCameraRotationWithAxisString(list[0], list[1]);
		}
	}

	public static void SetCameraRotationWithAxisString(string pitchStr, string yawStr)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		float num = MathCommon.Clamp(float.Parse(pitchStr), -89.9f, 89.9f);
		float num2 = MathUtils.Instance.WrapAngle(float.Parse(yawStr));
		float num3 = 0f;
		CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(new FRotator(num, num2, num3));
	}

	public static void ResetFocus(float time = 0.6f, CurveBase? curve = null, bool canBreakByInput = true, float stayTime = 0f)
	{
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && ((EntityComponent)fightCameraLogicComponent).Valid)
		{
			fightCameraLogicComponent.ResetCameraInput();
			fightCameraLogicComponent.PlayCameraEulerRotatorWithCurve(GetCameraDefaultFocusRotator(), time, curve, canBreakByInput, stayTime);
		}
	}

	public static void PrintRotationInNormalGravity(Rotator rotation, string printContent)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (((EntityComponent)logicComponent).Valid)
		{
			rotation.Quaternion(TempQuat);
			logicComponent.GravityQuat.Multiply(TempQuat, TempQuat2);
			TempQuat2.Rotator(TempRotator);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("rotation", rotation);
			buffer[1] = ("RotatorInNormalGravity", TempRotator);
			instance.Info((ELogModule)28, (ELogAuthor)58, printContent, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public static void PrintRotationInCameraGravity(Rotator rotation, string printContent)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (((EntityComponent)logicComponent).Valid)
		{
			rotation.Quaternion(TempQuat);
			logicComponent.GravityInverseQuat.Multiply(TempQuat, TempQuat2);
			TempQuat2.Rotator(TempRotator);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("rotation", rotation);
			buffer[1] = ("RotatorInCameraGravity", TempRotator);
			instance.Info((ELogModule)28, (ELogAuthor)58, printContent, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public static Rotator GetRotatorInGravity(Rotator rotator, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			return outRotator;
		}
		rotator.Quaternion(TempQuat);
		logicComponent.GravityInverseQuat.Multiply(TempQuat, TempQuat2);
		TempQuat2.Rotator(outRotator);
		return outRotator;
	}

	public static Rotator SetRotatorInGravity(Rotator inOutRotator, Rotator rotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			inOutRotator.DeepCopy(rotator);
			return inOutRotator;
		}
		rotator.Quaternion(TempQuat);
		logicComponent.GravityQuat.Multiply(TempQuat, TempQuat2);
		TempQuat2.Rotator(inOutRotator);
		return inOutRotator;
	}

	public static Rotator GetRotatorInNormal(Rotator rotator, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			return outRotator;
		}
		rotator.Quaternion(TempQuat);
		logicComponent.GravityQuat.Multiply(TempQuat, TempQuat2);
		TempQuat2.Rotator(outRotator);
		return outRotator;
	}

	public static Vector GetVectorInGravity(Vector vector, Vector outVector)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outVector.DeepCopy(vector);
			return outVector;
		}
		logicComponent.GravityInverseQuat.RotateVector(vector, outVector);
		return outVector;
	}

	public static Vector GetVectorInNormal(Vector vector, Vector outVector)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outVector.DeepCopy(vector);
			return outVector;
		}
		logicComponent.GravityQuat.RotateVector(vector, outVector);
		return outVector;
	}

	public static float GetPitchInGravity(Rotator rotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			return rotator.Pitch;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		return TempRotator.Pitch;
	}

	public static Rotator SetPitchInGravity(Rotator rotator, double pitch, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			outRotator.Pitch = (float)MathCommon.Clamp(pitch, -89.9000015258789, 89.9000015258789);
			return outRotator;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		TempRotator.Pitch = (float)MathCommon.Clamp(pitch, -89.9000015258789, 89.9000015258789);
		GravityUtils.Instance.GetRotatorInNormal(TempRotator, logicComponent.GravityQuat, outRotator);
		return outRotator;
	}

	public static Rotator AddPitchInGravity(Rotator rotator, double addPitch, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			outRotator.Pitch = (float)MathCommon.Clamp((double)outRotator.Pitch + addPitch, -89.9000015258789, 89.9000015258789);
			return outRotator;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		TempRotator.Pitch = (float)MathCommon.Clamp((double)TempRotator.Pitch + addPitch, -89.9000015258789, 89.9000015258789);
		GravityUtils.Instance.GetRotatorInNormal(TempRotator, logicComponent.GravityQuat, outRotator);
		return outRotator;
	}

	public static float GetYawInGravity(Rotator rotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			return rotator.Yaw;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		return TempRotator.Yaw;
	}

	public static Rotator SetYawInGravity(Rotator rotator, double yaw, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			outRotator.Yaw = (float)MathUtils.Instance.WrapAngle(yaw);
			return outRotator;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		TempRotator.Yaw = (float)MathUtils.Instance.WrapAngle(yaw);
		GravityUtils.Instance.GetRotatorInNormal(TempRotator, logicComponent.GravityQuat, outRotator);
		return outRotator;
	}

	public static Rotator AddYawInGravity(Rotator rotator, double addYaw, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			outRotator.Yaw = (float)MathUtils.Instance.WrapAngle((double)outRotator.Yaw + addYaw);
			return outRotator;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		TempRotator.Yaw = (float)MathUtils.Instance.WrapAngle((double)TempRotator.Yaw + addYaw);
		GravityUtils.Instance.GetRotatorInNormal(TempRotator, logicComponent.GravityQuat, outRotator);
		return outRotator;
	}

	public static float GetRollInGravity(Rotator rotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			return rotator.Roll;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		return TempRotator.Roll;
	}

	public static Rotator SetRollInGravity(Rotator rotator, double roll, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			outRotator.Roll = (float)MathUtils.Instance.WrapAngle(roll);
			return outRotator;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		TempRotator.Roll = (float)MathUtils.Instance.WrapAngle(roll);
		GravityUtils.Instance.GetRotatorInNormal(TempRotator, logicComponent.GravityQuat, outRotator);
		return outRotator;
	}

	public static Rotator AddRollInGravity(Rotator rotator, double addRoll, Rotator outRotator)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outRotator.DeepCopy(rotator);
			outRotator.Roll = (float)MathUtils.Instance.WrapAngle((double)outRotator.Roll + addRoll);
			return outRotator;
		}
		GravityUtils.Instance.GetRotatorInGravity(rotator, logicComponent.GravityInverseQuat, TempRotator);
		TempRotator.Roll = (float)MathUtils.Instance.WrapAngle((double)TempRotator.Roll + addRoll);
		GravityUtils.Instance.GetRotatorInNormal(TempRotator, logicComponent.GravityQuat, outRotator);
		return outRotator;
	}

	public static Vector SetXnInGravity(Vector vector, double x, Vector outVector)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outVector.DeepCopy(vector);
			outVector.X = x;
			return outVector;
		}
		GravityUtils.Instance.GetVectorInGravity(vector, logicComponent.GravityInverseQuat, outVector);
		outVector.X = x;
		GravityUtils.Instance.GetVectorInNormal(outVector, logicComponent.GravityQuat, outVector);
		return outVector;
	}

	public static Vector SetYnInGravity(Vector vector, float y, Vector outVector)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outVector.DeepCopy(vector);
			outVector.Y = y;
			return outVector;
		}
		GravityUtils.Instance.GetVectorInGravity(vector, logicComponent.GravityInverseQuat, outVector);
		outVector.Y = y;
		GravityUtils.Instance.GetVectorInNormal(outVector, logicComponent.GravityQuat, outVector);
		return outVector;
	}

	public static Vector SetZnInGravity(Vector vector, double z, Vector outVector)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outVector.DeepCopy(vector);
			outVector.Z = z;
			return outVector;
		}
		GravityUtils.Instance.GetVectorInGravity(vector, logicComponent.GravityInverseQuat, outVector);
		outVector.Z = z;
		GravityUtils.Instance.GetVectorInNormal(outVector, logicComponent.GravityQuat, outVector);
		return outVector;
	}

	public static float GetZnInGravity(Vector vector)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			return (float)vector.Z;
		}
		return (float)GetVectorInGravity(vector, TempVector).Z;
	}

	public static Vector AddZnInGravity(Vector vector, double addZ, Vector outVector)
	{
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (!((EntityComponent)logicComponent).Valid || logicComponent.IsInNormalGravityMode())
		{
			outVector.DeepCopy(vector);
			outVector.Z += addZ;
			return outVector;
		}
		outVector.DeepCopy(vector);
		GravityUtils.Instance.AddZnInGravity(logicComponent.GravityDirect, outVector, addZ);
		return outVector;
	}

	public static FName GetCameraMode(ECustomCameraMode cameraMode)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		switch (cameraMode)
		{
		case ECustomCameraMode.LockOn:
			return CameraModeLockOn;
		case ECustomCameraMode.Widget:
			return CameraModeWidget;
		case ECustomCameraMode.Sequence:
			return CameraModeSequence;
		case ECustomCameraMode.Scene:
			return CameraModeScene;
		case ECustomCameraMode.Orbital:
			return CameraModeOrbital;
		case ECustomCameraMode.Free:
			return CameraModeFree;
		default:
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "Invalid Camera Mode", new ReadOnlySpan<(string, object)>(("cameraMode", (object)cameraMode)));
			return CameraModeDefault;
		}
	}

	public static double GetValidPitchAngle(double limitPitchAngle, bool isMinValue)
	{
		if (!MathUtils.Instance.IsNearlyZero(limitPitchAngle, (double?)9.999999747378752E-05) && MathUtils.Instance.IsNearlyZero(Math.Abs(limitPitchAngle) % 90.0, (double?)9.999999747378752E-05))
		{
			return (limitPitchAngle > 0.0) ? 89.9f : (-89.9f);
		}
		if (!isMinValue)
		{
			return Math.Min(limitPitchAngle, 89.9000015258789);
		}
		return Math.Max(limitPitchAngle, -89.9000015258789);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_cameraSphereTrace = null;
	}
}
