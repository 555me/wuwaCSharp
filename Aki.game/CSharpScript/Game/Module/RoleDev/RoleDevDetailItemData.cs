using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public class RoleDevDetailItemData : IRoleDevDetailItemData
{
	public int RoleId { get; set; }

	public ERoleDevMainPage MainPage { get; set; }

	public ERoleDevSubPageButton ButtonType { get; set; }

	public string Title { get; set; }

	public int ItemGroupId { get; set; }

	public List<IItemMaterial> ItemGroup { get; set; }
}
