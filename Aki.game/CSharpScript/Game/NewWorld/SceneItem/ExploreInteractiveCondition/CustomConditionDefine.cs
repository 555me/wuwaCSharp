using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.ExploreInteractiveCondition;

public class CustomConditionDefine : IStaticVariableResetter
{
	public enum ECustomConditionType
	{
		QuantumDiffusion
	}

	private static Dictionary<ECustomConditionType, Func<Action<bool>, CustomConditionListener>>? _customConditionMap;

	public static CustomConditionListener CreateConditionListener(ECustomConditionType type, Action<bool> onConditionChange)
	{
		return _customConditionMap[type](onConditionChange);
	}

	static CustomConditionDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_customConditionMap = new Dictionary<ECustomConditionType, Func<Action<bool>, CustomConditionListener>> { 
		{
			ECustomConditionType.QuantumDiffusion,
			(Action<bool> onConditionChange) => new QuantumDiffusionConditionListener(onConditionChange)
		} };
	}

	public static void ResetStaticDefaultValue()
	{
		_customConditionMap = null;
	}
}
