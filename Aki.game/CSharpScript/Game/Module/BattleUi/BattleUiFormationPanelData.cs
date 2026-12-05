using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiFormationPanelData
{
	[StaticVariableRuleIgnore]
	private static readonly string[] ActionNames = new string[4] { "切换角色1", "切换角色2", "切换角色3", "切换角色4" };

	private Action<string>? InputHandler;

	private readonly Dictionary<EFormationInputType, Action<string>> InputHandlerMap = new Dictionary<EFormationInputType, Action<string>>();

	public Dictionary<int, FormationItemData> PositionItemMap = new Dictionary<int, FormationItemData>();

	public ETeamGroupType DataSource = ETeamGroupType.Battle;

	public void Init()
	{
	}

	public void Clear()
	{
		PositionItemMap.Clear();
	}

	public void UpdateFormationPanelData()
	{
		PositionItemMap.Clear();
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
					AddPositionItem(num, item.RoleId, item.RoleSkinId);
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
					AddPositionItem(num, roleId, roleSkinIdByRoleId, item2.CreatureDataId);
				}
				continue;
			}
			WorldTeamPlayerFightInfo worldTeamPlayerFightInfo = OnlineModel.Instance.GetWorldTeamPlayerFightInfo(num);
			foreach (SceneTeamRole item3 in list2)
			{
				int roleId2 = item3.RoleId;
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

	public FormationItemData? GetItemData(int position)
	{
		return PositionItemMap.GetValueOrDefault(position);
	}

	public int GetRolePosition(int playerId, int roleId)
	{
		foreach (KeyValuePair<int, FormationItemData> item in PositionItemMap)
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
