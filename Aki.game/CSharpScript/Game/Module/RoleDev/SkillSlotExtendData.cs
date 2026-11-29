namespace CSharpScript.Game.Module.RoleDev;

public class SkillSlotExtendData : ISkillSlotExtendData
{
	public int RoleId { get; set; }

	public int SkillNodeId { get; set; }

	public int IconId { get; set; }

	public int CurrentLevel { get; set; }

	public int NormalTargetLevel { get; set; }

	public int PerfectTargetLevel { get; set; }

	public ESkillType SkillType { get; set; }

	public int NodeIndex { get; set; }
}
