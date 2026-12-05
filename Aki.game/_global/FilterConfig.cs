using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

[Config(0)]
public class FilterConfig : ConfigBase
{
	private const int COST_4C = 4;

	private const int COST_3C = 3;

	private const int COST_1C = 1;

	private IReadOnlyList<int> Phantom4cMainProperty;

	private IReadOnlyList<int> Phantom3cMainProperty;

	private IReadOnlyList<int> Phantom1cMainProperty;

	private static FilterConfig? _Instance;

	public static FilterConfig Instance => _Instance;

	protected override bool OnInit()
	{
		Phantom4cMainProperty = ConfigCommonParamById.GetIntArrayConfig("Phantom4CMainProperty");
		Phantom3cMainProperty = ConfigCommonParamById.GetIntArrayConfig("Phantom3CMainProperty");
		Phantom1cMainProperty = ConfigCommonParamById.GetIntArrayConfig("Phantom1CMainProperty");
		return true;
	}

	public Nullable GetFilterConfig(int id)
	{
		return ConfigFilterById.GetConfig(id, true);
	}

	public Nullable GetFilterRuleConfig(int id)
	{
		return ConfigFilterRuleById.GetConfig(id, true);
	}

	public int GetFilterId(EFilterSortGroupId groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		FilterSortGroup value = ConfigFilterSortGroupById.GetConfig((int)groupId, true).Value;
		return value.FilterId;
	}

	public IReadOnlyList<int> GetCostByMainMainProp(int mainPropId)
	{
		List<int> list = new List<int>();
		if (ListExtensions.IndexOf<int>(Phantom4cMainProperty, mainPropId) >= 0)
		{
			list.Add(4);
		}
		if (ListExtensions.IndexOf<int>(Phantom3cMainProperty, mainPropId) >= 0)
		{
			list.Add(3);
		}
		if (ListExtensions.IndexOf<int>(Phantom1cMainProperty, mainPropId) >= 0)
		{
			list.Add(1);
		}
		return list;
	}

	public IReadOnlyList<int> GetMainPropIdsByCost(int cost)
	{
		return cost switch
		{
			4 => Phantom4cMainProperty, 
			3 => Phantom3cMainProperty, 
			1 => Phantom1cMainProperty, 
			_ => Array.Empty<int>(), 
		};
	}

	public static FilterConfig GetOrCreateInstance()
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
		_Instance = new FilterConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FilterConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
