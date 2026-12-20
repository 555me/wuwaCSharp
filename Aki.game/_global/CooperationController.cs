using System;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.DeadRevive;

[Controller(0)]
public class CooperationController : ControllerBase
{
	private static CooperationController? _Instance;

	public static CooperationController Instance => _Instance;

	public void FormationInputHandler(string actionName)
	{
		int num = -1;
		switch (actionName)
		{
		case "切换角色1":
			num = 1;
			break;
		case "切换角色2":
			num = 2;
			break;
		case "切换角色3":
			num = 3;
			break;
		case "切换角色4":
			num = 4;
			break;
		}
		if (num >= 0)
		{
			long valueOrDefault = (BattleUiModel.Instance.FormationPanelData?.GetItemData(num)?.CreatureDataId).GetValueOrDefault();
			TryCooperate(valueOrDefault);
		}
	}

	public void TryCooperate(long creatureDataId, ICooperationParams? @params = null)
	{
		if (SceneTeamModel.Instance.ChangingRole)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "在换人请求返回前尝试换人", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SceneTeamModel instance = SceneTeamModel.Instance;
		SceneTeamItem getCurrentTeamItem = instance.GetCurrentTeamItem;
		EntityHandle entityHandle = getCurrentTeamItem?.EntityHandle;
		if (entityHandle == null || (getCurrentTeamItem != null && getCurrentTeamItem.GetCreatureDataId() == creatureDataId))
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "下场角色实体不存在或相同", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		BaseTagComponent baseTagComponent = ((Entity)entityHandle.Entity).CheckGetComponent<BaseTagComponent>();
		bool flag = ((Entity)entityHandle.Entity).GetComponent<CharacterActionComponent>()?.IsSummonSitDownLocked ?? false;
		SceneTeamItem teamItem = instance.GetTeamItem(creatureDataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId,
			IncludeMecha = true
		});
		EntityHandle entityHandle2 = teamItem?.EntityHandle;
		if (entityHandle2 == null)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "上场角色实体不存在", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		BaseTagComponent baseTagComponent2 = ((Entity)entityHandle2.Entity).CheckGetComponent<BaseTagComponent>();
		if (!teamItem.IsMyRole())
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "上场角色为其他玩家的角色", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			if (teamItem.IsDead())
			{
				DeadReviveController.Instance.CheckOtherPlayerReviveCooldown(teamItem.GetPlayerId(), teamItem.GetCreatureDataId());
			}
			else if (!flag && !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]))
			{
				CooperateAction(getCurrentTeamItem, teamItem, @params);
			}
		}
		else if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			if (teamItem.IsDead())
			{
				DeadReviveController.Instance.TryReviveRoleWhenCurrentRoleDead(teamItem.GetCreatureDataId(), teamItem.GetConfigId);
			}
		}
		else
		{
			if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]))
			{
				return;
			}
			bool flag2 = TowerModel.Instance.CheckInTower();
			bool flag3 = ShipTowerModel.Instance.CheckInBattleShipTower();
			bool flag4 = flag2 | flag3;
			if (flag || baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]) || baseTagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]))
			{
				if (flag4 && !FormationDataController.Instance.GlobalIsInFight)
				{
					ScrollingTipsController.Instance.ShowTipsById("CannotChangeRoleBeforeStartBattle");
				}
				return;
			}
			if (instance.CurrentGroupType != ETeamGroupType.Battle)
			{
				Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "当前正在非战斗编队组，不能切角色", default(ReadOnlySpan<(string, object)>));
				return;
			}
			if (teamItem.IsDead())
			{
				if (SceneTeamModel.Instance.IsAllNormalRoleDid() | flag2)
				{
					if (flag2)
					{
						ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonShieldViewCantOpen");
					}
				}
				else
				{
					DeadReviveController.Instance.TryReviveRole(teamItem.GetCreatureDataId(), teamItem.GetConfigId);
				}
				return;
			}
			if ((@params == null || @params.IgnoreDistance != true) && !CheckCooperateDistance(entityHandle, entityHandle2))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("InfoDisplay_CannotChangeRoleTooFar");
				return;
			}
			EGoBattleResultType eGoBattleResultType = teamItem.CanGoBattle();
			if (eGoBattleResultType != EGoBattleResultType.Success)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Result", eGoBattleResultType);
				buffer[1] = ("roleId", teamItem.GetConfigId);
				instance2.Info((ELogModule)43, (ELogAuthor)49, "上场角色无法换人", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				CooperateAction(getCurrentTeamItem, teamItem, @params);
			}
		}
	}

	protected bool CheckCooperateDistance(EntityHandle? goDownHandle, EntityHandle? goBattleHandle)
	{
		WorldEntity worldEntity = goDownHandle?.Entity;
		WorldEntity worldEntity2 = goBattleHandle?.Entity;
		if (worldEntity == null || worldEntity2 == null)
		{
			return true;
		}
		ETeamState? eTeamState = ((Entity)worldEntity2).GetComponent<RoleTeamComponent>()?.GetTeamState();
		if (!((Entity)worldEntity2).Active && eTeamState != ETeamState.OnStageWithAi)
		{
			return true;
		}
		int tagId = GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.限制切人距离"];
		BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		if (component == null || !component.HasTag(tagId))
		{
			BaseTagComponent component2 = ((Entity)worldEntity2).GetComponent<BaseTagComponent>();
			if (component2 == null || !component2.HasTag(tagId))
			{
				return true;
			}
		}
		BaseActorComponent component3 = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		BaseActorComponent component4 = ((Entity)worldEntity2).GetComponent<BaseActorComponent>();
		if (component3 == null || component4 == null)
		{
			return true;
		}
		double num = Vector.DistSquared(component3.ActorLocationProxy, component4.ActorLocationProxy);
		double aiRoleRangeDisableDistSquared = SceneTeamModel.Instance.AiRoleRangeDisableDistSquared;
		if (num <= aiRoleRangeDisableDistSquared)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("goDownEntityId", ((ObjectBase)worldEntity).Id);
		buffer[1] = ("goBattleEntityId", ((ObjectBase)worldEntity2).Id);
		buffer[2] = ("goBattleActive", ((Entity)worldEntity2).Active);
		buffer[3] = ("goBattleTeamState", eTeamState);
		buffer[4] = ("distSquared", num);
		buffer[5] = ("maxDistSquared", aiRoleRangeDisableDistSquared);
		instance.Info((ELogModule)43, (ELogAuthor)114, "上场角色距离过远，不能切人", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public void TryGoDownOnly(long creatureDataId, ICooperationParams? @params)
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(creatureDataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId,
			IncludeMecha = true
		});
		EntityHandle entityHandle = teamItem?.EntityHandle;
		if (entityHandle == null)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "下场角色实体不存在", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		RoleTeamComponent roleTeamComponent = ((Entity)entityHandle.Entity).CheckGetComponent<RoleTeamComponent>();
		if (roleTeamComponent.GetTeamState() == ETeamState.OnStage)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "前台主控角色不可以仅下场", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
		}
		else if (roleTeamComponent.GetTeamState() == ETeamState.UnderStage)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "角色已经处于下场状态", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
		}
		else if (!teamItem.IsMyRole())
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "下场角色为其他玩家的角色", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
		}
		else
		{
			GoDownOnlyAction(teamItem, @params);
		}
	}

	private void CooperateAction(SceneTeamItem goDownRole, SceneTeamItem goBattleRole, ICooperationParams? @params = null)
	{
		ICooperationHandler[] handlers = CooperationModel.Instance.GetHandlers();
		for (int i = 0; i < handlers.Length && !handlers[i].Trigger(goDownRole, goBattleRole, @params); i++)
		{
		}
	}

	private void GoDownOnlyAction(SceneTeamItem goDownRole, ICooperationParams? @params = null)
	{
		if (@params != null && @params.Source == ECooperationActionSource.MechaCommonSkill && goDownRole.IsMecha())
		{
			CooperationModel.Instance.MechaGoDown(goDownRole);
		}
	}

	public static CooperationController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CooperationController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CooperationController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
