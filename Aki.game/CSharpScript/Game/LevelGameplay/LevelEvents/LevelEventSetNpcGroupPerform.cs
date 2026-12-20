using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.NpcSequencePerform;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetNpcGroupPerform(int id) : LevelEventBase(id)
{
	private readonly Vector CacheVector = Vector.Create();

	private SetNpcGroupPerform? Params;

	private GeneralContext? Context;

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		Params = (SetNpcGroupPerform?)(object)((inParams is SetNpcGroupPerform) ? inParams : null);
		Context = context;
		ISetNpcGroupPerformType performType = Params.PerformType;
		ENpcGroupPerformType type = Params.PerformType.Type;
		if ((int)type != 0)
		{
			switch (type - 5)
			{
			case 0:
				EnterGroupPerform((ISetNpcTwoPersonPerform)(object)((performType is ISetNpcTwoPersonPerform) ? performType : null));
				break;
			case 1:
				FinishExecute(EnterAssistedWalkGroupPerform((ISetNpcSupportedWalkingPerform)(object)((performType is ISetNpcSupportedWalkingPerform) ? performType : null)));
				break;
			case 3:
				FinishExecute(NpcSequencePerformController.Instance.Set(Params.Key, (ISetNpcSequencePerform?)(object)((performType is ISetNpcSequencePerform) ? performType : null), "关卡行为"));
				break;
			case 2:
				break;
			}
		}
		else
		{
			FinishExecute(EnterHandInHand((ISetNpcHandInHandPerform)(object)((performType is ISetNpcHandInHandPerform) ? performType : null)));
		}
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		SetNpcGroupPerform val = Params;
		GeneralContext context = Context;
		if (val == null || context == null)
		{
			FinishExecute(value: false);
			return;
		}
		ISetNpcGroupPerformType performType = val.PerformType;
		ENpcGroupPerformType type = performType.Type;
		if ((int)type != 0)
		{
			if ((int)type != 5)
			{
				if ((int)type == 6)
				{
					bool value = ExecuteNpcAssistedWalkPerform(val, context);
					FinishExecute(value);
				}
			}
			else
			{
				ISetNpcTwoPersonPerform val2 = (ISetNpcTwoPersonPerform)(object)((performType is ISetNpcTwoPersonPerform) ? performType : null);
				if (!ExecuteNpcGroupPerform(val2, val2.GroupPerformMark))
				{
					FinishExecute(value: false);
				}
			}
		}
		else
		{
			bool value2 = ExecuteNpcHandInHandPerform(val, context);
			FinishExecute(value2);
		}
	}

	private bool EnterGroupPerform(ISetNpcTwoPersonPerform perform)
	{
		if (perform == null || perform.Target == 0)
		{
			return false;
		}
		CreateWaitEntityTask(perform.Target);
		return true;
	}

	private Nullable GetGroupPerformConfig(ISetNpcTwoPersonPerform perform, string mark)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		int? num = characterActorComponent?.CreatureData.GetPbDataId();
		bool flag = characterActorComponent == null;
		if (!flag)
		{
			bool flag2 = ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return null;
		}
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(num.Value);
		IReadOnlyList<NpcGroupPerformConfig> configList = ConfigNpcGroupPerformConfigByRoleIdAndNpcPerformMark.GetConfigList(mark, baseRoleId, ENpcGroupPerformNpcTypeExtensions.ToEnumString(perform.NpcType), true);
		if (RoleModel.Instance.IsMainRole(baseRoleId) && (configList == null || configList.Count == 0))
		{
			foreach (MainRoleConfig item in RoleConfig.Instance.GetAllMainRoleConfig())
			{
				MainRoleConfig current = item;
				if (current.Id != baseRoleId)
				{
					configList = ConfigNpcGroupPerformConfigByRoleIdAndNpcPerformMark.GetConfigList(mark, current.Id, ENpcGroupPerformNpcTypeExtensions.ToEnumString(perform.NpcType), true);
					if (configList != null && configList.Count > 0)
					{
						break;
					}
				}
			}
		}
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		if (configList.Count > 1)
		{
			string text = "";
			foreach (NpcGroupPerformConfig item2 in configList)
			{
				NpcGroupPerformConfig current2 = item2;
				text = text + "[Id: " + current2.Id + "]";
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PerformType", mark);
			buffer[1] = ("RoleId", baseRoleId);
			buffer[2] = ("NpcType", perform.NpcType);
			buffer[3] = ("configList", text);
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[LevelEventSetNpcGroupPerform] 进行NPC组合表演时无法唯一确定一条选项，默认选择第一条匹配项", (ReadOnlySpan<(string, object)>)buffer);
		}
		NpcGroupPerformConfig value = configList[0];
		if (value.RelativeOffsetLength < 3)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("configId", value.Id);
			buffer2[1] = ("PerformType", mark);
			buffer2[2] = ("RoleId", baseRoleId);
			buffer2[3] = ("GroupPerformMark", perform.GroupPerformMark);
			buffer2[4] = ("RelativeOffset", value.GetRelativeOffsetArray());
			instance2.Warn((ELogModule)29, (ELogAuthor)43, "[LevelEventSetNpcGroupPerform] NPC组合表演配置项RelativeOffset异常", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		return value;
	}

	private bool ExecuteNpcGroupPerform(ISetNpcTwoPersonPerform perform, string mark)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (perform == null || perform.Target == 0)
		{
			return false;
		}
		if ((int)((INpcGroupPerformInitiatorType)perform.Initiator).Type != 0)
		{
			return false;
		}
		Nullable config = GetGroupPerformConfig(perform, mark);
		if (!config.HasValue)
		{
			return false;
		}
		Vector cacheVector = CacheVector;
		NpcGroupPerformConfig value = config.Value;
		double num = value.RelativeOffset(0);
		value = config.Value;
		double num2 = value.RelativeOffset(1);
		value = config.Value;
		cacheVector.Set(num, num2, (double)value.RelativeOffset(2));
		EntityHandle npc = CreatureModel.Instance.GetEntityByPbDataId(perform.Target);
		EntityHandle entityHandle = npc;
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent npcActor = (BaseActorComponent)obj;
		EntityHandle entityHandle2 = npc;
		object obj2;
		if (entityHandle2 == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = entityHandle2.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<PawnInteractNewComponent>() : null);
		}
		PawnInteractNewComponent pawnInteractNewComponent = (PawnInteractNewComponent)obj2;
		if (npc == null || npcActor == null || pawnInteractNewComponent == null)
		{
			return false;
		}
		if (!EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(npc, EEventName.RemoveEntity, OnRemoveEntity))
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(npc, EEventName.RemoveEntity, OnRemoveEntity);
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj3;
		if (baseCharacter == null)
		{
			obj3 = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj3 = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterCustomActionComponent>() : null);
		}
		((CharacterCustomActionComponent)obj3)?.AddCustomSetCollision(npcActor, true, (Action?)null);
		pawnInteractNewComponent.AddWaitNpcTurnCompleteCallback(() =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			MoveToGroupPerformLocation(npc, npcActor, config.Value, perform.WaitInteractNpcType);
		});
		return true;
	}

	private void MoveToGroupPerformLocation(EntityHandle npc, BaseActorComponent npcActor, NpcGroupPerformConfig config, Nullable interactType = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent playerActor = Global.BaseCharacter?.CharacterActorComponent;
		CharacterActorComponent characterActorComponent = playerActor;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !((EntityComponent)npcActor).Valid)
		{
			FinishExecute(value: false);
			return;
		}
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(playerActor.CreatureData.GetPbDataId());
		CharacterCustomActionComponent actComp = ((EntityComponent)playerActor).Entity.GetComponent<CharacterCustomActionComponent>();
		CharacterCustomActionComponent npcActComp = ((EntityComponent)npcActor).Entity.GetComponent<CharacterCustomActionComponent>();
		if (actComp == null)
		{
			FinishExecute(value: false);
			return;
		}
		FTransformDouble actorTransform = npcActor.ActorTransform;
		FVectorDouble val = CacheVector.ToUeVector(false);
		FVectorDouble val2 = actorTransform.TransformVector(ref val);
		CacheVector.DeepCopy(ref val2);
		CacheVector.AdditionEqual(npcActor.ActorLocationProxy);
		bool flag = RoleModel.Instance.IsMainRole(baseRoleId);
		if (!flag && baseRoleId != config.RoleId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("currentId", baseRoleId);
			buffer[1] = ("configId", config.RoleId);
			instance.Error((ELogModule)29, (ELogAuthor)43, "[LevelEventSetNpcGroupPerform] 当前角色ID与配置表ID不符", (ReadOnlySpan<(string, object)>)buffer);
			FinishExecute(value: false);
			return;
		}
		string roleMontage = ((flag && PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? config.MaleVariantMontage : config.RoleMontage);
		if (roleMontage == null)
		{
			FinishExecute(value: false);
			return;
		}
		actComp?.AddCustomSetPlayerControl(forbid: true);
		actComp?.AddCustomMoveToLocation(CacheVector, () =>
		{
			double angle = Math.Atan2(0f - config.RelativeOffset(1), 1f + config.RelativeOffset(0)) * 57.295780181884766;
			npcActComp?.AddCustomSetTurnToTarget(playerActor, angle, ECustomSetRotationType.FaceToTarget, () =>
			{
				actComp?.AddCustomSetTurnToTarget(npcActor, config.RelativeZRotation, ECustomSetRotationType.TargetForward, () =>
				{
					//IL_0013: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0032: Invalid comparison between Unknown and I4
					npcActComp?.AddCustomWaitMontageEnd(interactType == (Nullable)0, (int)interactType.GetValueOrDefault() == 1, () =>
					{
						npcActComp?.AddCustomPlayMontage(config.NpcMontage, config.NpcAbpMontageId, () =>
						{
							actComp?.AddCustomPlayMontage(roleMontage);
						}, () =>
						{
							OnGroupPerformFinish(npc);
						});
					});
				});
			});
		});
	}

	private void OnGroupPerformFinish(EntityHandle? npc)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterCustomActionComponent>() : null);
		}
		CharacterCustomActionComponent characterCustomActionComponent = (CharacterCustomActionComponent)obj;
		object obj2;
		if (npc == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity = npc.Entity;
			obj2 = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj2;
		if (baseActorComponent != null)
		{
			characterCustomActionComponent?.AddCustomSetCollision(baseActorComponent, ignore: false);
		}
		characterCustomActionComponent?.AddCustomSetPlayerControl(forbid: false);
		if (npc != null && EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(npc, EEventName.RemoveEntity, OnRemoveEntity))
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(npc, EEventName.RemoveEntity, OnRemoveEntity);
		}
		FinishExecute(value: true);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		OnGroupPerformFinish(handle);
	}

	private bool EnterHandInHand(ISetNpcHandInHandPerform perform)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (perform == null || perform.Follower == 0)
		{
			return false;
		}
		IHandInHandInitiatorType initiator = perform.Initiator.Initiator;
		EHandInHandInitiatorType type = initiator.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IEntityHandInHandInitiator val = (IEntityHandInHandInitiator)(object)((initiator is IEntityHandInHandInitiator) ? initiator : null);
				if (val.EntityId == 0)
				{
					return false;
				}
				CreateWaitEntityTask(new List<int> { perform.Follower, val.EntityId });
				return true;
			}
			return false;
		}
		CreateWaitEntityTask(perform.Follower);
		return true;
	}

	private bool ExecuteNpcHandInHandPerform(SetNpcGroupPerform params_, GeneralContext context)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected I4, but got Unknown
		ISetNpcGroupPerformType performType = params_.PerformType;
		ISetNpcHandInHandPerform val = (ISetNpcHandInHandPerform)(object)((performType is ISetNpcHandInHandPerform) ? performType : null);
		EntityHandle initiatorEntityHandle = GetInitiatorEntityHandle(val.Initiator.Initiator);
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val.Follower);
		if (initiatorEntityHandle == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)83, "[LevelEventSetNpcGroupPerform] 无法获取牵手发起者", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (entityByPbDataId == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)83, "[LevelEventSetNpcGroupPerform] 无法获取牵手目标", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int leaderHandType = (int)val.Initiator.HandType;
		bool? isWaitActionFinish = params_.IsWaitActionFinish;
		HoldingHandsController.Instance.RequestHoldHands(params_.Key, initiatorEntityHandle, entityByPbDataId, (EHandType)leaderHandType, isWaitActionFinish, waitServer: true, "关卡行为");
		return true;
	}

	private EntityHandle? GetInitiatorEntityHandle(IHandInHandInitiatorType target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		EHandInHandInitiatorType type = target.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				return CreatureModel.Instance.GetEntityByPbDataId(((IEntityHandInHandInitiator)((target is IEntityHandInHandInitiator) ? target : null)).EntityId);
			}
			return null;
		}
		return SceneTeamModel.Instance.GetCurrentEntity;
	}

	private bool EnterAssistedWalkGroupPerform(ISetNpcSupportedWalkingPerform perform)
	{
		if (perform == null || perform.Target == 0)
		{
			return false;
		}
		CreateWaitEntityTask(perform.Target);
		return true;
	}

	private bool ExecuteNpcAssistedWalkPerform(SetNpcGroupPerform params_, GeneralContext context)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ISetNpcGroupPerformType performType = params_.PerformType;
		ISetNpcSupportedWalkingPerform val = (ISetNpcSupportedWalkingPerform)(object)((performType is ISetNpcSupportedWalkingPerform) ? performType : null);
		if ((int)((INpcGroupPerformInitiatorType)val.Initiator).Type != 0)
		{
			return false;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val.Target);
		if (getCurrentEntity == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[LevelEventSetNpcGroupPerform] 无法获取搀扶发起者", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (entityByPbDataId == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[LevelEventSetNpcGroupPerform] 无法获取搀扶目标", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		bool? isWaitActionFinish = params_.IsWaitActionFinish;
		WorldEntity? entity = getCurrentEntity.Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		WorldEntity? entity2 = entityByPbDataId.Entity;
		BaseActorComponent baseActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
		WorldEntity? entity3 = entityByPbDataId.Entity;
		BaseMoveComponent baseMoveComponent = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseMoveComponent>() : null);
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid && baseMoveComponent != null)
		{
			AssistedWalkUtils.Instance.RequestStartAssistedWalk(params_.Key, characterActorComponent, baseActorComponent, baseMoveComponent, "/Game/Aki/Data/Level/AssistedWalk/DA_DefaultAssistedWalkConfig.DA_DefaultAssistedWalkConfig", isWaitActionFinish == true, "关卡行为");
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("LeaderValid", (characterActorComponent != null) ? new bool?(((EntityComponent)characterActorComponent).Valid) : ((bool?)null));
		buffer[1] = ("FollowerValid", (baseActorComponent != null) ? new bool?(((EntityComponent)baseActorComponent).Valid) : ((bool?)null));
		buffer[2] = ("FollowerMoveComp", baseMoveComponent != null);
		instance.Error((ELogModule)29, (ELogAuthor)43, "[LevelEventSetNpcGroupPerform] 搀扶前置编排失败：Leader / Follower 组件无效", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}
}
