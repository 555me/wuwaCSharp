using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;
using UnrealEngine;

[Model(0)]
public class RoleModel : ModelBase
{
	private readonly Dictionary<int, RoleInstance> RoleInstanceMap = new Dictionary<int, RoleInstance>();

	private readonly Dictionary<int, RoleRobotData> RoleRobotDataMap = new Dictionary<int, RoleRobotData>();

	private readonly Dictionary<int, RoleRobotData> RoleCommonRobotDataMap = new Dictionary<int, RoleRobotData>();

	private readonly Dictionary<int, RoleSpecialRobotData> RoleSpecialRobotDataMap = new Dictionary<int, RoleSpecialRobotData>();

	private readonly HashSet<int> MainRoleIdSet = new HashSet<int>();

	private readonly HashSet<int> LightMainRoleIdSet = new HashSet<int>();

	private readonly Dictionary<int, int> MainRoleIdMap = new Dictionary<int, int>();

	private bool IsShowMultiSkillDescInternal;

	private Dictionary<int, int[]>? ResonantItemRoleMapInternal;

	private bool IsInRoleTrialInternal;

	public HashSet<int> RoleTrialIdList = new HashSet<int>();

	public Dictionary<int, bool> RoleTrialShowMap = new Dictionary<int, bool>();

	private bool CanUseSpecialTrialRoleInternal = true;

	private readonly Dictionary<int, int> RoleSkillBranchMap = new Dictionary<int, int>();

	private readonly Dictionary<ESkillBranchCacheType, Dictionary<int, int>> RoleSkillBranchGamePlayCacheMap = new Dictionary<ESkillBranchCacheType, Dictionary<int, int>>();

	private ESkillBranchCacheType RoleSkillBranchCacheTypeInternal;

	private readonly HashSet<int> RoleSkillBranchChangeRequsetRecord = new HashSet<int>();

	private bool IsRecordRoleSkillBranchChangeRequset;

	private RoleSkillResponseData? RoleSkillResponseDataInternal;

	private int[] CanChangeRoleIdList = new int[0];

	private bool InUltraSkillInternal;

	private static RoleModel? _Instance;

	public bool IsInGamePlayRoleEdit => RoleSkillBranchCacheTypeInternal != ESkillBranchCacheType.Normal;

	public ESkillBranchCacheType RoleSkillBranchCacheType => RoleSkillBranchCacheTypeInternal;

	public bool IsInRoleTrial
	{
		get
		{
			return IsInRoleTrialInternal;
		}
		set
		{
			bool flag = IsInRoleTrialInternal != value;
			IsInRoleTrialInternal = value;
			OnlineModel.Instance.DisableOnline(EDisableOnlineType.TrialRole, value);
			if (flag)
			{
				EventSystem.Instance.Emit(EEventName.OnRoleTrialStateChanged, value);
			}
		}
	}

	public bool IsShowMultiSkillDesc
	{
		get
		{
			return IsShowMultiSkillDescInternal;
		}
		set
		{
			IsShowMultiSkillDescInternal = value;
		}
	}

