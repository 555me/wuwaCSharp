using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;

public class ExchangeRewardModel : ModelBase
{
	public const int POWER_DISCOUNT_HELP_ID = 26;

	private readonly Dictionary<int, ExchangeRewardData> ExchangeRewardMap = new Dictionary<int, ExchangeRewardData>();

	private readonly Dictionary<int, ExchangeShareData> ExchangeShareMap = new Dictionary<int, ExchangeShareData>();

	private static ExchangeRewardModel? _Instance;

	public static ExchangeRewardModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	public void Phrase(ExchangeRewardInfoResponse message)
	{
		ExchangeRewardMap.Clear();
		ExchangeShareMap.Clear();
		foreach (KeyValuePair<int, int> item in message.SharedDict)
		{
			ExchangeShareData exchangeShareData = new ExchangeShareData();
			exchangeShareData.Phrase(item.Key, item.Value);
			ExchangeShareMap.Add(exchangeShareData.GetId(), exchangeShareData);
		}
		foreach (KeyValuePair<int, int> item2 in message.ExchangeRewardDict)
		{
			ExchangeRewardData exchangeRewardData = new ExchangeRewardData();
			exchangeRewardData.Phrase(item2.Key, item2.Value);
			ExchangeRewardMap.Add(exchangeRewardData.GetId(), exchangeRewardData);
		}
	}

	public void OnExchangeRewardNotify(ExchangeRewardInfoNotify message)
	{
		if (!ExchangeRewardMap.TryGetValue(message.ExchangeRewardId, out ExchangeRewardData value))
		{
			value = new ExchangeRewardData();
			ExchangeRewardMap.Add(message.ExchangeRewardId, value);
		}
		value.Phrase(message.ExchangeRewardId, message.Count);
	}

	public void OnShareInfoNotify(ExchangeSharedInfoNotify message)
	{
		foreach (KeyValuePair<int, int> item in message.SharedUpdateDict)
		{
			int key = item.Key;
			if (!ExchangeShareMap.TryGetValue(key, out ExchangeShareData value))
			{
				value = new ExchangeShareData();
				ExchangeShareMap.Add(key, value);
			}
			value.Phrase(key, item.Value);
		}
	}

	public bool GetInstanceDungeonIfCanExchange(int instanceDungeonId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId).Value;
		int rewardId = value.RewardId;
		if (rewardId == 0)
		{
			return true;
		}
		int? exchangeShareId = ExchangeRewardConfig.Instance.GetExchangeShareId(rewardId);
		int num = 0;
		int? num2 = 0;
		if (exchangeShareId.HasValue && exchangeShareId.GetValueOrDefault() != 0)
		{
			num = ExchangeRewardConfig.Instance.GetShareMaxCount(exchangeShareId.Value);
			if (ExchangeShareMap.TryGetValue(exchangeShareId.Value, out ExchangeShareData value2))
			{
				num2 = value2.GetCount();
			}
		}
		else
		{
			num = ExchangeRewardConfig.Instance.GetExchangeRewardMaxCount(rewardId);
			if (ExchangeRewardMap.TryGetValue(rewardId, out ExchangeRewardData value3))
			{
				num2 = value3.GetCount();
			}
		}
		if (num != 0 && num2.Value >= num)
		{
			return false;
		}
		return true;
	}

	public bool GetRewardIfCanExchange(int rewardId)
	{
		int? exchangeShareId = ExchangeRewardConfig.Instance.GetExchangeShareId(rewardId);
		int num = 0;
		int? num2 = 0;
		if (exchangeShareId.HasValue && exchangeShareId.GetValueOrDefault() != 0)
		{
			num = ExchangeRewardConfig.Instance.GetShareMaxCount(exchangeShareId.Value);
			if (ExchangeShareMap.TryGetValue(exchangeShareId.Value, out ExchangeShareData value))
			{
				num2 = value.GetCount();
			}
		}
		else
		{
			num = ExchangeRewardConfig.Instance.GetExchangeRewardMaxCount(rewardId);
			if (ExchangeRewardMap.TryGetValue(rewardId, out ExchangeRewardData value2))
			{
				num2 = value2.GetCount();
			}
		}
		if (num != 0 && num2.Value >= num)
		{
			return false;
		}
		return true;
	}

	public int GetExchangeRewardShareCount(int shareId)
	{
		if (ExchangeShareMap.TryGetValue(shareId, out ExchangeShareData value))
		{
			return value.GetCount();
		}
		return 0;
	}

	public List<TItem>? GetExchangeNormalConsume(int instanceDungeonId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId).Value;
		int rewardId = value.RewardId;
		if (rewardId == 0)
		{
			return null;
		}
		Dictionary<int, int>? exchangeCost = ExchangeRewardConfig.Instance.GetExchangeCost(rewardId);
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in exchangeCost)
		{
			int key = item2.Key;
			int value2 = item2.Value;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value2);
			list.Add(item);
		}
		return list;
	}

	public bool IsFinishInstance(int instanceId)
	{
		int? instanceFirstRewardId = InstanceDungeonConfig.Instance.GetInstanceFirstRewardId(instanceId);
		if ((!instanceFirstRewardId.HasValue || instanceFirstRewardId.GetValueOrDefault() == 0) ? true : false)
		{
			return false;
		}
		int exchangeRewardMaxCount = ExchangeRewardConfig.Instance.GetExchangeRewardMaxCount(instanceFirstRewardId.Value);
		int? num = (ExchangeRewardMap.TryGetValue(instanceFirstRewardId.Value, out ExchangeRewardData value) ? new int?(value.GetCount()) : ((int?)null));
		if (exchangeRewardMaxCount != 0 && num.HasValue && num.Value >= exchangeRewardMaxCount)
		{
			return true;
		}
		return false;
	}

	public bool IsFinishInstanceCompatible(int instanceId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.RewardId;
		}
		int? num2 = num;
		if ((!num2.HasValue || num2.GetValueOrDefault() == 0) ? true : false)
		{
			return false;
		}
		if (ExchangeRewardConfig.Instance.GetExchangeRewardMaxCount(num2.Value) != 1)
		{
			return false;
		}
		int? num3 = null;
		if (ExchangeRewardMap.TryGetValue(num2.Value, out ExchangeRewardData value))
		{
			num3 = value.GetCount();
		}
		if (num3.HasValue && num3.Value >= 1)
		{
			return true;
		}
		return false;
	}

	public static ExchangeRewardModel GetOrCreateInstance()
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
		_Instance = new ExchangeRewardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExchangeRewardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
