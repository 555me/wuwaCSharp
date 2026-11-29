using System;
using System.Collections.Generic;

[Model(0)]
public class RoleSelectModel : ModelBase
{
	public readonly HashSet<int> SelectedRoleSet = new HashSet<int>();

	public readonly Dictionary<int, RoleDataBase> RoleIndexMap = new Dictionary<int, RoleDataBase>();

	private static RoleSelectModel? _Instance;

	public static RoleSelectModel Instance => _Instance;

	public int GetRoleIndex(int roleConfigId)
	{
		foreach (KeyValuePair<int, RoleDataBase> item in RoleIndexMap)
		{
			if (item.Value.GetDataId() == roleConfigId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void ClearData()
	{
		SelectedRoleSet.Clear();
		RoleIndexMap.Clear();
	}

	public static RoleSelectModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RoleSelectModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleSelectModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
