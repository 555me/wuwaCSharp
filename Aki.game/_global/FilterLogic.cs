using System;
using System.Collections;
using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class FilterLogic
{
	private readonly Dictionary<EFilterDataType, CommonFilter> DataMapInternal = new Dictionary<EFilterDataType, CommonFilter>
	{
		{
			EFilterDataType.Role,
			new RoleFilter()
		},
		{
			EFilterDataType.Phantom,
			new PhantomFilter()
		},
		{
			EFilterDataType.PhantomFetter,
			new PhantomFetterFilter()
		},
		{
			EFilterDataType.CalabashCollect,
			new CalabashCollectFilter()
		},
		{
			EFilterDataType.ItemData,
			new ItemFilter()
		},
		{
			EFilterDataType.MonsterDetect,
			new MonsterDetectFilter()
		},
		{
			EFilterDataType.SilentAreaDetect,
			new SilentAreaDetectFilter()
		},
		{
			EFilterDataType.DungeonDetect,
			new DungeonDetectFilter()
		},
		{
			EFilterDataType.Cook,
			new CookFilter()
		},
		{
			EFilterDataType.Reagent,
			new ComposeFilter()
		},
		{
			EFilterDataType.Structure,
			new ComposeFilter()
		},
		{
			EFilterDataType.InventoryItem,
			new InventoryFilter()
		},
		{
			EFilterDataType.VisionDestroy,
			new VisionDestroyFilter()
		},
		{
			EFilterDataType.VisionAssemble,
			new VisionAssembleFilter()
		},
		{
			EFilterDataType.FishingItem,
			new FishingItemFilter()
		},
		{
			EFilterDataType.EditFormationRole,
			new EditFormationRoleFilter()
		},
		{
			EFilterDataType.DangoAbyssPlugin,
			new DangoAbyssPluginFilter()
		},
		{
			EFilterDataType.MonsterHandBook,
			new MonsterHandBookFilter()
		},
		{
			EFilterDataType.WeaponHandBook,
			new WeaponHandBookFilter()
		},
		{
			EFilterDataType.WeaponSkinHandBook,
			new WeaponSkinHandBookFilter()
		},
		{
			EFilterDataType.PinballFormation,
			new PinballFormationFilter()
		},
		{
			EFilterDataType.PinballWeapon,
			new PinballWeaponFilter()
		},
		{
			EFilterDataType.PinballRoleSelect,
			new PinballRoleSelectFilter()
		},
		{
			EFilterDataType.DiceGameAssembly,
			new DiceGameAssemblyItemFilter()
		}
	};

	private readonly Dictionary<FilterDefine.EFilterType, Func<int[], FilterItemData[]>> FilterTypeMapInternal = new Dictionary<FilterDefine.EFilterType, Func<int[], FilterItemData[]>>
	{
		{
			FilterDefine.EFilterType.Element,
			FilterTypeFunctionLibrary.GetElementFilterData
		},
		{
			FilterDefine.EFilterType.Weapon,
			FilterTypeFunctionLibrary.GetWeaponFilterData
		},
		{
			FilterDefine.EFilterType.Phantom,
			FilterTypeFunctionLibrary.GetPhantomFilterData
		},
		{
			FilterDefine.EFilterType.PhantomFetter,
			FilterTypeFunctionLibrary.GetPhantomFilterData
		},
		{
			FilterDefine.EFilterType.MonsterDetect,
			FilterTypeFunctionLibrary.GetDetectFilterData
		},
		{
			FilterDefine.EFilterType.SilentAreaDetect,
			FilterTypeFunctionLibrary.GetDetectFilterData
		},
		{
			FilterDefine.EFilterType.DungeonDetect,
			FilterTypeFunctionLibrary.GetDetectFilterData
		},
		{
			FilterDefine.EFilterType.CookMenu,
			FilterTypeFunctionLibrary.GetCookMenuFilterData
		},
		{
			FilterDefine.EFilterType.CookType,
			FilterTypeFunctionLibrary.GetCookTypeFilterData
		},
		{
			FilterDefine.EFilterType.ComposeMenu,
			FilterTypeFunctionLibrary.GetComposeFilterData
		},
		{
			FilterDefine.EFilterType.ComposeStructureMenu,
			FilterTypeFunctionLibrary.GetComposeFilterData
		},
		{
			FilterDefine.EFilterType.PhantomRarity,
			FilterTypeFunctionLibrary.GetPhantomRarityFilterData
		},
		{
			FilterDefine.EFilterType.PhantomFettersEquip,
			FilterTypeFunctionLibrary.GetPhantomFettersEquipFilterData
		},
		{
			FilterDefine.EFilterType.PhantomFettersHas,
			FilterTypeFunctionLibrary.GetPhantomFettersHasFilterData
		},
		{
			FilterDefine.EFilterType.MonsterType,
			FilterTypeFunctionLibrary.GetDetectFilterData
		},
		{
			FilterDefine.EFilterType.VisionRarity1,
			FilterTypeFunctionLibrary.GetPhantomRarityZeroFilterData
		},
		{
			FilterDefine.EFilterType.VisionRarity2,
			FilterTypeFunctionLibrary.GetPhantomRarityOneFilterData
		},
		{
			FilterDefine.EFilterType.VisionRarity3,
			FilterTypeFunctionLibrary.GetPhantomRarityTwoFilterData
		},
		{
			FilterDefine.EFilterType.VisionRarity4,
			FilterTypeFunctionLibrary.GetPhantomRarityThreeFilterData
		},
		{
			FilterDefine.EFilterType.ItemQuality,
			FilterTypeFunctionLibrary.GetItemQualityFilterData
		},
		{
			FilterDefine.EFilterType.VisionDestroyCost,
			FilterTypeFunctionLibrary.GetVisionDestroyCostData
		},
		{
			FilterDefine.EFilterType.VisionDestroyQuality,
			FilterTypeFunctionLibrary.GetVisionDestroyQualityData
		},
		{
			FilterDefine.EFilterType.VisionDestroyFetterGroup,
			FilterTypeFunctionLibrary.GetVisionDestroyFetterGroupData
		},
		{
			FilterDefine.EFilterType.VisionDestroyAttribute,
			FilterTypeFunctionLibrary.GetVisionDestroyAttribute
		},
		{
			FilterDefine.EFilterType.RoleTag,
			FilterTypeFunctionLibrary.GetRoleTagFilterList
		},
		{
			FilterDefine.EFilterType.PhantomDeprecate,
			FilterTypeFunctionLibrary.GetItemDeprecateFilterList
		},
		{
			FilterDefine.EFilterType.Attribute,
			FilterTypeFunctionLibrary.GetVisionGroupAttributeFilterList
		},
		{
			FilterDefine.EFilterType.FishingTech,
			FilterTypeFunctionLibrary.GetFishingTechData
		},
		{
			FilterDefine.EFilterType.FishingArea,
			FilterTypeFunctionLibrary.GetFishingAreaData
		},
		{
			FilterDefine.EFilterType.FishingTime,
			FilterTypeFunctionLibrary.GetFishingTimeData
		},
		{
			FilterDefine.EFilterType.FishingType,
			FilterTypeFunctionLibrary.GetFishingTypeData
		},
		{
			FilterDefine.EFilterType.DangoAbyssPluginQuality,
			FilterTypeFunctionLibrary.GetDangoAbyssPluginQualityData
		},
		{
			FilterDefine.EFilterType.DangoAbyssPluginProp,
			FilterTypeFunctionLibrary.GetDangoAbyssPluginPropData
		},
		{
			FilterDefine.EFilterType.DangoAbyssPluginTag,
			FilterTypeFunctionLibrary.GetDangoAbyssPluginTagData
		},
		{
			FilterDefine.EFilterType.DangoAbyssPluginEquipState,
			FilterTypeFunctionLibrary.GetPhantomFettersEquipFilterData
		},
		{
			FilterDefine.EFilterType.DangoAbyssPluginLockState,
			FilterTypeFunctionLibrary.GetDangoAbyssPluginLockStateData
		},
		{
			FilterDefine.EFilterType.DangoAbyssPluginDeprecateState,
			FilterTypeFunctionLibrary.GetItemDeprecateFilterList
		},
		{
			FilterDefine.EFilterType.PhantomManageFirstMainProp,
			FilterTypeFunctionLibrary.GetPhantomManageFirstMainPropData
		},
		{
			FilterDefine.EFilterType.PhantomManageCost,
			FilterTypeFunctionLibrary.GetPhantomManageCostData
		},
		{
			FilterDefine.EFilterType.PinballRoleBd,
			FilterTypeFunctionLibrary.GetPinballRoleBdData
		},
		{
			FilterDefine.EFilterType.PinballRoleClass,
			FilterTypeFunctionLibrary.GetPinballRoleClassData
		},
		{
			FilterDefine.EFilterType.PinballWeaponType,
			FilterTypeFunctionLibrary.GetPinballWeaponTypeData
		},
		{
			FilterDefine.EFilterType.PinballWeaponQuality,
			FilterTypeFunctionLibrary.GetPinballWeaponQualityData
		},
		{
			FilterDefine.EFilterType.RoleLangCustomType,
			FilterTypeFunctionLibrary.GetRoleLangCustomData
		},
		{
			FilterDefine.EFilterType.DiceGameRarity,
			FilterTypeFunctionLibrary.GetDiceGameRarityData
		}
	};

	public Func<int[], FilterItemData[]> GetDataFuncByType(FilterDefine.EFilterType type)
	{
		if (FilterTypeMapInternal.TryGetValue(type, out Func<int[], FilterItemData[]> value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)213, (ELogAuthor)76, $"GetDataFuncByType not found {type}", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	private TDefaultFilter[] GetDefaultFilterFunction(EFilterDataType dataType)
	{
		return DataMapInternal[dataType].DefaultFilterList();
	}

	private TFilterConfig? GetFilterFunctionByParam(EFilterDataType dataType, FilterDefine.EFilterType filterType)
	{
		CommonFilter commonFilter = DataMapInternal[dataType];
		commonFilter.InitFilterMap();
		TFilterConfig filterFunction = commonFilter.GetFilterFunction(filterType);
		if (filterFunction == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("数据类型", dataType);
			buffer[1] = ("筛选表格类型", filterType);
			instance.Error((ELogModule)213, (ELogAuthor)10, "传入的筛选项id查找不到对应方法", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return filterFunction;
	}

	private List<T> GetFilterListIntersection<T>(List<T> dataList, EFilterDataType dataType, FilterDefine.EFilterType typeId, Dictionary<int, string> idMap)
	{
		TFilterConfig filterFunctionByParam = GetFilterFunctionByParam(dataType, typeId);
		if (filterFunctionByParam == null)
		{
			return dataList;
		}
		List<T> list = new List<T>();
		foreach (T data in dataList)
		{
			object obj = filterFunctionByParam(data, idMap);
			if (obj == null)
			{
				continue;
			}
			if (obj is Array array)
			{
				foreach (object item in array)
				{
					if (idMap.ContainsKey((int)item))
					{
						list.Add(data);
						break;
					}
				}
			}
			else if (obj is IList list2)
			{
				foreach (object item2 in list2)
				{
					if (idMap.ContainsKey((int)item2))
					{
						list.Add(data);
						break;
					}
				}
			}
			else if (idMap.ContainsKey((int)obj))
			{
				list.Add(data);
			}
		}
		return list;
	}

	private (List<T> FindList, List<T> UnFindList) GetFilterListUnion<T>(List<T> dataList, EFilterDataType dataType, FilterDefine.EFilterType typeId, Dictionary<int, string> idMap)
	{
		TFilterConfig filterFunctionByParam = GetFilterFunctionByParam(dataType, typeId);
		if (filterFunctionByParam == null)
		{
			return (FindList: new List<T>(), UnFindList: dataList);
		}
		List<T> list = new List<T>();
		List<T> list2 = new List<T>();
		foreach (T data in dataList)
		{
			object obj = filterFunctionByParam(data, idMap);
			if (obj == null)
			{
				list2.Add(data);
			}
			else if (obj is Array array)
			{
				bool flag = false;
				foreach (object item in array)
				{
					if (idMap.ContainsKey((int)item))
					{
						list.Add(data);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list2.Add(data);
				}
			}
			else if (idMap.ContainsKey((int)obj))
			{
				list.Add(data);
			}
			else
			{
				list2.Add(data);
			}
		}
		return (FindList: list, UnFindList: list2);
	}

	public List<T> GetFilterList<T>(List<T> dataList, EFilterDataType dataType, bool isSupportSelectAll, bool isSelectAllUnion, Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> ruleData)
	{
		List<T> list = new List<T>();
		List<T> list2 = new List<T>();
		TDefaultFilter[] defaultFilterFunction = GetDefaultFilterFunction(dataType);
		if (defaultFilterFunction.Length == 0)
		{
			list2 = dataList;
		}
		TDefaultFilter[] array = defaultFilterFunction;
		foreach (TDefaultFilter tDefaultFilter in array)
		{
			foreach (T data in dataList)
			{
				if (tDefaultFilter(data))
				{
					list.Add(data);
				}
				else
				{
					list2.Add(data);
				}
			}
		}
		if (isSupportSelectAll & isSelectAllUnion)
		{
			List<T> list3 = list2;
			List<T> list4 = new List<T>();
			bool flag = false;
			foreach (KeyValuePair<FilterDefine.EFilterType, Dictionary<int, string>> ruleDatum in ruleData)
			{
				FilterDefine.EFilterType key = ruleDatum.Key;
				Dictionary<int, string> value = ruleDatum.Value;
				if (value.Count > 0)
				{
					flag = true;
					(List<T>, List<T>) filterListUnion = GetFilterListUnion(list3, dataType, key, value);
					list3 = filterListUnion.Item2;
					list4.AddRange(filterListUnion.Item1);
				}
			}
			if (!flag)
			{
				List<T> list5 = new List<T>(list3);
				list5.AddRange(list);
				return list5;
			}
			list4.AddRange(list);
			return list4;
		}
		List<T> list6 = list2;
		foreach (KeyValuePair<FilterDefine.EFilterType, Dictionary<int, string>> ruleDatum2 in ruleData)
		{
			FilterDefine.EFilterType key2 = ruleDatum2.Key;
			Dictionary<int, string> value2 = ruleDatum2.Value;
			if (value2.Count > 0)
			{
				list6 = GetFilterListIntersection(list6, dataType, key2, value2);
			}
		}
		list6.AddRange(list);
		return list6;
	}

	public List<FilterItemData>? GetFilterItemDataList(int ruleId, int configId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		FilterRule value = FilterConfig.Instance.GetFilterRuleConfig(ruleId).Value;
		FilterDefine.EFilterType filterType = (FilterDefine.EFilterType)value.FilterType;
		if (!FilterTypeMapInternal.TryGetValue(filterType, out Func<int[], FilterItemData[]> value2))
		{
			Log.Instance.Error((ELogModule)213, (ELogAuthor)10, "传入的筛选表格类型未进行枚举定义以及方法实现", new ReadOnlySpan<(string, object)>(("FilterDefine.EFilterType", (object)filterType)));
			return null;
		}
		Filter value3 = FilterConfig.Instance.GetFilterConfig(configId).Value;
		FilterItemData[] array = value2(value.IdList());
		FilterItemData[] array2 = array;
		foreach (FilterItemData obj in array2)
		{
			obj.SetIsShowIcon(value3.IsShowIcon);
			obj.NeedChangeColor = value.NeedChangeColor;
		}
		return new List<FilterItemData>(array);
	}
}
