using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.LinkedItem;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

[Model(0)]
public class RoleOrnamentModel : ModelBase
{
	private readonly Dictionary<int, RoleOrnamentData> RoleOrnamentMap = new Dictionary<int, RoleOrnamentData>();

	private readonly Dictionary<int, List<int>> Skin2WearOrnamentMap = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, List<int>> Skin2OrnamentMap = new Dictionary<int, List<int>>();

	private readonly HashSet<int> OwnOrnamentSet = new HashSet<int>();

	private readonly Dictionary<int, int> MainRoleNormalizedSkinIdMap = new Dictionary<int, int>();

	private readonly Dictionary<int, HashSet<int>> Role2OrnamentMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, HashSet<int>> Skin2DefaultOrnamentMap = new Dictionary<int, HashSet<int>>();

	private readonly HashSet<int> DefaultOrnamentSet = new HashSet<int>();

	private readonly HashSet<int> NewlyAddedOrnamentSet = new HashSet<int>();

	private bool IsCommonItemFinished;

	private int[]? PendingOrnamentIdsForInit;

	private readonly List<int[]> PendingOrnamentUnlockBatches = new List<int[]>();

	private static RoleOrnamentModel? _Instance;

	public static RoleOrnamentModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		foreach (Ornament item in RoleConfig.Instance.GetAllOrnamentConfig())
		{
			Ornament current = item;
			foreach (int item2 in current.RoleSkinIdsIter())
			{
				if (!Skin2OrnamentMap.TryGetValue(item2, out List<int> value))
				{
					value = new List<int>();
					Skin2OrnamentMap[item2] = value;
				}
				value.Add(current.Id);
				RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(item2).Value;
				int roleId = value2.RoleId;
				if (!Role2OrnamentMap.TryGetValue(roleId, out HashSet<int> value3))
				{
					value3 = new HashSet<int>();
					Role2OrnamentMap[roleId] = value3;
				}
				value3.Add(current.Id);
				if (current.DefaultOrnament)
				{
					if (!Skin2DefaultOrnamentMap.TryGetValue(item2, out HashSet<int> value4))
					{
						value4 = new HashSet<int>();
						Skin2DefaultOrnamentMap[item2] = value4;
					}
					value4.Add(current.Id);
					DefaultOrnamentSet.Add(current.Id);
				}
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		IsCommonItemFinished = false;
		PendingOrnamentIdsForInit = null;
		PendingOrnamentUnlockBatches.Clear();
		return true;
	}

	public bool GetIsCommonItemFinished()
	{
		return IsCommonItemFinished;
	}

	public void SetCommonItemFinished()
	{
		IsCommonItemFinished = true;
	}

	public void SetPendingOrnamentIdsForInit(int[] ornamentIds)
	{
		PendingOrnamentIdsForInit = ornamentIds;
	}

	public int[]? TakePendingOrnamentIdsForInit()
	{
		int[]? pendingOrnamentIdsForInit = PendingOrnamentIdsForInit;
		PendingOrnamentIdsForInit = null;
		return pendingOrnamentIdsForInit;
	}

	public void AddPendingOrnamentUnlockBatch(int[] ornamentIds)
	{
		PendingOrnamentUnlockBatches.Add(ornamentIds);
	}

	public List<int[]> TakeAllPendingOrnamentUnlockBatches()
	{
		List<int[]> result = new List<int[]>(PendingOrnamentUnlockBatches);
		PendingOrnamentUnlockBatches.Clear();
		return result;
	}

	public void UpdateOwnOrnament(int[] ornamentIds)
	{
		foreach (int item in ornamentIds)
		{
			OwnOrnamentSet.Add(item);
		}
	}

	public void UpdateWearOrnament(IEnumerable<OrnamentDressInfo> dressInfo)
	{
		foreach (OrnamentDressInfo item in dressInfo)
		{
			int roleSkinId = item.RoleSkinId;
			List<int> value = new List<int>((IEnumerable<int>)item.DressOrnamentIds);
			Skin2WearOrnamentMap[roleSkinId] = value;
		}
	}

	public void UpdateNewlyAddedOrnament(int[] ornamentIds)
	{
		foreach (int item in ornamentIds)
		{
			NewlyAddedOrnamentSet.Add(item);
		}
	}

	public int GetNormalizedOrnamentSkinId(int skinId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(skinId);
		int roleId = roleSkinData.GetRoleId();
		if (RoleModel.Instance.IsMainRole(roleId))
		{
			RoleSkin val = roleSkinData.GetRoleSkinConfig();
			int groupId = val.GroupId;
			if (MainRoleNormalizedSkinIdMap.TryGetValue(groupId, out var value))
			{
				return value;
			}
			MainRoleConfig value2 = RoleConfig.Instance.GetMainRoleById(roleId).Value;
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("LightMainRoleIdList");
			roleId = ((value2.Gender == 1) ? intArrayConfig[0] : intArrayConfig[1]);
			val = SkinConfig.Instance.GetSkinConfigByRoleIdAndGroupId(roleId, groupId).Value;
			value = val.Id;
			MainRoleNormalizedSkinIdMap[groupId] = value;
			return value;
		}
		return skinId;
	}

	public RoleOrnamentData? GetRoleOrnamentData(int id)
	{
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(id) != InventoryDefine.EItemDataType.OrnamentItem)
		{
			Log.Instance.Error((ELogModule)331, (ELogAuthor)98, "无效的饰品道具id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		if (!RoleOrnamentMap.TryGetValue(id, out RoleOrnamentData value))
		{
			value = new RoleOrnamentData(id);
			RoleOrnamentMap[id] = value;
		}
		return value;
	}

	public List<int> GetSkinAllOrnaments(int id, bool? ownedFirst = null)
	{
		if (!Skin2OrnamentMap.TryGetValue(id, out List<int> value))
		{
			value = new List<int>();
		}
		List<int> list = new List<int>();
		foreach (int item in value)
		{
			if (!DefaultOrnamentSet.Contains(item) && !LinkedItemConfig.Instance.ShouldHide(item, IsOwnOrnament(item)))
			{
				list.Add(item);
			}
		}
		if (ownedFirst == true)
		{
			list.Sort(SortOwnedFirst);
		}
		else
		{
			list.Sort(SortBySortIndex);
		}
		return list;
	}

	public List<int> GetSkinAllWearingOrnaments(int id, bool includeDefault = true)
	{
		int normalizedOrnamentSkinId = GetNormalizedOrnamentSkinId(id);
		if (!Skin2WearOrnamentMap.TryGetValue(normalizedOrnamentSkinId, out List<int> value))
		{
			value = new List<int>();
		}
		if (!includeDefault)
		{
			return value;
		}
		return MergeDefaultOrnaments(value, id);
	}

	public List<int> MergeDefaultOrnaments(List<int> serverWearList, int skinId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (!Skin2DefaultOrnamentMap.TryGetValue(skinId, out HashSet<int> value) || value.Count == 0)
		{
			return serverWearList;
		}
		HashSet<int> hashSet = new HashSet<int>();
		Ornament val;
		foreach (int serverWear in serverWearList)
		{
			Nullable ornamentConfig = RoleConfig.Instance.GetOrnamentConfig(serverWear);
			if (ornamentConfig.HasValue)
			{
				val = ornamentConfig.GetValueOrDefault();
				_ = val.OrGroupId;
				if (true)
				{
					val = ornamentConfig.Value;
					hashSet.Add(val.OrGroupId);
				}
			}
		}
		List<int> list = new List<int>(serverWearList);
		foreach (int item in value)
		{
			Nullable ornamentConfig2 = RoleConfig.Instance.GetOrnamentConfig(item);
			if (ornamentConfig2.HasValue)
			{
				val = ornamentConfig2.GetValueOrDefault();
				_ = val.OrGroupId;
				if (0 == 0)
				{
					val = ornamentConfig2.Value;
					if (hashSet.Contains(val.OrGroupId))
					{
						continue;
					}
				}
			}
			list.Add(item);
		}
		return list;
	}

	public List<int> GetRoleSkinAllWearingOrnaments(int roleId, int skinId)
	{
		if (RoleUtils.IsTrialRole(roleId))
		{
			if (Skin2DefaultOrnamentMap.TryGetValue(skinId, out HashSet<int> value))
			{
				return new List<int>(value);
			}
			return new List<int>();
		}
		return GetSkinAllWearingOrnaments(skinId);
	}

	public int GetOrnamentCountById(int ornamentId)
	{
		return IsOwnOrnament(ornamentId) ? 1 : 0;
	}

	public bool IsOwnOrnament(int ornamentId)
	{
		if (!OwnOrnamentSet.Contains(ornamentId))
		{
			return DefaultOrnamentSet.Contains(ornamentId);
		}
		return true;
	}

	public bool IsDefaultOrnament(int ornamentId)
	{
		return DefaultOrnamentSet.Contains(ornamentId);
	}

	public bool IsOrnamentConflictOnSkin(int ornamentId, int skinId, bool includeDefault = true)
	{
		RoleOrnamentData roleOrnamentData = GetRoleOrnamentData(ornamentId);
		if (roleOrnamentData == null)
		{
			return false;
		}
		int groupId = roleOrnamentData.GetGroupId();
		if (groupId == 0)
		{
			return false;
		}
		foreach (int skinAllWearingOrnament in GetSkinAllWearingOrnaments(skinId, includeDefault))
		{
			RoleOrnamentData roleOrnamentData2 = GetRoleOrnamentData(skinAllWearingOrnament);
			if (roleOrnamentData2 != null && roleOrnamentData2.GetGroupId() == groupId)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetConflictOrnamentsOnSkin(int ornamentId, int skinId, bool includeDefault = true)
	{
		RoleOrnamentData roleOrnamentData = GetRoleOrnamentData(ornamentId);
		if (roleOrnamentData == null)
		{
			return new List<int>();
		}
		int groupId = roleOrnamentData.GetGroupId();
		if (groupId == 0)
		{
			return new List<int>();
		}
		List<int> skinAllWearingOrnaments = GetSkinAllWearingOrnaments(skinId, includeDefault);
		List<int> list = new List<int>();
		foreach (int item in skinAllWearingOrnaments)
		{
			RoleOrnamentData roleOrnamentData2 = GetRoleOrnamentData(item);
			if (roleOrnamentData2 != null && roleOrnamentData2.GetGroupId() == groupId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool IsSkinWearingOrnament(int ornamentId, int skinId, bool includeDefault = true)
	{
		return GetSkinAllWearingOrnaments(skinId, includeDefault).Contains(ornamentId);
	}

	private int SortBySortIndex(int a, int b)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(a).Value;
		Ornament value2 = RoleConfig.Instance.GetOrnamentConfig(b).Value;
		return value.SortIndex - value2.SortIndex;
	}

	private int SortOwnedFirst(int a, int b)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsOwnOrnament(a);
		bool flag2 = IsOwnOrnament(b);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(a).Value;
		Ornament value2 = RoleConfig.Instance.GetOrnamentConfig(b).Value;
		return value.SortIndex - value2.SortIndex;
	}

	public List<int> GetWearPreviewOrnamentResult(int ornamentId, int skinId)
	{
		List<int> skinAllWearingOrnaments = GetSkinAllWearingOrnaments(skinId);
		if (IsSkinWearingOrnament(ornamentId, skinId))
		{
			return skinAllWearingOrnaments;
		}
		HashSet<int> hashSet = new HashSet<int>(GetConflictOrnamentsOnSkin(ornamentId, skinId));
		List<int> list = new List<int>();
		foreach (int item in skinAllWearingOrnaments)
		{
			if (!hashSet.Contains(item))
			{
				list.Add(item);
			}
		}
		list.Add(ornamentId);
		return list;
	}

	private ServerStorageSet GetNewlyViewedOrnamentStorageData()
	{
		return ServerStorageModel.Instance.Get((EClientStorageSystemIdType)40) as ServerStorageSet;
	}

	public bool IsOrnamentNewlyAdded(int ornamentId)
	{
		if (!NewlyAddedOrnamentSet.Contains(ornamentId))
		{
			return false;
		}
		return !GetNewlyViewedOrnamentStorageData().Has(ornamentId);
	}

	public bool CheckNewlyAddedOrnamentHasRedDotByRoleId(int roleId)
	{
		if (!RoleModel.Instance.IsRoleOwned(roleId))
		{
			return false;
		}
		if (!Role2OrnamentMap.TryGetValue(roleId, out HashSet<int> value) || value.Count == 0)
		{
			return false;
		}
		foreach (int item in value)
		{
			if (IsOrnamentNewlyAdded(item))
			{
				return true;
			}
		}
		return false;
	}

	public void SetOrnamentNewlyViewed(int ornamentId)
	{
		ServerStorageSet newlyViewedOrnamentStorageData = GetNewlyViewedOrnamentStorageData();
		HashSet<int> hashSet = new HashSet<int>(newlyViewedOrnamentStorageData.GetContainer());
		hashSet.Add(ornamentId);
		List<int> list = new List<int>();
		foreach (int item in hashSet)
		{
			if (!NewlyAddedOrnamentSet.Contains(item))
			{
				list.Add(item);
			}
		}
		foreach (int item2 in list)
		{
			hashSet.Remove(item2);
		}
		HashSet<int> container = newlyViewedOrnamentStorageData.GetContainer();
		container.Clear();
		foreach (int item3 in hashSet)
		{
			container.Add(item3);
		}
		newlyViewedOrnamentStorageData.MarkDirty();
		NotifyRoleOrnamentRedDotRefresh(ornamentId);
	}

	private ServerStorageSet GetNewlyAcquiredOrnamentStorageData()
	{
		return ServerStorageModel.Instance.Get((EClientStorageSystemIdType)41) as ServerStorageSet;
	}

	public bool IsOrnamentNewlyAcquired(int ornamentId)
	{
		return GetNewlyAcquiredOrnamentStorageData().Has(ornamentId);
	}

	public void SetOrnamentNewlyAcquired(int ornamentId, bool value)
	{
		ServerStorageSet newlyAcquiredOrnamentStorageData = GetNewlyAcquiredOrnamentStorageData();
		if (value)
		{
			newlyAcquiredOrnamentStorageData.Add(ornamentId);
		}
		else
		{
			newlyAcquiredOrnamentStorageData.Remove(ornamentId);
		}
		EventSystem.Instance.Emit(EEventName.MainViewRoleButtonRefreshByRoleOrnament);
		NotifyRoleOrnamentRedDotRefresh(ornamentId);
	}

	public bool CheckNewlyAcquiredOrnamentHasRedDotByRoleId(int roleId)
	{
		if (!RoleModel.Instance.IsRoleOwned(roleId))
		{
			return false;
		}
		if (!Role2OrnamentMap.TryGetValue(roleId, out HashSet<int> value) || value.Count == 0)
		{
			return false;
		}
		foreach (int item in value)
		{
			if (IsOrnamentNewlyAcquired(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckNewlyAcquiredOrnamentInMainView()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageSet newlyAcquiredOrnamentStorageData = GetNewlyAcquiredOrnamentStorageData();
		if (newlyAcquiredOrnamentStorageData.Size() == 0)
		{
			return false;
		}
		foreach (int item in newlyAcquiredOrnamentStorageData.GetContainer())
		{
			Nullable ornamentConfig = RoleConfig.Instance.GetOrnamentConfig(item);
			if (!ornamentConfig.HasValue)
			{
				continue;
			}
			Ornament value = ornamentConfig.Value;
			foreach (int item2 in value.RoleSkinIdsIter())
			{
				Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(item2);
				if (roleSkinConfig.HasValue)
				{
					RoleModel instance = RoleModel.Instance;
					RoleSkin value2 = roleSkinConfig.Value;
					if (instance.IsRoleOwned(value2.RoleId))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void NotifyRoleOrnamentRedDotRefresh(int ornamentId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.OrnamentRedDotRefresh, ornamentId);
		HashSet<int> hashSet = new HashSet<int>();
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(ornamentId).Value;
		foreach (int item in value.RoleSkinIdsIter())
		{
			RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(item).Value;
			hashSet.Add(value2.RoleId);
		}
		foreach (int item2 in hashSet)
		{
			EventSystem.Instance.Emit(EEventName.RoleOrnamentRedDotRefresh, item2);
		}
	}

	public static RoleOrnamentModel GetOrCreateInstance()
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
		_Instance = new RoleOrnamentModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleOrnamentModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
