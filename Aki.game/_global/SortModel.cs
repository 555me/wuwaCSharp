using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;

[Model(0)]
public class SortModel : ModelBase
{
	private readonly Dictionary<int, SortResultData> SortResultDataMap;

	private readonly SortLogic SortLogic;

	private static SortModel? _Instance;

	public static SortModel Instance => _Instance;

	public SortModel()
	{
		SortResultDataMap = new Dictionary<int, SortResultData>();
		SortLogic = new SortLogic();
	}

	public void SetSortResultData(SortResultData viewData)
	{
		if (SortResultDataMap.TryGetValue(viewData.UniqueId, out SortResultData _))
		{
			SortResultDataMap[viewData.UniqueId] = viewData;
		}
		else
		{
			SortResultDataMap.Add(viewData.UniqueId, viewData);
		}
	}

	public void DeleteSortResultData(int uniqueId)
	{
		if (uniqueId != -1)
		{
			SortResultDataMap.Remove(uniqueId);
		}
	}

	public SortResultData? GetSortResultData(int uniqueId)
	{
		if (uniqueId == -1)
		{
			return null;
		}
		if (SortResultDataMap.TryGetValue(uniqueId, out SortResultData value))
		{
			return value;
		}
		return null;
	}

	public void SortDataList<T>(List<T> dataList, int config, SortResultData resultData, params object[] parameters)
	{
		SortLogic.SortDataList(dataList, config, resultData, parameters);
	}

	public void SortDataByData<T>(List<T> dataList, ESortDataType dataType, HashSet<int> ruleIdSet, bool isAscending)
	{
		SortLogic.SortDataByData(dataList, dataType, ruleIdSet, isAscending);
	}

	public SortStorageData? GetSortConfigData(EFilterSortConfigId saveConfigId, int groupId, string extraParam)
	{
		if (!SortConfig.Instance.IsConfigSortSave(saveConfigId, groupId))
		{
			return null;
		}
		string configSortFormatId = SortConfig.Instance.GetConfigSortFormatId(saveConfigId, groupId, extraParam);
		Dictionary<string, SortStorageData> player = LocalStorage.GetPlayer<Dictionary<string, SortStorageData>>(ELocalStoragePlayerKey.SortConfig);
		if (player != null && player.TryGetValue(configSortFormatId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetSortConfigData(EFilterSortConfigId saveConfigId, int groupId, SortStorageData data, string extraParam)
	{
		if (SortConfig.Instance.IsConfigSortSave(saveConfigId, groupId))
		{
			string configSortFormatId = SortConfig.Instance.GetConfigSortFormatId(saveConfigId, groupId, extraParam);
			Dictionary<string, SortStorageData> dictionary = LocalStorage.GetPlayer<Dictionary<string, SortStorageData>>(ELocalStoragePlayerKey.SortConfig);
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, SortStorageData>();
			}
			if (dictionary.TryGetValue(configSortFormatId, out var _))
			{
				dictionary[configSortFormatId] = data;
			}
			else
			{
				dictionary.Add(configSortFormatId, data);
			}
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SortConfig, dictionary);
		}
	}

	public void ClearSortConfigData(EFilterSortConfigId saveConfigId, int groupId, string extraParam)
	{
		if (SortConfig.Instance.IsConfigSortSave(saveConfigId, groupId))
		{
			string configSortFormatId = SortConfig.Instance.GetConfigSortFormatId(saveConfigId, groupId, extraParam);
			Dictionary<string, SortStorageData> player = LocalStorage.GetPlayer<Dictionary<string, SortStorageData>>(ELocalStoragePlayerKey.SortConfig);
			if (player != null)
			{
				player.Remove(configSortFormatId);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.SortConfig, player);
			}
		}
	}

	public static SortModel GetOrCreateInstance()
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
		_Instance = new SortModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SortModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
