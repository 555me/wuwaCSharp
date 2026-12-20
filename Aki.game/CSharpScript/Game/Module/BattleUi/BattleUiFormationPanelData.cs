using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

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
	}

	public void Clear()
	{
		PositionItemMap.Clear();
		OverrideItemMap.Clear();
		KeyHintHideOwners.Clear();
		ActionInputEnabled = true;
	}

	public bool RoleIsMecha(long roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig((int)roleId);
		if (!roleConfig.HasValue)
		{
			return false;
		}
		RoleInfo value = roleConfig.Value;
		if (value.RoleType != 7)
		{
			value = roleConfig.Value;
			return ListExtensions.IndexOf<int>((IReadOnlyList<int>)value.GetRoleSubTypeArray(), 7) >= 0;
		}
		return true;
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
		int[] array = (GameModeModel.Instance.IsMulti ? OnlineModel.Instance.GetAllWorldTeamPlayer() : new int[1] { valueOrDefault });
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
				List<WorldTeamRoleInfo> list = OnlineModel.Instance.GetWorldTeamPlayerFightInfo(num)?.RoleInfos;
				if (list == null)
				{
					continue;
				}
				foreach (WorldTeamRoleInfo item in list)
				{
					if (!RoleIsMecha(item.RoleId))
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
			List<SceneTeamRole> list2 = teamPlayerData.GetGroup(eTeamGroupType)?.GetRoleList();
			if (list2 == null)
			{
				continue;
			}
			if (flag2)
			{
				foreach (SceneTeamRole item2 in list2)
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
			foreach (SceneTeamRole item3 in list2)
			{
				int roleId2 = item3.RoleId;
				if (RoleIsMecha(item3.RoleId))
				{
					continue;
				}
				WorldTeamRoleInfo worldTeamRoleInfo = worldTeamPlayerFightInfo?.GetRoleInfoByConfigId(roleId2);
				int roleSkinId;
				if (worldTeamRoleInfo != null)
				{
					roleSkinId = worldTeamRoleInfo.RoleSkinId;
				}
				else
				{
					long creatureDataId = item3.CreatureDataId;
					if (creatureDataId == 0L)
					{
						return;
					}
					EntityHandle? entity = CreatureModel.Instance.GetEntity(creatureDataId);
					int? num2;
					if (entity == null)
					{
						num2 = null;
					}
					else
					{
						WorldEntity? entity2 = entity.Entity;
						num2 = ((entity2 == null) ? ((int?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.GetSkinId());
					}
					int? num3 = num2;
					roleSkinId = num3.GetValueOrDefault();
				}
				AddPositionItem(num, roleId2, roleSkinId, item3.CreatureDataId);
			}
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
