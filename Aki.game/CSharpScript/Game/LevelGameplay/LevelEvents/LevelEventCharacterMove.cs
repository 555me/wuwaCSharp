using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventCharacterMove : LevelEventBase
{
	private const int MAX_EXCUTE_TIME_SEC = 10;

	private EntityHandle? TargetEntityHandle;

	private bool IsPlayer;

	private MoveCharacterConfig? MoveConfig;

	private Vector? TargetPos;

	public LevelEventCharacterMove(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected I4, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] 参数不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		CharacterMoveToPoint val = (CharacterMoveToPoint)(object)((inParams is CharacterMoveToPoint) ? inParams : null);
		TargetPos = Vector.Create((double)val.Pos.X.GetValueOrDefault(), (double)val.Pos.Y.GetValueOrDefault(), (double)val.Pos.Z.GetValueOrDefault());
		ETargetEntityType type = val.Target.Type;
		switch ((int)type)
		{
		case 0:
		{
			CreatureModel instance = CreatureModel.Instance;
			object targetEntityHandle;
			if (instance == null)
			{
				targetEntityHandle = null;
			}
			else
			{
				ITargetEntityType target = val.Target;
				targetEntityHandle = instance.GetEntityByPbDataId(((ITargetEntity)((target is ITargetEntity) ? target : null)).EntityId);
			}
			TargetEntityHandle = (EntityHandle?)targetEntityHandle;
			break;
		}
		case 2:
			if (!(context is TriggerContext triggerContext) || !triggerContext.OtherEntityId.HasValue)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] context数据异常", default(ReadOnlySpan<(string, object)>));
				FinishExecute(value: false);
				return;
			}
			TargetEntityHandle = CreatureModel.Instance?.GetEntityById(triggerContext.OtherEntityId.Value);
			break;
		default:
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] 不支持的目标类型", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		case 3:
			break;
		}
		if (TargetEntityHandle != null)
		{
			WorldEntity? entity = TargetEntityHandle.Entity;
			CreatureDataComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
			if (obj == null || !obj.IsPlayer())
			{
				WorldEntity? entity2 = TargetEntityHandle.Entity;
				if (entity2 != null)
				{
					((Entity)entity2).GetComponent<BaseActorComponent>()?.SetActorLocation(TargetPos.ToUeVector(false), "LevelEventCharacterMove:Gm推进", sweep: false);
				}
			}
		}
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected I4, but got Unknown
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] 参数不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		CharacterMoveToPoint val = (CharacterMoveToPoint)(object)((inParams is CharacterMoveToPoint) ? inParams : null);
		TargetPos = Vector.Create((double)val.Pos.X.GetValueOrDefault(), (double)val.Pos.Y.GetValueOrDefault(), (double)val.Pos.Z.GetValueOrDefault());
		MoveCharacterPoint item = new MoveCharacterPoint
		{
			Index = 0,
			Position = TargetPos
		};
		MoveConfig = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)new List<MoveCharacterPoint> { item }),
			Navigation = ((int)val.MoveType == 0),
			IsFly = false,
			DebugMode = true,
			Loop = false,
			Callback = (IsAsync ? null : new Action<ELevelEventState>(OnMoveEnd)),
			ReturnFalseWhenNavigationFailed = false,
			ReturnTimeoutFailed = 10f
		};
		ETargetEntityType type = val.Target.Type;
		switch ((int)type)
		{
		case 3:
			if (!HandleMovePlayer())
			{
				FinishExecute(value: false);
				return;
			}
			break;
		case 0:
		{
			CreatureModel instance = CreatureModel.Instance;
			object targetEntityHandle;
			if (instance == null)
			{
				targetEntityHandle = null;
			}
			else
			{
				ITargetEntityType target = val.Target;
				targetEntityHandle = instance.GetEntityByPbDataId(((ITargetEntity)((target is ITargetEntity) ? target : null)).EntityId);
			}
			TargetEntityHandle = (EntityHandle?)targetEntityHandle;
			if (!HandleMoveEntity())
			{
				FinishExecute(value: false);
				return;
			}
			break;
		}
		case 2:
			if (!HandleMoveTriggered(context as TriggerContext))
			{
				FinishExecute(value: false);
				return;
			}
			break;
		default:
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] 不支持的目标类型", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		if (IsAsync)
		{
			FinishExecute(value: true);
		}
	}

	private bool HandleMovePlayer()
	{
		IsPlayer = true;
		TargetEntityHandle = CharacterModel.Instance?.GetHandleByEntity(Global.BaseCharacter?.GetEntityNoBlueprint());
		EntityHandle? targetEntityHandle = TargetEntityHandle;
		if (targetEntityHandle == null || !targetEntityHandle.Valid)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] 找不到玩家目标", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CharacterMoveComponent component = ((Entity)TargetEntityHandle.Entity).GetComponent<CharacterMoveComponent>();
		if (component.IsMovingToLocation())
		{
			component.StopMoveWithCallback(ELevelEventState.Success, "LevelEventCharacterMove.HandleMovePlayer");
		}
		TogglePlayerControl(enable: false);
		if (IsAsync)
		{
			EntityHandle handle = TargetEntityHandle;
			Vector targetPos = TargetPos;
			MoveConfig.Callback = (ELevelEventState result) =>
			{
				OnMoveEndAsync(result, handle, isPlayer: true, targetPos);
			};
		}
		component.MoveAlongPath(MoveConfig, "LevelEventCharacterMove.HandleMovePlayer");
		return true;
	}

	private bool HandleMoveEntity()
	{
		EntityHandle? targetEntityHandle = TargetEntityHandle;
		if (targetEntityHandle == null || !targetEntityHandle.Valid)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] 找不到有效目标实体", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		BaseMoveComponent component = ((Entity)TargetEntityHandle.Entity).GetComponent<BaseMoveComponent>();
		CreatureDataComponent component2 = ((Entity)TargetEntityHandle.Entity).GetComponent<CreatureDataComponent>();
		if (component2 == null || !component2.IsCharacter() || component == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] 目标实体非可移动角色", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (((ObjectBase)TargetEntityHandle.Entity).Id == Global.BaseCharacter?.GetEntityIdNoBlueprint())
		{
			return HandleMovePlayer();
		}
		if (component.IsMovingToLocation())
		{
			component.StopMoveWithCallback(ELevelEventState.Success, "LevelEventCharacterMove.HandleMoveEntity");
		}
		if (IsAsync)
		{
			EntityHandle handle = TargetEntityHandle;
			Vector targetPos = TargetPos;
			MoveConfig.Callback = (ELevelEventState result) =>
			{
				OnMoveEndAsync(result, handle, isPlayer: false, targetPos);
			};
		}
		component.MoveAlongPath(MoveConfig, "LevelEventCharacterMove.HandleMoveEntity");
		return true;
	}

	private bool HandleMoveTriggered(TriggerContext? context)
	{
		if (context != null)
		{
			if (context.OtherEntityId.HasValue)
			{
				TargetEntityHandle = CreatureModel.Instance?.GetEntityById(context.OtherEntityId.Value);
				return HandleMoveEntity();
			}
		}
		Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[LevelEventCharacterMove] context数据异常", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private static void OnMoveEndAsync(ELevelEventState moveResult, EntityHandle handle, bool isPlayer, Vector targetPos, Action? callback = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (moveResult != ELevelEventState.Success)
		{
			object obj;
			if (handle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = handle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
			CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
			if (isPlayer)
			{
				TeleportController instance = TeleportController.Instance;
				FVectorDouble targetPosition = targetPos.ToUeVector(false);
				FRotator value;
				if (characterActorComponent != null)
				{
					_ = characterActorComponent.ActorRotation;
					value = new FRotator(characterActorComponent.ActorRotation.Pitch, characterActorComponent.ActorRotation.Yaw, characterActorComponent.ActorRotation.Roll);
				}
				else
				{
					value = FRotator.ZeroRotator;
				}
				UniTaskExtensions.ContinueWith<bool>(instance.TeleportToPositionNoLoading(targetPosition, value, "[LevelEventCharacterMove] 移动失败或超时，传送到目标位置"), (Action<bool>)((bool r) =>
				{
					TogglePlayerControl(enable: true);
					callback?.Invoke();
				}));
			}
			else
			{
				characterActorComponent?.TeleportAndFindStandLocation(targetPos);
				callback?.Invoke();
			}
		}
		else
		{
			if (isPlayer)
			{
				TogglePlayerControl(enable: true);
			}
			callback?.Invoke();
		}
	}

	private void OnMoveEnd(ELevelEventState moveResult)
	{
		OnMoveEndAsync(moveResult, TargetEntityHandle, IsPlayer, TargetPos, () =>
		{
			FinishExecute(value: true);
		});
	}

	private static void TogglePlayerControl(bool enable)
	{
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (val == null || !((ObjectBase)val).Valid)
		{
			return;
		}
		CharacterUnifiedStateComponent component = val.GetComponent<CharacterUnifiedStateComponent>();
		CharacterSkillComponent component2 = val.GetComponent<CharacterSkillComponent>();
		CharacterActorComponent component3 = val.GetComponent<CharacterActorComponent>();
		CharacterInputComponent component4 = val.GetComponent<CharacterInputComponent>();
		BaseTagComponent component5 = val.GetComponent<BaseTagComponent>();
		CharacterMoveComponent component6 = val.GetComponent<CharacterMoveComponent>();
		if (!enable)
		{
			EventSystem.Instance.Emit(EEventName.ForceReleaseInput, "LevelEventCharacterMove");
			if (component != null && component.DirectionState == ECharDirectionState.AimDirection)
			{
				component?.ExitAimStatus();
			}
			if (component2?.CurrentSkill != null)
			{
				component2.EndOwnerAndFollowSkills();
			}
			component3?.ClearInput();
			component4?.ClearMoveVectorCache();
			component4?.SetActive(value: false);
			component5?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
			component5?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"]);
			component5?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"]);
			component5?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止锁定目标"]);
			component5?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止瞄准开镜"]);
			InputDistributeController.Instance.RefreshInputTag();
		}
		else
		{
			component6?.StopMove(isStop: false, "LevelEventCharacterMove.TogglePlayerControl");
			component6?.ResetMaxSpeed(component?.MoveState);
			component3?.ClearInput();
			component4?.ClearMoveVectorCache();
			component4?.SetActive(value: true);
			component5?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
			component5?.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"]);
			component5?.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"]);
			component5?.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止锁定目标"]);
			component5?.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止瞄准开镜"]);
			InputDistributeController.Instance.RefreshInputTag();
		}
	}
}
