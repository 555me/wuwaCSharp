namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomConfigSkillData : ITowerDefensePhantomConfigSkillData
{
	public string Name { get; set; }

	public string Description { get; set; }

	public string UnlockDescription { get; set; }

	public double? ExpThreshold { get; set; }

	public int PhantomSkill { get; set; }
}
