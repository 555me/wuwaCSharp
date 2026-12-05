using System.Collections.Generic;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevViewModel
{
	private List<RoleDataBase> RoleDataListInternal = new List<RoleDataBase>();

	private readonly List<RoleDisplayModelBase> HotRoleDataListInternal = new List<RoleDisplayModelBase>();

	private RoleDevRoleViewItemDataBase? RoleDevRoleViewItemDataInternal;

	private RoleDevWeaponViewItemDataBase? RoleDevWeaponViewItemDataInternal;

	private RoleDevPhantomViewItemDataBase? RoleDevPhantomViewItemDataInternal;

	private RoleDevSkillViewItemDataBase? RoleDevSkillViewItemDataInternal;

	private readonly HashSet<int> CreatedRoleIdSet = new HashSet<int>();

	private readonly Dictionary<int, bool> RoleIdToSkillPlanStateMap = new Dictionary<int, bool>();

	private readonly Dictionary<int, ERoleDevWeaponTabType> RoleIdToWeaponTabTypeMap = new Dictionary<int, ERoleDevWeaponTabType>();

	private readonly Dictionary<int, int> RoleIdToRecommendPlanIdMap = new Dictionary<int, int>();

	public List<RoleDataBase> RoleDataList => RoleDataListInternal;

	public RoleDevRoleViewItemDataBase? RoleDevRoleViewItemData => RoleDevRoleViewItemDataInternal;

	public RoleDevWeaponViewItemDataBase? RoleDevWeaponViewItemData => RoleDevWeaponViewItemDataInternal;

	public RoleDevPhantomViewItemDataBase? RoleDevPhantomViewItemData => RoleDevPhantomViewItemDataInternal;

	public RoleDevSkillViewItemDataBase? RoleDevSkillViewItemData => RoleDevSkillViewItemDataInternal;

	public List<RoleDisplayModelBase> HotRoleDataList => HotRoleDataListInternal;

	public void InitHotRoleDataList()
	{
		HotRoleDataListInternal.Clear();
		IReadOnlyList<IRoleDevProsConfig> allRoleDevProsListConfig = RoleDevConfig.Instance.GetAllRoleDevProsListConfig();
		foreach (IRoleDevProsConfig item in allRoleDevProsListConfig)
		{
			if (item.TypeId != 6 && item.TypeId != 0)
			{
				RoleDevUtils.IsProspectTimeValid(item.Id);
				RoleDevUtils.IsGachaValid(item.GachaId);
			}
		}
		List<int> list = new List<int>();
		foreach (IRoleDevProsConfig item2 in allRoleDevProsListConfig)
		{
			if (item2.TypeId != 6 && item2.TypeId != 0)
			{
				bool flag = RoleDevUtils.IsProspectTimeValid(item2.Id);
				bool flag2 = RoleDevUtils.IsGachaValid(item2.GachaId);
				if (flag | flag2)
				{
					list.Add(item2.Id);
				}
			}
		}
		List<RoleDisplayModelBase> list2 = new List<RoleDisplayModelBase>();
		foreach (int item3 in list)
		{
			list2.Add(RoleDisplayModelFactory.Instance.BuildRoleDisplayModel(item3));
		}
		HotRoleDataListInternal.AddRange(list2);
		SortRoleDisplayModelList();
	}

	private void SortRoleDisplayModelList()
	{
		HotRoleDataListInternal.Sort((RoleDisplayModelBase a, RoleDisplayModelBase b) => GetSortId(a) - GetSortId(b));
		static int GetSortId(RoleDisplayModelBase item)
		{
			return RoleDevConfig.Instance.GetRoleDevProsListConfig(item.Id)?.SortId ?? int.MaxValue;
		}
	}

	public void SetRoleDataList(List<RoleDataBase> dataList)
	{
		RoleDataListInternal = dataList;
	}

	public void InitAllDevItemDataByRoleId(int roleId)
	{
		RoleDevRoleViewItemDataInternal = RoleDevRoleViewItemDataFactory.Create(roleId);
		RoleDevWeaponViewItemDataInternal = RoleDevWeaponViewItemDataFactory.Create(roleId, this);
		RoleDevSkillViewItemDataInternal = RoleDevSkillViewItemDataFactory.Create(roleId, this);
		RoleDevPhantomViewItemDataInternal = RoleDevPhantomViewItemDataFactory.Create(roleId, this);
		CreatedRoleIdSet.Add(roleId);
	}

	public bool GetRoleSkillPlanState(int roleId)
	{
		if (RoleIdToSkillPlanStateMap.TryGetValue(roleId, out var value))
		{
			return value;
		}
		return RoleDevUtils.GetDefaultSkillPlanByRoleId(roleId);
	}

	public void SetRoleSkillPlanState(int roleId, bool isPerfectPlan)
	{
		RoleIdToSkillPlanStateMap[roleId] = isPerfectPlan;
	}

	public ERoleDevWeaponTabType GetRoleWeaponTabType(int roleId)
	{
		if (RoleIdToWeaponTabTypeMap.TryGetValue(roleId, out var value))
		{
			return value;
		}
		return ERoleDevWeaponTabType.None;
	}

	public void SetRoleWeaponTabType(int roleId, ERoleDevWeaponTabType weaponTabType)
	{
		RoleIdToWeaponTabTypeMap[roleId] = weaponTabType;
	}

	public int GetRoleRecommendPlanId(int roleId)
	{
		if (RoleIdToRecommendPlanIdMap.TryGetValue(roleId, out var value))
		{
			return value;
		}
		return 0;
	}

	public void SetRoleRecommendPlanId(int roleId, int recommendPlanId)
	{
		RoleIdToRecommendPlanIdMap[roleId] = recommendPlanId;
	}

	public bool CheckRoleIdIsCreated(int roleId)
	{
		return CreatedRoleIdSet.Contains(roleId);
	}
}
