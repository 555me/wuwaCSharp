using CSharpScript.Game.Input;

public interface ICheckKeyCondition : IBaseCheckConditionInfo
{
	EInputAction ActionKey { get; set; }

	EComboKeyType ActionType { get; set; }

	float? HoldTime { get; set; }
}
