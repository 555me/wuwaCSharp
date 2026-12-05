using System;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public interface IRoleDevelopOverviewMaterialItemData
{
	RoleDevelopItemGroup GroupItem { get; set; }

	Action<RoleDevelopItemGroup> JumpCallback { get; set; }
}
