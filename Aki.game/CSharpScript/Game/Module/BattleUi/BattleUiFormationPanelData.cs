using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiFormationPanelData
{
	[StaticVariableRuleIgnore]
	private static readonly string[] ActionNames = new string[4] { "切换角色1", "切换角色2", "切换角色3", "切换角色4" };

	private Action<string>? InputHandler;

	private readonly Dictionary<EFormationInputType, Action<string>> InputHandlerMap = new Dictionary<EFormationInputType, Action<string>>();

	private readonly HashSet<object> KeyHintHideOwners = new HashSet<object>(ReferenceEqualityComparer.Instance);

	public Dictionary<int, FormationItemData> PositionItemMap = new Dictionary<int, FormationItemData>();

	public Dictionary<int, FormationItemData> OverrideItemMap = new Dictionary<int, FormationItemData>();

	public ETeamGroupType DataSource = ETeamGroupType.Battle;

	public bool ActionInputEnabled = true;

	public bool KeyHintsVisible => KeyHintHideOwners.Count == 0;

	public bool SetKeyHintsVisible(object owner, bool visible)
	{
		bool keyHintsVisible = KeyHintsVisible;
		if (visible)
		{
			KeyHintHideOwners.Remove(owner);
		}
		else
		{
			KeyHintHideOwners.Add(owner);
		}
		return keyHintsVisible != KeyHintsVisible;
	}

	public void Init()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnOtherChangeRole, OnOtherChangeRole);
		EventSystem.Instance.Add(EEventName.OnMechaChangeDriver, (Delegate)new Action<long, long?, long?>(OnMechaChangeDriver));
	}

	public void Clear()
	{
		EventSystem.Instance.Remove(EEventName.OnOtherChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnOtherChangeRole));
		EventSystem.Instance.Remove(EEventName.OnMechaChangeDriver, (Delegate)new Action<long, long?, long?>(OnMechaChangeDriver));
		PositionItemMap.Clear();
		OverrideItemMap.Clear();
		KeyHintHideOwners.Clear();
		ActionInputEnabled = true;
	}

	private void OnMechaChangeDriver(long mechaId, long? newDriver, long? oldDriver)
	{
		EntityHandle? entity = CreatureModel.Instance.GetEntity(mechaId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		if (creatureDataComponent == null)
		{
			return;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		int playerId2 = creatureDataComponent.GetPlayerId();
		if (playerId != playerId2)
		{
			RemoveOverridePositionItem(playerId2, creatureDataComponent.GetRoleId());
			EntityHandle? entity3 = CreatureModel.Instance.GetEntity(newDriver.GetValueOrDefault());
			object obj2;
			if (entity3 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity4 = entity3.Entity;
				obj2 = ((entity4 != null) ? ((Entity)entity4).GetComponent<CreatureDataComponent>() : null);
			}
			CreatureDataComponent creatureDataComponent2 = (CreatureDataComponent)obj2;
			if (creatureDataComponent2 != null)
			{
				int rolePosition = GetRolePosition(playerId2, creatureDataComponent2.GetRoleId());
				SetOverridePositionItem(rolePosition, playerId2, creatureDataComponent.GetRoleId(), creatureDataComponent.GetSkinId(), creatureDataComponent.GetCreatureDataId());
			}
		}
	}

	private void OnOtherChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		CreatureDataComponent component = ((Entity)newEntity.Entity).GetComponent<CreatureDataComponent>();
		object obj;
		if (oldEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = oldEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		int playerId = component.GetPlayerId();
		if (component.IsMecha())
		{
			ProcessMechaItem(playerId, component.GetRoleId(), component.GetSkinId(), component.GetCreatureDataId());
		}
		else if (creatureDataComponent != null && creatureDataComponent.IsMecha())
		{
			RemoveOverridePositionItem(playerId, creatureDataComponent.GetRoleId());
		}
	}

	public bool RoleIsMecha(long roleId)
	{
		return SceneTeamModel.Instance.GetTeamItem(roleId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			IncludeMecha = true
		})?.IsMecha() ?? false;
	}

	public bool RoleIsUsing(int playerId, long roleId)
	{
		return SceneTeamModel.Instance.GetTeamPlayerData(playerId)?.GetCurrentGroup()?.GetCurrentRole()?.RoleId == roleId;
	}

	public void UpdateFormationPanelData()
	{
		PositionItemMap.Clear();
		OverrideItemMap.Clear();
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		bool flag = !GameModeController.Instance.IsInInstance();
		int[] obj = (GameModeModel.Instance.IsMulti ? OnlineModel.Instance.GetAllWorldTeamPlayer() : new int[1] { valueOrDefault });
		List<(int, int, int, long?)> list = new List<(int, int, int, long?)>();
		int[] array = obj;
		foreach (int num in array)
		{
			bool flag2 = num == valueOrDefault;
			SceneTeamPlayer teamPlayerData = SceneTeamModel.Instance.GetTeamPlayerData(num);
			if (teamPlayerData == null)
			{
				if (!(!flag2 & flag))
				{
					continue;
				}
				List<WorldTeamRoleInfo> list2 = OnlineModel.Instance.GetWorldTeamPlayerFightInfo(num)?.RoleInfos;
				if (list2 == null)
				{
					continue;
				}
				foreach (WorldTeamRoleInfo item in list2)
				{
					if (RoleIsMecha(item.RoleId))
					{
						list.Add((num, item.RoleId, item.RoleSkinId, null));
					}
					else
					{
						AddPositionItem(num, item.RoleId, item.RoleSkinId);
					}
				}
				continue;
			}
			ETeamGroupType eTeamGroupType = ETeamGroupType.Battle;
			ETeamGroupType? currentGroupType = teamPlayerData.GetCurrentGroupType();
			if (!GameModeModel.Instance.IsMulti && currentGroupType == ETeamGroupType.Phantom && IsPhantomContainsSpecialRole(teamPlayerData))
			{
				eTeamGroupType = ETeamGroupType.Phantom;
			}
			DataSource = eTeamGroupType;
			List<SceneTeamRole> list3 = teamPlayerData.GetGroup(eTeamGroupType)?.GetRoleList();
			if (list3 == null)
			{
				continue;
			}
			if (flag2)
			{
				foreach (SceneTeamRole item2 in list3)
				{
					int roleId = item2.RoleId;
					int roleSkinIdByRoleId = RoleSkinModel.Instance.GetRoleSkinIdByRoleId(roleId);
					if (!RoleIsMecha(item2.RoleId))
					{
						AddPositionItem(num, roleId, roleSkinIdByRoleId, item2.CreatureDataId);
					}
				}
				continue;
			}
			WorldTeamPlayerFightInfo worldTeamPlayerFightInfo = OnlineModel.Instance.GetWorldTeamPlayerFightInfo(num);
			foreach (SceneTeamRole item3 in list3)
			{
				int roleId2 = item3.RoleId;
				WorldTeamRoleInfo worldTeamRoleInfo = worldTeamPlayerFightInfo?.GetRoleInfoByConfigId(roleId2);
				int num2;
				if (worldTeamRoleInfo != null)
				{
					num2 = worldTeamRoleInfo.RoleSkinId;
				}
				else
				{
					long creatureDataId = item3.CreatureDataId;
					if (creatureDataId == 0L)
					{
						return;
					}
					EntityHandle? entity = CreatureModel.Instance.GetEntity(creatureDataId);
					int? num3;
					if (entity == null)
					{
						num3 = null;
					}
					else
					{
						WorldEntity? entity2 = entity.Entity;
						num3 = ((entity2 == null) ? ((int?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.GetSkinId());
					}
					int? num4 = num3;
					num2 = num4.GetValueOrDefault();
				}
				if (RoleIsMecha(item3.RoleId))
				{
					list.Add((num, roleId2, num2, item3.CreatureDataId));
				}
				else
				{
					AddPositionItem(num, roleId2, num2, item3.CreatureDataId);
				}
			}
		}
		foreach (var item4 in list)
		{
			ProcessMechaItem(item4.Item1, item4.Item2, item4.Item3, item4.Item4);
		}
	}

	private bool IsPhantomContainsSpecialRole(SceneTeamPlayer? playerData)
	{
		if (playerData == null)
		{
			return false;
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("PhantomTeamShowRoleIds");
		if (intArrayConfig == null || intArrayConfig.Count == 0)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>(intArrayConfig);
		List<SceneTeamRole> list = playerData.GetGroup(ETeamGroupType.Phantom)?.GetRoleList();
		if (list == null)
		{
			return false;
		}
		foreach (SceneTeamRole item in list)
		{
			if (hashSet.Contains(item.RoleId))
			{
				return true;
			}
		}
		return false;
	}

	private void ProcessMechaItem(int playerId, int roleId, int roleSkinId, long? creatureDataId = null)
	{
		if (!RoleIsUsing(playerId, roleId))
		{
			return;
		}
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(roleId, new GetTeamItemOptions
		{
			IncludeMecha = true,
			OwnerPlayerId = playerId,
			ParamType = ETeamParamType.ConfigId
		});
		if (teamItem != null)
		{
			EntityHandle? entityHandle = teamItem.EntityHandle;
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<MechaPerformComponent>() : null);
			}
			int? num = ((MechaPerformComponent)obj)?.GetDriverRoleId();
			if (num.HasValue)
			{
				int rolePosition = GetRolePosition(playerId, num.Value);
				SetOverridePositionItem(rolePosition, playerId, roleId, roleSkinId, creatureDataId);
			}
		}
	}

	private void AddPositionItem(int playerId, int roleId, int roleSkinId, long? creatureDataId = null)
	{
		int key = PositionItemMap.Count + 1;
		FormationItemData formationItemData = new FormationItemData();
		formationItemData.PlayerId = playerId;
		formationItemData.RoleId = roleId;
		formationItemData.RoleSkinId = roleSkinId;
		if (creatureDataId.HasValue)
		{
			formationItemData.CreatureDataId = creatureDataId.Value;
		}
		PositionItemMap[key] = formationItemData;
	}

	private void SetOverridePositionItem(int position, int playerId, int roleId, int roleSkinId, long? creatureDataId = null)
	{
		FormationItemData formationItemData = new FormationItemData();
		formationItemData.PlayerId = playerId;
		formationItemData.RoleId = roleId;
		formationItemData.RoleSkinId = roleSkinId;
		if (creatureDataId.HasValue)
		{
			formationItemData.CreatureDataId = creatureDataId.Value;
		}
		OverrideItemMap[position] = formationItemData;
	}

	private void RemoveOverridePositionItemByPosition(int position)
	{
		OverrideItemMap.Remove(position);
	}

	private void RemoveOverridePositionItem(int playerId, int roleId)
	{
		OverrideItemMap.Remove(GetOverrideRolePosition(playerId, roleId));
	}

	public FormationItemData? GetItemData(int position)
	{
		FormationItemData valueOrDefault = OverrideItemMap.GetValueOrDefault(position);
		if (valueOrDefault != null)
		{
			return valueOrDefault;
		}
		return PositionItemMap.GetValueOrDefault(position);
	}

	public FormationItemData? GetItemData(int playerId, int roleId)
	{
		int overrideRolePosition = GetOverrideRolePosition(playerId, roleId);
		if (overrideRolePosition > 0)
		{
			return OverrideItemMap.GetValueOrDefault(overrideRolePosition);
		}
		int rolePosition = GetRolePosition(playerId, roleId);
		return PositionItemMap.GetValueOrDefault(rolePosition);
	}

	public int GetRolePosition(int playerId, int roleId)
	{
		int overrideRolePosition = GetOverrideRolePosition(playerId, roleId);
		if (overrideRolePosition > 0)
		{
			return overrideRolePosition;
		}
		foreach (KeyValuePair<int, FormationItemData> item in PositionItemMap)
		{
			if (item.Value.PlayerId == playerId && item.Value.RoleId == roleId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public int GetOverrideRolePosition(int playerId, int roleId)
	{
		foreach (KeyValuePair<int, FormationItemData> item in OverrideItemMap)
		{
			if (item.Value.PlayerId == playerId && item.Value.RoleId == roleId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public IReadOnlyList<string> GetActionNames()
	{
		return ActionNames;
	}

	public void SetInputType(EFormationInputType type)
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)49, "切换编队ActionInputHandler", new ReadOnlySpan<(string, object)>(("type", (object)type)));
		InputHandler = InputHandlerMap.GetValueOrDefault(type);
	}

	public void RegisterInputHandler(EFormationInputType type, Action<string> handler)
	{
		InputHandlerMap[type] = handler;
	}

	public Action<string>? GetInputHandler()
	{
		return InputHandler;
	}
}
