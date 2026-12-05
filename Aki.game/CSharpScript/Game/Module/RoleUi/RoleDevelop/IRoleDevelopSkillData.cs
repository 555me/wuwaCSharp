namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevelopSkillData
{
	int RoleId { get; set; }

	int SkillNodeId { get; set; }

	int CurrentLevel { get; set; }

	int TargetLevel { get; set; }

	int Index { get; set; }
}
