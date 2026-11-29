namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopNeedItem : IRoleDevelopNeedItem
{
	public int ItemId { get; set; }

	public int Count { get; set; }

	public EItemMaterialType? Type { get; set; }
}
