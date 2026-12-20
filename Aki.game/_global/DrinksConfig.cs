using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class DrinksConfig : ConfigBase
{
	private static DrinksConfig? _Instance;

	public static DrinksConfig Instance => _Instance;

	public Nullable GetDrinkBase(int id)
	{
		Nullable config = ConfigDrinksDrinkBaseById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksDrinkBase表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<DrinksDrinkBase> GetAllDrinkBase()
	{
		IReadOnlyList<DrinksDrinkBase> configList = ConfigDrinksDrinkBaseAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<DrinksDrinkBase>();
		}
		return configList;
	}

	public Nullable GetBatching(int id)
	{
		Nullable config = ConfigDrinksBatchingById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksBatching表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<DrinksBatching> GetAllBatching()
	{
		IReadOnlyList<DrinksBatching> configList = ConfigDrinksBatchingAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<DrinksBatching>();
		}
		return configList;
	}

	public Nullable GetOrnament(int id)
	{
		Nullable config = ConfigDrinksOrnamentById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksOrnament表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<DrinksOrnament> GetAllOrnament()
	{
		IReadOnlyList<DrinksOrnament> configList = ConfigDrinksOrnamentAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<DrinksOrnament>();
		}
		return configList;
	}

	public Nullable GetRequireList(int id)
	{
		Nullable config = ConfigDrinksRequireListById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksRequireList表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetRoleLikeDrink(int id)
	{
		Nullable config = ConfigDrinksRoleLikeDrinkById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksRoleLikeDrink表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetFlavorRange(int id)
	{
		Nullable config = ConfigDrinksFlavorRangeById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksFlavorRange表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<DrinksFlavorRange> GetFlavorRangeGroup(int id)
	{
		IReadOnlyList<DrinksFlavorRange> configList = ConfigDrinksFlavorRangeByGroupId.GetConfigList(id, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksFlavorRange表无效Group", new ReadOnlySpan<(string, object)>(("Group", (object)id)));
			return new List<DrinksFlavorRange>();
		}
		return configList;
	}

	public Nullable GetFlavorType(EDrinksFlavorType id)
	{
		Nullable config = ConfigDrinksFlavorTypeById.GetConfig((int)id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksFlavorType表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetDrinkMix(int id)
	{
		Nullable config = ConfigDrinksDrinkMixById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksDrinkMix表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<DrinksDrinkMix> GetAllMix()
	{
		IReadOnlyList<DrinksDrinkMix> configList = ConfigDrinksDrinkMixAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksDrinkMix表无效", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<DrinksDrinkMix>();
		}
		return configList;
	}

	public IReadOnlyList<DrinksRequireList> GetRequireListByRole(int roleId)
	{
		IReadOnlyList<DrinksRequireList> configList = ConfigDrinksRequireListByRoleId.GetConfigList(roleId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksRequireList表无效role", new ReadOnlySpan<(string, object)>(("role", (object)roleId)));
			return Array.Empty<DrinksRequireList>();
		}
		return configList;
	}

	public Nullable GetStepConfig(EDrinksPlayStep step)
	{
		Nullable config = ConfigDrinksStepConfigById.GetConfig((int)step, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksStepConfig表无效role", new ReadOnlySpan<(string, object)>(("step", (object)step)));
			return null;
		}
		return config;
	}

	public Nullable GetInviteConfig(int configId)
	{
		Nullable config = ConfigDrinksRoleInviteById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksRoleInvite表无效id", new ReadOnlySpan<(string, object)>(("configId", (object)configId)));
			return null;
		}
		return config;
	}

	public Nullable GetInviteConfigByRole(int id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DrinksRoleInvite> allInvite = GetAllInvite();
		for (int i = 0; i < allInvite.Count; i++)
		{
			DrinksRoleInvite value = allInvite[i];
			if (value.RoleId == id)
			{
				return value;
			}
		}
		Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksRoleInvite表无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)id)));
		return null;
	}

	public IReadOnlyList<DrinksRoleInvite> GetAllInvite()
	{
		IReadOnlyList<DrinksRoleInvite> configList = ConfigDrinksRoleInviteAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<DrinksRoleInvite>();
		}
		return configList;
	}

	public Nullable GetDialog(string id)
	{
		Nullable config = ConfigDrinksDialogById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksDialog表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetParam(int id)
	{
		Nullable config = ConfigDrinksParamById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)326, (ELogAuthor)78, "DrinksParam表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public int GetFlavorMax()
	{
		return ConfigCommonParamById.GetIntConfig("DrinksFlavorMax") ?? 10;
	}

	public int GetQTETimeLimit()
	{
		return ConfigCommonParamById.GetIntConfig("DrinksQTETimeLimit") ?? 9000;
	}

	public int GetQTESpeed()
	{
		return ConfigCommonParamById.GetIntConfig("DrinksQTETimeSpeed") ?? 1500;
	}

	public int GetQTESeqTime()
	{
		return ConfigCommonParamById.GetIntConfig("DrinksQTESeqTime") ?? 500;
	}

	public IReadOnlyList<int> GetNeedHideNpcId()
	{
		return ConfigCommonParamById.GetIntArrayConfig("DrinksNPCEntity") ?? new List<int>();
	}

	public static DrinksConfig GetOrCreateInstance()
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
		_Instance = new DrinksConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DrinksConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
