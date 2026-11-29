using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class MenuDetailPopData
{
	public string Title = "";

	public string Description = "";

	public bool IsMulti;

	public List<MenuDetailPopItemData> ItemList = new List<MenuDetailPopItemData>();
}
