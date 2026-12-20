using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.ComboTimeline;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrewarTeamFightRequest_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool fromTeachingPopup;

		public InstanceDungeonController _003C_003E4__this;

		public int instanceId;

		public int entranceId;

		public List<int> roleIds;

		public int posEntityId;

		public TransitionOptionPb transitionOption;

		public List<int> towerDefencePhantomId;

		public int requestTimeoutMs;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Expected Obj, but got Unknown
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			InstanceDungeonController instanceDungeonController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0209;
				}
				EnterInstRequest val = default;
				EnterInstResponse val2;
				if (!fromTeachingPopup && !instanceDungeonController.SkipTrailRoleCheckEnterDungeon() && RoleController.Instance.IsInRoleTrial() && !AdventureGuideModel.Instance.IsSameRoleTeachingDungeon(CreatureModel.Instance.GetInstanceId(), instanceId) && !instanceDungeonController.CanTrialRoleEnterDungeon(entranceId, instanceId))
				{
					InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
					InstanceDungeonModel.Instance.ClearInstanceEnterContentText();
					GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
					result = false;
				}
				else if (SceneTeamModel.Instance.IsPhantomTeam)
				{
					InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
					InstanceDungeonModel.Instance.ClearInstanceEnterContentText();
					ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
					result = false;
				}
				else
				{
					if (!instanceDungeonController.IsForbidDungeon(instanceId))
					{
						InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
						List<int> list = new List<int>();
						List<int>.Enumerator enumerator = roleIds.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								if (current != 0)
								{
									list.Add(current);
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
						val = new EnterInstRequest();
						val.InstanceId = instanceId;
						val.RoleIds.Add((IEnumerable<int>)list);
						val.EntranceId = entranceId;
						val.PosEntityId = posEntityId;
						val.TransitionOption = transitionOption;
						val.TowerDefencePhantomId.Add((IEnumerable<int>)(towerDefencePhantomId ?? new List<int>()));
						val.EnterInstContext = InstanceDungeonModel.Instance.InstanceEnterContentText;
						val.ContinueLastInst = InstanceDungeonModel.Instance.InstanceContinue;
						BlackScreenController.Instance.AddBlackScreen("None", "PreWarLeaveScene");
						instanceDungeonController.IsBlackScreenAdded = true;
						val2 = null;
						goto IL_0209;
					}
					InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
					InstanceDungeonModel.Instance.ClearInstanceEnterContentText();
					ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
					result = false;
				}
				goto end_IL_000e;
				IL_0209:
				try
				{
					Awaiter<IMessage> val3;
					if (num != 0)
					{
						val3 = Net.Instance.CallAsync((ERequestMessageId)28178, (IMessage)(object)val, requestTimeoutMs).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPrewarTeamFightRequest_003Ed__15>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2 = (EnterInstResponse)val3.GetResult();
				}
				catch
				{
					InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
					throw;
				}
				finally
				{
					if (num < 0)
					{
						BlackScreenController.Instance.RemoveBlackScreen("None", "PreWarLeaveScene");
					}
				}
				InstanceDungeonModel.Instance.InstanceContinue = false;
				InstanceDungeonModel.Instance.ClearInstanceEnterContentText();
				if (val2 == null)
				{
					InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
					result = false;
				}
				else if ((int)val2.ErrorCode != 0)
				{
					InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)28871, null, showToScreen: true, instanceDungeonController.OverrideErrorCodeStateGetter(val2.ErrorCode));
					EventSystem.Instance.Emit<ErrorCode>(EEventName.EnterInstanceDungeonFail, val2.ErrorCode);
					result = false;
				}
				else
				{
					InstanceDungeonModel.Instance.LastEnterRoleList = roleIds;
					EventSystem.Instance.Emit(EEventName.EnterInstanceDungeon);
					result = true;
				}
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSingleInstReChallengeRequest_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool rechallengeInInst;

		private bool _003CneedBlackScreen_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Expected Obj, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00c1;
				}
				SingleInstRechallengeRequest val = default;
				SingleInstRechallengeResponse val2;
				if (!SceneTeamModel.Instance.IsPhantomTeam)
				{
					int instanceId = CreatureModel.Instance.GetInstanceId();
					Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
					int num2;
					if (!config.HasValue)
					{
						num2 = 0;
					}
					else
					{
						InstanceDungeon valueOrDefault = config.GetValueOrDefault();
						num2 = (valueOrDefault.CanRechallenge ? 1 : 0);
					}
					bool flag = (byte)num2 != 0;
					bool flag2 = rechallengeInInst & flag;
					InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
					val = new SingleInstRechallengeRequest
					{
						RechallengeInInst = flag2
					};
					_003CneedBlackScreen_003E5__2 = !flag2;
					if (_003CneedBlackScreen_003E5__2)
					{
						BlackScreenController.Instance.AddBlackScreen("None", "SingleInstReChallengeRequest");
					}
					val2 = null;
					goto IL_00c1;
				}
				ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
				result = false;
				goto end_IL_0007;
				IL_00c1:
				try
				{
					Awaiter<IMessage> val3;
					if (num != 0)
					{
						val3 = Net.Instance.CallAsync((ERequestMessageId)21886, (IMessage)(object)val, 0).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSingleInstReChallengeRequest_003Ed__16>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2 = (SingleInstRechallengeResponse)val3.GetResult();
				}
				finally
				{
					if (num < 0 && _003CneedBlackScreen_003E5__2)
					{
						BlackScreenController.Instance.RemoveBlackScreen("None", "SingleInstReChallengeRequest");
					}
				}
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)20505);
					result = false;
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.EnterInstanceDungeon);
					result = true;
				}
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

	private bool IsEnableTeleport = true;

	private bool IsBlackScreenAdded;

	private IList<int>? PermitList = new List<int>();

	public int TeleportDungeonActionHostIdHandle;

	public int TeleportDungeonActionIncIdHandle;

	public int TeleportDungeonActionDungeonIdHandle;

	public bool TeleportDungeonContinueLastInst;

	private static InstanceDungeonController? _Instance;

	public static InstanceDungeonController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeWakeUp, (Action)OnBehaviorTreeWakedUp);
		EventSystem.Instance.Add<long>(EEventName.OnCreateBehaviorTree, OnCreateBehaviorTree);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDone);
		EventSystem.Instance.Add<string>(EEventName.InputDistribute, OnInputDistribute);
		EventSystem.Instance.Add<InstResultNotify>(EEventName.OnInstResultNotify, EventInstResultNotify);
		EventSystem.Instance.Add(EEventName.LoadingViewOnAfterShow, (Action)HandleLoadingViewOnAfterShow);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeWakeUp, (Action)OnBehaviorTreeWakedUp);
		EventSystem.Instance.Remove<long>(EEventName.OnCreateBehaviorTree, OnCreateBehaviorTree);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDone);
		EventSystem.Instance.Remove<string>(EEventName.InputDistribute, OnInputDistribute);
		EventSystem.Instance.Remove<InstResultNotify>(EEventName.OnInstResultNotify, EventInstResultNotify);
		EventSystem.Instance.Remove(EEventName.LoadingViewOnAfterShow, (Action)HandleLoadingViewOnAfterShow);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29042, (Action<IMessage, CallbackStatus>)InstPlayDataNotify);
		Net.Instance.Register((ENotifyMessageId)26197, (Action<IMessage, CallbackStatus>)InstResultNotify);
		Net.Instance.Register((ENotifyMessageId)28358, (Action<IMessage, CallbackStatus>)TeleportDungeonActionNotify);
		Net.Instance.Register((ENotifyMessageId)15741, (Action<IMessage, CallbackStatus>)TeleportDungeonForbidNotify);
		Net.Instance.Register((ENotifyMessageId)23385, (Action<IMessage, CallbackStatus>)InstSaveDataNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29042);
		Net.Instance.UnRegister((ENotifyMessageId)26197);
		Net.Instance.UnRegister((ENotifyMessageId)28358);
		Net.Instance.UnRegister((ENotifyMessageId)15741);
		Net.Instance.UnRegister((ENotifyMessageId)23385);
	}

	public double GetBeInviteOverdueTime(InstanceBeInviteData? info)
	{
		if (info == null)
		{
			return 0.0;
		}
		return ((double)info.GetLimitTimestamp() - TimeUtil.Instance.GetServerTimeStamp()) / 1000.0;
	}

	public void GetInstExchangeRewardRequest(int exchangeCount)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		GetInstExchangeRewardRequest val = new GetInstExchangeRewardRequest();
		val.ExchangeCount = exchangeCount;
		Net.Instance.Call((ERequestMessageId)18837, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			GetInstExchangeRewardResponse val2 = (GetInstExchangeRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeScrollingTipsView(val2.ErrorCode, Array.Empty<string>());
			}
		}), 0);
	}

	private void OnInputDistribute(string input)
	{
		if (GameModeController.Instance.IsInInstance() && input == "功能菜单" && !RecallQuestModel.Instance.IsInRecallInstance() && !LevelEventLockInputState.Instance.InputLimitEsc)
		{
			if (ComboTimelineReplayController.IsReplaying)
			{
				ComboTimelineReplayController.RequestSkip();
			}
			else if (!ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
			{
				OnClickInstanceDungeonExitButton();
			}
		}
	}

	public void OnClickInstanceDungeonExitButton(Action? confirmBack = null, Action? cancelBack = null, bool isButton = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		Dictionary<EDungeonSubType, InstanceDungeonExitHandlerBase> dungeonExitHandlerMap = DungeonExitHandlerDefine.DungeonExitHandlerMap;
		InstanceDungeon value = instanceDungeon.Value;
		if (dungeonExitHandlerMap.TryGetValue((EDungeonSubType)value.InstSubType, out InstanceDungeonExitHandlerBase value2) && value2.Checker())
		{
			InstanceDungeonExitHandlerData instanceDungeonExitHandlerData = new InstanceDungeonExitHandlerData();
			instanceDungeonExitHandlerData.IsButton = isButton;
			instanceDungeonExitHandlerData.ConfirmBack = confirmBack;
			instanceDungeonExitHandlerData.CancelBack = cancelBack;
			value2.HandleExit(instanceDungeonExitHandlerData);
		}
		else
		{
			int exitConfirmBoxConfigId = GetExitConfirmBoxConfigId();
			OpenNormalInstanceDungeonExitConfirmBox(exitConfirmBoxConfigId, confirmBack, cancelBack, isButton);
		}
	}

	public void OpenNormalInstanceDungeonExitConfirmBox(int id, Action? confirmBack, Action? cancelBack, bool isButton, Action<ConfirmBoxDataNew>? configureConfirmBox = null)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		bool needOpenReChallengeConfirmBox = NeedOpenReChallengeConfirmBox();
		EInstanceFinishState? eInstanceFinishState = InstanceDungeonModel.Instance?.InstanceFinishSuccess;
		if (((InstanceDungeonModel.Instance?.GetInstanceDungeonInfo()?.FinishEscAction != null) & isButton) && eInstanceFinishState == EInstanceFinishState.Success)
		{
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)1);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)id);
		Action value = () =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (needOpenReChallengeConfirmBox)
			{
				if (!CheckIfExitByOtherModule())
				{
					InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
				}
				EventSystem.Instance.Emit(EEventName.LeaveInstanceDungeonConfirm);
			}
			EventSystem.Instance.Emit(EEventName.LeaveInstanceExternalCancel);
			cancelBack?.Invoke();
		};
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[0] = cancelBack;
		confirmBoxDataNew.FunctionMap[1] = value;
		confirmBoxDataNew.FunctionMap[2] = ConfirmCallback;
		configureConfirmBox?.Invoke(confirmBoxDataNew);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void ConfirmCallback()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (!CheckIfExitByOtherModule())
			{
				if (!needOpenReChallengeConfirmBox)
				{
					if (BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
					{
						UKuroVariableFunctionLibrary.SetBoolValue("IosAuditNeedHotPatch", true);
						ReConnectController.Instance.Logout(ELogoutReason.ExitGameConfirmBox);
						return;
					}
					InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
				}
				else
				{
					InstanceDungeonEntranceController.Instance.RestartInstanceDungeon();
				}
			}
			EventSystem.Instance.Emit(EEventName.LeaveInstanceDungeonConfirm);
			EventSystem.Instance.Emit(EEventName.LeaveInstanceExternalConfirm);
			confirmBack?.Invoke();
		}
	}

	public bool NeedOpenReChallengeConfirmBox()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId()).Value;
		int instSubType = value.InstSubType;
		if (instSubType == 4 || instSubType == 43)
		{
			return !GameModeModel.Instance.IsMulti;
		}
		return false;
	}

	public int GetExitConfirmBoxConfigId()
	{
		int num = 0;
		int? currentDungeonExitConfirmId = InstanceDungeonModel.Instance.GetCurrentDungeonExitConfirmId();
		if (currentDungeonExitConfirmId.HasValue && currentDungeonExitConfirmId > 0)
		{
			return currentDungeonExitConfirmId.Value;
		}
		if (NeedOpenReChallengeConfirmBox())
		{
			return 219;
		}
		return BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip() ? 296 : 4;
	}

	private bool CheckIfExitByOtherModule()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		int id = InstanceDungeonEntranceModel.Instance.SelectInstanceId;
		if (GameModeController.Instance.IsInInstance())
		{
			id = CreatureModel.Instance.GetInstanceId();
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(id);
		InstanceDungeon valueOrDefault;
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 19)
			{
				goto IL_0164;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 20)
			{
				goto IL_0164;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 24)
			{
				goto IL_0164;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 21)
			{
				goto IL_0164;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 22)
			{
				goto IL_0164;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 25)
			{
				goto IL_0164;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 68)
			{
				goto IL_0164;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 33)
			{
				goto IL_0164;
			}
		}
		if (!config.HasValue)
		{
			return false;
		}
		valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.InstSubType == 42;
		IL_0164:
		return true;
	}

	[AsyncStateMachine(typeof(_003CPrewarTeamFightRequest_003Ed__15))]
	public UniTask<bool> PrewarTeamFightRequest(int instanceId, List<int> roleIds, int entranceId = 0, int posEntityId = 0, TransitionOptionPb? transitionOption = null, List<int>? towerDefencePhantomId = null, int requestTimeoutMs = 0, bool fromTeachingPopup = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		_003CPrewarTeamFightRequest_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.instanceId = instanceId;
		obj.roleIds = roleIds;
		obj.entranceId = entranceId;
		obj.posEntityId = posEntityId;
		obj.transitionOption = transitionOption;
		obj.towerDefencePhantomId = towerDefencePhantomId;
		obj.requestTimeoutMs = requestTimeoutMs;
		obj.fromTeachingPopup = fromTeachingPopup;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrewarTeamFightRequest_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSingleInstReChallengeRequest_003Ed__16))]
	public UniTask<bool> SingleInstReChallengeRequest(bool rechallengeInInst = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSingleInstReChallengeRequest_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.rechallengeInInst = rechallengeInInst;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSingleInstReChallengeRequest_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCreateBehaviorTree(long treeIncId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		if (GameModeModel.Instance.WorldDone && GeneralLogicTreeModel.Instance.IsWakeUp && GameModeController.Instance.IsInInstance())
		{
			BaseBehaviorTree baseBehaviorTree = InstanceDungeonModel.Instance.GetInstanceDungeonInfo()?.Tree;
			if (baseBehaviorTree != null && baseBehaviorTree.TreeIncId == treeIncId && (int)baseBehaviorTree.BtType == 3 && !baseBehaviorTree.GetBlackBoard().IsSleeping)
			{
				baseBehaviorTree.SetTrack(value: true);
			}
		}
	}

	private void OnBehaviorTreeWakedUp()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			InstanceDungeonModel.Instance.GetInstanceDungeonInfo()?.SetTrack(value: true);
		}
	}

	private void WorldDone()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			InstanceDungeonModel.Instance.ConstructCurrentDungeonAreaName();
			if (!string.IsNullOrEmpty(InstanceDungeonModel.Instance.GetInstanceDungeonName()))
			{
				UiManager.Instance.OpenView(EUiViewName.InstanceDungeonAreaView);
			}
			InstanceDungeonModel.Instance.CurrentInstanceIsFinish = ExchangeRewardModel.Instance?.IsFinishInstance(InstanceDungeonEntranceModel.Instance.InstanceId);
			ApplyInstanceEnterBuff();
		}
		if (TeleportDungeonActionDungeonIdHandle != 0)
		{
			FormationController.Instance.OpenBattleTeamView(TeleportDungeonActionDungeonIdHandle, isMulti: false, isNeedEntrance: false);
			TeleportDungeonActionDungeonIdHandle = 0;
		}
	}

	private void ApplyInstanceEnterBuff()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return;
		}
		InstanceDungeon value = config.Value;
		if (value.EnterBuff == 0)
		{
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null)
		{
			BaseBuffComponent component = ((Entity)worldEntity).GetComponent<BaseBuffComponent>();
			if (component != null)
			{
				long instigatorId = ((Entity)worldEntity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0;
				value = config.Value;
				component.AddBuffLocal(value.EnterBuff, new AddBuffParam
				{
					InstigatorId = instigatorId,
					Reason = "InstanceDungeonEnterBuff"
				});
			}
		}
	}

	private void InstPlayDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InstPlayDataNotify val = (InstPlayDataNotify)msg;
		Log.Instance.Info((ELogModule)105, (ELogAuthor)5, "副本信息通知", new ReadOnlySpan<(string, object)>(("副本玩法Id:", (object)val.Id)));
		InstanceDungeonModel.Instance.ResetInstanceRoundState();
		InstanceDungeonModel.Instance.CreateInstanceInfo(val.Id);
		if (GameModeModel.Instance.WorldDone)
		{
			InstanceDungeonModel.Instance.CurrentInstanceIsFinish = ExchangeRewardModel.Instance.IsFinishInstance(InstanceDungeonEntranceModel.Instance.InstanceId);
		}
	}

	private void EventInstResultNotify(InstResultNotify data)
	{
		InstResultNotify((IMessage?)(object)data, null);
	}

	private void InstResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InstResultNotify val = (InstResultNotify)msg;
		Log.Instance.Info((ELogModule)105, (ELogAuthor)5, "副本结束通知", new ReadOnlySpan<(string, object)>(("副本Id:", (object)val.Id)));
		if (val.Id == CreatureModel.Instance.GetInstanceId())
		{
			InstanceDungeonModel.Instance.InstanceFinishSuccess = (val.Succ ? EInstanceFinishState.Success : EInstanceFinishState.Fail);
			if (InstanceDungeonModel.Instance.InstanceFinishSuccess == EInstanceFinishState.Success && !string.IsNullOrEmpty(OnlineController.Instance.HandleTips))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("OnlineSomeOneLeaveInstance");
				OnlineController.Instance.HandleTips = "";
			}
			InstanceDungeonModel.Instance.InstanceRewardHaveTake = val.IsRecReward;
			EventSystem.Instance.Emit(EEventName.OnDungeonFinish);
		}
	}

	private void HandleLoadingViewOnAfterShow()
	{
		if (IsBlackScreenAdded)
		{
			BlackScreenController.Instance.RemoveBlackScreen("None", "PreWarLeaveScene");
			IsBlackScreenAdded = false;
		}
	}

	private void TeleportDungeonActionNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Invalid comparison between Unknown and I4
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		TeleportDungeonActionNotify val = (TeleportDungeonActionNotify)msg;
		int dungeonId = val.DungeonId;
		TeleportDungeonActionHostIdHandle = val.HostPlayerId;
		TeleportDungeonActionIncIdHandle = val.IncId;
		SundryModel instance = SundryModel.Instance;
		if (instance != null && instance.IsBlockTpDungeon())
		{
			ScrollingTipsController.Instance.ShowTipsByText("TeleportDungeon被GM屏蔽，跳过执行");
			TeleportDungeonRequest(new List<int>(), isConfirm: false);
			return;
		}
		if (IsForbidDungeon(dungeonId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
			TeleportDungeonRequest(new List<int>(), isConfirm: false);
			return;
		}
		if (ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			TeleportDungeonRequest(new List<int>(), isConfirm: false);
			return;
		}
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstType != 0)
			{
				TeleportDungeonContinueLastInst = val.ContinueLastInst;
				if (val.IsNeedSecondaryConfirmation)
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TeleportDungeonConfirm);
					confirmBoxDataNew.FunctionMap[2] = () =>
					{
						InstanceDungeonEntranceModel.Instance.InstanceId = dungeonId;
						TeleportDungeonRequest(InstanceDungeonModel.Instance.LastEnterRoleList ?? new List<int>());
					};
					confirmBoxDataNew.FunctionMap[1] = () =>
					{
						TeleportDungeonRequest(new List<int>(), isConfirm: false);
						ConfirmBoxController.Instance.CloseConfirmBoxView();
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					return;
				}
				if (val.IsRegroup)
				{
					BattleTeamModel.Instance.IsFormTeleportAction = true;
					LoadingModel instance2 = LoadingModel.Instance;
					if (instance2 == null || !instance2.IsLoading)
					{
						FormationController.Instance.OpenBattleTeamView(dungeonId, isMulti: false, isNeedEntrance: false);
					}
					else
					{
						TeleportDungeonActionDungeonIdHandle = dungeonId;
					}
					return;
				}
				TransitionOptionPb transitionOption = val.TransitionOption;
				if (transitionOption != null && (int)transitionOption.TransitionType == 5)
				{
					TransitionInSeamlessPb transitionInSeamless = val.TransitionOption.TransitionInSeamless;
					if (transitionInSeamless != null && transitionInSeamless.KeepStates.Contains((KeepMovementState)1))
					{
						SeamlessTravelContext seamlessTravelContext = new SeamlessTravelContext();
						seamlessTravelContext.ParseParamsByProto(val.TransitionOption.TransitionInSeamless);
						UniTaskExtensions.ContinueWith<bool>(SeamlessTravelController.Instance.EnableSeamlessTravel(seamlessTravelContext, isPreEnable: true), (Action<bool>)((bool result) =>
						{
							TeleportDungeonRequest(new List<int>());
						}));
						return;
					}
				}
				TeleportDungeonRequest(InstanceDungeonModel.Instance.LastEnterRoleList ?? new List<int>());
				return;
			}
		}
		TeleportDungeonRequest(new List<int>(), isConfirm: false);
	}

	public void TeleportDungeonRequest(List<int> roleIds, bool isConfirm = true)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		TeleportDungeonActionRequest val = new TeleportDungeonActionRequest();
		val.IncId = TeleportDungeonActionIncIdHandle;
		val.HostPlayerId = TeleportDungeonActionHostIdHandle;
		val.RoleIds.Add((IEnumerable<int>)roleIds);
		val.IsConfirm = isConfirm;
		if (!isConfirm)
		{
			InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
		}
		val.ContinueLastInst = TeleportDungeonContinueLastInst;
		Net.Instance.Call((ERequestMessageId)28981, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			TeleportDungeonActionResponse val2 = (TeleportDungeonActionResponse)msg;
			if ((int)val2.Code != 0)
			{
				InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)28871);
			}
		}), 0);
		InstanceDungeonModel.Instance.LastEnterRoleList = roleIds;
		TeleportDungeonContinueLastInst = false;
		TeleportDungeonActionHostIdHandle = 0;
		TeleportDungeonActionIncIdHandle = 0;
	}

	public bool IsForbidDungeon(int instanceId)
	{
		if (!IsEnableTeleport)
		{
			if (PermitList == null)
			{
				return true;
			}
			if (!PermitList.Contains(instanceId))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateForbidDungeon(bool isEnableTeleport, IList<int>? permitList)
	{
		IsEnableTeleport = isEnableTeleport;
		PermitList = permitList;
	}

	private void TeleportDungeonForbidNotify(IMessage? msg, CallbackStatus? callbackStatus = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int dungeonId = ((TeleportDungeonForbidNotify)msg).DungeonId;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(dungeonId);
		string text;
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstType == 1)
			{
				text = "TrialRoleTransmitLimit";
				goto IL_0044;
			}
		}
		text = "TrialRoleDungeonsLimit";
		goto IL_0044;
		IL_0044:
		string promptId = text;
		GenericPromptController.Instance.ShowPromptByCode(promptId);
	}

	private void InstSaveDataNotify(IMessage? msg, CallbackStatus? callbackStatus = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		InstSaveDataNotify val = (InstSaveDataNotify)msg;
		InstanceDungeonModel.Instance?.ClearInstanceIdsWithSaveData();
		foreach (long id in val.Ids)
		{
			int num = (int)id;
			InstanceDungeonModel.Instance?.AddInstanceIdsWithSaveData(num);
		}
	}

	public void UpdateTrialRoleDungeonWhiteList(int[] canEnterDungeonList)
	{
		Log.Instance.Info((ELogModule)105, (ELogAuthor)49, "更新试用角色副本白名单", new ReadOnlySpan<(string, object)>(("DungeonList", (object)canEnterDungeonList)));
		List<int> trialRoleDungeonWhiteList = InstanceDungeonModel.Instance.TrialRoleDungeonWhiteList;
		trialRoleDungeonWhiteList.Clear();
		trialRoleDungeonWhiteList.AddRange(canEnterDungeonList);
	}

	public bool SkipTrailRoleCheckEnterDungeon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId <= 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		EDungeonSubType[]? trialRoleSkipCheckInstanceType = InstanceDungeonDefine.TrialRoleSkipCheckInstanceType;
		InstanceDungeon value = config.Value;
		if (Array.IndexOf(trialRoleSkipCheckInstanceType, (EDungeonSubType)value.InstSubType) >= 0)
		{
			return true;
		}
		return false;
	}

	public bool CanTrialRoleEnterDungeon(int entranceId, int dungeonId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (entranceId <= 0 || dungeonId <= 0)
		{
			return false;
		}
		if (!InstanceDungeonModel.Instance.TrialRoleDungeonWhiteList.Contains(dungeonId))
		{
			return false;
		}
		bool flag = true;
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId > 0)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (config.HasValue)
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.InstSubType == 12 && config.HasValue)
				{
					valueOrDefault = config.GetValueOrDefault();
					if (valueOrDefault.WorldDungeonSubType > 0)
					{
						flag = false;
					}
				}
			}
		}
		Nullable config2 = InstanceDungeonEntranceConfig.Instance.GetConfig(entranceId);
		if (flag)
		{
			if (config2.HasValue)
			{
				InstanceDungeonEntrance value = config2.Value;
				if (value.FlowId == 2)
				{
					goto IL_00ad;
				}
			}
			return false;
		}
		goto IL_00ad;
		IL_00ad:
		return true;
	}

	private bool OverrideErrorCodeStateGetter(ErrorCode errorCode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)errorCode == 1900168)
		{
			return false;
		}
		return true;
	}

	public void CheckAndShowDungeonArchiveExpireTips(int dungeonId)
	{
		if (InstanceDungeonEntranceModel.Instance.IsDungeonArchiveActivate(dungeonId) && dungeonId > 0 && InstanceDungeonEntranceModel.Instance.IsDungeonArchiveExpire(dungeonId) && !InstanceDungeonEntranceModel.Instance.IsDungeonArchiveExpireTipsShow(dungeonId))
		{
			string dungeonArchiveExpireLocalTips = InstanceDungeonEntranceModel.Instance.GetDungeonArchiveExpireLocalTips(dungeonId);
			if (!string.IsNullOrEmpty(dungeonArchiveExpireLocalTips))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(dungeonArchiveExpireLocalTips);
			}
			InstanceDungeonEntranceModel.Instance.SetDungeonArchiveExpireTipsShow(dungeonId);
		}
	}

	public static InstanceDungeonController GetOrCreateInstance()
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
		_Instance = new InstanceDungeonController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
