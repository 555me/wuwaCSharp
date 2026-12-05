namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevProsSpecialGachaConfig(int TypeId, int GachaId) : IRoleDevProsSpecialGachaConfig
{
	public int TypeId { get; set; } = TypeId;

	public int GachaId { get; set; } = GachaId;
}
