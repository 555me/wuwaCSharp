using System;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public interface IRoleDevelopProjectMaterialItemData
{
	RoleDevelopItemGroup GroupItem { get; set; }

	Action<RoleDevelopItemGroup> JumpCallback { get; set; }

	int? LogRoleId { get; set; }

	ERoleDevelopCategoryType? LogMainPage { get; set; }

	ERoleDevelopLogSubPage? LogSubPage { get; set; }
}
