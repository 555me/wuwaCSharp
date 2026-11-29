using System;
using System.Collections.Generic;

public class DangoManager : Singleton
{
	private readonly Dictionary<int, DangoData> DangoDataMap = new Dictionary<int, DangoData>();

	private static DangoManager? _instance;

	public static DangoManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new DangoManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public DangoData GetDangoData(int id)
	{
		if (!DangoDataMap.TryGetValue(id, out DangoData value))
		{
			value = DangoData.Create(id);
			DangoDataMap[id] = value;
		}
		return value;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		DangoManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static DangoManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
