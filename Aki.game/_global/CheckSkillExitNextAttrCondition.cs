public class CheckSkillExitNextAttrCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.NextAttrEnd;

	public CheckSkillExitNextAttrCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		FailType = EComboTeachingFailCondition.NextAttrEnd;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		if (ComboTeachingModel.Instance.UseSkillId == ComboTeachingModel.Instance.NextAttrSkillId && !ComboTeachingModel.Instance.NextAttr && ComboTeachingModel.Instance.PreNextAttr)
		{
			return true;
		}
		return false;
	}
}
