using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

public class CharacterAnimOptimizationSetting : Singleton
{
	public readonly EVisibilityBasedAnimTickOption[] DisableAnimOptimizationTypeDefines;

	private static CharacterAnimOptimizationSetting? _instance;

	public static CharacterAnimOptimizationSetting Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CharacterAnimOptimizationSetting();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CharacterAnimOptimizationSetting? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CharacterAnimOptimizationSetting()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public CharacterAnimOptimizationSetting()
	{
		EVisibilityBasedAnimTickOption[] array = new EVisibilityBasedAnimTickOption[10];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.DA52E65D1DB0E4E74C2599646907B11DBF3257742E083DB0FC67F24824D0A3E0));
		DisableAnimOptimizationTypeDefines = array;
		((Singleton)this)._002Ector();
	}
}
