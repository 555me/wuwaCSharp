using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.SolarSchool;
using UnrealEngine;

namespace CSharpScript.Game.Module.ActivityAction;

[Model(0)]
public class ActivityActionModel : ModelBase
{
	private readonly List<ActivityActionExecuteHandler> Handlers = new List<ActivityActionExecuteHandler>();

	private readonly List<ActivityActionExecuteHandler> PendingAdd = new List<ActivityActionExecuteHandler>();

	private readonly List<ActivityActionExecuteHandler> PendingRemove = new List<ActivityActionExecuteHandler>();

	private bool InTick;

	private const int LeakWarnThreshold = 256;

	private bool LeakWarned;

	private int TickerId = -1;

	private static ActivityActionModel? _Instance;

	public int HandlerCount => Handlers.Count + PendingAdd.Count;

	public bool IsTicking => TickerId != -1;

	public static ActivityActionModel Instance => _Instance;

	protected override bool OnInit()
	{
		RegisterAll();
		if (!IsTicking)
		{
			Ticker val = TickSystem.Instance.Add((Action<float>)Tick, "ActivityActionModel", (ETickingGroup)0, true, 0, false);
			if (val != null)
			{
				TickerId = val.Id;
			}
		}
		return true;
	}

	private static void RegisterAll()
	{
		ActivityActionFactory instance = ActivityActionFactory.Instance;
		Register(instance, EActivityActionType.SolarSchoolAvg, () => new SolarSchoolAvgAction());
		Register(instance, EActivityActionType.SolarSchoolReward, () => new SolarSchoolRewardAction());
		Register(instance, EActivityActionType.SolarSchoolBehavior, () => new SolarSchoolBehaviorAction());
		Register(instance, EActivityActionType.SolarSchoolEventCheck, () => new SolarSchoolEventCheckGameplay());
		Register(instance, EActivityActionType.SolarSchoolAffairs, () => new SolarSchoolAffairsGameplay());
		Register(instance, EActivityActionType.SolarSchoolLetter, () => new SolarSchoolLetterGameplay());
		Register(instance, EActivityActionType.SolarSchoolForum, () => new SolarSchoolForumGameplay());
		Register(instance, EActivityActionType.SolarSchoolExam, () => new SolarSchoolExamGameplay());
		Register(instance, EActivityActionType.SolarSchoolFavorLevel, () => new SolarSchoolFavorLevelAction());
		Register(instance, EActivityActionType.SolarSchoolScoreNotify, () => new SolarSchoolScoreNotifyGameplay());
		Register(instance, EActivityActionType.SolarSchoolEnding, () => new SolarSchoolEndingAction());
		Register(instance, EActivityActionType.SolarSchoolPopup, () => new SolarSchoolPopupAction());
		Register(instance, EActivityActionType.SolarSchoolAvgParam, () => new SolarSchoolAvgParamAction());
		Register(instance, EActivityActionType.SolarSchoolAvgDialogue, () => new SolarSchoolAvgDialogueAction());
		Register(instance, EActivityActionType.SolarSchoolScratchTicket, () => new SolarSchoolScratchTicketGameplay());
		Register(instance, EActivityActionType.SolarSchoolSpecialBehaviorAccept, () => new SolarSchoolSpecialBehaviorAcceptAction());
		Register(instance, EActivityActionType.SolarSchoolShop, () => new SolarSchoolShopAction());
		Register(instance, EActivityActionType.SolarSchoolGiveGift, () => new SolarSchoolGiveGiftAction());
		Register(instance, EActivityActionType.SolarSchoolEndingTimeSwitch, () => new SolarSchoolEndingTimeSwitchAction());
		Register(instance, EActivityActionType.SolarSchoolInfluenceLevel, () => new SolarSchoolInfluenceLevelAction());
		Register(instance, EActivityActionType.SolarSchoolTimeSlotSwitch, () => new SolarSchoolTimeSlotSwitchAction());
		Register(instance, EActivityActionType.SolarSchoolGoHome, () => new SolarSchoolGoHomeAction());
		Register(instance, EActivityActionType.SolarSchoolDayTransition, () => new SolarSchoolDayTransitionAction());
		Register(instance, EActivityActionType.SolarSchoolFullScreenDayTransition, () => new SolarSchoolFullScreenDayTransitionAction());
		Register(instance, EActivityActionType.SolarSchoolPrizeDrawing, () => new SolarSchoolPrizeDrawingGameplay());
		Register(instance, EActivityActionType.SolarSchoolMonthSummary, () => new SolarSchoolMonthSummaryAction());
		Register(instance, EActivityActionType.SolarSchoolEndingSummary, () => new SolarSchoolEndingSummaryAction());
		Register(instance, EActivityActionType.SolarSchoolMapUnlock, () => new SolarSchoolMapUnlockAction());
		Register(instance, EActivityActionType.SolarSchoolSaveReminder, () => new SolarSchoolSaveReminderAction());
		Register(instance, EActivityActionType.SolarSchoolAttrImportant, () => new SolarSchoolAttrImportantAction());
		Register(instance, EActivityActionType.SolarSchoolSkipDays, () => new SolarSchoolSkipDaysAction());
		Register(instance, EActivityActionType.SolarSchoolItemGetPopup, () => new SolarSchoolItemGetPopupAction());
	}

