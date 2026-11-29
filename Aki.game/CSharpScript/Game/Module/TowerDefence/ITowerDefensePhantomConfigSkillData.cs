namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePhantomConfigSkillData
{
	string Name { get; set; }

	string Description { get; set; }

	string UnlockDescription { get; set; }

	double? ExpThreshold { get; set; }

	int PhantomSkill { get; set; }
}
