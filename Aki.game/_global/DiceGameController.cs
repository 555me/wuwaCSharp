using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf;

[Controller(0)]
public class DiceGameController : ActivityControllerBase
{
	private static DiceGameController? _Instance;

	public static DiceGameController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DiceGameMainView, data.Id);
	}

	public DiceGameActivityData? GetActivityData(int activityId)
	{
		return ActivityModel.Instance.GetActivityById(activityId) as DiceGameActivityData;
	}

	public List<DiceGameActivityData> GetCurrentActivityDataList()
	{
		List<DiceGameActivityData> list = new List<DiceGameActivityData>();
		foreach (ActivityBaseData item2 in ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)121))
		{
			if (item2 is DiceGameActivityData item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityDice";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new DiceGameActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new DiceGameActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DiceGameUnlockTipView);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26222, (Action<IMessage, CallbackStatus>)OnRankUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)25779, (Action<IMessage, CallbackStatus>)OnNpcUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)21852, (Action<IMessage, CallbackStatus>)OnItemUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23566, (Action<IMessage, CallbackStatus>)DiceGameMatchController.Instance.OnMatchInitNotify);
		Net.Instance.Register((ENotifyMessageId)19826, (Action<IMessage, CallbackStatus>)DiceGameMatchController.Instance.OnMatchSnapshotNotify);
		Net.Instance.Register((ENotifyMessageId)27463, (Action<IMessage, CallbackStatus>)DiceGameMatchController.Instance.OnMatchSettleNotify);
		DiceGameMatchController.Instance.Enable();
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26222);
		Net.Instance.UnRegister((ENotifyMessageId)25779);
		Net.Instance.UnRegister((ENotifyMessageId)21852);
		Net.Instance.UnRegister((ENotifyMessageId)23566);
		Net.Instance.UnRegister((ENotifyMessageId)19826);
		Net.Instance.UnRegister((ENotifyMessageId)27463);
		DiceGameMatchController.Instance.Disable();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ActivityBpDataChanged, OnBpDataChanged);
		EventSystem.Instance.Add<int, int>(EEventName.ActivityBpLevelUp, OnBpLevelUp);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int>(EEventName.ActivityBpDataChanged, OnBpDataChanged);
		EventSystem.Instance.Remove<int, int>(EEventName.ActivityBpLevelUp, OnBpLevelUp);
	}

	private void OnBpDataChanged(int activityId)
	{
		if (GetActivityData(activityId) != null)
		{
			DiceGameModel.Instance.NotifyBpDataChanged(activityId);
		}
	}

	private void OnBpLevelUp(int activityId, int bpLevel)
	{
		if (GetActivityData(activityId) != null)
		{
			DiceGameModel.Instance.ShowBpLevelUp(bpLevel);
		}
	}

	private void OnRankUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		DiceGameRankUpdateNotify val = (DiceGameRankUpdateNotify)(object)((msg is DiceGameRankUpdateNotify) ? msg : null);
		if (val != null && val.RankInfo != null)
		{
			int num = 0;
			if (num <= 0)
			{
				List<DiceGameActivityData> currentActivityDataList = GetCurrentActivityDataList();
				num = ((currentActivityDataList.Count == 1) ? currentActivityDataList[0].Id : 0);
			}
			DiceGameActivityData activityData = GetActivityData(num);
			DiceGameViewData diceGameViewData = activityData?.GetViewData();
			if (diceGameViewData == null)
			{
				RefreshActivityIfOwned(num);
			}
			else
			{
				activityData.SetViewData(diceGameViewData.WithRank(val.RankInfo));
			}
		}
	}

	private void OnItemUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		DiceGameItemUpdateNotify val = (DiceGameItemUpdateNotify)(object)((msg is DiceGameItemUpdateNotify) ? msg : null);
		if (val == null || val.InfoList.Count == 0)
		{
			return;
		}
		foreach (DiceGameActivityData currentActivityData in GetCurrentActivityDataList())
		{
			DiceGameViewData viewData = currentActivityData.GetViewData();
			if (viewData != null)
			{
				currentActivityData.SetViewData(viewData.WithItemUpdates((IEnumerable<DiceGameItemUpdateInfo>)val.InfoList));
			}
		}
	}

	private void OnNpcUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		DiceGameNpcEntryUpdateNotify val = (DiceGameNpcEntryUpdateNotify)(object)((msg is DiceGameNpcEntryUpdateNotify) ? msg : null);
		if (val == null)
		{
			return;
		}
		Dictionary<int, List<DiceGameNpcEntry>> dictionary = new Dictionary<int, List<DiceGameNpcEntry>>();
		foreach (DiceGameNpcEntry npcEntry in val.NpcEntryList)
		{
			Nullable npc = DiceGameConfig.Instance.GetNpc(npcEntry.NpcId);
			int num;
			if (!npc.HasValue)
			{
				num = 0;
			}
			else
			{
				DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
				num = valueOrDefault.ActivityId;
			}
			int num2 = num;
			if (num2 > 0)
			{
				if (!dictionary.TryGetValue(num2, out var value))
				{
					value = new List<DiceGameNpcEntry>();
					dictionary.Add(num2, value);
				}
				value.Add(npcEntry);
			}
		}
		foreach (var (activityId, updates) in dictionary)
		{
			DiceGameActivityData activityData = GetActivityData(activityId);
			DiceGameViewData diceGameViewData = activityData?.GetViewData();
			if (diceGameViewData == null)
			{
				RefreshActivityIfOwned(activityId);
			}
			else
			{
				activityData.SetViewData(diceGameViewData.WithNpcUpdates(updates));
			}
		}
	}

	private void RefreshActivityIfOwned(int activityId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (activityId > 0 && GetActivityData(activityId) != null)
		{
			UniTaskExtensions.Forget<DiceGameViewData>(DiceGameEntryController.RefreshActivityAsync(activityId));
		}
	}

	protected override bool OnClear()
	{
		DiceGameOutgameController.Reset();
		((ModelBase)DiceGameModel.Instance).Clear();
		return base.OnClear();
	}

	public static DiceGameController GetOrCreateInstance()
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
		_Instance = new DiceGameController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DiceGameController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
