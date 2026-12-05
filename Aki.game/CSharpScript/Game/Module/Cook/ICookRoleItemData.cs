namespace CSharpScript.Game.Module.Cook;

public interface ICookRoleItemData
{
	int RoleId { get; set; }

	string RoleName { get; set; }

	string RoleIcon { get; set; }

	bool IsBuff { get; set; }

	int ItemId { get; set; }
}
