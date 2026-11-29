using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf.Collections;

[Model(0)]
public class RoleFavorConditionModel : ModelBase
{
	private readonly Dictionary<int, Dictionary<EFavorContentType, Dictionary<int, List<int>>>> RoleFavorConditionMap = new Dictionary<int, Dictionary<EFavorContentType, Dictionary<int, List<int>>>>();

	private static RoleFavorConditionModel? _Instance;

	public static RoleFavorConditionModel Instance => _Instance;

	public void UpdateRoleFavorCondition(int roleId, ConditionInfo conditionInfo)
	{
		if (!RoleFavorConditionMap.TryGetValue(roleId, out Dictionary<EFavorContentType, Dictionary<int, List<int>>> value))
		{
			value = new Dictionary<EFavorContentType, Dictionary<int, List<int>>>();
		}
		foreach (KeyValuePair<int, ConditionItem> item2 in conditionInfo.FinishConditionMap)
		{
			EFavorContentType key = (EFavorContentType)item2.Key;
			MapField<int, ItemFinishList> itemFinishMap = item2.Value.ItemFinishMap;
			if (!value.TryGetValue(key, out var value2))
			{
				value2 = new Dictionary<int, List<int>>();
			}
			foreach (KeyValuePair<int, ItemFinishList> item3 in itemFinishMap)
			{
				int key2 = item3.Key;
				RepeatedField<int> conditionIdList = item3.Value.ConditionIdList;
				if (!value2.TryGetValue(key2, out var value3))
				{
					value3 = new List<int>();
				}
				int count = conditionIdList.Count;
				for (int i = 0; i < count; i++)
				{
					int item = conditionIdList[i];
					value3.Add(item);
				}
				value2[key2] = value3;
			}
			value[key] = value2;
		}
		RoleFavorConditionMap[roleId] = value;
	}

	public bool IsConditionFinish(int roleId, EFavorContentType type, int id, int conditionId)
	{
		if (!RoleFavorConditionMap.TryGetValue(roleId, out Dictionary<EFavorContentType, Dictionary<int, List<int>>> value))
		{
			return false;
		}
		if (!value.TryGetValue(type, out var value2))
		{
			return false;
		}
		if (!value2.TryGetValue(id, out var value3))
		{
			return false;
		}
		int count = value3.Count;
		for (int i = 0; i < count; i++)
		{
			if (value3[i] == conditionId)
			{
				return true;
			}
		}
		return false;
	}

	public static RoleFavorConditionModel GetOrCreateInstance()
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
		_Instance = new RoleFavorConditionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleFavorConditionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