	private static void Register(ActivityActionFactory factory, EActivityActionType type, Func<ActivityActionBase> creator)
	{
		if (!factory.IsRegistered(type))
		{
			factory.Register(type, creator);
		}
	}

	protected override bool OnClear()
	{
		if (IsTicking)
		{
			TickSystem.Instance.Remove(TickerId);
			TickerId = -1;
		}
		ClearAllHandlers();
		return true;
	}

	public ActivityActionExecuteHandler GetHandler()
	{
		ActivityActionExecuteHandler activityActionExecuteHandler = new ActivityActionExecuteHandler();
		if (InTick)
		{
			PendingAdd.Add(activityActionExecuteHandler);
		}
		else
		{
			Handlers.Add(activityActionExecuteHandler);
		}
		CheckLeak();
		return activityActionExecuteHandler;
	}

	public ActivityActionBase? CreateAction(int actionId, EActivityCategory expectedCategory = EActivityCategory.None)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigActivityActionById.GetConfig(actionId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)79, "ActivityActionModel 获取 ActivityAction 配置失败", new ReadOnlySpan<(string, object)>(("actionId", (object)actionId)));
			return null;
		}
		ActivityAction value = config.Value;
		if (!CheckCategory(actionId, value.ActionType, expectedCategory))
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < value.ActionParamsLength; i++)
		{
			Nullable val = value.ActionParams(i);
			if (val.HasValue)
			{
				DicStringString value2 = val.Value;
				if (!string.IsNullOrEmpty(value2.Key))
				{
					value2 = val.Value;
					string key = value2.Key;
					value2 = val.Value;
					dictionary[key] = value2.Value ?? string.Empty;
				}
			}
		}
		ActivityActionBase activityActionBase = ActivityActionFactory.Instance.Create((EActivityActionType)value.ActionType, dictionary);
		if (activityActionBase == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("actionId", actionId);
			buffer[1] = ("ActionType", value.ActionType);
			instance.Error((ELogModule)202, (ELogAuthor)79, "ActivityActionModel 根据配置创建 action 失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		activityActionBase.ActionId = actionId;
		return activityActionBase;
	}

	private bool CheckCategory(int actionId, int actionType, EActivityCategory expectedCategory)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (expectedCategory == EActivityCategory.None)
		{
			return true;
		}
		Nullable config = ConfigActivityActionClientTypeById.GetConfig(actionType, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("actionId", actionId);
			buffer[1] = ("ActionType", actionType);
			instance.Error((ELogModule)202, (ELogAuthor)79, "ActivityActionModel 找不到 ActionType 的类型配置，无法校验玩法大类", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ActivityActionClientType value = config.Value;
		EActivityCategory category = (EActivityCategory)value.Category;
		if (category != expectedCategory)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("actionId", actionId);
			buffer2[1] = ("ActionType", actionType);
			buffer2[2] = ("category", category);
			buffer2[3] = ("expectedCategory", expectedCategory);
			instance2.Error((ELogModule)202, (ELogAuthor)79, "ActivityActionModel ActionType 不属于当前玩法，已拒绝创建", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		return true;
	}

	public void PushAction(ActivityActionExecuteHandler handler, int actionId)
	{
		if (handler != null)
		{
			ActivityActionBase activityActionBase = CreateAction(actionId);
			if (activityActionBase != null)
			{
				handler.Push(activityActionBase);
			}
		}
	}

	internal void Release(ActivityActionExecuteHandler executeHandler)
	{
		if (InTick)
		{
			PendingRemove.Add(executeHandler);
		}
		else
		{
			Handlers.Remove(executeHandler);
		}
	}

	private void ClearAllHandlers()
	{
		ActivityActionExecuteHandler[] array = Handlers.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Dispose();
		}
		Handlers.Clear();
		PendingAdd.Clear();
		PendingRemove.Clear();
		LeakWarned = false;
	}

	public void Tick(float delta)
	{
		InTick = true;
		foreach (ActivityActionExecuteHandler handler in Handlers)
		{
			handler.Tick(delta);
		}
		InTick = false;
		if (PendingRemove.Count > 0)
		{
			foreach (ActivityActionExecuteHandler item in PendingRemove)
			{
				Handlers.Remove(item);
			}
			PendingRemove.Clear();
		}
		if (PendingAdd.Count > 0)
		{
			Handlers.AddRange(PendingAdd);
			PendingAdd.Clear();
		}
	}

	private void CheckLeak()
	{
		if (!LeakWarned && HandlerCount >= 256)
		{
			LeakWarned = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HandlerCount", HandlerCount);
			buffer[1] = ("Threshold", 256);
			instance.Warn((ELogModule)202, (ELogAuthor)79, "ActivityActionModel 存活 Handler 数超阈值，疑似业务忘记 Dispose", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public static ActivityActionModel GetOrCreateInstance()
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
		_Instance = new ActivityActionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityActionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
