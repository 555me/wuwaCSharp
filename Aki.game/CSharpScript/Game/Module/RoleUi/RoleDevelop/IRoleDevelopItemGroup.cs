using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevelopItemGroup
{
	EItemMaterialType Type { get; set; }

	List<RoleDevelopNeedItem> Items { get; set; }
}
