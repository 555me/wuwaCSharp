namespace CSharpScript.Game.Module.RoleDev;

public interface IRoleDevSkillSlotItemData
{
	int RoleId { get; set; }

	int SkillNodeId { get; set; }

	int CurrentLevel { get; set; }

	int NormalTargetLevel { get; set; }

	int PerfectTargetLevel { get; set; }
}
