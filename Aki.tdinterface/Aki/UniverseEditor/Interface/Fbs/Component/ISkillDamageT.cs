namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISkillDamageT
{
	public int DefaultValue { get; set; }

	public int NormalAttack { get; set; }

	public int AccumulatorAttack { get; set; }

	public int SuperSkill { get; set; }

	public int QteAttack { get; set; }

	public int NormalSkill { get; set; }

	public int FightVersion { get; set; }

	public int ExploreVersion { get; set; }

	public int GearOrEnvironment { get; set; }

	public int DamageOverTime { get; set; }

	public ushort NullMask { get; set; }

	public ISkillDamageT()
	{
		DefaultValue = 0;
		NormalAttack = 0;
		AccumulatorAttack = 0;
		SuperSkill = 0;
		QteAttack = 0;
		NormalSkill = 0;
		FightVersion = 0;
		ExploreVersion = 0;
		GearOrEnvironment = 0;
		DamageOverTime = 0;
		NullMask = 0;
	}
}
