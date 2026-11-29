using CSharpScript.Game.Input;

public class CheckKeyCondition : IBaseCheckConditionInfo, ICheckKeyCondition
{
	public EInputAction ActionKey { get; set; }

	public EComboKeyType ActionType { get; set; }

	public float? HoldTime { get; set; }
}
