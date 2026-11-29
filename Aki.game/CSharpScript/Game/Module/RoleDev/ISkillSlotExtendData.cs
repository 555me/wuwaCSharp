namespace CSharpScript.Game.Module.RoleDev;

public interface ISkillSlotExtendData
{
	int RoleId { get; set; }

	int SkillNodeId { get; set; }

	int IconId { get; set; }

	int CurrentLevel { get; set; }

	int NormalTargetLevel { get; set; }

	int PerfectTargetLevel { get; set; }

	ESkillType SkillType { get; set; }

	int NodeIndex { get; set; }
}
