using System;
using Aki.Config;

[Config(0)]
public class AdvanceNoticeConfig : ConfigBase
{
	private static AdvanceNoticeConfig? _Instance;

	public static AdvanceNoticeConfig Instance => _Instance;

	public AdvertisingPageInfo GetAdvertisingPageInfoById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingPageInfoById.GetConfig(id, true).Value;
	}

	public AdvertisingPageInfo GetAdvertisingPageInfoByActivityId(int activityId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingPageInfoByActivityId.GetConfig(activityId, true).Value;
	}

	public AdvertisingTabInfo GetAdvertisingTabInfoById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabInfoById.GetConfig(id, true).Value;
	}

	public AdvertisingTabCharacter GetAdvertisingTabCharacterById(int childTabId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabCharacterById.GetConfig(childTabId, true).Value;
	}

	public AdvertisingTabEnemy GetAdvertisingTabEnemyById(int childTabId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabEnemyById.GetConfig(childTabId, true).Value;
	}

	public AdvertisingTabStory GetAdvertisingTabStoryById(int childTabId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabStoryById.GetConfig(childTabId, true).Value;
	}

	public AdvertisingTabRegion GetAdvertisingTabRegionById(int childTabId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabRegionById.GetConfig(childTabId, true).Value;
	}

	public AdvertisingTabCostume GetAdvertisingTabCostumeById(int childTabId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabCostumeById.GetConfig(childTabId, true).Value;
	}

	public AdvertisingTabActivity GetAdvertisingTabActivityById(int childTabId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabActivityById.GetConfig(childTabId, true).Value;
	}

	public AdvertisingTabSystem GetAdvertisingTabSystemById(int childTabId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingTabSystemById.GetConfig(childTabId, true).Value;
	}

	public AdvertisingUrlConfig GetAdvertisingUrlConfigById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigAdvertisingUrlConfigById.GetConfig(id, true).Value;
	}

	public static AdvanceNoticeConfig GetOrCreateInstance()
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
		_Instance = new AdvanceNoticeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AdvanceNoticeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
