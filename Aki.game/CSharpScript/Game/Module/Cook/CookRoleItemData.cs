namespace CSharpScript.Game.Module.Cook;

public class CookRoleItemData : ICookRoleItemData
{
	public int RoleId { get; set; }

	public string RoleName { get; set; }

	public string RoleIcon { get; set; }

	public bool IsBuff { get; set; }

	public int ItemId { get; set; }
}
