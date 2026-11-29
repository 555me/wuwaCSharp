using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

[Model(0)]
public class ItemExchangeModel : ModelBase
{
	private Dictionary<int, ItemExchangeInfo>? ItemExchangeTimeInfo;

	private static ItemExchangeModel? _Instance;

	public static ItemExchangeModel Instance => _Instance;

	protected override bool OnInit()
	{
		ItemExchangeTimeInfo = new Dictionary<int, ItemExchangeInfo>();
		return true;
	}

	protected override bool OnClear()
	{
		ItemExchangeTimeInfo = null;
		return true;
	}

	public void InitItemExchangeTimeInfo(IEnumerable<ItemExchangeInfo> info)
	{
		foreach (ItemExchangeInfo item in info)
		{
			ItemExchangeTimeInfo[item.ItemId] = item;
		}
	}

	public ItemExchangeInfo? GetExchangeInfo(int itemId)
	{
		ItemExchangeTimeInfo.TryGetValue(itemId, out ItemExchangeInfo value);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)8, "前后端版本可能不一致, 当前兑换的道具并没有后端配置!", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
		}
		ItemExchangeTimeInfo.TryGetValue(itemId, out ItemExchangeInfo value2);
		return value2;
	}

	public int GetExChangeTime(int itemId)
	{
		ItemExchangeTimeInfo.TryGetValue(itemId, out ItemExchangeInfo value);
		if (value == null)
		{
			return 0;
		}
		return value.TodayTimes;
	}

	public void AddExchangeTime(int itemId, int exChangeTimes)
	{
		ItemExchangeTimeInfo.TryGetValue(itemId, out ItemExchangeInfo value);
		if (value != null)
		{
			ItemExchangeInfo val = value;
			val.TotalTimes += exChangeTimes;
			ItemExchangeInfo val2 = value;
			val2.TodayTimes += exChangeTimes;
		}
	}

	public ExchangeSimulation? CalculateConsume(int itemId, int needCount = 0, int exChangeTime = 0, bool ignore = false)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		int num = needCount;
		if (exChangeTime > 0)
		{
			num = 999999999;
		}
		IReadOnlyList<ItemExchangeContent> exChangeConfigList = ItemExchangeConfig.Instance.GetExChangeConfigList(itemId);
		if (exChangeConfigList == null || exChangeConfigList.Count <= 0)
		{
			return null;
		}
		int i = 0;
		int num2 = exChangeConfigList.Count - 1;
		int num3 = GetExChangeTime(itemId) + 1;
		int num4 = 0;
		for (int num5 = num2; num5 >= 0; num5--)
		{
			ItemExchangeContent val = exChangeConfigList[num5];
			if (num3 >= val.Times)
			{
				i = num5;
				int? num6 = null;
				using (Dictionary<int, int>.Enumerator enumerator = val.Consume().GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						num6 = enumerator.Current.Key;
					}
				}
				num4 = InventoryModel.Instance.GetItemCountByConfigId(num6.Value);
				break;
			}
		}
		int restExChangeTime = GetRestExChangeTime(itemId);
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		for (; i <= num2; i++)
		{
			ItemExchangeContent val2 = exChangeConfigList[i];
			Nullable val3 = ((i < num2) ? new Nullable(exChangeConfigList[i + 1]) : ((Nullable)null));
			int num10 = (int)Math.Ceiling((double)(num - num8) / (double)val2.GainCount);
			if (val3.HasValue)
			{
				ItemExchangeContent value = val3.Value;
				int val4 = value.Times - val2.Times;
				num10 = Math.Min(num10, val4);
			}
			if (exChangeTime > 0 && num10 + num7 > exChangeTime)
			{
				num10 = exChangeTime - num7;
			}
			if (num10 + num7 > restExChangeTime)
			{
				num10 = restExChangeTime - num7;
			}
			int? num11 = null;
			using (Dictionary<int, int>.Enumerator enumerator = val2.Consume().GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					num11 = enumerator.Current.Value;
				}
			}
			if (!ignore && num9 + num10 * num11.Value > num4)
			{
				num10 = (int)Math.Floor((double)(num4 - num9) / (double)num11.Value);
			}
			num9 += num10 * num11.Value;
			num7 += num10;
			num8 += num10 * val2.GainCount;
			if (num8 >= num || (exChangeTime > 0 && num7 >= exChangeTime) || num7 >= restExChangeTime || num9 >= num4)
			{
				break;
			}
		}
		return new ExchangeSimulation
		{
			ExChangeTime = num7,
			ExChangeCount = num8,
			ConsumeCount = num9
		};
	}

	private int GetRestExChangeTime(int itemId)
	{
		ItemExchangeInfo exchangeInfo = GetExchangeInfo(itemId);
		int val = ((exchangeInfo.TotalLimit > 0) ? (exchangeInfo.TotalLimit - exchangeInfo.TotalTimes) : 999999999);
		int val2 = ((exchangeInfo.DailyLimit > 0) ? (exchangeInfo.DailyLimit - exchangeInfo.TodayTimes) : 999999999);
		return Math.Min(val, val2);
	}

	public ExchangeInfo GetCurExchangeInfo(int itemId, int addTime = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ExchangeInfo exchangeInfo = new ExchangeInfo();
		IReadOnlyList<ItemExchangeContent> exChangeConfigList = ItemExchangeConfig.Instance.GetExChangeConfigList(itemId);
		if (exChangeConfigList == null)
		{
			return exchangeInfo;
		}
		int num = GetExChangeTime(itemId) + addTime + 1;
		foreach (ItemExchangeContent item in exChangeConfigList)
		{
			ItemExchangeContent current = item;
			if (num < current.Times)
			{
				break;
			}
			foreach (KeyValuePair<int, int> item2 in current.Consume())
			{
				exchangeInfo.ConsumeCount = item2.Value;
				exchangeInfo.GainCount = current.GainCount;
			}
		}
		return exchangeInfo;
	}

	public bool CheckIsMaxExChangeTime(int itemId, int addTime = 0)
	{
		ItemExchangeInfo exchangeInfo = GetExchangeInfo(itemId);
		if (exchangeInfo.TotalLimit > 0 && exchangeInfo.TotalTimes + addTime >= exchangeInfo.TotalLimit)
		{
			return true;
		}
		if (exchangeInfo.DailyLimit > 0 && exchangeInfo.TodayTimes + addTime >= exchangeInfo.DailyLimit)
		{
			return true;
		}
		return false;
	}

	public int GetMaxExChangeTime(int itemId)
	{
		int restExChangeTime = GetRestExChangeTime(itemId);
		return CalculateConsume(itemId, 0, restExChangeTime)?.ExChangeTime ?? 0;
	}

	public static ItemExchangeModel GetOrCreateInstance()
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
		_Instance = new ItemExchangeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemExchangeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
