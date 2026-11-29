using System;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectMaterialItemData : IRoleDevelopProjectMaterialItemData
{
	public RoleDevelopItemGroup GroupItem { get; set; }

	public Action<RoleDevelopItemGroup> JumpCallback { get; set; }

	public int? LogRoleId { get; set; }

	public ERoleDevelopCategoryType? LogMainPage { get; set; }

	public ERoleDevelopLogSubPage? LogSubPage { get; set; }
}
