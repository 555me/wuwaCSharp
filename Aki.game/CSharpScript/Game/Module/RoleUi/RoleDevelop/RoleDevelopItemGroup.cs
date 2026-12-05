using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopItemGroup : IRoleDevelopItemGroup
{
	public EItemMaterialType Type { get; set; }

	public List<RoleDevelopNeedItem> Items { get; set; }
}
