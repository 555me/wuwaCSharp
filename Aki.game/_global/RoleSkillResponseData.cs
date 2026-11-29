public class RoleSkillResponseData
{
	private SkillEffect? SkillEffectList;

	private SkillEffect? NextSkillEffectList;

	private int SkillId;

	public void UpdateRoleSkillViewResponse(SkillEffect? skillEffectList, SkillEffect? nextSkillEffectList, int skillId)
	{
		SkillEffectList = skillEffectList;
		NextSkillEffectList = nextSkillEffectList;
		SkillId = skillId;
	}

	public int GetSkillId()
	{
		return SkillId;
	}

	public SkillEffect? GetSkillEffect()
	{
		return SkillEffectList;
	}

	public SkillEffect? GetNextLevelSkillEffect()
	{
		return NextSkillEffectList;
	}
}
