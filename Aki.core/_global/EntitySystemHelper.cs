using System;

public class EntitySystemHelper : Singleton
{
	public bool IsSortDirty;

	public bool IsFilterDirty;

	public int SortedFrame = -1;

	private static EntitySystemHelper? _instance;

	public static EntitySystemHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EntitySystemHelper();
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
		EntitySystemHelper? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EntitySystemHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
