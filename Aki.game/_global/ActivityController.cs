using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitActivityDataOnWorldDone_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityController activityController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = activityController.RequestActivityData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitActivityDataOnWorldDone_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					EventSystem.Instance.Emit(EEventName.ActivityDataInitComplete);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestActivityData_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00b6;
				}
				if (FunctionModel.Instance.IsOpen(10053))
				{
					UniTaskCompletionSource<bool> promise = new UniTaskCompletionSource<bool>();
					ActivityRequest val2 = ActivityRequest.Create();
					Net.Instance.Call((ERequestMessageId)16076, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_0019: Unknown result type (might be due to invalid IL or missing references)
						//IL_0026: Unknown result type (might be due to invalid IL or missing references)
						ActivityResponse val3 = (ActivityResponse)msg;
						if (val3 == null)
						{
							promise.TrySetResult(false);
						}
						else if ((int)val3.ErrorCode != 0)
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15999);
							promise.TrySetResult(false);
						}
						else
						{
							ActivityModel.Instance.OnReceiveMessageData((IReadOnlyList<ActivityData>)val3.Activities);
							ActivityModel.Instance.InitCache();
							promise.TrySetResult(true);
						}
					}), 0);
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestActivityData_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_00b6;
				}
				result = false;
				goto end_IL_0007;
				IL_00b6:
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

	private TimerHandle? CheckActivityTimer;

	private bool IsDataInit;

	private TimerHandle? RefreshTimer;

	private HashSet<Action<float>> RefreshTimerDelegateSet = new HashSet<Action<float>>();

	private static ActivityController? _Instance;

	public static ActivityController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		ActivityManager.Init();
		OnAddOpenViewCheckFunction();
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.CommonActivityView, OpenActivityView);
		IsDataInit = false;
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		ActivityManager.Clear();
		CancelTimer();
		OnRemoveOpenViewCheckFunction();
		IsDataInit = false;
		DisableRefreshTimer();
		return true;
	}

	public void EnableRefreshTimer(float interval)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		if (RefreshTimer == null)
		{
			RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshTimer, interval, 1f, (Stat)null, (string)null, true);
		}
	}

	public void DisableRefreshTimer()
	{
		if (RefreshTimer != null)
		{
			RefreshTimerDelegateSet.Clear();
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	public void RegisterRefreshTimerDelegate(Action<float> @delegate)
	{
		RefreshTimerDelegateSet.Add(@delegate);
	}

	public void UnregisterRefreshTimerDelegate(Action<float> @delegate)
	{
		RefreshTimerDelegateSet.Remove(@delegate);
	}

	private void OnRefreshTimer(float delta)
	{
		if (RefreshTimerDelegateSet.Count == 0)
		{
			return;
		}
		foreach (Action<float> item in RefreshTimerDelegateSet)
		{
			item(delta);
		}
	}

	private void OpenActivityView()
	{
		OpenActivityById(0, EActivityViewOpenType.HotKey);
	}

	protected void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.CommonActivityView, CheckCanOpen, "ActivityController.CheckCanOpen");
	}

	protected void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.CommonActivityView, CheckCanOpen);
	}

	public bool CheckCanOpen(EUiViewName viewName, object param)
	{
		if (!FunctionModel.Instance.IsOpen(10053))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return false;
		}
		return ActivityModel.Instance.GetCurrentShowingActivities().Count != 0;
	}

	public bool CheckCanOpenWithoutPrompt()
	{
		if (!FunctionModel.Instance.IsOpen(10053))
		{
			return false;
		}
		return ActivityModel.Instance.GetCurrentShowingActivities().Count != 0;
	}

	private void CheckActivityActiveState()
	{
		ActivityModel.Instance.RefreshShowingActivities();
	}

	public void ShowActivityRefreshAndBackToBattleView()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
		confirmBoxDataNew.FunctionMap.Add(1, ConfirmCallback);
		confirmBoxDataNew.FunctionMap.Add(0, ConfirmCallback);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		static void ConfirmCallback()
		{
			UiManager.Instance.ResetToBattleView();
		}
	}

	private void ShowActivityClose()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AllActivityClose);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.LocalStorageInitPlayerId, (Action)InitActivityLocalRedPointData);
		EventSystem.Instance.Add<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.LocalStorageInitPlayerId, (Action)InitActivityLocalRedPointData);
		EventSystem.Instance.Remove(EEventName.OnReceiveActivityData, (Delegate)new Action<int, IReadOnlyList<int>>(OnReceiveActivityData));
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
	}

	private void OnReceiveActivityData(int type, IReadOnlyList<int> activityIds)
	{
		InitActivity(type);
	}

	public void InitActivity(int type)
	{
	}

	private void InitActivityLocalRedPointData()
	{
		ActivityModel.Instance.InitCache();
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17864, (Action<IMessage, CallbackStatus>)OnActivityUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18605, (Action<IMessage, CallbackStatus>)OnActivityDisableNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17864);
		Net.Instance.UnRegister((ENotifyMessageId)18605);
	}

	private void OnDataDone()
	{
		InitTimer();
	}

	private void OnWorldDone()
	{
		if (!IsDataInit)
		{
			IsDataInit = true;
			GameModeController.Instance.AddWorldDoneBlocker(InitActivityDataOnWorldDone);
		}
	}

	[AsyncStateMachine(typeof(_003CInitActivityDataOnWorldDone_003Ed__28))]
	private UniTask InitActivityDataOnWorldDone()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitActivityDataOnWorldDone_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitActivityDataOnWorldDone_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		foreach (int closeActivity in closeActivities)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(closeActivity);
			if (activityById != null && IsOpeningActivityRelativeView((int)activityById.Type))
			{
				ShowActivityRefreshAndBackToBattleView();
				break;
			}
		}
	}

	private void OnCrossDay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(RequestActivityData(), (Action<bool>)((bool success) =>
		{
			if (success)
			{
				Log.Instance.Info((ELogModule)199, (ELogAuthor)38, "[CrossDay][Activity] 跨天活动数据刷新完成", default(ReadOnlySpan<(string, object)>));
				EventSystem.Instance.Emit(EEventName.ActivityCrossDayRefresh);
			}
		}));
	}

	private void CancelTimer()
	{
		if (CheckActivityTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CheckActivityTimer);
			CheckActivityTimer = null;
		}
	}

	private void InitTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelTimer();
		CheckActivityTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnCheckActivityTimer, 600000f, 1f, (Stat)null, (string)null, false);
	}

	private void OnCheckActivityTimer(float delta)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RequestActivityData();
	}

	public bool OpenActivityById(int id = 0, EActivityViewOpenType openType = EActivityViewOpenType.Other, object? activityOpenParam = null, Action<bool>? finishCallback = null)
	{
		if (!FunctionModel.Instance.IsOpen(10053))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return false;
		}
		if (ActivityModel.Instance.GetCurrentShowingActivities().Count == 0)
		{
			ShowActivityClose();
			return false;
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.CommonActivityView))
		{
			UiManager.Instance.OpenView(EUiViewName.CommonActivityView, new object[3] { openType, id, activityOpenParam }, (bool success, int viewId) =>
			{
				finishCallback?.Invoke(success);
			});
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.ActivityViewChange, id);
		}
		return true;
	}

	public void OpenActivityContentView(ActivityBaseData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ActivityManager.GetActivityController(data.Type).OpenView(data);
	}

	public void JumpToViewOrOpenPreGuideQuest(ActivityBaseData data, EUiViewName unlockedJumpToViewName, object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		switch (data.GetActivityOpenStatus())
		{
		case EActivityOpenStatus.Unlocked:
			UiManager.Instance.OpenView(unlockedJumpToViewName, param ?? data, finishCallback);
			break;
		case EActivityOpenStatus.PreGuideQuestPending:
		{
			int unFinishPreGuideQuestId = data.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			break;
		}
		}
	}

	public void JumpAndLog(ActivityBaseData data, EUiViewName unlockedJumpToViewName, object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		JumpToViewOrOpenPreGuideQuest(data, unlockedJumpToViewName, param ?? data, finishCallback);
		ActivityModel.Instance.SendActivityViewJumpClickLogData(data);
	}

	public void JumpAndLog(ActivityBaseData data, Action onClicked)
	{
		onClicked();
		ActivityModel.Instance.SendActivityViewJumpClickLogData(data);
	}

	public void JumpAndLog(ActivityBaseData data, Action<ActivityViewJumpClickLogData> onClicked)
	{
		ActivityViewJumpClickLogData defaultActivityViewJumpClickLogData = ActivityModel.Instance.GetDefaultActivityViewJumpClickLogData(data);
		onClicked(defaultActivityViewJumpClickLogData);
		ActivityModel.Instance.SendActivityViewJumpClickLogData(defaultActivityViewJumpClickLogData);
	}

	[AsyncStateMachine(typeof(_003CRequestActivityData_003Ed__40))]
	public UniTask<bool> RequestActivityData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestActivityData_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestActivityData_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestReadActivity(ActivityBaseData? activityData)
	{
		ActivityBaseData? activityBaseData = activityData;
		if (activityBaseData != null && activityBaseData.GetIfFirstOpen())
		{
			ActivityFirstReadRequest val = ActivityFirstReadRequest.Create();
			val.ActivityId = activityData.Id;
			Net.Instance.Call((ERequestMessageId)19271, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				ActivityFirstReadResponse val2 = (ActivityFirstReadResponse)msg;
				if (val2 != null)
				{
					if ((int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19193);
					}
					ActivityModel.Instance.OnReceiveActivityRead(activityData.Id);
				}
			}), 0);
		}
		ActivityModel.Instance.OnReceiveActivityRead(activityData.Id);
	}

	public void RequestPreOpenActivity(ActivityBaseData? activityData, Action<bool>? callback)
	{
		ActivityBaseData? activityBaseData = activityData;
		if (activityBaseData == null || !activityBaseData.CanPreOpen())
		{
			return;
		}
		ActivityPreOpenRequest val = ActivityPreOpenRequest.Create();
		val.ActivityId = activityData.Id;
		Net.Instance.Call((ERequestMessageId)18144, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ActivityPreOpenResponse val2 = (ActivityPreOpenResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26181);
				callback?.Invoke(obj: false);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnActivityPreOpen, activityData.Id);
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	private void OnActivityUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ActivityUpdateNotify val = (ActivityUpdateNotify)msg;
		ActivityModel.Instance.OnActivityUpdate((IReadOnlyList<ActivityData>)val.Activities);
		CheckActivityActiveState();
	}

	private void OnActivityDisableNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ActivityDisableNotify val = (ActivityDisableNotify)msg;
		ActivityModel.Instance.OnDisableActivity((IReadOnlyList<int>)val.ActivityIds);
		CheckActivityActiveState();
	}

	public ActivityBaseData CreateActivityData(ActivityData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ActivityManager.GetActivityController(data.Type).CreateActivityData(data);
	}

	public bool IsOpeningActivityRelativeView(int type)
	{
		return ActivityManager.GetActivityController(type)?.GetIsOpeningActivityRelativeView() ?? false;
	}

	public void OpenActivityConditionView(int activityId)
	{
		if (activityId != 0)
		{
			ActivityConditionGroupData param = new ActivityConditionGroupData(activityId);
			UiManager.Instance.OpenView(EUiViewName.ActivityConditionView, param);
		}
	}

	public void CheckIsActivityClose(int? type = null, int? activityId = null)
	{
		if (activityId.HasValue)
		{
			ActivityBaseData? activityById = ActivityModel.Instance.GetActivityById(activityId.Value);
			if (activityById != null && activityById.CheckIfClose())
			{
				ShowActivityRefreshAndBackToBattleView();
			}
		}
		else
		{
			if (!type.HasValue)
			{
				return;
			}
			foreach (ActivityBaseData item in ActivityModel.Instance.GetActivitiesByType(type.Value))
			{
				if (item.CheckIfClose())
				{
					ShowActivityRefreshAndBackToBattleView();
					break;
				}
			}
		}
	}

	public static ActivityController GetOrCreateInstance()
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
		_Instance = new ActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
