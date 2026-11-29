public class CheckNotInSkillCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.InSkillChecker;

	public CheckNotInSkillCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		FailType = EComboTeachingFailCondition.InSkillChecker;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		return !(BaseCheckCondition.GetPlayerComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) ?? false);
	}
}
