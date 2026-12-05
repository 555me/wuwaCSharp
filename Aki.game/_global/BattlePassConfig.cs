using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

[Config(0)]
public class BattlePassConfig : ConfigBase
{
	private static BattlePassConfig? _Instance;

	public static BattlePassConfig Instance => _Instance;

	public IReadOnlyList<BattlePassReward> GetAllRewardData(int battlePassId)
	{
		return ConfigBattlePassRewardByBattlePassId.GetConfigList(battlePassId, true);
	}

	public Nullable GetBattlePassData(int battlePassId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBattlePassById.GetConfig(battlePassId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)10, "获取战令配置错误，BattlePass表格里没有这个id", new ReadOnlySpan<(string, object)>(("battlePassId", (object)battlePassId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetBattlePassTask(int taskId)
	{
		Nullable config = ConfigBattlePassTaskByTaskId.GetConfig(taskId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)10, "获取战令配置错误，BattlePassTask表格里没有这个id", new ReadOnlySpan<(string, object)>(("taskId", (object)taskId)));
			return null;
		}
		return config;
	}

	public Nullable GetBattlePassUnlock(int typeId)
	{
		Nullable config = ConfigBattlePassUnlockPopByBattlePassTypeId.GetConfig(typeId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)54, "获取战令配置错误，BattlePassTask表格里没有这个id", new ReadOnlySpan<(string, object)>(("taskId", (object)typeId)));
			return null;
		}
		return config;
	}

	public void GetBattlePassUnlockReward(EBattlePassUnlockType type, List<TItem> outList)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		outList.Clear();
		Nullable config = ConfigBattlePassUnlockPopByBattlePassTypeId.GetConfig((int)type, true);
		if (config.HasValue)
		{
			BattlePassUnlockPop value = config.Value;
			{
				foreach (KeyValuePair<int, int> item2 in value.UnlockReward())
				{
					TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
					outList.Add(item);
				}
				return;
			}
		}
		Log.Instance.Error((ELogModule)4, (ELogAuthor)54, "BattlePassUnlockPop里没有该type", new ReadOnlySpan<(string, object)>(("type", (object)type)));
	}

	public static BattlePassConfig GetOrCreateInstance()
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
		_Instance = new BattlePassConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattlePassConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
