using CSharpScript.Game.Module.RoleUi.RoleSkill;
using CSharpScript.Game.Ui;

public class RoleSkillTreeInfoViewData : UiPopViewData, IRoleSkillTreeInfoItemData
{
	public RoleViewAgent? RoleViewAgent;

	public int RoleId { get; set; }

	public int SkillNodeId { get; set; }
}
