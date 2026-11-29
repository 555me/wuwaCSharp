using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureActivityData : ActivityBaseData
{
	private readonly Dictionary<int, InfrastructureLimitTaskData> ActivityTaskDataMap = new Dictionary<int, InfrastructureLimitTaskData>();

	protected override void OnInit(ActivityData data)
	{
		InfrThemeActivityPb infrThemeActivityPb = data.InfrThemeActivityPb;
		if (infrThemeActivityPb == null)
		{
			Log.Instance.Error((ELogModule)305, (ELogAuthor)87, "InfrastructureActivityData初始化 无效activityInfo", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UpdateActivityAllTaskData(infrThemeActivityPb.ActivityTaskData);
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		InfrThemeActivityPb infrThemeActivityPb = data.InfrThemeActivityPb;
		if (infrThemeActivityPb == null)
		{
			Log.Instance.Error((ELogModule)305, (ELogAuthor)87, "InfrastructureActivityDataPhrase 无效activityInfo", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UpdateActivityAllTaskData(infrThemeActivityPb.ActivityTaskData);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckRedDot();
	}

	public bool CheckRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (!GetLimitedTaskReadDot() && !GetShopHasNewRedDot())
		{
			return InfrastructureModel.Instance.GetArchiveRedDot();
		}
		return true;
	}

	public bool GetLimitedTaskReadDot()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		foreach (InfrastructureLimitTaskData value in ActivityTaskDataMap.Values)
		{
			if ((int)value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetShopHasNewRedDot()
	{
		InfrastructureModel instance = InfrastructureModel.Instance;
		int infrRecordObservatoryLevel = instance.GetInfrRecordObservatoryLevel();
		return instance.FireLevel > infrRecordObservatoryLevel;
	}

	public bool GetQuestRedDot()
	{
		int currentQuestId = InfrastructureModel.Instance.GetCurrentQuestId();
		if (currentQuestId == 0)
		{
			return false;
		}
		return QuestNewModel.Instance.CheckQuestRedDotDataState(currentQuestId) == true;
	}

	public ICountDown GetActivityCountDownData()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		double num = ((EndOpenTime > 0) ? ((double)EndOpenTime - TimeUtil.Instance.GetServerTime()) : 0.0);
		if (num <= 1.0)
		{
			num = 1.0;
		}
		ETimeType value = (ETimeType)((num >= 86400.0) ? 3 : ((!(num >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((num >= 86400.0) ? 2 : ((num >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2);
	}

	private void UpdateActivityAllTaskData(ActivityTaskData? data)
	{
		ActivityTaskDataMap.Clear();
		foreach (ActivityTask item in ((data != null) ? data.ActivityTasks : null) ?? new RepeatedField<ActivityTask>())
		{
			InfrastructureLimitTaskData infrastructureLimitTaskData = new InfrastructureLimitTaskData(item.Id);
			infrastructureLimitTaskData.UpdateData(item);
			ActivityTaskDataMap[item.Id] = infrastructureLimitTaskData;
		}
		EventSystem.Instance.Emit(EEventName.InfrastructureActivityTaskDataUpdate);
	}

	public void UpdateActivityTaskData(ActivityTask data)
	{
		if (ActivityTaskDataMap.TryGetValue(data.Id, out InfrastructureLimitTaskData value))
		{
			value.UpdateData(data);
			EventSystem.Instance.Emit(EEventName.InfrastructureActivityTaskDataUpdate);
		}
	}

	public List<InfrastructureLimitTaskData> GetActivityTaskDataList()
	{
		List<InfrastructureLimitTaskData> list = new List<InfrastructureLimitTaskData>(ActivityTaskDataMap.Values);
		list.Sort((InfrastructureLimitTaskData a, InfrastructureLimitTaskData b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			return (a.Status != b.Status) ? (GetStatusPriority(a.Status) - GetStatusPriority(b.Status)) : (a.ConfigId - b.ConfigId);
		});
		for (int num = 0; num < list.Count; num++)
		{
			list[num].Index = num + 1;
		}
		return list;
	}

	private int GetStatusPriority(ActivityTaskState status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)status switch
		{
			1 => 1, 
			0 => 2, 
			2 => 3, 
			_ => 0, 
		};
	}

	public InfrastructureLimitTaskData? GetActivityTaskDataById(int taskId)
	{
		ActivityTaskDataMap.TryGetValue(taskId, out InfrastructureLimitTaskData value);
		return value;
	}

	public List<InfrastructureLimitTaskData> GetActivityTaskDataListByStatus(ActivityTaskState status)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<InfrastructureLimitTaskData> list = new List<InfrastructureLimitTaskData>();
		foreach (InfrastructureLimitTaskData value in ActivityTaskDataMap.Values)
		{
			if (value.Status == status)
			{
				list.Add(value);
			}
		}
		return list;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		foreach (InfrastructureLimitTaskData value in ActivityTaskDataMap.Values)
		{
			if ((int)value.Status != 2)
			{
				return false;
			}
		}
		InfrastructureModel instance = InfrastructureModel.Instance;
		foreach (InfrastructureDefine.IInfrLibraryTaskData libraryTaskDatum in instance.GetLibraryTaskData())
		{
			if ((int)libraryTaskDatum.Status != 2)
			{
				return false;
			}
		}
		foreach (InfrastructureDefine.IInfrLibraryTaskData phoneTaskDatum in instance.GetPhoneTaskData())
		{
			if ((int)phoneTaskDatum.Status != 2)
			{
				return false;
			}
		}
		if (instance.GetAllShopCurrencyNum() != instance.MoneyHistorySpent)
		{
			return false;
		}
		return true;
	}
}
