using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

public abstract class RoleDevelopProjectBaseData
{
	protected int Id;

	protected RoleDevelopRoleBaseData DevelopRoleData;

	public RoleDevelopProjectBaseData(int id, RoleDevelopRoleBaseData developRoleData)
	{
		Id = id;
		DevelopRoleData = developRoleData;
	}

	public int GetId()
	{
		return Id;
	}

	protected List<ISelectedData> GetSortedRoleExpItemList()
	{
		List<ISelectedData> list = new List<ISelectedData>(RoleModel.Instance.GetExpItemInInventory());
		list.Sort((ISelectedData a, ISelectedData b) =>
		{
			ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ItemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.ItemId);
			return (itemConfigData?.QualityId ?? 0) - (itemConfigData2?.QualityId ?? 0);
		});
		return list;
	}

	protected List<ISelectedData> GetSortedWeaponExpItemList()
	{
		List<ISelectedData> expItemInInventory = WeaponModel.Instance.GetExpItemInInventory();
		expItemInInventory.Sort((ISelectedData a, ISelectedData b) =>
		{
			ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ItemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.ItemId);
			return (itemConfigData?.QualityId ?? 0) - (itemConfigData2?.QualityId ?? 0);
		});
		return expItemInInventory;
	}

	protected bool IsShouldSkipItem(int itemId)
	{
		return itemId == 2;
	}

	protected void HandleItemJumpCallback(RoleDevelopItemGroup groupItem)
	{
		RoleDevelopUtil.HandleItemJump(Id, groupItem);
	}

	public abstract ERoleDevelopRoleType GetRoleType();

	public abstract int GetRoleTargetLevel();

	public abstract int GetRoleUpgradeExp();

	public abstract List<RoleDevelopNeedItem> GetRoleUpgradeNeedItems();

	public abstract List<RoleDevelopNeedItem> GetRoleBreachNeedItems();

	public abstract List<RoleDevelopNeedItem> GetRoleDevelopNeedItems();

	public abstract List<RoleDevelopProjectMaterialItemData> GetRoleDevelopProjectViewItems();

	public abstract int GetWeaponType();

	public abstract int GetWeaponTargetLevel();

	public abstract int GetWeaponUpgradeExp();

	public abstract List<RoleDevelopNeedItem> GetWeaponUpgradeNeedItems();

	public abstract List<RoleDevelopNeedItem> GetWeaponBreachNeedItems();

	public abstract List<RoleDevelopProjectMaterialItemData> GetWeaponDevelopProjectViewItems();

	public abstract List<RoleDevelopSkillData> GetSkillDevelopData();

	public abstract bool IsSkillPlanFinished();

	public abstract List<RoleDevelopNeedItem> GetSkillPlanNeedItems();

	public abstract List<RoleDevelopProjectMaterialItemData> GetSkillDevelopProjectViewItems();

	public abstract bool IsShowUpgradeHint(ERoleDevelopCategoryType categoryType);

	public abstract bool IsShowFinishHint(ERoleDevelopCategoryType categoryType);

	public abstract bool IsShowCanImproveHint(ERoleDevelopCategoryType categoryType);

	public abstract bool IsRoleDevelopFinished();

	public abstract bool IsWeaponDevelopFinished();

	public abstract bool IsRoleReachTargetLevel();

	public abstract bool IsRoleReachBreachLevel();

	public abstract bool IsWeaponReachTargetLevel();

	public abstract bool IsWeaponReachBreachLevel();
}
