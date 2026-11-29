using System;

namespace CSharpScript.Game.Ui;

public class ComponentActionId : Singleton
{
	public int SelfIncrementId;

	private static ComponentActionId? _instance;

	public static ComponentActionId Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ComponentActionId();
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
		ComponentActionId? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ComponentActionId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
