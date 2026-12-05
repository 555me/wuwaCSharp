using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using FilterDefine;

[Model(0)]
public class FilterModel : ModelBase
{
	private readonly Dictionary<int, FilterResultData> FilterResultDataMap = new Dictionary<int, FilterResultData>();

	private readonly FilterLogic FilterLogic = new FilterLogic();

	private static FilterModel? _Instance;

	public static FilterModel Instance => _Instance;

	public void SetFilterResultData(FilterResultData viewData)
	{
		FilterResultDataMap[viewData.UniqueId] = viewData;
	}

	public void DeleteFilterResultData(int uniqueId)
	{
		if (uniqueId != -1)
		{
			FilterResultDataMap.Remove(uniqueId);
		}
	}

	public FilterResultData? GetFilterResultData(int uniqueId)
	{
		if (uniqueId == -1)
		{
			return null;
		}
		FilterResultDataMap.TryGetValue(uniqueId, out FilterResultData value);
		return value;
	}

	public void ClearData(int uniqueId)
	{
		if (uniqueId != -1 && FilterResultDataMap.TryGetValue(uniqueId, out FilterResultData value))
		{
			value?.ClearSelectRuleData();
		}
	}

	public List<T> GetFilterList<T>(List<T> dataList, int filterId, Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> ruleData)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(filterId);
		Filter value = filterConfig.Value;
		EFilterDataType dataType = (EFilterDataType)value.DataType;
		value = filterConfig.Value;
		bool isSupportSelectAll = value.IsSupportSelectAll;
		value = filterConfig.Value;
		bool isSelectAllUnion = value.IsSelectAllUnion;
		return FilterLogic.GetFilterList(dataList, dataType, isSupportSelectAll, isSelectAllUnion, ruleData);
	}

	public Func<int[], FilterItemData[]> GetFilterDataFuncByFilterType(FilterDefine.EFilterType filterType)
	{
		return FilterLogic.GetDataFuncByType(filterType);
	}

	public List<FilterItemData>? GetFilterItemDataList(int ruleId, int configId)
	{
		return FilterLogic.GetFilterItemDataList(ruleId, configId);
	}

	public FilterStorageData? GetFilterConfigData(EFilterSortConfigId saveConfigId, int groupId, string extraParam)
	{
		if (!SortConfig.Instance.IsConfigSortSave(saveConfigId, groupId))
		{
			return null;
		}
		string configSortFormatId = SortConfig.Instance.GetConfigSortFormatId(saveConfigId, groupId, extraParam);
		Dictionary<string, FilterStorageData> player = LocalStorage.GetPlayer<Dictionary<string, FilterStorageData>>(ELocalStoragePlayerKey.FilterConfig);
		if (player != null && player.TryGetValue(configSortFormatId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetFilterConfigData(EFilterSortConfigId saveConfigId, int groupId, FilterStorageData data, string extraParam)
	{
		if (SortConfig.Instance.IsConfigSortSave(saveConfigId, groupId))
		{
			string configSortFormatId = SortConfig.Instance.GetConfigSortFormatId(saveConfigId, groupId, extraParam);
			Dictionary<string, FilterStorageData> dictionary = LocalStorage.GetPlayer<Dictionary<string, FilterStorageData>>(ELocalStoragePlayerKey.FilterConfig);
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, FilterStorageData>();
			}
			dictionary[configSortFormatId] = data;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.FilterConfig, dictionary);
		}
	}

	public void ClearFilterConfigData(EFilterSortConfigId saveConfigId, int groupId, string extraParam)
	{
		if (SortConfig.Instance.IsConfigSortSave(saveConfigId, groupId))
		{
			string configSortFormatId = SortConfig.Instance.GetConfigSortFormatId(saveConfigId, groupId, extraParam);
			Dictionary<string, FilterStorageData> player = LocalStorage.GetPlayer<Dictionary<string, FilterStorageData>>(ELocalStoragePlayerKey.FilterConfig);
			if (player != null)
			{
				player.Remove(configSortFormatId);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.FilterConfig, player);
			}
		}
	}

	public static FilterModel GetOrCreateInstance()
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
		_Instance = new FilterModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FilterModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
