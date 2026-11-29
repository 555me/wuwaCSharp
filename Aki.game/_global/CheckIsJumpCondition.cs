public class CheckIsJumpCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.Jump;

	public CheckIsJumpCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		SuccessType = EComboTeachingSuccessCondition.Jump;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		return BaseCheckCondition.GetPlayerComponent<CharacterMoveComponent>()?.IsJump ?? false;
	}
}