	public bool IsShowSkillResume
	{
		get
		{
			return LocalStorage.GetPlayer(ELocalStoragePlayerKey.ShowSkillResume, defaultValue: false);
		}
		set
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.ShowSkillResume, value);
		}
	}

	public bool IsShowSkillShowTag
	{
		get
		{
			return LocalStorage.GetPlayer(ELocalStoragePlayerKey.ShowSkillShowTag, defaultValue: true);
		}
		set
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.ShowSkillShowTag, value);
		}
	}

	public RoleSkillResponseData RoleSkillResponseData
	{
		get
		{
			if (RoleSkillResponseDataInternal == null)
			{
				RoleSkillResponseDataInternal = new RoleSkillResponseData();
			}
			return RoleSkillResponseDataInternal;
		}
	}

	public static RoleModel Instance => _Instance;

	public void SetCanUseSpecialTrialRole(bool value)
	{
		CanUseSpecialTrialRoleInternal = value;
	}

	public bool CanUseSpecialTrialRole(int? instanceId = null)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		int? num = instanceId;
		int? num2;
		if (!num.HasValue)
		{
			Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				num2 = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num2 = valueOrDefault.Id;
			}
		}
		else
		{
			num2 = num;
		}
		int? num3 = num2;
		if (num3.HasValue && !IsDungeonCanUseSpecialTrialRole(num3.Value))
		{
			return false;
		}
		return CanUseSpecialTrialRoleInternal;
	}

	public bool IsDungeonCanUseSpecialTrialRole(int instanceId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("NewTrialRoleEnableInsSubType");
		if (intArrayConfig == null)
		{
			return false;
		}
		InstanceDungeon value = config.Value;
		return ListExtensions.IndexOf<int>(intArrayConfig, value.InstSubType) >= 0;
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		return true;
	}

	public List<RoleDataBase> GetAllConfigRoleDataList()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDataBase> list = new List<RoleDataBase>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (RoleInfo item in RoleConfig.Instance.GetRoleList() ?? new List<RoleInfo>())
		{
			RoleInfo current = item;
			if (current.RoleType != 1 || hashSet.Contains(current.Id))
			{
				continue;
			}
			hashSet.Add(current.Id);
			int id = current.Id;
			bool flag = RoleInstanceMap.TryGetValue(id, out RoleInstance value);
			bool flag2 = RoleDevUtils.GetRoleTypeTagByRoleId(id) == ERoleTypeTag.Forecast;
			if ((flag || !IsMainRole(id)) && !flag2 && HandBookModel.Instance.GetRoleCanShowInHandBook(id))
			{
				if (value == null)
				{
					value = new RoleInstance(id);
				}
				list.Add(value);
			}
		}
		SortRoleDataList(list);
		return list;
	}

	public List<int> GetAllConfigRoleIdList()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (RoleInfo item in RoleConfig.Instance.GetRoleList() ?? new List<RoleInfo>())
		{
			RoleInfo current = item;
			if (current.RoleType == 1 && !hashSet.Contains(current.Id))
			{
				hashSet.Add(current.Id);
				int id = current.Id;
				bool flag = RoleInstanceMap.TryGetValue(id, out RoleInstance _);
				bool flag2 = RoleDevUtils.GetRoleTypeTagByRoleId(id) == ERoleTypeTag.Forecast;
				if ((flag || !IsMainRole(id)) && !flag2 && HandBookModel.Instance.GetRoleCanShowInHandBook(id))
				{
					list.Add(id);
				}
			}
		}
		SortRoleIdList(list);
		return list;
	}

	public void SortRoleDataList(List<RoleDataBase> resultList)
	{
		resultList.Sort(SortByFormationLevelQuality);
	}

	private void SortRoleIdList(List<int> roleIdList)
	{
		roleIdList.Sort((int a, int b) =>
		{
			RoleDataBase roleDataByIdOrCreateDefault = GetRoleDataByIdOrCreateDefault(a);
			RoleDataBase roleDataByIdOrCreateDefault2 = GetRoleDataByIdOrCreateDefault(b);
			return (roleDataByIdOrCreateDefault != null && roleDataByIdOrCreateDefault2 != null) ? SortByFormationLevelQuality(roleDataByIdOrCreateDefault, roleDataByIdOrCreateDefault2) : 0;
		});
	}

	private int SortByFormationLevelQuality(RoleDataBase a, RoleDataBase b)
	{
		int num = SortFormation(a, b);
		if (num != 0)
		{
			return num;
		}
		int num2 = SortLevel(a, b);
		if (num2 != 0)
		{
			return num2;
		}
		return SortQuality(a, b);
	}

	private int SortFormation(RoleDataBase a, RoleDataBase b)
	{
		int num = -1;
		int num2 = -1;
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
		for (int i = 0; i < teamItems.Count; i++)
		{
			SceneTeamItem sceneTeamItem = teamItems[i];
			if (a.GetDataId() == sceneTeamItem.GetConfigId)
			{
				num = i;
			}
			if (b.GetDataId() == sceneTeamItem.GetConfigId)
			{
				num2 = i;
			}
		}
		SceneTeamItem sceneTeamItem2 = ((num >= 0 && num < teamItems.Count) ? teamItems[num] : null);
		SceneTeamItem obj = ((num2 >= 0 && num2 < teamItems.Count) ? teamItems[num2] : null);
		bool flag = sceneTeamItem2 != null;
		bool flag2 = obj != null;
		if (flag | flag2)
		{
			if (flag != flag2)
			{
				int num3 = (flag ? 1 : 0);
				return (flag2 ? 1 : 0) - num3;
			}
			return num - num2;
		}
		return 0;
	}

	private int SortLevel(RoleDataBase a, RoleDataBase b)
	{
		RoleLevelData levelData = a.GetLevelData();
		RoleLevelData levelData2 = b.GetLevelData();
		if (levelData.GetLevel() != levelData2.GetLevel())
		{
			return levelData2.GetLevel() - levelData.GetLevel();
		}
		if (levelData.GetBreachLevel() != levelData2.GetBreachLevel())
		{
			return levelData2.GetBreachLevel() - levelData.GetBreachLevel();
		}
		return 0;
	}

	private int SortQuality(RoleDataBase a, RoleDataBase b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = a.GetRoleConfig();
		int qualityId = roleConfig.QualityId;
		roleConfig = b.GetRoleConfig();
		int qualityId2 = roleConfig.QualityId;
		if (qualityId != qualityId2)
		{
			return qualityId2 - qualityId;
		}
		return 0;
	}

	public RoleDataBase? GetRoleDataByIdOrCreateDefault(int roleId)
	{
		if (!RoleConfig.Instance.GetRoleConfig(roleId).HasValue)
		{
			return null;
		}
		if (!RoleInstanceMap.TryGetValue(roleId, out RoleInstance value))
		{
			return new RoleInstance(roleId);
		}
		return value;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RoleDataItem);
		IsInRoleTrial = false;
		RoleTrialShowMap.Clear();
		RoleInstanceMap.Clear();
		MainRoleIdMap.Clear();
		RoleRobotDataMap.Clear();
		RoleCommonRobotDataMap.Clear();
		RoleSpecialRobotDataMap.Clear();
		return true;
	}

	public void UpdateRoleInfoByServerData(roleInfo[] roleDataList)
	{
		foreach (roleInfo val in roleDataList)
		{
			UpdateRoleInfo(val);
			EventSystem.Instance.Emit(EEventName.RoleInfoUpdate, val.RoleId);
		}
	}

	public void RoleChange(int sourceRoleId, roleInfo roleInfo)
	{
		RoleInstanceMap.Remove(sourceRoleId);
		UpdateRoleInfo(roleInfo);
		EventSystem.Instance.Emit(EEventName.RoleSystemDeleteRole, sourceRoleId);
		EventSystem.Instance.Emit(EEventName.RoleSystemChangeRole, roleInfo.RoleId);
	}

	public void UpdateRoleInfo(roleInfo roleInfo)
	{
		RoleInstance roleInstance = null;
		if (RoleInstanceMap.ContainsKey(roleInfo.RoleId))
		{
			roleInstance = RoleInstanceMap[roleInfo.RoleId];
		}
		if (roleInstance == null)
		{
			roleInstance = new RoleInstance(roleInfo.RoleId);
			RoleInstanceMap[roleInfo.RoleId] = roleInstance;
		}
		if (IsMainRole(roleInfo.RoleId))
		{
			UpdateMainRoleMap(roleInfo.RoleId);
			EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.GENDERSETTING);
		}
		roleInstance.RefreshRoleInfo(roleInfo);
	}

	public void UpdateMainRoleMap(int newMainRoleId)
	{
		foreach (int item in GetMainRoleSet())
		{
			MainRoleIdMap[item] = newMainRoleId;
		}
	}

	public void RoleLevelUp(int roleId, int exp, int level)
	{
		RoleInstance? roleInstanceById = GetRoleInstanceById(roleId);
		RoleLevelData levelData = roleInstanceById.GetLevelData();
		int level2 = levelData.GetLevel();
		if (roleInstanceById != null)
		{
			levelData.SetLevel(level);
			levelData.SetExp(exp);
		}
		EventSystem.Instance.Emit(EEventName.RoleInfoUpdate, roleId);
		if (level2 < level)
		{
			EventSystem.Instance.Emit(EEventName.RoleLevelUp, roleId, exp, level);
		}
	}

	public void RoleLevelUpReceiveItem(Dictionary<int, int> itemMap)
	{
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in itemMap)
		{
			int key = item2.Key;
			TItem item = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = item2.Value
			};
			list.Add(item);
		}
		EventSystem.Instance.Emit(EEventName.RoleLevelUpReceiveItem, (IReadOnlyList<TItem>)list);
	}

	public void RoleBreakUp(int roleId, int breakLevel)
	{
		GetRoleInstanceById(roleId)?.GetLevelData().SetBreachLevel(breakLevel);
		EventSystem.Instance.Emit(EEventName.RoleInfoUpdate, roleId);
		EventSystem.Instance.Emit(EEventName.RoleBreakUp, roleId, breakLevel);
	}

	public void RoleSkillLevelUp(int roleId, ArrayIntInt skillInfo)
	{
		GetRoleInstanceById(roleId)?.RefreshSkillInfo(skillInfo.Key, skillInfo.Value);
		EventSystem.Instance.Emit<int, ArrayIntInt>(EEventName.RoleSkillLevelUp, roleId, skillInfo);
	}

	public void RoleNameUpdate(int roleId, string name)
	{
		RoleInstance roleInstanceById = GetRoleInstanceById(roleId);
		if (roleInstanceById != null)
		{
			roleInstanceById.SetRoleName(name);
			EventSystem.Instance.Emit(EEventName.RoleRefreshName);
		}
	}

	public void RoleAttrUpdate(int roleId, ArrayIntInt[] baseAttr, ArrayIntInt[] addAttr)
	{
		GetRoleInstanceById(roleId)?.RefreshRoleAttr(baseAttr, addAttr);
	}

	public void RoleResonanceLockFinish(PbRoleResonLockFinishNotify notify)
	{
		RoleInstanceMap[notify.RoleId].GetResonanceData().SetResonanceLock(notify.ResonId);
	}

	public RoleViewAgent GetRoleViewAgent(ERoleAgentType agentType)
	{
		return agentType switch
		{
			ERoleAgentType.Preview => new RolePreviewAgent(), 
			ERoleAgentType.RoleNewJoin => new RoleNewJoinAgent(), 
			_ => new RoleViewAgent(), 
		};
	}

	public bool IsSkillShowTagUnlocked()
	{
		return FunctionModel.Instance.IsOpen(EFunctionType.RoleDev);
	}

	public ERoleSkillDescType GetRoleSkillDescType()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			return ERoleSkillDescType.MultiDesc;
		}
		return ERoleSkillDescType.ResumeDesc;
	}

	public RoleInstance[] GetRoleList()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(RoleInstanceMap.Keys);
		SortRoleList(list);
		List<RoleInstance> list2 = new List<RoleInstance>();
		foreach (int item in list)
		{
			RoleInstance roleInstance = RoleInstanceMap[item];
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			if (roleConfig.RoleType == 1)
			{
				list2.Add(roleInstance);
			}
		}
		return list2.ToArray();
	}

	public RoleInstance[] GetRoleListWithoutMainRole()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(RoleInstanceMap.Keys);
		SortRoleList(list);
		List<RoleInstance> list2 = new List<RoleInstance>();
		foreach (int item in list)
		{
			RoleInstance roleInstance = RoleInstanceMap[item];
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			if (roleConfig.RoleType == 1 && !IsMainRole(item))
			{
				list2.Add(roleInstance);
			}
		}
		return list2.ToArray();
	}

	public List<RoleDataBase> GetRoleDataList(bool includeRobots = false)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (int item in new List<int>(RoleInstanceMap.Keys))
		{
			RoleInstance roleInstance = RoleInstanceMap[item];
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			if (roleConfig.RoleType == 1)
			{
				list.Add(roleInstance);
			}
		}
		if (includeRobots)
		{
			foreach (int item2 in new List<int>(RoleSpecialRobotDataMap.Keys))
			{
				if (RoleSpecialRobotDataMap.TryGetValue(item2, out RoleSpecialRobotData value) && value != null && value.IsVisibleInFormation())
				{
					list.Add(value);
				}
			}
		}
		list.Sort((RoleDataBase a, RoleDataBase b) => CompareByCondition(a.GetDataId(), b.GetDataId()));
		return list;
	}

	public Dictionary<int, RoleDataBase> GetRoleDataMap(bool includeRobots = false)
	{
		Dictionary<int, RoleInstance> roleMap = GetRoleMap();
		if (!includeRobots)
		{
			Dictionary<int, RoleDataBase> dictionary = new Dictionary<int, RoleDataBase>();
			{
				foreach (KeyValuePair<int, RoleInstance> item in roleMap)
				{
					dictionary[item.Key] = item.Value;
				}
				return dictionary;
			}
		}
		Dictionary<int, RoleDataBase> dictionary2 = new Dictionary<int, RoleDataBase>();
		foreach (KeyValuePair<int, RoleInstance> item2 in roleMap)
		{
			dictionary2[item2.Key] = item2.Value;
		}
		foreach (KeyValuePair<int, RoleSpecialRobotData> item3 in RoleSpecialRobotDataMap)
		{
			RoleSpecialRobotData value = item3.Value;
			if (value != null && value.IsVisibleInFormation())
			{
				dictionary2[item3.Key] = item3.Value;
			}
		}
		return dictionary2;
	}

	public Dictionary<int, RoleInstance> GetRoleMap()
	{
		return RoleInstanceMap;
	}

	public Dictionary<int, RoleRobotData> GetRoleRobotMap()
	{
		return RoleRobotDataMap;
	}

	public Dictionary<int, RoleRobotData> GetCommonRoleRobotMap()
	{
		return RoleCommonRobotDataMap;
	}

	public Dictionary<int, RoleSpecialRobotData> GetRoleFormationRobotMap()
	{
		return RoleSpecialRobotDataMap;
	}

	public int? GetBattleTeamFirstRoleId()
	{
		return SceneTeamModel.Instance.GetCurrentTeamItem?.GetConfigId;
	}

	private int CompareByCondition(int a, int b)
	{
		int num = -1;
		int num2 = -1;
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true);
		for (int i = 0; i < teamItems.Count; i++)
		{
			SceneTeamItem sceneTeamItem = teamItems[i];
			if (a == sceneTeamItem.GetConfigId)
			{
				num = i;
			}
			if (b == sceneTeamItem.GetConfigId)
			{
				num2 = i;
			}
		}
		SceneTeamItem sceneTeamItem2 = ((num >= 0 && num < teamItems.Count) ? teamItems[num] : null);
		SceneTeamItem obj = ((num2 >= 0 && num2 < teamItems.Count) ? teamItems[num2] : null);
		bool flag = sceneTeamItem2 != null;
		bool flag2 = obj != null;
		if (flag != flag2)
		{
			int num3 = (flag ? 1 : 0);
			return (flag2 ? 1 : 0) - num3;
		}
		if (flag)
		{
			return num - num2;
		}
		RoleDataBase roleDataById = GetRoleDataById(a);
		RoleDataBase roleDataById2 = GetRoleDataById(b);
		return DefaultSortFunc(roleDataById, roleDataById2);
	}

	private void SortRoleList(List<int> roleIdList, Comparison<int>? customCompare = null)
	{
		if (customCompare != null)
		{
			roleIdList.Sort(customCompare);
			return;
		}
		roleIdList.Sort((int a, int b) =>
		{
			int num = -1;
			int num2 = -1;
			List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true);
			for (int i = 0; i < teamItems.Count; i++)
			{
				SceneTeamItem sceneTeamItem = teamItems[i];
				if (a == sceneTeamItem.GetConfigId)
				{
					num = i;
				}
				if (b == sceneTeamItem.GetConfigId)
				{
					num2 = i;
				}
			}
			SceneTeamItem sceneTeamItem2 = ((num >= 0) ? teamItems[num] : null);
			SceneTeamItem obj = ((num2 >= 0) ? teamItems[num2] : null);
			bool flag = sceneTeamItem2 != null;
			bool flag2 = obj != null;
			if (flag != flag2)
			{
				int num3 = (flag ? 1 : 0);
				return (flag2 ? 1 : 0) - num3;
			}
			if (flag)
			{
				return num - num2;
			}
			RoleDataBase roleDataById = GetRoleDataById(a);
			RoleDataBase roleDataById2 = GetRoleDataById(b);
			return DefaultSortFunc(roleDataById, roleDataById2);
		});
	}

	public int CompareForMainView(int a, int b)
	{
		List<SceneTeamItem> myItems = SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true);
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		int num = GetTier(a, out var teamIndex);
		int num2 = GetTier(b, out var teamIndex2);
		if (num != num2)
		{
			return num - num2;
		}
		if (num == 0)
		{
			return teamIndex - teamIndex2;
		}
		RoleDataBase roleDataById = GetRoleDataById(a);
		RoleDataBase roleDataById2 = GetRoleDataById(b);
		return DefaultSortFunc(roleDataById, roleDataById2);
		int GetTier(int roleId, out int reference)
		{
			reference = -1;
			for (int i = 0; i < myItems.Count; i++)
			{
				if (myItems[i].GetConfigId == roleId)
				{
					reference = i;
					return 0;
				}
			}
			if (devTargetRoleId > 0 && roleId == devTargetRoleId)
			{
				return 1;
			}
			RoleDataBase roleDataById3 = GetRoleDataById(roleId);
			if (roleDataById3 != null && roleDataById3.GetIsNew())
			{
				return 2;
			}
			return 3;
		}
	}

	public int DefaultSortFunc(RoleDataBase a, RoleDataBase b)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = a.GetLevelData();
		RoleLevelData levelData2 = b.GetLevelData();
		if (levelData.GetLevel() != levelData2.GetLevel())
		{
			return levelData2.GetLevel() - levelData.GetLevel();
		}
		RoleInfo roleConfig = a.GetRoleConfig();
		int qualityId = roleConfig.QualityId;
		roleConfig = b.GetRoleConfig();
		if (qualityId != roleConfig.QualityId)
		{
			roleConfig = b.GetRoleConfig();
			int qualityId2 = roleConfig.QualityId;
			roleConfig = a.GetRoleConfig();
			return qualityId2 - roleConfig.QualityId;
		}
		roleConfig = a.GetRoleConfig();
		int priority = roleConfig.Priority;
		roleConfig = b.GetRoleConfig();
		if (priority != roleConfig.Priority)
		{
			roleConfig = b.GetRoleConfig();
			int priority2 = roleConfig.Priority;
			roleConfig = a.GetRoleConfig();
			return priority2 - roleConfig.Priority;
		}
		return 0;
	}

	public RoleDataBase? GetRoleDataById(int id, bool isSelf = true)
	{
		RoleDataBase roleDataBase = null;
		if (!isSelf)
		{
			return new RoleOnlineInstanceData(id);
		}
		if (id > 100000)
		{
			roleDataBase = GetRoleRobotData(id);
		}
		else
		{
			if (RoleInstanceMap.ContainsKey(id))
			{
				roleDataBase = RoleInstanceMap[id];
			}
			if (roleDataBase == null && IsMainRole(id))
			{
				int? newMainRoleId = GetNewMainRoleId(id);
				if (newMainRoleId.HasValue && RoleInstanceMap.ContainsKey(newMainRoleId.Value))
				{
					roleDataBase = RoleInstanceMap[newMainRoleId.Value];
				}
			}
		}
		return roleDataBase;
	}

	public int? GetNewMainRoleId(int oldMainRoleId)
	{
		if (MainRoleIdMap.ContainsKey(oldMainRoleId))
		{
			return MainRoleIdMap[oldMainRoleId];
		}
		return null;
	}

	public RoleDataBase? GetRoleDataByTrialRoleId(int trialRoleId)
	{
		RoleDataBase roleDataBase = null;
		if (!RoleUtils.IsTrialRole(trialRoleId))
		{
			return roleDataBase;
		}
		int trailRoleRealRoleId = RoleUtils.GetTrailRoleRealRoleId(trialRoleId);
		if (RoleInstanceMap.TryGetValue(trailRoleRealRoleId, out RoleInstance value))
		{
			roleDataBase = value;
		}
		if (roleDataBase == null && IsMainRole(trailRoleRealRoleId))
		{
			roleDataBase = GetCurSelectMainRoleInstance();
		}
		if (roleDataBase == null)
		{
			roleDataBase = GetRoleRobotData(trialRoleId);
		}
		return roleDataBase;
	}

	public RoleRobotData GetRoleRobotData(int id)
	{
		RoleRobotData roleRobotData = null;
		if (RoleRobotDataMap.ContainsKey(id))
		{
			roleRobotData = RoleRobotDataMap[id];
		}
		if (roleRobotData == null)
		{
			if (RoleUtils.IsSpecialTrialRole(id))
			{
				roleRobotData = new RoleSpecialRobotData(id);
				RoleSpecialRobotDataMap[id] = roleRobotData as RoleSpecialRobotData;
			}
			else
			{
				roleRobotData = new RoleRobotData(id);
				RoleCommonRobotDataMap[id] = roleRobotData;
			}
			RoleRobotDataMap[id] = roleRobotData;
		}
		return roleRobotData;
	}

	public bool HasAnyTrialRole()
	{
		foreach (int roleSystemRole in GetRoleSystemRoleList())
		{
			if (roleSystemRole > 100000)
			{
				return true;
			}
		}
		return false;
	}

	public RoleInstance? GetRoleInstanceById(int id)
	{
		if (RoleInstanceMap.ContainsKey(id))
		{
			return RoleInstanceMap[id];
		}
		return null;
	}

	public string GetRoleName(int roleId, int? playerId = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = Instance.GetRoleDataById(roleId);
		if (roleDataById != null)
		{
			return roleDataById.GetName(playerId);
		}
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
	}

	private int SimulateAutoAddExpItem(int needExp, ISelectedData[] sourceList, Func<ISelectedData, int> getExp)
	{
		int num = 0;
		WeaponModel.Instance.AutoAddExpItemEx(needExp, sourceList, getExp);
		foreach (ISelectedData selectedData in sourceList)
		{
			num += selectedData.SelectedCount * getExp(selectedData);
		}
		return num;
	}

	public ISelectedData[] GetExpItemInInventory()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		List<ISelectedData> list = new List<ISelectedData>();
		ItemInfo[] roleCostExpList = Instance.GetRoleCostExpList();
		for (int i = 0; i < roleCostExpList.Length; i++)
		{
			ItemInfo val = roleCostExpList[i];
			SelectedData item = new SelectedData
			{
				IncId = 0,
				ItemId = val.Id,
				Count = InventoryModel.Instance.GetCommonItemCount(val.Id),
				SelectedCount = 0
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	public int GetSelectLevelUpItemNeedMoney(int roleId)
	{
		RoleLevelData roleLevelData = GetRoleInstanceById(roleId)?.GetLevelData();
		if (roleLevelData == null)
		{
			return 0;
		}
		int levelUpNeedExp = roleLevelData.GetLevelUpNeedExp();
		ISelectedData[] expItemInInventory = GetExpItemInInventory();
		int exp = SimulateAutoAddExpItem(levelUpNeedExp, expItemInInventory, (ISelectedData data) => GetRoleExpItemExp(data.ItemId).GetValueOrDefault());
		return GetMoneyToLevelUp(exp);
	}

	public int GetMoneyToLevelUp(int exp)
	{
		int value = ConfigCommonParamById.GetIntConfig("ExpConversionCount").Value;
		return (int)Math.Ceiling((double)(exp * value) / 1000.0);
	}

	public bool GetHasEnoughMoneyLevelUp(int roleId)
	{
		int selectLevelUpItemNeedMoney = GetSelectLevelUpItemNeedMoney(roleId);
		int playerMoney = PlayerInfoModel.Instance.GetPlayerMoney(2);
		if (selectLevelUpItemNeedMoney > playerMoney)
		{
			return false;
		}
		return true;
	}

	public bool GetSelectHasEnoughItemToLevelUp(int roleId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData roleLevelData = GetRoleInstanceById(roleId)?.GetLevelData();
		if (roleLevelData == null)
		{
			return false;
		}
		int levelUpNeedExp = roleLevelData.GetLevelUpNeedExp();
		int num = 0;
		ItemInfo[] roleCostExpList = GetRoleCostExpList();
		for (int i = 0; i < roleCostExpList.Length; i++)
		{
			ItemInfo val = roleCostExpList[i];
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(val.Id);
			num += GetRoleExpItemExp(val.Id).GetValueOrDefault() * commonItemCount;
		}
		return num >= levelUpNeedExp;
	}

	public ERoleBreachState GetRoleBreachState(int roleId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = GetRoleInstanceById(roleId).GetLevelData();
		Nullable breachConfig = levelData.GetBreachConfig(levelData.GetBreachLevel() + 1);
		if (!breachConfig.HasValue)
		{
			return ERoleBreachState.MaxLevel;
		}
		LevelGeneralController instance = LevelGeneralController.Instance;
		RoleBreach value = breachConfig.Value;
		if (!instance.CheckCondition(value.ConditionId.ToString(), null, true))
		{
			return ERoleBreachState.NoEnoughCondition;
		}
		value = breachConfig.Value;
		foreach (KeyValuePair<int, int> item in value.BreachConsume())
		{
			if (item.Key == 2)
			{
				if (PlayerInfoModel.Instance.GetPlayerMoney(2) < item.Value)
				{
					return ERoleBreachState.NoEnoughMoney;
				}
			}
			else if (InventoryModel.Instance.GetItemCountByConfigId(item.Key) < item.Value)
			{
				return ERoleBreachState.NoEnoughMaterial;
			}
		}
		return ERoleBreachState.CanBreach;
	}

	public bool GetRoleNeedBreakUp(int roleId)
	{
		return GetRoleInstanceById(roleId)?.GetLevelData().GetRoleNeedBreakUp() ?? false;
	}

	public ItemInfo[] GetRoleCostExpList()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<ItemInfo> list = new List<ItemInfo>();
		IReadOnlyList<RoleExpItem> roleExpItemList = RoleConfig.Instance.GetRoleExpItemList();
		if (roleExpItemList != null)
		{
			foreach (RoleExpItem item in roleExpItemList)
			{
				RoleExpItem current = item;
				Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(current.Id);
				if (config.HasValue)
				{
					list.Add(config.Value);
				}
			}
		}
		return list.ToArray();
	}

	public int? GetRoleExpItemExp(int itemId)
	{
		return RoleConfig.Instance.GetRoleExpItemExp(itemId);
	}

	public RoleInstance[] GetAllRoleList()
	{
		List<RoleInstance> list = new List<RoleInstance>();
		foreach (KeyValuePair<int, RoleInstance> item in RoleInstanceMap)
		{
			list.Add(item.Value);
		}
		return list.ToArray();
	}

	public List<int> GetRoleIdList(Comparison<int>? customCompare = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(RoleInstanceMap.Keys);
		SortRoleList(list, customCompare);
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			RoleInfo roleConfig = RoleInstanceMap[item].GetRoleConfig();
			if (roleConfig.RoleType == 1)
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	public RoleInstance[] GetOfficialRoleList()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<RoleInstance> list = new List<RoleInstance>();
		foreach (KeyValuePair<int, RoleInstance> item in RoleInstanceMap)
		{
			RoleInstance value = item.Value;
			RoleInfo roleConfig = value.GetRoleConfig();
			if (roleConfig.RoleType == 1 && !value.IsTrialRole())
			{
				list.Add(value);
			}
		}
		return list.ToArray();
	}

	public UiDynamicTab[] GetRoleTabList()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RoleRootView);
		int count = viewTabList.Count;
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		for (int i = 0; i < count; i++)
		{
			UiDynamicTab item = viewTabList[i];
			if (FunctionModel.Instance.IsOpen(item.FunctionId))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public UiDynamicTab[] GetNormalRoleTabList()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab[] roleTabList = GetRoleTabList();
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		UiDynamicTab[] array = roleTabList;
		for (int i = 0; i < array.Length; i++)
		{
			UiDynamicTab item = array[i];
			if (item.ChildViewName == EUiTabViewName.RoleAttributeTabView || item.ChildViewName == EUiTabViewName.RoleWeaponTabView || item.ChildViewName == EUiTabViewName.RolePhantomTabView || item.ChildViewName == EUiTabViewName.RoleSkillTabView || item.ChildViewName == EUiTabViewName.RoleResonanceTabNewView || item.ChildViewName == EUiTabViewName.RoleFavorTabView)
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public bool IsTrialRoleShowFullTab(int trialRoleId)
	{
		if (RoleTrialShowMap.TryGetValue(trialRoleId, out var value))
		{
			return value;
		}
		return true;
	}

	public UiDynamicTab[] GetTrialRoleTabList(int trialRoleId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab[] roleTabList = GetRoleTabList();
		bool flag = IsTrialRoleShowFullTab(trialRoleId);
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		UiDynamicTab[] array = roleTabList;
		for (int i = 0; i < array.Length; i++)
		{
			UiDynamicTab item = array[i];
			if (item.ChildViewName == EUiTabViewName.RoleAttributeTabView || item.ChildViewName == EUiTabViewName.RolePhantomTabView || (flag && (item.ChildViewName == EUiTabViewName.RoleWeaponTabView || item.ChildViewName == EUiTabViewName.RoleSkillTabView || item.ChildViewName == EUiTabViewName.RoleResonanceTabNewView)))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public UiDynamicTab[] GetSpecialTrialRoleTabList(int trialRoleId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab[] roleTabList = GetRoleTabList();
		if (roleTabList == null)
		{
			return new UiDynamicTab[0];
		}
		bool flag = IsTrialRoleShowFullTab(trialRoleId);
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		UiDynamicTab[] array = roleTabList;
		for (int i = 0; i < array.Length; i++)
		{
			UiDynamicTab item = array[i];
			if (item.ChildViewName == EUiTabViewName.RoleAttributeTabView || item.ChildViewName == EUiTabViewName.RolePhantomTabView || (flag && (item.ChildViewName == EUiTabViewName.RoleWeaponTabView || item.ChildViewName == EUiTabViewName.RoleSkillTabView || item.ChildViewName == EUiTabViewName.RoleResonanceTabNewView)))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public UiDynamicTab[] GetPreviewRoleTabList()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab[] roleTabList = GetRoleTabList();
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		UiDynamicTab[] array = roleTabList;
		for (int i = 0; i < array.Length; i++)
		{
			UiDynamicTab item = array[i];
			if (item.ChildViewName == EUiTabViewName.RolePreviewAttributeTabView || item.ChildViewName == EUiTabViewName.RoleSkillTabView || item.ChildViewName == EUiTabViewName.RoleResonanceTabNewView)
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public UiDynamicTab[] GetRoleTabListByUiParam(ERoleSystemMode roleMode, int trialRoleId = 0)
	{
		switch (roleMode)
		{
		case ERoleSystemMode.Normal:
		case ERoleSystemMode.RoleNewJoin:
			return GetNormalRoleTabList();
		case ERoleSystemMode.Trial:
			return GetTrialRoleTabList(trialRoleId);
		case ERoleSystemMode.SpecialTrial:
			return GetSpecialTrialRoleTabList(trialRoleId);
		case ERoleSystemMode.Preview:
			return GetPreviewRoleTabList();
		default:
			return GetNormalRoleTabList();
		}
	}

	public bool RedDotRoleSelectionListCondition()
	{
		HashSet<int> newFlagSet = NewFlagModel.Instance.GetNewFlagSet(ELocalStoragePlayerKey.RoleDataItem);
		if (newFlagSet == null)
		{
			return false;
		}
		RoleInstance[] allRoleList = GetAllRoleList();
		foreach (RoleInstance roleInstance in allRoleList)
		{
			if (newFlagSet.Contains(roleInstance.GetDataId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotRoleSystemRoleListCondition(int roleId)
	{
		bool flag = false;
		List<int> list = FormationModel.Instance.CurrentFormationData?.RoleIdList;
		if (list != null)
		{
			foreach (int item in list)
			{
				if (item == roleId)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return RedDotResonanceTabCondition(roleId);
		}
		if (RedDotResonanceTabCondition(roleId))
		{
			return true;
		}
		if (VisionRecommendModel.Instance.CheckVisionOneKeyEquipRedDot(roleId))
		{
			return true;
		}
		return false;
	}

	public bool RedDotAttributeTabLevelUpCondition(int roleId)
	{
		RoleDataBase roleDataById = GetRoleDataById(roleId);
		if (roleDataById == null || roleDataById.IsTrialRole())
		{
			return false;
		}
		if (roleDataById.GetLevelData().GetRoleIsMaxLevel())
		{
			return false;
		}
		if (GetSelectHasEnoughItemToLevelUp(roleId) && GetHasEnoughMoneyLevelUp(roleId))
		{
			return true;
		}
		return false;
	}

	public bool RedDotAttributeTabBreakUpCondition(int roleId)
	{
		RoleDataBase roleDataById = GetRoleDataById(roleId);
		if (roleDataById == null)
		{
			return false;
		}
		if (roleDataById.IsTrialRole())
		{
			return false;
		}
		if (roleDataById.GetLevelData().GetRoleNeedBreakUp())
		{
			return RedDotAttributeTabBreachCondition(roleDataById);
		}
		return false;
	}

	public bool RedDotFavorItemActiveCondition(int roleId)
	{
		RoleDataBase roleDataById = GetRoleDataById(roleId);
		if (roleDataById.IsTrialRole())
		{
			return false;
		}
		return roleDataById.GetFavorData().IsExistCanUnlockFavorItem();
	}

	private bool RedDotAttributeTabBreachCondition(RoleDataBase roleInstance)
	{
		return roleInstance.GetLevelData().IsEnoughBreachConsume();
	}

	public bool RedDotResonanceTabCondition(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance roleInstanceById = Instance.GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			return false;
		}
		int roleResonanceGroupIndex = GetRoleResonanceGroupIndex(roleInstanceById);
		RoleInfo roleConfig = roleInstanceById.GetRoleConfig();
		IReadOnlyList<ResonantChain> configList = ConfigResonantChainByGroupId.GetConfigList(roleConfig.ResonanceId, true);
		if (roleResonanceGroupIndex < 0 || roleResonanceGroupIndex >= configList.Count)
		{
			return false;
		}
		ResonantChain val = configList[roleResonanceGroupIndex];
		foreach (DicIntInt item in val.ActivateConsumeIter())
		{
			DicIntInt current = item;
			if (InventoryModel.Instance.GetCommonItemCount(current.Key) < current.Value)
			{
				return false;
			}
		}
		return true;
	}

	public bool RedDotCondition()
	{
		if (!RedDotResonanceCondition() && !RedDotRoleSkinCondition())
		{
			return RedDotRoleOrnamentCondition();
		}
		return true;
	}

	public bool RedDotResonanceCondition()
	{
		RoleInstance[] allRoleList = GetAllRoleList();
		foreach (RoleInstance roleInstance in allRoleList)
		{
			if (RedDotResonanceTabCondition(roleInstance.GetDataId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotRoleSkinCondition()
	{
		RoleInstance[] allRoleList = GetAllRoleList();
		foreach (RoleInstance roleInstance in allRoleList)
		{
			if (RoleSkinModel.Instance.HasRoleSkinRedDotByRoleId(roleInstance.GetDataId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotResonanceTabHoleCondition(int roleId, int groupIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance roleInstanceById = Instance.GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			return false;
		}
		int roleResonanceGroupIndex = GetRoleResonanceGroupIndex(roleInstanceById);
		if (groupIndex - roleResonanceGroupIndex != 1)
		{
			return false;
		}
		ResonantChain val = GetRoleResonanceConfigList(roleInstanceById)[groupIndex - 1];
		bool result = true;
		foreach (DicIntInt item in val.ActivateConsumeIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value = current.Value;
			if (InventoryModel.Instance.GetCommonItemCount(key) < value)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public ERoleResonanceNodeState GetRoleResonanceState(RoleDataBase roleInstance, int GroupIndex)
	{
		int resonantChainGroupIndex = roleInstance.GetResonanceData().GetResonantChainGroupIndex();
		if (GroupIndex <= resonantChainGroupIndex)
		{
			return ERoleResonanceNodeState.Activated;
		}
		if (GroupIndex - 1 == resonantChainGroupIndex)
		{
			return ERoleResonanceNodeState.ToBeActivated;
		}
		return ERoleResonanceNodeState.NeedFrontActivated;
	}

	public int GetRoleResonanceGroupIndex(RoleDataBase roleInstance)
	{
		return roleInstance.GetResonanceData().GetResonantChainGroupIndex();
	}

	public List<ResonantChain>? GetRoleResonanceConfigList(RoleDataBase roleInstance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int dataId = roleInstance.GetDataId();
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(dataId).Value;
		int resonantChainGroupId = value.ResonantChainGroupId;
		return RoleResonanceConfig.Instance.GetRoleResonanceList(resonantChainGroupId);
	}

	public SkillEffect GetCurRoleSkillViewDataLocal(int roleId, int skillGroupId)
	{
		int skillLevel = GetRoleDataById(roleId).GetSkillData().GetSkillLevel(skillGroupId);
		return GetRoleSkillEffect(skillGroupId, skillLevel);
	}

	public SkillEffect GetNextRoleSkillViewDataLocal(int roleId, int skillGroupId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int skillLevel = GetRoleDataById(roleId).GetSkillData().GetSkillLevel(skillGroupId);
		Skill value = RoleSkillConfig.Instance.GetSkillConfigById(skillGroupId).Value;
		int maxSkillLevel = value.MaxSkillLevel;
		int skillLevel2 = ((skillLevel < maxSkillLevel) ? (skillLevel + 1) : maxSkillLevel);
		return GetRoleSkillEffect(skillGroupId, skillLevel2);
	}

	public SkillEffect GetRoleSkillEffect(int skillGroupId, int skillLevel)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		SkillEffect skillEffect = new SkillEffect();
		List<SkillDescription> list = ConfigCommon.ToList<SkillDescription>(RoleSkillConfig.Instance.GetAllRoleSkillDescConfigByGroupId(skillGroupId));
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				SkillDescription val = list[i];
				int order = val.Order;
				val = list[j];
				if (order > val.Order)
				{
					SkillDescription value = list[i];
					list[i] = list[j];
					list[j] = value;
				}
			}
		}
		List<OneSkillEffect> list2 = new List<OneSkillEffect>();
		foreach (SkillDescription item in list)
		{
			SkillDescription current = item;
			OneSkillEffect oneSkillEffect = new OneSkillEffect();
			oneSkillEffect.Id = current.Id;
			oneSkillEffect.Desc = new List<string>();
			foreach (StringArray item2 in current.SkillDetailNumIter())
			{
				StringArray current2 = item2;
				if (current2.ArrayString().Length != 0 && skillLevel <= current2.ArrayString().Length)
				{
					oneSkillEffect.Desc.Add((skillLevel - 1 >= 0) ? current2.ArrayString()[skillLevel - 1] : null);
				}
			}
			list2.Add(oneSkillEffect);
		}
		skillEffect.Level = skillLevel;
		skillEffect.EffectDescList = list2;
		return skillEffect;
	}

	public void UpdateRoleSkillViewData(SkillEffect? skillEffectList, SkillEffect? nextSkillEffectList, int skillId)
	{
		RoleSkillResponseData.UpdateRoleSkillViewResponse(skillEffectList, nextSkillEffectList, skillId);
	}

	public void UpdateRoleSkillNodeData(int roleId, ArraySkillNode[] skillNodeState)
	{
		RoleInstance roleInstanceById = Instance.GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			return;
		}
		RoleSkillData skillData = roleInstanceById.GetSkillData();
		if (skillData != null)
		{
			int num = skillNodeState.Length;
			Dictionary<int, SkillNodeDataInfo> dictionary = new Dictionary<int, SkillNodeDataInfo>();
			for (int i = 0; i < num; i++)
			{
				ArraySkillNode val = skillNodeState[i];
				int skillNodeId = val.SkillNodeId;
				SkillNodeDataInfo value = new SkillNodeDataInfo(skillNodeId, val.IsActive, val.SkillId);
				dictionary.Add(skillNodeId, value);
			}
			skillData.SetSkillNodeStateData(dictionary);
		}
	}

	public int GetUpgradeSkillIdIfUpgraded(int skillId, int roleDataId)
	{
		return GetRoleDataById(roleDataId).GetSkillData().GetSkillIdAfterUpgrade(skillId);
	}

	public void UpdateRoleFavorData(RoleFavor[] favorList)
	{
		int num = favorList.Length;
		for (int i = 0; i < num; i++)
		{
			UpdateRoleFavorDataSingle(favorList[i]);
		}
	}

	public void UpdateRoleFavorCondition(Dictionary<int, ConditionInfo> conditionMap)
	{
		foreach (KeyValuePair<int, ConditionInfo> item in conditionMap)
		{
			int key = item.Key;
			ConditionInfo value = item.Value;
			RoleFavorConditionModel.Instance.UpdateRoleFavorCondition(key, value);
		}
	}

	public void UpdateRoleFavorDataSingle(RoleFavor roleFavor)
	{
		int roleId = roleFavor.RoleId;
		RoleInstance roleInstanceById = Instance.GetRoleInstanceById(roleId);
		if (roleInstanceById != null)
		{
			RoleFavorData favorData = roleInstanceById.GetFavorData();
			if (favorData != null)
			{
				int level = roleFavor.Level;
				int exp = roleFavor.Exp;
				RepeatedField<FavorItem> wordIds = roleFavor.WordIds;
				RepeatedField<FavorItem> storyIds = roleFavor.StoryIds;
				RepeatedField<FavorItem> goodsIds = roleFavor.GoodsIds;
				favorData.SetFavorLevel(level);
				favorData.SetFavorExp(exp);
				favorData.UpdateRoleFavorData(EFavorContentType.Voice, NoLinq.ToArray<FavorItem>((IEnumerable<FavorItem>)wordIds));
				favorData.UpdateRoleFavorData(EFavorContentType.ExperienceStory, NoLinq.ToArray<FavorItem>((IEnumerable<FavorItem>)storyIds));
				favorData.UpdateRoleFavorData(EFavorContentType.PreciousItem, NoLinq.ToArray<FavorItem>((IEnumerable<FavorItem>)goodsIds));
				EventSystem.Instance.Emit(EEventName.UpdateRoleFavorData, roleId);
			}
		}
	}

	public void UpdateRoleFavorNewCanUnLockId(RoleFavorNewCanUnLockNotify info)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int roleId = info.RoleId;
		Instance.GetRoleInstanceById(roleId)?.GetFavorData().UpdateCanUnlockId(info.ItemType, info.CanUnLockId);
	}

	public void UpdateRoleFavorLevelAndExp(RoleFavorLevelUpdateNotify info)
	{
		int roleId = info.RoleId;
		RoleFavorData favorData = Instance.GetRoleInstanceById(roleId).GetFavorData();
		favorData.SetFavorLevel(info.Level);
		favorData.SetFavorExp(info.Exp);
	}

	public void UpdateRoleSkinInfo(int roleId, int skinId)
	{
		RoleInstance roleInstanceById = Instance.GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "UpdateRoleSkinInfo 无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		}
		else
		{
			roleInstanceById.SetRoleSkinId(skinId);
		}
	}

	public void UpdateRoleBackgroundMusicEnabled(int roleDataId, bool enabled)
	{
		RoleInstance roleInstanceById = Instance.GetRoleInstanceById(roleDataId);
		if (roleInstanceById == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "UpdateRoleBackgroundMusicEnabled 无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleDataId)));
		}
		else
		{
			roleInstanceById.SetBackgroundMusicEnabled(enabled);
		}
	}

	public bool GetRoleBackgroundMusicEnabled(int roleDataId)
	{
		return Instance.GetRoleInstanceById(roleDataId)?.GetBackgroundMusicEnabled() ?? true;
	}

	public List<int> GetRoleSystemRoleList(bool includeRobots = false, Comparison<int>? customCompare = null)
	{
		if (DangoAbyssModel.Instance.CheckIfInSmallWorldInstance())
		{
			return GetRoleIdList(customCompare);
		}
		if (GameModeModel.Instance.IsMulti)
		{
			return GetRoleIdList(customCompare);
		}
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
		List<int> list = new List<int>();
		foreach (SceneTeamItem item in teamItems)
		{
			int getConfigId = item.GetConfigId;
			RoleDataBase roleDataById = GetRoleDataById(getConfigId);
			if (roleDataById != null && roleDataById.IsTrialRole())
			{
				list.Add(getConfigId);
			}
		}
		int teamLength = SceneTeamModel.Instance.GetTeamLength();
		if (GameModeController.Instance.IsInInstance() && list.Count > 0 && list.Count == teamLength)
		{
			return list;
		}
		if (list.Count > 0)
		{
			List<int> list2 = new List<int>(RoleInstanceMap.Keys);
			foreach (int item2 in list)
			{
				list2.Add(item2);
			}
			if (includeRobots)
			{
				MergeSpecialRoleIdList(list2);
			}
			SortRoleList(list2, customCompare);
			return list2;
		}
		List<int> roleIdList = GetRoleIdList(customCompare);
		if (includeRobots)
		{
			List<int> list3 = new List<int>(roleIdList);
			MergeSpecialRoleIdList(list3);
			SortRoleList(list3, customCompare);
			return list3;
		}
		return roleIdList;
	}

	private void MergeSpecialRoleIdList(List<int> roleList)
	{
		foreach (RoleSpecialRobotData value in RoleSpecialRobotDataMap.Values)
		{
			if (value.IsVisibleInRoleSystem())
			{
				int dataId = value.GetDataId();
				if (!roleList.Contains(dataId))
				{
					roleList.Add(dataId);
				}
			}
		}
	}

	public int GetRoleListHighestLevel()
	{
		int num = -1;
		foreach (KeyValuePair<int, RoleInstance> item in RoleInstanceMap)
		{
			int level = item.Value.GetLevelData().GetLevel();
			num = ((level > num) ? level : num);
		}
		foreach (KeyValuePair<int, RoleRobotData> item2 in RoleRobotDataMap)
		{
			RoleRobotData value = item2.Value;
			if (SceneTeamModel.Instance.GetTeamItem(value.GetDataId(), new GetTeamItemOptions
			{
				ParamType = ETeamParamType.ConfigId
			}) != null)
			{
				int level2 = value.GetLevelData().GetLevel();
				num = ((level2 > num) ? level2 : num);
			}
		}
		return num;
	}

	public void UpdateCanChangeRoleIdList(int[] roleIds)
	{
		List<int> list = new List<int>(CanChangeRoleIdList);
		foreach (int item in roleIds)
		{
			list.Add(item);
		}
		CanChangeRoleIdList = list.ToArray();
	}

	public int[] GetCanChangeRoleIdList()
	{
		return CanChangeRoleIdList;
	}

	public bool IsMainRole(int roleId)
	{
		return GetMainRoleSet().Contains(roleId);
	}

	public bool IsLightMainRole(int roleId)
	{
		return GetLightMainRoleSet().Contains(roleId);
	}

	private HashSet<int> GetMainRoleSet()
	{
		if (MainRoleIdSet.Count == 0)
		{
			InitMainRoleIdSet();
		}
		return MainRoleIdSet;
	}

	private HashSet<int> GetLightMainRoleSet()
	{
		if (LightMainRoleIdSet.Count == 0)
		{
			InitLightMainRoleIdSet();
		}
		return LightMainRoleIdSet;
	}

	private void InitMainRoleIdSet()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MainRoleConfig> allMainRoleConfig = RoleConfig.Instance.GetAllMainRoleConfig();
		int count = allMainRoleConfig.Count;
		for (int i = 0; i < count; i++)
		{
			MainRoleConfig val = allMainRoleConfig[i];
			MainRoleIdSet.Add(val.Id);
		}
	}

	private void InitLightMainRoleIdSet()
	{
		foreach (int item in ConfigCommonParamById.GetIntArrayConfig("LightMainRoleIdList"))
		{
			LightMainRoleIdSet.Add(item);
		}
	}

	public int? GetCurSelectMainRoleId()
	{
		foreach (int item in GetMainRoleSet())
		{
			if (RoleInstanceMap.ContainsKey(item))
			{
				return item;
			}
		}
		return null;
	}

	public RoleInstance? GetCurSelectMainRoleInstance()
	{
		foreach (int item in GetMainRoleSet())
		{
			if (RoleInstanceMap.ContainsKey(item))
			{
				return RoleInstanceMap[item];
			}
		}
		return null;
	}

	public bool IsHasRole(int roleId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (IsMainRole(roleId))
		{
			int? curSelectMainRoleId = GetCurSelectMainRoleId();
			if (!curSelectMainRoleId.HasValue)
			{
				return false;
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			Nullable roleConfig2 = RoleConfig.Instance.GetRoleConfig(curSelectMainRoleId.Value);
			if (!roleConfig.HasValue || !roleConfig2.HasValue)
			{
				return false;
			}
			RoleInfo value = roleConfig.Value;
			int elementId = value.ElementId;
			value = roleConfig2.Value;
			return elementId == value.ElementId;
		}
		return GetRoleDataById(roleId) != null;
	}

	public Nullable GetCorrectMainRoleConfig(int roleId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMainRole(roleId))
		{
			return null;
		}
		Nullable mainRoleById = RoleConfig.Instance.GetMainRoleById(roleId);
		if (!mainRoleById.HasValue)
		{
			return null;
		}
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		MainRoleConfig value = mainRoleById.Value;
		if (value.Gender != (int)playerGender)
		{
			IReadOnlyList<MainRoleConfig> mainRoleByGender = RoleConfig.Instance.GetMainRoleByGender((LoginDefine.ELoginSex)playerGender);
			if (mainRoleByGender != null)
			{
				foreach (MainRoleConfig item in mainRoleByGender)
				{
					MainRoleConfig current = item;
					Nullable roleConfig2 = RoleConfig.Instance.GetRoleConfig(current.Id);
					if (roleConfig2.HasValue)
					{
						RoleInfo value2 = roleConfig2.Value;
						int elementId = value2.ElementId;
						value2 = roleConfig.Value;
						if (elementId == value2.ElementId)
						{
							return current;
						}
					}
				}
			}
		}
		return mainRoleById.Value;
	}

	public int GetRoleLevelUpExp(int roleId, int level)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo value = roleConfig.Value;
		Nullable roleLevelConsume = instance.GetRoleLevelConsume(value.LevelConsumeId, level);
		if (roleLevelConsume.HasValue)
		{
			RoleLevelConsume value2 = roleLevelConsume.Value;
			return value2.ExpCount;
		}
		return 1;
	}

	public Dictionary<int, int> CalculateExpBackItem(int overExp)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleExpItem> roleExpItemList = RoleConfig.Instance.GetRoleExpItemList();
		int count = roleExpItemList.Count;
		int num = overExp;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			RoleExpItem val = roleExpItemList[num2];
			int basicExp = val.BasicExp;
			int num3 = (int)Math.Floor((double)num / (double)basicExp);
			num %= basicExp;
			if (num3 > 0)
			{
				val = roleExpItemList[num2];
				dictionary[val.Id] = num3;
			}
		}
		return dictionary;
	}

	public int GetBaseAttributeById(int roleId, EAttributeType attributeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		Nullable config = ConfigBasePropertyById.GetConfig(value.PropertyId, true);
		BaseProperty value2;
		if ((int)attributeId != 2)
		{
			if ((int)attributeId != 7)
			{
				if ((int)attributeId == 10)
				{
					value2 = config.Value;
					return value2.Def;
				}
				return 0;
			}
			value2 = config.Value;
			return value2.Atk;
		}
		value2 = config.Value;
		return value2.LifeMax;
	}

	public float GetAttributeRadioByLevel(EAttributeType attributeId, int level, int breachLevel)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRolePropertyGrowthByLevelAndBreachLevel.GetConfig(level, breachLevel, true);
		RolePropertyGrowth value;
		if ((int)attributeId != 2)
		{
			if ((int)attributeId != 7)
			{
				if ((int)attributeId == 10)
				{
					value = config.Value;
					return value.DefRatio;
				}
				return 0f;
			}
			value = config.Value;
			return value.AtkRatio;
		}
		value = config.Value;
		return value.LifeMaxRatio;
	}

	public int GetAttributeByLevel(int roleId, EAttributeType attributeId, int level, int breachLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int baseAttributeById = GetBaseAttributeById(roleId, attributeId);
		float attributeRadioByLevel = GetAttributeRadioByLevel(attributeId, level, breachLevel);
		return (int)Math.Floor((float)baseAttributeById * attributeRadioByLevel * 0.0001f);
	}

	public int GetAddAttrLevelUp(int roleId, int srcLevel, int srcBreachLevel, int tarLevel, int tarBreachLevel, int attributeId)
	{
		int attributeByLevel = GetAttributeByLevel(roleId, (EAttributeType)attributeId, srcLevel, srcBreachLevel);
		return GetAttributeByLevel(roleId, (EAttributeType)attributeId, tarLevel, tarBreachLevel) - attributeByLevel;
	}

	public int GetRoleSkillTreeNodeLevel(int roleId, int skillNodeId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId);
		if (!skillTreeNode.HasValue)
		{
			return 0;
		}
		RoleDataBase roleDataBase = GetRoleInstanceById(roleId);
		if (roleDataBase == null)
		{
			roleDataBase = GetRoleDataById(roleId);
		}
		return GetRoleSkillTreeNodeLevelByConfig(roleDataBase, skillTreeNode.Value);
	}

	public int GetRoleSkillTreeNodeLevelByConfig(RoleDataBase roleInstance, SkillTree config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return roleInstance.GetSkillData().GetSkillNodeLevel(config);
	}

	public ESkillTreeNodeState? GetRoleSkillTreeNodeState(int roleId, int skillNodeId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (skillNodeId <= 0)
		{
			return null;
		}
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId);
		if (!skillTreeNode.HasValue)
		{
			return null;
		}
		RoleDataBase roleDataBase = GetRoleInstanceById(roleId);
		if (roleDataBase == null)
		{
			roleDataBase = GetRoleDataById(roleId);
		}
		return roleDataBase.GetSkillData().GetSkillTreeNodeState(skillTreeNode.Value, roleId);
	}

	public bool GetRoleSkillTreeNodeConsumeSatisfied(int roleId, int skillNodeId)
	{
		return GetRoleInstanceById(roleId)?.GetSkillData().IsSkillTreeNodeConsumeSatisfied(skillNodeId) ?? false;
	}

	public string GetSkillAttributeNameByOneSkillEffect(OneSkillEffect effect)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SkillDescription value = RoleSkillConfig.Instance.GetRoleSkillDescriptionConfigById(effect.Id).Value;
		return value.AttributeName;
	}

	public string GetSkillAttributeDescriptionByOneSkillEffect(OneSkillEffect effect)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkillDescriptionConfigById = RoleSkillConfig.Instance.GetRoleSkillDescriptionConfigById(effect.Id);
		string text = "";
		SkillDescription value = roleSkillDescriptionConfigById.Value;
		if (!StringUtils.IsBlank(value.Description))
		{
			string[] array = new string[effect.Desc.Count];
			for (int i = 0; i < effect.Desc.Count; i++)
			{
				array[i] = effect.Desc[i];
			}
			value = roleSkillDescriptionConfigById.Value;
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(value.Description, (string)null), array);
		}
		StringBuilder stringBuilder = new StringBuilder();
		int count = effect.Desc.Count;
		for (int j = 0; j < count; j++)
		{
			stringBuilder.Append(effect.Desc[j]);
		}
		return stringBuilder.ToString();
	}

	public Dictionary<int, int[]> GetResonantItemRoleMap()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (ResonantItemRoleMapInternal != null)
		{
			return ResonantItemRoleMapInternal;
		}
		ResonantItemRoleMapInternal = new Dictionary<int, int[]>();
		foreach (RoleInfo role in RoleConfig.Instance.GetRoleList())
		{
			RoleInfo current = role;
			if (current.ResonantChainGroupId <= 0)
			{
				continue;
			}
			List<ResonantChain> roleResonanceList = RoleResonanceConfig.Instance.GetRoleResonanceList(current.ResonantChainGroupId);
			if (roleResonanceList == null)
			{
				continue;
			}
			foreach (ResonantChain item in roleResonanceList)
			{
				ResonantChain current2 = item;
				foreach (DicIntInt item2 in current2.ActivateConsumeIter())
				{
					DicIntInt current3 = item2;
					int key = current3.Key;
					_ = current3.Value;
					int[] array = null;
					if (ResonantItemRoleMapInternal.ContainsKey(key))
					{
						array = ResonantItemRoleMapInternal[key];
					}
					if (array == null)
					{
						array = new int[0];
					}
					bool flag = false;
					int[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						if (array2[i] == current.Id)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						int[] array3 = new int[array.Length + 1];
						for (int j = 0; j < array.Length; j++)
						{
							array3[j] = array[j];
						}
						array3[array.Length] = current.Id;
						array = array3;
					}
					ResonantItemRoleMapInternal[key] = array;
				}
			}
		}
		return ResonantItemRoleMapInternal;
	}

	public int[]? GetResonantItemRoleId(int itemId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		object obj;
		if (!itemConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			ItemInfo valueOrDefault = itemConfig.GetValueOrDefault();
			obj = valueOrDefault.ShowTypes();
		}
		int[] array = (int[])obj;
		if (array == null || Array.IndexOf(array, 30) < 0)
		{
			return null;
		}
		int[] array2 = (GetResonantItemRoleMap().TryGetValue(itemId, out int[] value) ? value : null);
		if (array2 != null && array2.Length != 0)
		{
			return array2;
		}
		return null;
	}

	public bool CheckRoleResonantIfMax(int roleId)
	{
		RoleInstance roleInstanceById = GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			return false;
		}
		return GetRoleResonanceGroupIndex(roleInstanceById) >= RoleResonanceConfig.Instance.GetResonanceMaxLevel();
	}

	public int GetRoleLeftResonantCount(int roleId)
	{
		RoleInstance roleInstanceById = GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			return 0;
		}
		int roleResonanceGroupIndex = GetRoleResonanceGroupIndex(roleInstanceById);
		return RoleResonanceConfig.Instance.GetResonanceMaxLevel() - roleResonanceGroupIndex;
	}

	public int GetRoleLeftResonantCountWithInventoryItem(int roleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance roleInstanceById = GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			return 0;
		}
		RoleInfo roleConfig = roleInstanceById.GetRoleConfig();
		int num = 0;
		foreach (KeyValuePair<int, int> item in roleConfig.SpilloverItem())
		{
			num += InventoryModel.Instance.GetItemCountByConfigId(item.Key);
		}
		int roleResonanceGroupIndex = GetRoleResonanceGroupIndex(roleInstanceById);
		return RoleResonanceConfig.Instance.GetResonanceMaxLevel() - roleResonanceGroupIndex - num;
	}

	public List<TItem> GetResonantItemConvertItemResult(int itemId)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		int[] resonantItemRoleId = Instance.GetResonantItemRoleId(itemId);
		if (resonantItemRoleId == null || resonantItemRoleId.Length == 0)
		{
			return new List<TItem>();
		}
		List<TItem> list = new List<TItem>();
		int id = resonantItemRoleId[0];
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id);
		DicIntInt value2;
		if (roleConfig.HasValue)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				RoleInfo value = roleConfig.Value;
				if (num2 < value.SpiloverCompensateLength)
				{
					value = roleConfig.Value;
					Nullable val = value.SpiloverCompensate(num);
					if (val.HasValue)
					{
						TItem tItem = default;
						value2 = val.Value;
						tItem.ItemData = new InventoryDefine.GetItemData(value2.Key, 0);
						value2 = val.Value;
						tItem.Count = value2.Value;
						TItem item = tItem;
						list.Add(item);
					}
					num++;
					continue;
				}
				break;
			}
		}
		else
		{
			RoleQualityInfo qualityConfig = GetRoleInstanceById(id).GetQualityConfig();
			for (int i = 0; i < qualityConfig.SpiloverCompensateLength; i++)
			{
				Nullable val2 = qualityConfig.SpiloverCompensate(i);
				if (val2.HasValue)
				{
					TItem tItem = default;
					value2 = val2.Value;
					tItem.ItemData = new InventoryDefine.GetItemData(value2.Key, 0);
					value2 = val2.Value;
					tItem.Count = value2.Value;
					TItem item2 = tItem;
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public bool InUltraSkill()
	{
		return InUltraSkillInternal;
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		if (oldEntityHandle != null)
		{
			WorldEntity? entity = oldEntityHandle.Entity;
			((entity != null) ? ((Entity)entity).GetComponent<RoleTagComponent>() : null).RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"], OnUltraTagChange);
		}
		if (newEntityHandle != null)
		{
			WorldEntity? entity2 = newEntityHandle.Entity;
			RoleTagComponent roleTagComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<RoleTagComponent>() : null);
			roleTagComponent.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"], OnUltraTagChange);
			if (InUltraSkillInternal != roleTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"]))
			{
				InUltraSkillInternal = !InUltraSkillInternal;
				EventSystem.Instance.Emit(EEventName.OnEnterOrExitUltraSkill, InUltraSkillInternal);
			}
		}
	}

	private void OnUltraTagChange(int tagId, bool tagExist)
	{
		if (tagId == GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"])
		{
			InUltraSkillInternal = tagExist;
			EventSystem.Instance.Emit(EEventName.OnEnterOrExitUltraSkill, tagExist);
		}
	}

	public int[] GetRoleTagByRoleInfo(RoleInfo roleInfo)
	{
		if (ClientCheckRoleIsUpgradeLightMainRole(roleInfo.Id))
		{
			return NoLinq.ToArray<int>((IEnumerable<int>)ConfigCommonParamById.GetIntArrayConfig("MainRoleReplaceTagList"));
		}
		return roleInfo.GetTagArray();
	}

	public bool ClientCheckRoleIsUpgradeLightMainRole(int roleId)
	{
		if (!IsLightMainRole(roleId))
		{
			return false;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("MainRoleTagReplaceCondition");
		return LevelGeneralController.Instance.CheckCondition(intConfig.Value.ToString(), null, false);
	}

	public int[] GetRoleBranchIdList(int roleId)
	{
		return RoleConfig.Instance.GetRoleBranchIds(roleId);
	}

	public int GetRoleCurrentBranchId(int roleId)
	{
		if (!IsRoleHasBranch(roleId))
		{
			return 0;
		}
		if (RoleSkillBranchMap.TryGetValue(roleId, out var value))
		{
			return value;
		}
		return GetRoleDefaultBranchId(roleId);
	}

	public int GetRoleBranchIdByIndex(int roleId, int index)
	{
		return GetRoleBranchIdList(roleId)[index];
	}

	public int GetRoleDefaultBranchId(int roleId)
	{
		return RoleConfig.Instance.GetRoleDefaultBranch(roleId);
	}

	public int GetRoleCurrentBranchIndex(int roleId)
	{
		int[] roleBranchIdList = GetRoleBranchIdList(roleId);
		int skillBranch = GetRoleCurrentBranchId(roleId);
		return Array.FindIndex(roleBranchIdList, (int id) => skillBranch == id);
	}

	public int GetRoleOppositeBranchId(int roleId)
	{
		int roleCurrentBranchIndex = GetRoleCurrentBranchIndex(roleId);
		return GetRoleBranchIdByIndex(roleId, (roleCurrentBranchIndex == 0) ? 1 : 0);
	}

	public int GetRoleDefaultBranchIndex(int roleId)
	{
		int[] roleBranchIdList = GetRoleBranchIdList(roleId);
		int skillBranch = GetRoleDefaultBranchId(roleId);
		return Array.FindIndex(roleBranchIdList, (int id) => skillBranch == id);
	}

	public bool IsSkillNodeHasBranch(int nodeId)
	{
		int[] skillNodeBranchIdList = GetSkillNodeBranchIdList(nodeId);
		if (skillNodeBranchIdList != null)
		{
			return skillNodeBranchIdList.Length == 2;
		}
		return false;
	}

	public bool IsInHideSkillBranchInstSubTypeList(int instSubType)
	{
		IReadOnlyList<int> readOnlyList = ConfigCommonParamById.GetIntArrayConfig("HideSkillBranchInstSubTypeList") ?? Array.Empty<int>();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList[i] == instSubType)
			{
				return true;
			}
		}
		return false;
	}

	public int GetSkillNodeCurrentBranchId(int roleId, int nodeId)
	{
		int roleCurrentBranchIndex = GetRoleCurrentBranchIndex(roleId);
		return RoleConfig.Instance.GetSkillNodeBranchIds(nodeId)[roleCurrentBranchIndex];
	}

	public int[] GetSkillNodeBranchIdList(int nodeId)
	{
		return RoleConfig.Instance.GetSkillNodeBranchIds(nodeId);
	}

	public void SetRoleBranch(int roleId, int skillBranch)
	{
		RoleSkillBranchMap[roleId] = skillBranch;
	}

	public bool IsRoleHasBranch(int roleId)
	{
		if (roleId == 0)
		{
			return false;
		}
		int[] roleBranchIdList = GetRoleBranchIdList(roleId);
		if (roleBranchIdList != null)
		{
			return roleBranchIdList.Length == 2;
		}
		return false;
	}

	public bool CheckCanSwitchRoleBranch(bool showTips = false)
	{
		if (RoleController.Instance.CheckCharacterInBattleTag(useIgnoreList: true))
		{
			if (showTips)
			{
				ScrollingTipsController.Instance.ShowTipsById("ForbiddenActionInFight");
			}
			return false;
		}
		return true;
	}

	public bool IsRoleOwned(int roleId)
	{
		return RoleInstanceMap.ContainsKey(roleId);
	}

	public int GetRoleBranchIndexById(int roleId, int skillBranchId)
	{
		return Array.FindIndex(GetRoleBranchIdList(roleId), (int id) => skillBranchId == id);
	}

	public void StartGamePlayRoleEdit(ESkillBranchCacheType gamePlayType)
	{
		RoleSkillBranchCacheTypeInternal = gamePlayType;
	}

	public void ClearGamePlayRoleEdit(ESkillBranchCacheType gamePlayType)
	{
		(RoleSkillBranchGamePlayCacheMap.TryGetValue(gamePlayType, out Dictionary<int, int> value) ? value : null)?.Clear();
		if (RoleSkillBranchCacheTypeInternal == gamePlayType)
		{
			RoleSkillBranchCacheTypeInternal = ESkillBranchCacheType.Normal;
		}
	}

	public void StartRecordRoleSkillBranchChangeRequest()
	{
		IsRecordRoleSkillBranchChangeRequset = true;
	}

	public void AddRoleSkillBranchChangeRequestRecord(int roleId)
	{
		if (IsRecordRoleSkillBranchChangeRequset)
		{
			RoleSkillBranchChangeRequsetRecord.Add(roleId);
		}
	}

	public List<int> StopRecordRoleSkillBranchChangeRequest()
	{
		List<int> result = new List<int>(RoleSkillBranchChangeRequsetRecord);
		RoleSkillBranchChangeRequsetRecord.Clear();
		IsRecordRoleSkillBranchChangeRequset = false;
		return result;
	}

	public bool RedDotRoleOrnamentCondition()
	{
		return RoleOrnamentModel.Instance.CheckNewlyAcquiredOrnamentInMainView();
	}

	public void SetRoleSkillBranchGamePlayCache(int roleId, int branchId, ESkillBranchCacheType gamePlayType)
	{
		if (branchId != 0 && roleId != 0)
		{
			Dictionary<int, int> dictionary = (RoleSkillBranchGamePlayCacheMap.TryGetValue(gamePlayType, out Dictionary<int, int> value) ? value : null);
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, int>();
				RoleSkillBranchGamePlayCacheMap[gamePlayType] = dictionary;
			}
			dictionary[roleId] = branchId;
		}
	}

	public int GetRoleSkillBranchIdInCurrentGamePlay(int roleId)
	{
		return GetRoleSkillBranchIdInGamePlay(roleId, RoleSkillBranchCacheTypeInternal);
	}

	public int GetRoleSkillBranchIdInGamePlay(int roleId, ESkillBranchCacheType gamePlayType)
	{
		if (roleId <= 0 || !IsRoleHasBranch(roleId))
		{
			return 0;
		}
		Dictionary<int, int> obj = (RoleSkillBranchGamePlayCacheMap.TryGetValue(gamePlayType, out Dictionary<int, int> value) ? value : null);
		int? num = ((obj != null && obj.TryGetValue(roleId, out var value2)) ? new int?(value2) : ((int?)null));
		if (!num.HasValue)
		{
			return GetRoleCurrentBranchId(roleId);
		}
		return num.Value;
	}

	public int GetRoleSkillBranchIndexInCurrentGamePlay(int roleId)
	{
		return GetRoleSkillBranchIndexInGamePlay(roleId, RoleSkillBranchCacheTypeInternal);
	}

	public int GetRoleSkillBranchIndexInGamePlay(int roleId, ESkillBranchCacheType gamePlayType)
	{
		int branchId = GetRoleSkillBranchIdInGamePlay(roleId, gamePlayType);
		if (branchId == 0)
		{
			return -1;
		}
		return Array.FindIndex(GetRoleBranchIdList(roleId), (int id) => branchId == id);
	}

	public static RoleModel GetOrCreateInstance()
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
		_Instance = new RoleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
