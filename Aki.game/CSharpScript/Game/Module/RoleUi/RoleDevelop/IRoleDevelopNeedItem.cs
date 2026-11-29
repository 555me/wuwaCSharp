namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevelopNeedItem
{
	int ItemId { get; set; }

	int Count { get; set; }

	EItemMaterialType? Type { get; set; }
}
