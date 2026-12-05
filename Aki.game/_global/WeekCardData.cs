using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class WeekCardData
{
	private int WeekCardIdInner;

	private int DaysInner;

	private long BuyTimeStampInner;

	private long EndTimeStampInner;

	private List<WeekCardContentInfo> WeekCardContentInfosInner = new List<WeekCardContentInfo>();

	public int WeekCardId => WeekCardIdInner;

	public int Days => DaysInner;

	public long BuyTimeStamp => BuyTimeStampInner;

	public long EndTimeStamp => EndTimeStampInner;

	public WeekCardData(WeekCardInfo info)
	{
		Update(info);
	}

	public void Update(WeekCardInfo info)
	{
		WeekCardIdInner = info.WeekCardId;
		DaysInner = info.Days;
		BuyTimeStampInner = info.BuyTimeStamp;
		EndTimeStampInner = info.EndTimeStamp;
		WeekCardContentInfosInner = new List<WeekCardContentInfo>((IEnumerable<WeekCardContentInfo>)info.WeekCardContentInfos);
	}

	public WeekCardContentInfo GetWeekCardContentInfo(int index)
	{
		return WeekCardContentInfosInner[index];
	}

	public List<WeekCardContentInfo> GetAllWeekCardContentInfos()
	{
		return WeekCardContentInfosInner;
	}

	public PayPackageData? GetWeekCardGiftData()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = WeekCardConfig.Instance.GetConfig(WeekCardIdInner);
		if (!config.HasValue)
		{
			return null;
		}
		foreach (PayPackageData item in PayGiftModel.Instance.GetPayGiftDataByType(EPayGiftType.WeekCard))
		{
			int id = item.Id;
			WeekCard value = config.Value;
			if (id == value.PayGiftId)
			{
				return item;
			}
		}
		return null;
	}

	public long GetActivityBeginTime()
	{
		return GetWeekCardGiftData()?.BeginTime ?? 0;
	}

	public long GetActivityEndTime()
	{
		return GetWeekCardGiftData()?.EndTime ?? 0;
	}

	public bool GetIsWeekCardBuyOpen()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((double)GetActivityEndTime() > serverTime)
		{
			return serverTime >= (double)GetActivityBeginTime();
		}
		return false;
	}

	public bool GetHasBuyWeekCard()
	{
		return EndTimeStampInner > 0;
	}

	public bool GetIsWeekCardInRewardStage()
	{
		if (GetHasBuyWeekCard())
		{
			return TimeUtil.Instance.SetTimeSecond(EndTimeStampInner) > TimeUtil.Instance.GetServerTime();
		}
		return false;
	}

	public bool HasRewardUnReceive()
	{
		if (!GetIsWeekCardInRewardStage())
		{
			return false;
		}
		foreach (WeekCardContentInfo item in WeekCardContentInfosInner)
		{
			if (item.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetWeekCardRedDotState()
	{
		if (!HasRewardUnReceive())
		{
			return GetWeekCardGiftData()?.GetPayShopGoods()?.GetIfNeedRemind() == true;
		}
		return true;
	}

	public bool GetWeekCardIsOpen()
	{
		if (GetHasBuyWeekCard())
		{
			return GetIsWeekCardInRewardStage();
		}
		return GetIsWeekCardBuyOpen();
	}
}
