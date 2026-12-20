using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;

public class FormationModel : ModelBase
{
	private const int HEALTH_ATTR_ID = 3;

	private readonly Dictionary<int, FormationData> FormationDataMap = new Dictionary<int, FormationData>();

	private FormationData? CurrentFormationDataInternal;

	private readonly Dictionary<int, List<EditingRoleData_Tmp>> EditingFormationMap = new Dictionary<int, List<EditingRoleData_Tmp>>();

	private FormationViewSwitchCache? ViewSwitchCache;

	private bool IsViewSwitchingInternal;

	private static FormationModel? _Instance;

	public FormationData? CurrentFormationData => CurrentFormationDataInternal;

	public int? CurrentFormationId => CurrentFormationDataInternal?.FormationId;

	public static FormationModel Instance => _Instance;

	public void UpdatePlayerFormations(IList<PlayerFightFormations> playerFormations)
	{
		FormationDataMap.Clear();
		int? id = PlayerInfoModel.Instance.GetId();
		int num = 0;
		Dictionary<int, List<(FormationRoleInfo, int, bool)>> dictionary = new Dictionary<int, List<(FormationRoleInfo, int, bool)>>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (PlayerFightFormations playerFormation in playerFormations)
		{
			int playerId = playerFormation.PlayerId;
			bool flag = playerId == id;
			foreach (FightFormationNotifyInfo formation in playerFormation.Formations)
			{
				int formationId = formation.FormationId;
				if (!flag && formationId > 0)
				{
					continue;
				}
				if (flag && formation.IsCurrent)
				{
					num = formationId;
				}
				dictionary2[formationId] = formation.Name ?? string.Empty;
				if (!dictionary.TryGetValue(formationId, out var value))
				{
					value = (dictionary[formationId] = new List<(FormationRoleInfo, int, bool)>());
				}
				foreach (FormationRoleInfo roleInfo in formation.RoleInfos)
				{
					bool item = flag && roleInfo.RoleId == formation.CurRole;
					value.Add((roleInfo, playerId, item));
				}
			}
		}
		foreach (KeyValuePair<int, List<(FormationRoleInfo, int, bool)>> item5 in dictionary)
		{
			int key = item5.Key;
			List<(FormationRoleInfo, int, bool)> value2 = item5.Value;
			FormationData formationData = new FormationData(key)
			{
				Name = dictionary2.GetValueOrDefault(key, string.Empty)
			};
			FormationDataMap[key] = formationData;
			foreach (var item6 in value2)
			{
				FormationRoleInfo item2 = item6.Item1;
				int item3 = item6.Item2;
				bool item4 = item6.Item3;
				int[] array = new int[item2.DressList.Count];
				item2.DressList.CopyTo(array, 0);
				formationData.AddRoleData(item2.RoleId, item2.RoleSkinId, item2.Level, item3, item4, item2.SkillBranchId, new FormationRoleEquip
				{
					WeaponId = item2.WeaponId,
					WeaponBreachLevel = item2.WeaponBreachLevel,
					WeaponSkinId = item2.WeaponSkinId,
					DressList = array
				});
			}
			if (key == num)
			{
				CurrentFormationDataInternal = formationData;
			}
		}
	}

