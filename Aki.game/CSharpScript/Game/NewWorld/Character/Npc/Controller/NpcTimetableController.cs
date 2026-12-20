using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.LevelAi.BehaviorTree;
using CSharpScript.Game.NewWorld.Character.Npc.Component;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.Character.Npc.Controller;

[Controller(0)]
public class NpcTimetableController : ControllerBase
{
	protected float MaxDelaySwitchTime;

	protected readonly Dictionary<long, TimetableSavedData> TimetableSavedDataMap = new Dictionary<long, TimetableSavedData>();

	protected readonly Dictionary<int, TimetableConfigData> TimeScheduleConfigDataMap = new Dictionary<int, TimetableConfigData>();

	protected readonly Dictionary<long, TimetableConfigData> TimeScheduleCache = new Dictionary<long, TimetableConfigData>();

	private static NpcTimetableController? _Instance;

	public static NpcTimetableController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("Schedule.MaxDelayTime", true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			GlobalConfigFromCsv valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Value;
		}
		string text = (string)obj;
		MaxDelaySwitchTime = float.Parse(text ?? "0");
		Net.Instance.Register((ENotifyMessageId)18374, (Action<IMessage, CallbackStatus>)OnTimeScheduleTriggerNotify);
		Net.Instance.Register((ENotifyMessageId)19134, (Action<IMessage, CallbackStatus>)OnTimeScheduleEndNotify);
		Net.Instance.Register((ENotifyMessageId)18147, (Action<IMessage, CallbackStatus>)OnTimeScheduleStopSplineNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18374);
		Net.Instance.UnRegister((ENotifyMessageId)19134);
		Net.Instance.UnRegister((ENotifyMessageId)18147);
		return true;
	}

	protected void OnTimeScheduleTriggerNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TimeScheduleTriggerNotify val = (TimeScheduleTriggerNotify)msg;
		TimetableConfigData timetableConfigData = GetTimetableConfigData(val.TimeScheduleId);
		if (timetableConfigData == null)
		{
			return;
		}
		foreach (long entityId in val.EntityIds)
		{
			TimeScheduleCache[entityId] = timetableConfigData;
			ClearTimetableSavedData(entityId, "Notify");
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
			if (entity != null)
			{
				WorldEntity? entity2 = entity.Entity;
				if (((entity2 != null) ? new bool?(((Entity)entity2).IsInit) : ((bool?)null)) == true)
				{
					((Entity)entity.Entity).GetComponent<NpcTimetableComponent>()?.SwitchTimetable(timetableConfigData, "Notify", bDelay: true);
				}
			}
		}
	}

	protected void OnTimeScheduleEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (long entityId in ((TimeScheduleIdleNotify)msg).EntityIds)
		{
			TimeScheduleCache.Remove(entityId);
			ClearTimetableSavedData(entityId, "Notify");
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
			if (entity != null)
			{
				WorldEntity? entity2 = entity.Entity;
				if (((entity2 != null) ? new bool?(((Entity)entity2).IsInit) : ((bool?)null)) == true)
				{
					((Entity)entity.Entity).GetComponent<NpcTimetableComponent>()?.StopTimetable("Notify", bDelay: true);
				}
			}
		}
	}

	protected void OnTimeScheduleStopSplineNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TimeScheduleStopSplineNotify val = (TimeScheduleStopSplineNotify)msg;
		if (val == null)
		{
			return;
		}
		foreach (long entityId in val.EntityIds)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
			if (entity != null)
			{
				WorldEntity entity2 = entity.Entity;
				if (entity2 != null && ((Entity)entity2).IsInit)
				{
					((Entity)entity.Entity).GetComponent<NpcTimetableComponent>()?.InterruptTimetableSpline("AdjustSceneTime");
				}
			}
		}
	}

	public TimetableConfigData? GetTimeScheduleByCreatureId(long creatureId)
	{
		TimeScheduleCache.TryGetValue(creatureId, out TimetableConfigData value);
		return value;
	}

	protected TimetableConfigData? GetTimetableConfigData(int scheduleId)
	{
		if (!TimeScheduleConfigDataMap.TryGetValue(scheduleId, out TimetableConfigData value))
		{
			TimetableConfigData timetableConfigData = ParseTimeScheduleFromId(scheduleId);
			if (timetableConfigData == null)
			{
				return null;
			}
			TimeScheduleConfigDataMap[scheduleId] = timetableConfigData;
			return timetableConfigData;
		}
		return value;
	}

	protected TimetableConfigData? ParseTimeScheduleFromId(int scheduleId)
	{
		RawTimeScheduleConfigData timeScheduleData = TimeScheduleConfig.Instance.GetTimeScheduleData(scheduleId);
		if (timeScheduleData == null)
		{
			return null;
		}
		TimetableConfigData timetableConfigData = new TimetableConfigData();
		timetableConfigData.BehaviorTreePath = AiBehaviorTreeConfig.Instance.GetAiBehaviorTreeData(timeScheduleData.BehaviorTree)?.BtPath ?? "";
		if (BehaviorTreeDefines.TryParseCommonBtOverride(scheduleId, timeScheduleData.CommonBtOverride, out ICommonBtOverride commonBtOverride))
		{
			timetableConfigData.CommonBtOverride = commonBtOverride;
		}
		if (string.IsNullOrEmpty(timetableConfigData.BehaviorTreePath) && timetableConfigData.CommonBtOverride == null)
		{
			return null;
		}
		int num = timeScheduleData.SplineEntityUid.LastIndexOf('_');
		timetableConfigData.SplineId = int.Parse(timeScheduleData.SplineEntityUid.Substring(num + 1));
		num = timeScheduleData.StartTime.IndexOf(':');
		timetableConfigData.StartTime = int.Parse(timeScheduleData.StartTime.Substring(0, num));
		return timetableConfigData;
	}

	public void SaveTimetableSavedData(long creatureId, TimetableSavedData state)
	{
		TimetableSavedDataMap[creatureId] = state.DeepCopy();
	}

	public void ClearTimetableSavedData(long creatureId, string reason = "")
	{
		if (TimetableSavedDataMap.TryGetValue(creatureId, out TimetableSavedData _))
		{
			TimetableSavedDataMap.Remove(creatureId);
		}
	}

	public TimetableSavedData? GetTimetableSavedData(long creatureId)
	{
		TimetableSavedDataMap.TryGetValue(creatureId, out TimetableSavedData value);
		return value;
	}

	public bool IsInTimeSchedule(Entity entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		return TimeScheduleCache.ContainsKey(component.GetCreatureDataId());
	}

	public float GetMaxDelaySwitchTime()
	{
		return MaxDelaySwitchTime;
	}

	public static NpcTimetableController GetOrCreateInstance()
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
		_Instance = new NpcTimetableController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NpcTimetableController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
