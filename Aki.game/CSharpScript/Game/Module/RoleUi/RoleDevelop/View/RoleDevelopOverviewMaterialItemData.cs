using System;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopOverviewMaterialItemData : IRoleDevelopOverviewMaterialItemData
{
	public RoleDevelopItemGroup GroupItem { get; set; }

	public Action<RoleDevelopItemGroup> JumpCallback { get; set; }
}