	public void ApplyCurrentFormationData(int formationId)
	{
		if (FormationDataMap.TryGetValue(formationId, out FormationData value))
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] 应用当前编队", new ReadOnlySpan<(string, object)>(("formationId", (object)formationId)));
			CurrentFormationDataInternal = value;
		}
	}

	public void ReorderFormation(int formationId, int targetId)
	{
		int maxFormationId = FormationConfig.Instance.GetMaxFormationId();
		if (formationId < 1 || formationId > maxFormationId || targetId < 1 || targetId > maxFormationId)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 1; i <= maxFormationId; i++)
		{
			list.Add(i);
		}
		list.RemoveAt(formationId - 1);
		list.Insert(targetId - 1, formationId);
		Dictionary<int, FormationData> dictionary = new Dictionary<int, FormationData>();
		Dictionary<int, List<EditingRoleData_Tmp>> dictionary2 = new Dictionary<int, List<EditingRoleData_Tmp>>();
		for (int j = 1; j <= maxFormationId; j++)
		{
			if (FormationDataMap.Remove(j, out FormationData value))
			{
				dictionary[j] = value;
			}
			if (EditingFormationMap.Remove(j, out List<EditingRoleData_Tmp> value2))
			{
				dictionary2[j] = value2;
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			int num = k + 1;
			int key = list[k];
			if (dictionary.TryGetValue(key, out var value3))
			{
				value3.FormationId = num;
				FormationDataMap[num] = value3;
			}
			if (dictionary2.TryGetValue(key, out var value4))
			{
				EditingFormationMap[num] = value4;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("formationId", formationId);
		buffer[1] = ("targetId", targetId);
		instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] 编队重排落地", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void ChangeEditedMainRole()
	{
		RoleModel instance = RoleModel.Instance;
		foreach (List<EditingRoleData_Tmp> value in EditingFormationMap.Values)
		{
			foreach (EditingRoleData_Tmp item in value)
			{
				if (instance.IsMainRole(item.RoleId))
				{
					int? newMainRoleId = instance.GetNewMainRoleId(item.RoleId);
					if (newMainRoleId.HasValue && item.RoleId != newMainRoleId)
					{
						item.RoleId = newMainRoleId.Value;
					}
				}
			}
		}
	}

	public FormationData? GetFormationData(int formationId)
	{
		if (FormationDataMap.TryGetValue(formationId, out FormationData value))
		{
			return value;
		}
		return null;
	}

	public void SetFormationName(int formationId, string name)
	{
		if (!FormationDataMap.TryGetValue(formationId, out FormationData value))
		{
			value = new FormationData(formationId);
			FormationDataMap[formationId] = value;
		}
		value.Name = name;
	}

	public bool IsRoleInCurrentFormation(int roleId)
	{
		return CurrentFormationDataInternal?.RoleIdList.Contains(roleId) ?? false;
	}

	public int GetCurrentFormationSkillBranchId(int position)
	{
		return (CurrentFormationDataInternal?.GetRoleDataByPosition(position)?.MultiSkillBranchIndex).GetValueOrDefault();
	}

	public void InitEditingFormationMap()
	{
		EditingFormationMap.Clear();
		foreach (FormationData value in FormationDataMap.Values)
		{
			int formationId = value.FormationId;
			foreach (FormationRoleData value2 in value.GetRoleDataMap().Values)
			{
				value2.PlayerName = null;
				value2.ThirdPartyOnlineId = null;
				value2.OnlineIndex = null;
				SetEditingRoleId(formationId, value2.Position, value2.ConfigId);
			}
		}
	}

	public bool SetEditingRoleId(int editFormationId, int editPosition, int roleId = 0, bool fillEmpty = true)
	{
		if (editPosition > 3 || editPosition <= 0)
		{
			return false;
		}
		if (!IsMyPosition(editPosition))
		{
			return false;
		}
		if (!EditingFormationMap.TryGetValue(editFormationId, out List<EditingRoleData_Tmp> value))
		{
			value = new List<EditingRoleData_Tmp>();
			for (int i = 1; i <= 3; i++)
			{
				value.Add(new EditingRoleData_Tmp(i));
			}
			EditingFormationMap[editFormationId] = value;
		}
		foreach (EditingRoleData_Tmp item in value)
		{
			if (item.Position == editPosition)
			{
				item.RoleId = roleId;
				break;
			}
		}
		if (GameModeModel.Instance.IsMulti || !fillEmpty)
		{
			return true;
		}
		List<int> list = new List<int>();
		foreach (EditingRoleData_Tmp item2 in value)
		{
			if (item2.RoleId > 0)
			{
				list.Add(item2.RoleId);
			}
		}
		foreach (EditingRoleData_Tmp item3 in value)
		{
			int num = item3.Position - 1;
			item3.RoleId = ((num < list.Count) ? list[num] : 0);
		}
		return true;
	}

	public int GetEditingRoleId(int editFormationId, int position)
	{
		if (!EditingFormationMap.TryGetValue(editFormationId, out List<EditingRoleData_Tmp> value))
		{
			return 0;
		}
		foreach (EditingRoleData_Tmp item in value)
		{
			if (item.Position == position)
			{
				return item.RoleId;
			}
		}
		return 0;
	}

	public int GetEditingRolePosition(int editFormationId, int roleConfigId)
	{
		if (!EditingFormationMap.TryGetValue(editFormationId, out List<EditingRoleData_Tmp> value))
		{
			return -1;
		}
		foreach (EditingRoleData_Tmp item in value)
		{
			if (item.RoleId == roleConfigId)
			{
				return item.Position;
			}
		}
		return -1;
	}

	public int[] GetEditingRoleIdList(int editFormationId)
	{
		if (!EditingFormationMap.TryGetValue(editFormationId, out List<EditingRoleData_Tmp> value))
		{
			return new int[0];
		}
		List<int> list = new List<int>();
		foreach (EditingRoleData_Tmp item in value)
		{
			if (item.RoleId > 0)
			{
				list.Add(item.RoleId);
			}
		}
		return list.ToArray();
	}

	public HashSet<int> GetEditingRoleIdSet(int editFormationId)
	{
		return new HashSet<int>(GetEditingRoleIdList(editFormationId));
	}

	public Dictionary<int, int[]> GetAllEditingFormation()
	{
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		foreach (KeyValuePair<int, List<EditingRoleData_Tmp>> item in EditingFormationMap)
		{
			List<int> list = new List<int>();
			foreach (EditingRoleData_Tmp item2 in item.Value)
			{
				if (item2.RoleId > 0)
				{
					list.Add(item2.RoleId);
				}
			}
			dictionary[item.Key] = list.ToArray();
		}
		return dictionary;
	}

	public Dictionary<int, int[]> CreateEditingFormationSnapshot()
	{
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>(EditingFormationMap.Count);
		foreach (KeyValuePair<int, List<EditingRoleData_Tmp>> item in EditingFormationMap)
		{
			dictionary[item.Key] = NoLinq.SelectToArray<EditingRoleData_Tmp, int>((IEnumerable<EditingRoleData_Tmp>)item.Value, (Func<EditingRoleData_Tmp, int>)((EditingRoleData_Tmp role) => role.RoleId));
		}
		return dictionary;
	}

	public void RestoreEditingFormationSnapshot(Dictionary<int, int[]> snapshot)
	{
		EditingFormationMap.Clear();
		foreach (KeyValuePair<int, int[]> item in snapshot)
		{
			List<EditingRoleData_Tmp> list = new List<EditingRoleData_Tmp>();
			for (int i = 0; i < 3; i++)
			{
				EditingRoleData_Tmp editingRoleData_Tmp = new EditingRoleData_Tmp(i + 1);
				editingRoleData_Tmp.RoleId = ((i < item.Value.Length) ? item.Value[i] : 0);
				list.Add(editingRoleData_Tmp);
			}
			EditingFormationMap[item.Key] = list;
		}
	}

	public void SetViewSwitchCache(int editFormationId, int goBattleFormationId)
	{
		ViewSwitchCache = new FormationViewSwitchCache
		{
			EditFormationId = editFormationId,
			GoBattleFormationId = goBattleFormationId,
			EditingSnapshot = CreateEditingFormationSnapshot(),
			SwitchStartTimeMs = DateTimeOffset.Now.ToUnixTimeMilliseconds()
		};
	}

	public FormationViewSwitchCache? TakeViewSwitchCache()
	{
		FormationViewSwitchCache? viewSwitchCache = ViewSwitchCache;
		ViewSwitchCache = null;
		return viewSwitchCache;
	}

	public void ClearViewSwitchCache()
	{
		ViewSwitchCache = null;
	}

	public bool IsViewSwitching()
	{
		return IsViewSwitchingInternal;
	}

	public void SetViewSwitching(bool isSwitching)
	{
		IsViewSwitchingInternal = isSwitching;
	}

	public bool IsInEditingFormation(int editFormationId, int configId)
	{
		return GetEditingRolePosition(editFormationId, configId) > 0;
	}

	public bool IsRoleDead(int roleConfigId)
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(roleConfigId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true
		});
		if (teamItem?.EntityHandle?.Entity != null)
		{
			return teamItem.IsDead();
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleConfigId);
		if (roleDataById == null)
		{
			return true;
		}
		return roleDataById.GetAttributeData().GetAttrValueById(3) <= 0;
	}

	public bool IsMyPosition(int position)
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			return true;
		}
		bool isMyTeam = OnlineModel.Instance.GetIsMyTeam();
		FormationRoleData formationRoleData = CurrentFormationDataInternal?.GetRoleDataByPosition(position);
		if (formationRoleData == null || formationRoleData.ConfigId == 0)
		{
			return isMyTeam;
		}
		return PlayerInfoModel.Instance.GetId() == formationRoleData.PlayerId;
	}

	public float GetFormationAverageLevel(bool includeMecha)
	{
		float num = 0f;
		int num2 = 0;
		foreach (EntityHandle item in includeMecha ? SceneTeamModel.Instance.GetTeamEntities() : SceneTeamModel.Instance.GetTeamNormalRoleEntities())
		{
			WorldEntity? entity = item.Entity;
			BaseAttributeComponent baseAttributeComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseAttributeComponent>() : null);
			if (baseAttributeComponent != null)
			{
				num += baseAttributeComponent.GetCurrentValue((EAttributeType)1);
				num2++;
			}
		}
		if (num2 <= 0)
		{
			return 0f;
		}
		return num / (float)num2;
	}

	public int[] GetFormationAllSpecialTrialRole()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (FormationData value in FormationDataMap.Values)
		{
			foreach (int item in value.GetRoleIdListWithTrial(includeTrial: true))
			{
				if (RoleUtils.IsSpecialTrialRole(item))
				{
					hashSet.Add(item);
				}
			}
		}
		int[] array = new int[hashSet.Count];
		hashSet.CopyTo(array);
		return array;
	}

	public bool IsFormationHasSpecialTrialRole()
	{
		foreach (FormationData value in FormationDataMap.Values)
		{
			foreach (int item in value.GetRoleIdListWithTrial(includeTrial: true))
			{
				if (RoleUtils.IsSpecialTrialRole(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsEditingFormationHasSpecialTrialRole()
	{
		foreach (int[] value in GetAllEditingFormation().Values)
		{
			for (int i = 0; i < value.Length; i++)
			{
				if (RoleUtils.IsSpecialTrialRole(value[i]))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsCurrentFormationHasSpecialTrialRole()
	{
		List<int> list = CurrentFormationDataInternal?.RoleIdList;
		if (list == null)
		{
			return false;
		}
		foreach (int item in list)
		{
			if (RoleUtils.IsSpecialTrialRole(item))
			{
				return true;
			}
		}
		return false;
	}

	public static FormationModel GetOrCreateInstance()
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
		_Instance = new FormationModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FormationModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
