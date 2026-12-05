using System.Collections.Generic;

namespace CSharpScript.Game.Input.InputActionLogic;

public class InputActionLogicFactory
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EInputAction, InputActionLogicBase> InputActionLogicMap = new Dictionary<EInputAction, InputActionLogicBase>();

	public static void Initialize()
	{
		InputActionLogicMap.Clear();
		InputActionLogicMap[EInputAction.跳跃] = new JumpInputActionLogic();
		InputActionLogicMap[EInputAction.闪避] = new DodgeInputActionLogic();
	}

	public static InputActionLogicBase? GetInputActionLogic(EInputAction action)
	{
		if (InputActionLogicMap.TryGetValue(action, out InputActionLogicBase value))
		{
			return value;
		}
		return null;
	}
}
