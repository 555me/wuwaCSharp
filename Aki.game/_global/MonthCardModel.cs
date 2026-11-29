using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;

[Model(0)]
public class MonthCardModel : ModelBase
{
	private int MonthCardRemainDays = -1;

	public bool CanShowDailyRewardView;

	public TItem? ServerOnceReward;

	public TItem? ServerDailyReward;

	public TItem? LocalOnceReward;

	public TItem? LocalDailyReward;

	public long? NextShowPayButtonRedDotTime;

	public int RedDotRefreshType = 1;

	private static MonthCardModel? _Instance;

	public static MonthCardModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = MonthCardConfig.Instance.GetConfig(1);
		MonthCardContent value = config.Value;
		InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(value.ItemId, 0);
		value = config.Value;
		LocalOnceReward = new TItem(itemData, value.Count);
		LocalDailyReward = new TItem(new InventoryDefine.GetItemData(ConfigCommonParamById.GetIntConfig("MonthCardDailyItemId").Value, 0), ConfigCommonParamById.GetIntConfig("MonthCardDailyItemCount").Value);
		RedDotRefreshType = ConfigCommonParamById.GetIntConfig("MonthCardRedDotRefreshTime").Value;
		return true;
	}

	public int GetRemainDays()
	{
		return MonthCardRemainDays;
	}

	public void SetRemainDays(int value)
	{
		MonthCardRemainDays = value;
	}

	public string GetRemainDayText(string? colorTag = null)
	{
		int remainDays = Instance.GetRemainDays();
		if (remainDays < 0)
		{
			return "";
		}
		if (remainDays == 0)
		{
			string textById = TextConfig.Instance.GetTextById("MonthCardLeftTimeText_2");
			if (colorTag != null)
			{
				return StringUtils.Format(textById, new string[1] { "<color=#" + colorTag + ">1</color>" });
			}
			return StringUtils.Format(textById, new string[1] { "1" });
		}
		string textById2 = TextConfig.Instance.GetTextById("MonthCardLeftTimeText_1");
		if (colorTag != null)
		{
			return StringUtils.Format(textById2, new string[1] { $"<color=#{colorTag}>{remainDays.ToString()}</color>" });
		}
		return StringUtils.Format(textById2, new string[1] { remainDays.ToString() });
	}

	public bool IsRemainDayInMaxLimit()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("MonthCardMaxDays");
		return GetRemainDays() <= intConfig;
	}

	public bool CheckMonthCardIfCanBuy()
	{
		if (Instance.GetRemainDays() > ConfigCommonParamById.GetIntConfig("MonthCardMaxDays"))
		{
			return false;
		}
		return true;
	}

	public bool GetPayButtonRedDotState()
	{
		if (!NextShowPayButtonRedDotTime.HasValue)
		{
			NextShowPayButtonRedDotTime = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MonthCardNextShowRedDotTime, 0L);
		}
		double serverTimeStamp = Time.Instance.ServerTimeStamp;
		if ((double?)NextShowPayButtonRedDotTime < serverTimeStamp)
		{
			return GetRemainDays() < 0;
		}
		return false;
	}

	public void RefreshNextShowPayButtonRedDotTime()
	{
		if (RedDotRefreshType == 1)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Time.Instance.ServerTimeStamp).AddMonths(1);
			double totalMilliseconds = new DateTime(dateTime.Year, dateTime.Month, 1, 4, 0, 0, DateTimeKind.Utc).Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
			if (NextShowPayButtonRedDotTime != (long)totalMilliseconds)
			{
				NextShowPayButtonRedDotTime = (long)totalMilliseconds;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.MonthCardNextShowRedDotTime, (long)totalMilliseconds);
			}
		}
		else if (RedDotRefreshType == 2)
		{
			DateTime dateTime2 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Time.Instance.ServerTimeStamp);
			dateTime2 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, 4, 0, 0, DateTimeKind.Utc);
			int num = (int)(8 - dateTime2.DayOfWeek) % 7;
			if (num == 0)
			{
				num = 7;
			}
			double totalMilliseconds2 = dateTime2.AddDays(num).Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
			if (NextShowPayButtonRedDotTime != (long)totalMilliseconds2)
			{
				NextShowPayButtonRedDotTime = (long)totalMilliseconds2;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.MonthCardNextShowRedDotTime, (long)totalMilliseconds2);
			}
		}
		EventSystem.Instance.Emit(EEventName.PayShopGoodsBuy);
	}

	protected override bool OnClear()
	{
		CanShowDailyRewardView = false;
		return true;
	}

	public static MonthCardModel GetOrCreateInstance()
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
		_Instance = new MonthCardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonthCardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
