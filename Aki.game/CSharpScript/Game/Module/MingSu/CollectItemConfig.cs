using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.MingSu;

[Config(0)]
public class CollectItemConfig : ConfigBase
{
	private static CollectItemConfig? _Instance;

	public static CollectItemConfig Instance => _Instance;

	public IReadOnlyList<DragonPool>? GetAllDragonPoolConfigList()
	{
		return ConfigDragonPoolAll.GetConfigList(true);
	}

	public Nullable GetDragonPoolConfigById(int id)
	{
		return ConfigDragonPoolById.GetConfig(id, true);
	}

	public Nullable GetDragonPoolConfigByCoreId(int coreId)
	{
		return ConfigDragonPoolByCoreId.GetConfig(coreId, true);
	}

	public Nullable GetMingSuPlotConfigById(int id)
	{
		return ConfigMingSuPlotById.GetConfig(id, true);
	}

	public List<int>? GetIsDragonPoolCompositeRewardIdList()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CompositeRewardDisplay> configList = ConfigCompositeRewardDisplayAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)58, (ELogAuthor)59, "CompositeRewardDisplay表无配置", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < configList.Count; i++)
		{
			CompositeRewardDisplay val = configList[i];
			if (val.IsDragonPool)
			{
				list.Add(val.Id);
			}
		}
		return list;
	}

	public Nullable GetDarkCoastDeliveryById(int id)
	{
		Nullable config = ConfigDarkCoastDeliveryById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)58, (ELogAuthor)59, "DarkCoastDelivery表无当前id", new ReadOnlySpan<(string, object)>(("id", (object)id.ToString())));
			return null;
		}
		return config;
	}

	public static CollectItemConfig GetOrCreateInstance()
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
		_Instance = new CollectItemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CollectItemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
