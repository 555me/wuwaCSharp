using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public interface IRoleDevDetailItemData
{
	int RoleId { get; set; }

	ERoleDevMainPage MainPage { get; set; }

	ERoleDevSubPageButton ButtonType { get; set; }

	string Title { get; set; }

	int ItemGroupId { get; set; }

	List<IItemMaterial> ItemGroup { get; set; }
}
