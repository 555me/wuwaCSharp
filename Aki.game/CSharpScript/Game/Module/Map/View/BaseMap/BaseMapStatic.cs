using System;

namespace CSharpScript.Game.Module.Map.View.BaseMap;

public class BaseMapStatic : Singleton
{
	public int MapMaterialVersion = 2;

	private static BaseMapStatic? _instance;

	public static BaseMapStatic Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new BaseMapStatic();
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
		BaseMapStatic? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static BaseMapStatic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
