namespace CSharpScript.Game.Module.RoleDev;

public class RoleDevSkillSlotItemData : IRoleDevSkillSlotItemData
{
	public int RoleId { get; set; }

	public int SkillNodeId { get; set; }

	public int CurrentLevel { get; set; }

	public int NormalTargetLevel { get; set; }

	public int PerfectTargetLevel { get; set; }
}
