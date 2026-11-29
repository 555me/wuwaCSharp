using CSharpScript.Game.Module.Battle;

namespace CSharpScript.Game.Module.SkillButtonUi;

public interface ISkillButtonUiEventInterface
{
	void EquipExplorePhantomSkill()
	{
	}

	void SkillCountChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
	}

	void SkillRemainCdChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
	}
}
