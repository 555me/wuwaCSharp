using System;

namespace CSharpScript.Game.Module.Map.View.BaseMap;

public class MiniMapStatic : Singleton
{
	public int MapMaterialVersion = 2;

	private static MiniMapStatic? _instance;

	public static MiniMapStatic Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MiniMapStatic();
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
		MiniMapStatic? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MiniMapStatic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
