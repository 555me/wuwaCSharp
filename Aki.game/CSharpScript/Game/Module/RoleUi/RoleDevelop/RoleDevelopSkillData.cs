namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopSkillData : IRoleDevelopSkillData
{
	public int RoleId { get; set; }

	public int SkillNodeId { get; set; }

	public int CurrentLevel { get; set; }

	public int TargetLevel { get; set; }

	public int Index { get; set; }
}
