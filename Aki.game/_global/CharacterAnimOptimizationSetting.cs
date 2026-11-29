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
		EVisibilityBasedAnimTickOption[] array = new EVisibilityBasedAnimTickOption[9];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.D2DCD027297326BE5922C0FDABEA867C1FD485C387D3D910C582B914204C7DAB));
		DisableAnimOptimizationTypeDefines = array;
		((Singleton)this)._002Ector();
	}
}
