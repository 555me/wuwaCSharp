using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

public class ActivityPreWarmCollectItemData : ActivityExData
{
	private int Id;

	public ActivityPreWarmCollectItemData(int id)
		: base(id)
	{
	}

	public void SetId(int id)
	{
		Id = id;
	}

	public int GetId()
	{
		return Id;
	}

	public List<TItem>? GetPreviewReward()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			PreHeatTaskActivity value = val.Value;
			IQuest? questConfig = instance.GetQuestConfig(value.QuestId);
			num = ((questConfig != null) ? questConfig.RewardId : ((int?)null));
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			return null;
		}
		RewardConfig instance2 = RewardConfig.Instance;
		object obj;
		if (instance2 == null)
		{
			obj = null;
		}
		else
		{
			Nullable dropPackage = instance2.GetDropPackage(num2.Value);
			if (!dropPackage.HasValue)
			{
				obj = null;
			}
			else
			{
				DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
				obj = valueOrDefault.DropPreview();
			}
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		if (dictionary == null)
		{
			return null;
		}
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			list.Add(item);
		}
		return list;
	}

	public string? GetTitleNumIconPath()
	{
		return UiResourceConfig.Instance?.GetResourcePath(ActivityPreWarmDefine.titleNumIcons[Id]);
	}

	public string? GetTitle()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.Title;
	}

	public string? GetDesc()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.Desc;
	}

	public string? GetIconPath()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.IconPath;
	}

	public string? GetShadowIconPath()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.ShadowIconPath;
	}

	public string? GetBgPath()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.BgPath;
	}

	public int? GetQuestId()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.QuestId;
	}

	public Nullable GetQuestState()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		if (instance == null)
		{
			return null;
		}
		PreHeatTaskActivity value = val.Value;
		return instance.GetQuestState(value.QuestId);
	}

	public string? GetItemIconPath()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.ItemIconPath;
	}

	public string? GetShadowItemIconPath()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.ShadowItemIconPath;
	}

	private long GetQuestUnlockStamp()
	{
		DateTime utcDateTime = DateTimeOffset.FromUnixTimeSeconds(ActivityModel.Instance.GetActivityById(ActivityId).BeginOpenTime).UtcDateTime;
		utcDateTime = new DateTime(utcDateTime.Year, utcDateTime.Month, utcDateTime.Day, TimeUtil.Instance.CrossDayHour, utcDateTime.Minute, utcDateTime.Second, utcDateTime.Millisecond, DateTimeKind.Utc);
		long num = new DateTimeOffset(utcDateTime, TimeSpan.Zero).ToUnixTimeSeconds();
		int openDay = GetOpenDay();
		return num + openDay * TimeUtil.Instance.OneDaySeconds;
	}

	public IActivityPreWarmQuestUnlockState GetIsUnlock()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		long questUnlockStamp = GetQuestUnlockStamp();
		if (serverTime >= (double)questUnlockStamp)
		{
			return new IActivityPreWarmQuestUnlockState
			{
				IsUnlock = true
			};
		}
		double remainTime = Math.Max((double)questUnlockStamp - serverTime, 1.0);
		string cdTime = TimeUtil.Instance.GetRemainTimeDataFormat(remainTime).CountDownText ?? "";
		return new IActivityPreWarmQuestUnlockState
		{
			IsUnlock = false,
			CdTime = cdTime
		};
	}

	public int GetOpenDay()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return 0;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.OpenDay;
	}

	public string? GetParsingMatPath()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPreWarmConfig.Instance?.GetPreWarmConfig(Id);
		if (!val.HasValue)
		{
			return null;
		}
		PreHeatTaskActivity valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.ParsingMatPath;
	}
}
