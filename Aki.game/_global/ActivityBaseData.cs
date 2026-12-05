using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

public class ActivityBaseData
{
	private int IdInternal;

	private ActivityType ActivityType;

	private EActivityTimeType ActivityTimeType;

	private int ActivityOpenType;

	private long BeginShowTimeInternal;

	protected long EndShowTimeInternal;

	private long BeginOpenTimeInternal;

	protected long EndOpenTimeInternal;

	protected long BeginLimitTimeInternal;

	protected long EndLimitTimeInternal;

	protected long BeginRewardTimeInternal;

	protected long EndRewardTimeInternal;

	private EActivityBubbleType BubbleTypeInternal;

	private string BubbleEndShowTimeTextInternal = "";

	private bool IsUnLockInternal;

	private bool IsPreOpenInternal;

	private bool IsFirstOpen;

	private List<int>? PreGuideQuestIds = new List<int>();

	private int ConditionGroupIdInternal;

	private int PreOpenConditionGroupIdInternal;

	private List<int> FinishedConditionIdsInternal = new List<int>();

	private bool IsShowImportantBubbleInternal;

	private string CacheKey = "";

	private long BubbleEndShowTimeInternal;

	public Nullable LocalConfig;

	private bool IsEventRegistered;

	private bool _finishSinkStateCache;

	public int Id => IdInternal;

