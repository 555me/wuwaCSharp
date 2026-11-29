using System.Collections.Generic;
using CSharpScript.Game.Module.Util;

public class RoleHandBookSelectionComponent
{
	protected GenericScrollView<RoleHandBookSelectionItem>? RoleScroll;

	protected RoleHandBookItem? RoleHandBookItem;

	public void UpdateRoleHandBookItem(int id)
	{
	}

	public int GetCurSelectRoleId()
	{
		return 0;
	}

	public IReadOnlyDictionary<object, RoleHandBookSelectionItem> GetAllRoleItemMap()
	{
		return RoleScroll.GetScrollItemMap();
	}

	public void UpdateComponent(RoleDataBase[] roleList)
	{
	}

	protected void RefreshRoleItem(RoleDataBase[] roleList)
	{
	}

	public void UpdateItemByRoleId(int roleId)
	{
		if (GetAllRoleItemMap().TryGetValue(roleId, out RoleHandBookSelectionItem value))
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
			value.UpdateItem(roleDataById);
		}
	}

	public void PlaySequence()
	{
		if (RoleHandBookItem != null)
		{
			RoleHandBookItem.PlaySequence();
		}
	}

	protected void OnBeforeDestroy()
	{
	}
}
