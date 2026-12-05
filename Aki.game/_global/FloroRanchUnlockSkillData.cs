public class FloroRanchUnlockSkillData : FloroRanchUnlockDataBase
{
	private FloroRanchSkillData SkillData;

	public FloroRanchUnlockSkillData(int id, bool isUnLock, int conditionId)
		: base(id, isUnLock, conditionId, EFloroRanchCardType.Skill)
	{
	}

	public void SetSkillData(FloroRanchSkillData skillData)
	{
		SkillData = skillData;
	}

	public FloroRanchSkillData GetSkillData()
	{
		return SkillData;
	}

	protected string GetConditionText()
	{
		return LevelGeneralCommons.GetConditionGroupHintText(ConditionId) ?? "";
	}
}