	public ActivityType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ActivityType;
		}
	}

	public EActivityTimeType TimeType => ActivityTimeType;

	public int OpenType => ActivityOpenType;

	public int Sort
	{
		get
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			if (!LocalConfig.HasValue)
			{
				return -1;
			}
			Activity value;
			if (TimeType == EActivityTimeType.Permanent)
			{
				value = LocalConfig.Value;
				if (value.PermanentSort != -1)
				{
					value = LocalConfig.Value;
					return value.PermanentSort;
				}
				value = LocalConfig.Value;
				return value.Sort;
			}
			value = LocalConfig.Value;
			return value.Sort;
		}
	}

	public long BeginShowTime => BeginShowTimeInternal;

	public long EndShowTime => EndShowTimeInternal;

	public long BeginOpenTime => BeginOpenTimeInternal;

	public long EndOpenTime => EndOpenTimeInternal;

	public long BeginLimitTime => BeginLimitTimeInternal;

	public long EndLimitTime => EndLimitTimeInternal;

	public long BeginRewardTime => BeginRewardTimeInternal;

	public long EndRewardTime => EndRewardTimeInternal;

	public bool FinishShowState
	{
		get
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected I4, but got Unknown
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (!LocalConfig.HasValue)
			{
				return false;
			}
			Activity value = LocalConfig.Value;
			if (!value.ShowTabFinish)
			{
				return false;
			}
			if (!IsUnLock())
			{
				return false;
			}
			try
			{
				if (!GetExDataFinishShowState())
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				ActivityModel.Instance.OpenActivityErrorConfirmBox(Id, (int)Type);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("id", Id);
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)199, (ELogAuthor)38, "[Activity] 活动完成状态异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
			return true;
		}
	}

	public bool FinishSinkState
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (!LocalConfig.HasValue)
			{
				return false;
			}
			Activity value = LocalConfig.Value;
			if (value.SinkTabFinish)
			{
				return FinishShowState;
			}
			return false;
		}
	}

	public bool SortSinkStateCached { get; private set; }

	public virtual bool RedPointShowState
	{
		get
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected I4, but got Unknown
			if (!CheckIfInShowTime())
			{
				return false;
			}
			if (IsHiddenByConfig())
			{
				return false;
			}
			if (IsFirstOpen)
			{
				return true;
			}
			bool flag = IsPreOpenInternal && HasPreOpenCondition();
			if (!IsUnLockInternal && !flag)
			{
				return false;
			}
			try
			{
				if (GetExDataRedPointShowState())
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				ActivityModel.Instance.OpenActivityErrorConfirmBox(Id, (int)Type);
				if (ex != null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("id", Id);
					buffer[1] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)199, (ELogAuthor)38, "[Activity] 活动红点异常", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "[Activity] 活动红点异常", new ReadOnlySpan<(string, object)>(("id", (object)Id)));
				}
			}
			return false;
		}
	}

	public long BubbleEndShowTime
	{
		get
		{
			if (BubbleEndShowTimeInternal > 0)
			{
				return BubbleEndShowTimeInternal;
			}
			if (EndOpenTimeInternal > 0)
			{
				return EndOpenTimeInternal;
			}
			return EndShowTimeInternal;
		}
	}

	public string BubbleEndShowTimeText => BubbleEndShowTimeTextInternal;

	public EActivityBubbleType BubbleType => BubbleTypeInternal;

	public bool IsShowImportantBubble => IsShowImportantBubbleInternal;

	public int ConditionGroupId => ConditionGroupIdInternal;

	public int PreOpenConditionGroupId => PreOpenConditionGroupIdInternal;

	public List<int> FinishedConditionIdList => FinishedConditionIdsInternal;

	public string BgTexturePath
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Activity value = LocalConfig.Value;
			return value.BgResource;
		}
	}

	public string GetCacheKey()
	{
		return CacheKey;
	}

	public virtual long GetProtocolBeginOpenTime()
	{
		return BeginOpenTimeInternal;
	}

	public void CacheSortSinkState()
	{
		SortSinkStateCached = FinishSinkState;
	}

	public EActivityOpenStatus GetActivityOpenStatus()
	{
		if (IsUnLock())
		{
			if (GetPreGuideQuestFinishState())
			{
				return EActivityOpenStatus.Unlocked;
			}
			return EActivityOpenStatus.PreGuideQuestPending;
		}
		if (CanPreOpen())
		{
			return EActivityOpenStatus.CanPreOpen;
		}
		return EActivityOpenStatus.Locked;
	}

	public bool IsHiddenByConfig()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable localConfig = ref LocalConfig;
		if (!localConfig.HasValue)
		{
			return false;
		}
		Activity valueOrDefault = localConfig.GetValueOrDefault();
		return valueOrDefault.HideActivity;
	}

	public void UpdateImportantBubble()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (FinishShowState)
		{
			IsShowImportantBubbleInternal = false;
			return;
		}
		if (!CheckIfInOpenTime())
		{
			IsShowImportantBubbleInternal = false;
			return;
		}
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(this);
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		long num = (BubbleEndShowTimeInternal = timeVisibleAndRemainTime.Item3);
		BubbleEndShowTimeTextInternal = item2;
		if (!item || num <= 0)
		{
			IsShowImportantBubbleInternal = false;
			return;
		}
		ActivityConfig instance = ActivityConfig.Instance;
		Activity value = LocalConfig.Value;
		Nullable activityTimeShow = instance.GetActivityTimeShow(value.TimeShowId);
		if (!activityTimeShow.HasValue)
		{
			IsShowImportantBubbleInternal = false;
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double time = Math.Max((double)num - serverTime, 1.0);
		IRemainTime? val = TimeUtil.Instance.CalculateRemainingTime(time, (ETimeType)3);
		int numberDay = ((val != null) ? val.TimeValue : 0);
		if ((BubbleTypeInternal = ActivityModel.Instance.GetBubbleTypeByTimeInterval(activityTimeShow.Value, numberDay)) != EActivityBubbleType.Important)
		{
			IsShowImportantBubbleInternal = false;
		}
		else
		{
			IsShowImportantBubbleInternal = true;
		}
	}

	public virtual ERedDotName? GetExternalButtonRedPointName()
	{
		return null;
	}

	public virtual int GetExternalButtonRedPointId()
	{
		return 0;
	}

	public virtual bool GetExternalButtonRedPointState()
	{
		return false;
	}

	public bool IsActivityConditionFinished(int conditionId)
	{
		if (IsUnLock())
		{
			return true;
		}
		return FinishedConditionIdsInternal.Contains(conditionId);
	}

	public virtual bool CheckIfInShowTime()
	{
		return CheckIfInTimeInterval(BeginShowTimeInternal, EndShowTimeInternal);
	}

	public bool CheckIfClose()
	{
		if (BeginOpenTimeInternal == -1 && EndOpenTimeInternal == -1)
		{
			return true;
		}
		if (!CheckIfInOpenTime() && !CheckIfInShowTime())
		{
			return true;
		}
		return false;
	}

	public virtual bool CheckIfInOpenTime()
	{
		return CheckIfInTimeInterval(BeginOpenTimeInternal, EndOpenTimeInternal);
	}

	public bool CheckIfInLimitTime()
	{
		if (OpenType == 0)
		{
			return CheckIfInOpenTime();
		}
		if (OpenType == 2)
		{
			return CheckIfInTimeInterval(BeginLimitTimeInternal, EndLimitTimeInternal);
		}
		return false;
	}

	public bool CheckIfInRewardTime()
	{
		return CheckIfInTimeInterval(BeginRewardTimeInternal, EndRewardTimeInternal);
	}

	public bool CheckIfInTimeInterval(long startTime, long endTime)
	{
		if (startTime == -1 && endTime == -1)
		{
			return false;
		}
		if (startTime == 0L && endTime == 0L)
		{
			return true;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)startTime)
		{
			if (endTime == 0L)
			{
				return true;
			}
			if (serverTime <= (double)endTime)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshActivityTimeType(ActivityOpenType configOpenType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		switch ((int)configOpenType)
		{
		case 0:
			ActivityTimeType = EActivityTimeType.TimeLimit;
			break;
		case 1:
			ActivityTimeType = EActivityTimeType.Permanent;
			break;
		case 2:
			ActivityTimeType = ((!CheckIfInLimitTime()) ? EActivityTimeType.Permanent : EActivityTimeType.TimeLimit);
			break;
		default:
			ActivityTimeType = EActivityTimeType.TimeLimit;
			break;
		}
	}

	public List<TItem> GetPreviewReward(int? dropId = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		int num = dropId.GetValueOrDefault();
		if (!dropId.HasValue)
		{
			Activity value;
			if (TimeType == EActivityTimeType.Permanent)
			{
				value = LocalConfig.Value;
				num = value.PermanentPreviewDrop;
			}
			else
			{
				value = LocalConfig.Value;
				num = value.PreviewDrop;
			}
		}
		if (num == 0)
		{
			return list;
		}
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(num);
		object obj;
		if (!dropPackage.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			obj = valueOrDefault.DropPreview();
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		if (dictionary == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			int value2 = item2.Value;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value2);
			list.Add(item);
		}
		return list;
	}

	public string GetTitle()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!LocalConfig.HasValue)
		{
			return "";
		}
		Activity value = LocalConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
	}

	public string GetTitleTextId()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!LocalConfig.HasValue)
		{
			return "";
		}
		Activity value = LocalConfig.Value;
		return value.Title;
	}

	public int GetHelpId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Activity value = LocalConfig.Value;
		return value.HelpId;
	}

	public bool IsUnLock()
	{
		if (IsUnLockInternal)
		{
			return true;
		}
		return false;
	}

	public bool CanPreOpen()
	{
		if (IsPreOpenInternal && HasPreOpenCondition())
		{
			return true;
		}
		return IsPreOpenInternal;
	}

	public bool HasPreOpenCondition()
	{
		return PreOpenConditionGroupIdInternal > 0;
	}

	public bool GetPreGuideQuestFinishState()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		List<int> preGuideQuestIds = PreGuideQuestIds;
		int count = preGuideQuestIds.Count;
		for (int i = 0; i < count; i++)
		{
			if ((int)QuestNewModel.Instance.GetQuestState(preGuideQuestIds[i]) < 3)
			{
				return false;
			}
		}
		if (!IsUnLockInternal)
		{
			return false;
		}
		return true;
	}

	public int GetUnFinishPreGuideQuestId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		List<int> preGuideQuestIds = PreGuideQuestIds;
		int count = preGuideQuestIds.Count;
		for (int i = 0; i < count; i++)
		{
			if ((int)QuestNewModel.Instance.GetQuestState(preGuideQuestIds[i]) < 3)
			{
				return preGuideQuestIds[i];
			}
		}
		return 0;
	}

	public string GetPreShowGuideQuestName()
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<int> list = new List<int>();
		List<int> preGuideQuestIds = PreGuideQuestIds;
		int count = preGuideQuestIds.Count;
		for (int i = 0; i < count; i++)
		{
			if (!QuestNewModel.Instance.CheckQuestFinished(preGuideQuestIds[0]))
			{
				list.Add(preGuideQuestIds[i]);
			}
		}
		count = list.Count;
		for (int j = 0; j < count; j++)
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(QuestNewModel.Instance.GetQuestConfig(list[j]).TidName);
			stringBuilder.Append(configTextByKey);
			if (j != count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		return stringBuilder.ToString();
	}

	public List<int>? GetPreGuideQuestIds()
	{
		return PreGuideQuestIds;
	}

	public void SetIfFirstOpen(bool isFirstOpen)
	{
		IsFirstOpen = isFirstOpen;
	}

	public bool GetIfFirstOpen()
	{
		return IsFirstOpen;
	}

	public void SetFirstOpenFalse()
	{
		if (IsFirstOpen)
		{
			OnSetFirstOpenFalse();
			IsFirstOpen = false;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, IdInternal);
		}
	}

	public bool CheckIfShowTabTime()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (OpenType == 1 || OpenType == 2)
		{
			return false;
		}
		if (!CheckIfInOpenTime())
		{
			return false;
		}
		Activity value = LocalConfig.Value;
		return value.ShowTabTime;
	}

	protected virtual void OnSetFirstOpenFalse()
	{
	}

	protected virtual bool GetExDataFinishShowState()
	{
		return false;
	}

	public virtual bool GetExDataRedPointShowState()
	{
		return false;
	}

	public void ForceClose()
	{
		BeginOpenTimeInternal = -1L;
		EndOpenTimeInternal = -1L;
		BeginShowTimeInternal = -1L;
		EndShowTimeInternal = -1L;
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, IdInternal);
	}

	public void ActivityClose()
	{
		OnActivityClose();
	}

	protected virtual void OnActivityClose()
	{
	}

	public void RegisterEvents()
	{
		if (!IsEventRegistered)
		{
			IsEventRegistered = true;
			OnAddEvents();
		}
	}

	public void UnRegisterEvents()
	{
		if (IsEventRegistered)
		{
			IsEventRegistered = false;
			OnRemoveEvents();
		}
	}

	public void Init(ActivityData data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected I4, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		IdInternal = data.Id;
		ActivityType = data.Type;
		LocalConfig = ActivityConfig.Instance.GetActivityConfig(IdInternal);
		if (LocalConfig.HasValue)
		{
			Activity value = LocalConfig.Value;
			ConditionGroupIdInternal = value.PreConditionGroupId;
			value = LocalConfig.Value;
			PreOpenConditionGroupIdInternal = value.PreOpenCondition;
			value = LocalConfig.Value;
			PreGuideQuestIds = new List<int>(value.PreShowGuideQuest());
		}
		QuestNewModel.Instance.SetActivityQuestData(IdInternal, PreGuideQuestIds.ToArray() ?? new int[0]);
		BeginShowTimeInternal = MathUtils.Instance.LongToBigInt(data.BeginShowTime);
		EndShowTimeInternal = MathUtils.Instance.LongToBigInt(data.EndShowTime);
		BeginOpenTimeInternal = MathUtils.Instance.LongToBigInt(data.BeginOpenTime);
		EndOpenTimeInternal = MathUtils.Instance.LongToBigInt(data.EndOpenTime);
		BeginLimitTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitBeginTime);
		EndLimitTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitEndTime);
		BeginRewardTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitRewardBeginTime);
		EndRewardTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitRewardEndTime);
		IsUnLockInternal = data.IsUnlock;
		IsPreOpenInternal = data.CanPreOpen;
		IsFirstOpen = data.IsFirstOpen;
		FinishedConditionIdsInternal = new List<int>((IEnumerable<int>)data.FinishConditions);
		ActivityOpenType = (int)data.ActivityOpenType;
		RefreshActivityTimeType(data.ActivityOpenType);
		OnInit(data);
		RegisterEvents();
	}

	public void Phrase(ActivityData data)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected I4, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected I4, but got Unknown
		BeginShowTimeInternal = MathUtils.Instance.LongToBigInt(data.BeginShowTime);
		EndShowTimeInternal = MathUtils.Instance.LongToBigInt(data.EndShowTime);
		BeginOpenTimeInternal = MathUtils.Instance.LongToBigInt(data.BeginOpenTime);
		EndOpenTimeInternal = MathUtils.Instance.LongToBigInt(data.EndOpenTime);
		BeginLimitTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitBeginTime);
		EndLimitTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitEndTime);
		BeginRewardTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitRewardBeginTime);
		EndRewardTimeInternal = MathUtils.Instance.LongToBigInt(data.LimitRewardEndTime);
		IsUnLockInternal = data.IsUnlock;
		IsPreOpenInternal = data.CanPreOpen;
		IsFirstOpen = data.IsFirstOpen;
		FinishedConditionIdsInternal = new List<int>((IEnumerable<int>)data.FinishConditions);
		ActivityOpenType = (int)data.ActivityOpenType;
		RefreshActivityTimeType(data.ActivityOpenType);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(data.Id);
		stringBuilder.Append("_");
		stringBuilder.Append(BeginOpenTimeInternal.ToString());
		CacheKey = stringBuilder.ToString();
		if (CheckIfInShowTime())
		{
			RegisterEvents();
		}
		PhraseEx(data);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("Id", IdInternal);
		buffer[1] = ("Type", (int)ActivityType);
		buffer[2] = ("IsUnlock", IsUnLockInternal);
		buffer[3] = ("ShowTime", (BeginShowTimeInternal, EndShowTimeInternal));
		buffer[4] = ("OpenTime", (BeginOpenTimeInternal, EndOpenTimeInternal));
		buffer[5] = ("HasRedDot", RedPointShowState);
		instance.Info((ELogModule)199, (ELogAuthor)38, "活动数据刷新", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, IdInternal);
		TryReportFinishSinkLog();
	}

	private void TryReportFinishSinkLog()
	{
		bool finishSinkState = FinishSinkState;
		if (finishSinkState && !_finishSinkStateCache)
		{
			ActivityModel.Instance?.SendActivityFinishSinkLogData(this);
		}
		_finishSinkStateCache = finishSinkState;
	}

	protected virtual void OnAddEvents()
	{
	}

	protected virtual void OnRemoveEvents()
	{
	}

	protected virtual void OnInit(ActivityData data)
	{
	}

	protected virtual void PhraseEx(ActivityData data)
	{
	}

	public virtual bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}
}
