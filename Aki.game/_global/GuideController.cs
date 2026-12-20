using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.GroupInfo;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class GuideController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForCurrentTutorialFinish_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				Dictionary<int, GuideGroupInfo> currentGroupMap = GuideModel.Instance.CurrentGroupMap;
				if (currentGroupMap != null)
				{
					List<UniTask> list = new List<UniTask>();
					Dictionary<int, GuideGroupInfo>.ValueCollection.Enumerator enumerator = currentGroupMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							GuideGroupInfo current = enumerator.Current;
							List<CSharpScript.Game.Guide.StepInfo.GuideStepInfo>.Enumerator enumerator2 = current.StepInfoList.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									GuideStep config = enumerator2.Current.Config;
									if (config.ContentType == 3 && current.FinishPromise != null)
									{
										list.Add(current.FinishPromise.Promise);
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (list.Count > 0)
					{
						UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForCurrentTutorialFinish_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_011b;
					}
				}
				goto end_IL_0007;
				IL_011b:
				val.GetResult();
				end_IL_0007:;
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

	private readonly Dictionary<int, ConditionPassCallback> AutoOpenConditionCallBackMap = new Dictionary<int, ConditionPassCallback>();

	private readonly int[] OnWorldDoneGuideKillList = new int[1] { 20013 };

	private bool GmEnableFocusTextPosTickInternal = true;

	private static GuideController? _Instance;

	public bool GmEnableFocusTextPosTick
	{
		get
		{
			return GmEnableFocusTextPosTickInternal;
		}
		set
		{
			GmEnableFocusTextPosTickInternal = value;
		}
	}

	public static GuideController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22455, (Action<IMessage, CallbackStatus>)OnGuideGroupOpenByServer);
		Net.Instance.Register((ENotifyMessageId)27588, (Action<IMessage, CallbackStatus>)OnGuideGroupResetNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22455);
		Net.Instance.UnRegister((ENotifyMessageId)27588);
	}

	private void OnGuideGroupOpenByServer(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		GuideCondDoneNotify val = (GuideCondDoneNotify)msg;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "服务端发来的GuideTriggerNotify为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int groupId = val.GroupId;
		TryStartGuide(groupId);
	}

	private void OnGuideGroupResetNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		GuideGroupResetNotify val = (GuideGroupResetNotify)msg;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "服务端发来的GuideGroupResetNotify为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (int groupId in val.GroupIds)
		{
			ResetFinishedGuide(groupId);
		}
	}

	private void OnAutoOpenConditionPass(object[]? param)
	{
		if (!TryStartGuide((int)param[0]))
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerResetEvent);
		}
	}

	private void RegisterEventsForAllAutoOpenConditions()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (GuideGroup item in GuideConfig.Instance.GetAllGroup())
		{
			GuideGroup current = item;
			int autoOpenCondition = current.AutoOpenCondition;
			if (autoOpenCondition != 0)
			{
				int id = current.Id;
				if (GuideModel.Instance.CanGroupInvoke(id) && !AutoOpenConditionCallBackMap.ContainsKey(id))
				{
					ConditionPassCallback conditionPassCallback = new ConditionPassCallback(OnAutoOpenConditionPass, new object[1] { id });
					LevelConditionRegistry.Instance.RegisterConditionGroup(autoOpenCondition, conditionPassCallback);
					AutoOpenConditionCallBackMap.Add(id, conditionPassCallback);
				}
			}
		}
	}

	private void UnRegisterEventsForAllAutoOpenConditions()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (GuideGroup item in GuideConfig.Instance.GetAllGroup())
		{
			GuideGroup current = item;
			int autoOpenCondition = current.AutoOpenCondition;
			if (autoOpenCondition != 0)
			{
				int id = current.Id;
				if (AutoOpenConditionCallBackMap.TryGetValue(id, out ConditionPassCallback value))
				{
					LevelConditionRegistry.Instance.UnRegisterConditionGroup(autoOpenCondition, value);
					AutoOpenConditionCallBackMap.Remove(id);
				}
			}
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.GuideGroupOpening, OnGuideGroupOpening);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.OnBlackFadeScreenFinish, (Action)OnBlackFadeScreenFinish);
		EventSystem.Instance.Add<bool>(EEventName.BattleSettlementStateChanged, OnGuideTutorialEnabled);
		EventSystem.Instance.Add<bool, string>(EEventName.OnCameraSequenceSetUiVisible, OnCameraSequenceSetUiVisible);
		EventSystem.Instance.Add<string>(EEventName.OnGuideTriggerEvent, LogGuideTriggerEvent);
		EventSystem.Instance.Add(EEventName.NotifyGuideBreakFocus, (Action)OnNotifyGuideBreakFocus);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.GuideGroupOpening, (Delegate)new Action<int, bool>(OnGuideGroupOpening));
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.OnBlackFadeScreenFinish, (Action)OnBlackFadeScreenFinish);
		EventSystem.Instance.Remove(EEventName.BattleSettlementStateChanged, (Delegate)new Action<bool>(OnGuideTutorialEnabled));
		EventSystem.Instance.Remove(EEventName.OnCameraSequenceSetUiVisible, (Delegate)new Action<bool, string>(OnCameraSequenceSetUiVisible));
		EventSystem.Instance.Remove(EEventName.OnGuideTriggerEvent, (Delegate)new Action<string>(LogGuideTriggerEvent));
		EventSystem.Instance.Remove(EEventName.NotifyGuideBreakFocus, (Action)OnNotifyGuideBreakFocus);
		UnRegisterEventsForAllAutoOpenConditions();
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.GuideTutorialView, CanOpenTutorial, "GuideController.CanOpenTutorial");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.GuideTutorialPopView, CanOpenTutorial, "GuideController.CanOpenTutorial");
	}

	private static void LogGuideTriggerEvent(string name)
	{
	}

	private static bool CanOpenTutorial(EUiViewName viewName, object param)
	{
		return !BattleUiModel.Instance.IsInBattleSettlement;
	}

	public void InvokeGuideGroupByGm(int groupId, bool isfake)
	{
		GuideModel.Instance.IsGmInvoke = true;
		GuideGroupInfo guideGroupInfo = GuideModel.Instance.TryGetGuideGroup(groupId);
		GuideModel.Instance.IsGmInvoke = false;
		if (guideGroupInfo == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "引导组  数据创建失败！", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
			return;
		}
		guideGroupInfo.IsFake = isfake;
		if (isfake)
		{
			if (guideGroupInfo.StateMachine.CurrentState != EGuideGroupState.Init)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "(GM)引导组  正在执行中, 不再重复执行", new ReadOnlySpan<(string, object)>(("group.Id", (object)guideGroupInfo.Id)));
			}
			else
			{
				guideGroupInfo.SwitchState(EGuideGroupState.Executing);
			}
		}
		else
		{
			TryStartGuide(groupId);
		}
	}

	private void OnGuideGroupOpening(int groupId, bool isPreExecute)
	{
		GuideTriggerRequest val = GuideTriggerRequest.Create();
		val.GroupId = groupId;
		Net.Instance.Call((ERequestMessageId)16798, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			GuideTriggerResponse val2 = (GuideTriggerResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				GuideModel.Instance.SwitchGroupState(groupId, EGuideGroupState.Init);
				if (val2 != null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21948, (IReadOnlyList<string>?)val2.ErrorParams);
				}
			}
			else if (!isPreExecute)
			{
				GuideModel.Instance.SwitchGroupState(groupId, EGuideGroupState.Executing);
			}
		}), 0);
	}

	public void FinishGuide(int groupId, bool isFake = false)
	{
		if (isFake)
		{
			OnGuideFinished(groupId);
			return;
		}
		GuideFinishRequest val = GuideFinishRequest.Create();
		val.GroupId = groupId;
		Net.Instance.Call((ERequestMessageId)25632, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			GuideFinishResponse val2 = (GuideFinishResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				Nullable val3 = ((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				bool flag = val2 == null;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("组Id", groupId);
				buffer[1] = ("errorCode", val3);
				buffer[2] = ("responseNull", flag);
				instance.Error((ELogModule)52, (ELogAuthor)16, "引导请求服务端完成失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			OnGuideFinished(groupId);
		}), 0);
	}

	private static void OnNotifyGuideBreakFocus()
	{
		GuideModel.Instance.BreakTypeViewStep(EGuideViewType.GuideFocus);
	}

	private static void OnActiveBattleView()
	{
		GuideModel.Instance.ShowFailedOpenTutorialView();
	}

	private static void OnBlackFadeScreenFinish()
	{
		GuideModel.Instance.ShowFailedOpenTutorialView();
	}

	private static void OnGuideTutorialEnabled(bool state)
	{
		GuideModel.Instance.ShowFailedOpenTutorialView();
	}

	private static void OnWorldDone()
	{
		GuideModel.Instance.EnsureCurrentDungeonId();
	}

	private void OnWorldDoneAndCloseLoading()
	{
		Dictionary<int, GuideGroupInfo> currentGroupMap = GuideModel.Instance.CurrentGroupMap;
		if (currentGroupMap == null)
		{
			return;
		}
		int[] onWorldDoneGuideKillList = OnWorldDoneGuideKillList;
		foreach (int num in onWorldDoneGuideKillList)
		{
			if (currentGroupMap.TryGetValue(num, out var value))
			{
				Log.Instance.Info((ELogModule)52, (ELogAuthor)16, "引导组在场景加载完成（包括客户端加载和服务器交互确认）前被触发，强制终止引导", new ReadOnlySpan<(string, object)>(("GuideGroupId", (object)num)));
				value.Break();
				currentGroupMap.Remove(num);
			}
		}
	}

	public void GmCleanGuideData()
	{
		GuideModel.Instance.GmResetAllGuideGroup();
		UnRegisterEventsForAllAutoOpenConditions();
		RegisterEventsForAllAutoOpenConditions();
	}

	public void OnGmCleanGuideGroupDataByGroupId(int groupId)
	{
		ResetFinishedGuide(groupId);
	}

	private void OnEnterGameSuccess()
	{
		GuideInfoRequest val = GuideInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)17573, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			GuideInfoResponse val2 = (GuideInfoResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "服务端发来的GuideInfoNotify为空", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				foreach (int guideGroupFinish in val2.GuideGroupFinishList)
				{
					GuideModel.Instance.FinishGroup(guideGroupFinish);
				}
				RegisterEventsForAllAutoOpenConditions();
			}
		}), 0);
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		GuideModel.Instance.ClearAllGroup();
	}

	private void OnCameraSequenceSetUiVisible(bool isVisible, string cameraName)
	{
		if (!(cameraName != "MainCamera"))
		{
			GuideModel.Instance.ShouldBlockGuideBecauseUiNotRender = !isVisible;
		}
	}

	public bool TryStartGuide(int guideId)
	{
		GuideGroupInfo guideGroupInfo = GuideModel.Instance.TryGetGuideGroup(guideId);
		if (guideGroupInfo == null)
		{
			return false;
		}
		guideGroupInfo.SwitchState(EGuideGroupState.Opening);
		return true;
	}

	public int StartStandaloneStep(int stepId, Action<bool>? onCompleted = null)
	{
		GuideGroupInfo guideGroupInfo = GuideModel.Instance.CreateStandaloneStepGroup(stepId, onCompleted);
		if (guideGroupInfo == null)
		{
			return 0;
		}
		guideGroupInfo.SwitchState(EGuideGroupState.Executing);
		return guideGroupInfo.Id;
	}

	public void StopStandaloneStep(int standaloneGroupId)
	{
		if (standaloneGroupId < 0)
		{
			GuideModel.Instance.CancelStandaloneGroupById(standaloneGroupId);
		}
	}

	public bool TryFinishGuide(int guideId)
	{
		if (GuideModel.Instance.IsGroupFinished(guideId).Value)
		{
			return false;
		}
		FinishGuide(guideId);
		return true;
	}

	public void TryFinishRunningGuides()
	{
		int[] runningGroupIdList = GuideModel.Instance.GetRunningGroupIdList();
		foreach (int guideId in runningGroupIdList)
		{
			TryFinishGuide(guideId);
		}
	}

	public void FinishGuideGm(int groupId)
	{
		if (!GuideModel.Instance.CheckGuideInfoExist(groupId))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "引导GM命令请求完成时错误, 当前引导数据不存在", new ReadOnlySpan<(string, object)>(("引导Id", (object)groupId)));
		}
		else
		{
			OnGuideFinished(groupId);
		}
	}

	private void OnGuideFinished(int groupId)
	{
		GuideModel.Instance.FinishGroup(groupId);
		UnRegisterEventsForAutoOpenCondition(groupId);
		EventSystem.Instance.Emit(EEventName.GuideGroupFinished, groupId);
	}

	public void ResetFinishedGuide(int groupId)
	{
		if (GuideModel.Instance.IsGroupFinished(groupId).Value)
		{
			GuideModel.Instance.ResetFinishedGuide(groupId);
			RegisterEventsForAutoOpenCondition(groupId);
		}
	}

	private void RegisterEventsForAutoOpenCondition(int groupId)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (AutoOpenConditionCallBackMap.ContainsKey(groupId) || !GuideModel.Instance.CanGroupInvoke(groupId))
		{
			return;
		}
		Nullable val = GuideConfig.Instance.GetGroup(groupId);
		if (!val.HasValue)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)96, "注册引导自动触发条件时配置不存在", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
			return;
		}
		GuideGroup value = val.Value;
		int autoOpenCondition = value.AutoOpenCondition;
		if (autoOpenCondition != 0)
		{
			ConditionPassCallback conditionPassCallback = new ConditionPassCallback(OnAutoOpenConditionPass, new object[1] { groupId });
			LevelConditionRegistry.Instance.RegisterConditionGroup(autoOpenCondition, conditionPassCallback);
			AutoOpenConditionCallBackMap.Add(groupId, conditionPassCallback);
		}
	}

	private void UnRegisterEventsForAutoOpenCondition(int groupId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (AutoOpenConditionCallBackMap.TryGetValue(groupId, out ConditionPassCallback value) && !GuideModel.Instance.CanGroupInvoke(groupId))
		{
			GuideGroup value2 = GuideConfig.Instance.GetGroup(groupId).Value;
			int autoOpenCondition = value2.AutoOpenCondition;
			if (autoOpenCondition != 0)
			{
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(autoOpenCondition, value);
				AutoOpenConditionCallBackMap.Remove(groupId);
			}
		}
	}

	public bool CheckAvailableWhenOnline(EGuideOnlineMode modeInGuideCfg)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			if (modeInGuideCfg != EGuideOnlineMode.OffOnly)
			{
				return true;
			}
		}
		else if (modeInGuideCfg != EGuideOnlineMode.OnOnly)
		{
			return true;
		}
		return false;
	}

	public bool CheckHasNewTagInHookNameForShow(GuideFocusNew config)
	{
		if (!config.HookNameForShow.Contains("New:"))
		{
			if (config.ExtraParam().Length != 0)
			{
				return config.ExtraParam()[0].Contains("New:");
			}
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CWaitForCurrentTutorialFinish_003Ed__40))]
	public UniTask WaitForCurrentTutorialFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForCurrentTutorialFinish_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForCurrentTutorialFinish_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static GuideController GetOrCreateInstance()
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
		_Instance = new GuideController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuideController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
