using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class DiceGameController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		public int activityId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				if (num != 1)
				{
					if (viewName == EUiViewName.DiceGameMainView)
					{
						UiManager.Instance.OpenView(EUiViewName.DiceGameMainView, activityId);
						val = UniTask.FromResult<bool>(true).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOpenSubView_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0095;
					}
					val = UniTask.FromResult<bool>(false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOpenSubView_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
				goto end_IL_0007;
				IL_0095:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string BpReachMaxTipsTextId = "FateDice_Reward_ReachMax";

	private static DiceGameController? _Instance;

	public static DiceGameController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (!data.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = data.GetUnFinishPreGuideQuestId();
			if (unFinishPreGuideQuestId > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
		}
		else
		{
			DiceGameEntryController.OpenNpcMap(data.Id, 0, EDiceGameMapOpenSource.Terminal);
		}
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__1))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public DiceGameActivityData? GetActivityData(int activityId)
	{
		return ActivityModel.Instance.GetActivityById(activityId) as DiceGameActivityData;
	}

	internal bool HasLimitedRewardCountdown(int activityId)
	{
		DiceGameActivityData activityData = GetActivityData(activityId);
		if (activityData != null && activityData.EndLimitTime > 0)
		{
			return activityData.CheckIfInRewardTime();
		}
		return false;
	}

	public bool CheckLimitedRewardTimeOrBackToBattleView(int activityId)
	{
		DiceGameActivityData activityData = GetActivityData(activityId);
		if (activityData == null || activityData.CheckIfInRewardTime())
		{
			return true;
		}
		ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		return false;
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
		Net.Instance.Register((ENotifyMessageId)27463, (Action<IMessage, CallbackStatus>)DiceGameMatchController.Instance.OnMatchSettleNotify);
		DiceGameMatchController.Instance.Enable();
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26222);
		Net.Instance.UnRegister((ENotifyMessageId)25779);
		Net.Instance.UnRegister((ENotifyMessageId)21852);
		Net.Instance.UnRegister((ENotifyMessageId)23566);
		Net.Instance.UnRegister((ENotifyMessageId)27463);
		DiceGameMatchController.Instance.Disable();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ActivityBpDataChanged, OnBpDataChanged);
		EventSystem.Instance.Add<int, int>(EEventName.ActivityBpLevelUp, OnBpLevelUp);
		EventSystem.Instance.Add<int>(EEventName.ActivityBpExpOverflow, OnBpExpOverflow);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int>(EEventName.ActivityBpDataChanged, OnBpDataChanged);
		EventSystem.Instance.Remove<int, int>(EEventName.ActivityBpLevelUp, OnBpLevelUp);
		EventSystem.Instance.Remove<int>(EEventName.ActivityBpExpOverflow, OnBpExpOverflow);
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

	private void OnBpExpOverflow(int activityId)
	{
		if (GetActivityData(activityId) != null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("FateDice_Reward_ReachMax");
		}
	}

	private void OnRankUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		DiceGameRankUpdateNotify val = (DiceGameRankUpdateNotify)(object)((msg is DiceGameRankUpdateNotify) ? msg : null);
		if (val != null && val.RankInfo != null)
		{
			int num = val.ActivityId;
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
