namespace CSharpScript.Game.Module.Manufacture.Common;

public class ICommonRoleItemData
{
	public int RoleId { get; set; }

	public string RoleName { get; set; } = string.Empty;

	public string RoleIcon { get; set; } = string.Empty;

	public bool IsBuff { get; set; }

	public int ItemId { get; set; }
}
