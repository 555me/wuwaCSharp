public class CheckIsInJumpCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.NotInJump;

	public CheckIsInJumpCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		FailType = EComboTeachingFailCondition.NotInJump;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		BaseTagComponent? playerComponent = BaseCheckCondition.GetPlayerComponent<BaseTagComponent>();
		bool flag = ComboTeachingModel.Instance.BeforeJumpTime > 0f;
		bool? flag2 = playerComponent?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]);
		if (!flag)
		{
			return flag2 == true;
		}
		return false;
	}
}
