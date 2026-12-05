public abstract class CodeSkillBase
{
	protected readonly SpecialSkillBase SpecialSkill;

	protected Entity Entity => SpecialSkill.GetOwnerEntity();

	protected BaseSkillComponent SkillComp => SpecialSkill.GetSkillComp();

	protected CodeSkillBase(SpecialSkillBase specialSkill)
	{
		SpecialSkill = specialSkill;
	}

	public virtual void OnBegin(Skill skill)
	{
	}

	public virtual void OnTick(float delta, Skill skill)
	{
	}

	public virtual void OnEnd(Skill skill)
	{
	}

	public virtual void OnInterrupt(Skill skill)
	{
	}

	protected void EndSelf(Skill skill)
	{
		SkillComp.DoSkillEnd(skill);
	}
}
