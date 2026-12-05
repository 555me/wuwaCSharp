using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class BattlePassController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoOpenBattlePassView_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private BattlePassResponse _003CbattlePassResponse_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Expected Obj, but got Unknown
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017c;
					}
					BattlePassModel.Instance.IsRequiringViewData = true;
					BattlePassRequest val2 = BattlePassRequest.Create();
					val = Net.Instance.CallAsync((ERequestMessageId)22649, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CDoOpenBattlePassView_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMessage result = val.GetResult();
				_003CbattlePassResponse_003E5__2 = (BattlePassResponse)result;
				if (_003CbattlePassResponse_003E5__2 != null)
				{
					if ((int)_003CbattlePassResponse_003E5__2.ErrorCode == 0)
					{
						BattlePassModel.Instance.SetDataFromBattlePassResponse(_003CbattlePassResponse_003E5__2);
						if (BattlePassModel.Instance.GetInTimeRange())
						{
							BattlePassTaskRequest val3 = BattlePassTaskRequest.Create();
							val = Net.Instance.CallAsync((ERequestMessageId)22950, (IMessage)(object)val3, 0).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CDoOpenBattlePassView_003Ed__7>(ref val, ref this);
								return;
							}
							goto IL_017c;
						}
						ConfirmBoxController.Instance.ShowConfirmBoxNew(new ConfirmBoxDataNew(EConfirmBoxConfigId.BattlePassOutTime));
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(_003CbattlePassResponse_003E5__2.ErrorCode, 26557);
					}
				}
				goto end_IL_0007;
				IL_017c:
				BattlePassTaskResponse val4 = (BattlePassTaskResponse)val.GetResult();
				if (val4 != null)
				{
					if (LoadingModel.Instance.IsLoading)
					{
						Log.Instance.Info((ELogModule)155, (ELogAuthor)28, "[BattlePassController.DoOpenBattlePassView] 在Loading中,打开界面取消", default(ReadOnlySpan<(string, object)>));
					}
					else if ((int)val4.ErrorCode == 0)
					{
						BattlePassModel.Instance.BattlePassTaskMap.Clear();
						IEnumerator<PbBattlePassTask> enumerator = val4.Tasks.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								PbBattlePassTask current = enumerator.Current;
								BattlePassModel.Instance.AddTaskDataFromProtocol(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						BattlePassModel.Instance.SetDayEndTime(val4.DayEnd);
						BattlePassModel.Instance.SetWeekEndTime(val4.WeekEnd);
						EventSystem.Instance.Emit(EEventName.ReceiveBattlePassTaskEvent, p1: false);
						if (_003CbattlePassResponse_003E5__2.BattlePass.InTimeRange)
						{
							if (!_003CbattlePassResponse_003E5__2.BattlePass.HadEnter)
							{
								UiManager.Instance.OpenView(EUiViewName.BattlePassFirstOpenView);
							}
							else
							{
								UiManager.Instance.OpenView(EUiViewName.BattlePassMainView);
							}
						}
						else
						{
							GenericPromptController.Instance.ShowPromptByCode("BattlePassNotInTime");
						}
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 27662);
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattlePassResponse_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattlePassResponse_003E5__2 = null;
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

	private TimerHandle? BattlePassTimer;

	private static BattlePassController? _Instance;

	public static BattlePassController Instance => _Instance;

	protected override bool OnInit()
	{
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.BattlePassMainView, RegisterOpenView);
		InputManager.Instance.RegisterCloseViewFunc(EUiViewName.BattlePassMainView, RegisterCloseView);
		return true;
	}

	protected override bool OnClear()
	{
		StopBattlePassTimer();
		return true;
	}

	private void RegisterOpenView()
	{
		OpenBattlePassView();
	}

	private void RegisterCloseView()
	{
		CloseView();
	}

	public void RequestBattlePassDataForTask()
	{
		BattlePassRequest val = BattlePassRequest.Create();
		Net.Instance.Call((ERequestMessageId)22649, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)Response, 0);
		void Response(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			BattlePassResponse val2 = (BattlePassResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					BattlePassModel.Instance.SetDataFromBattlePassResponse(val2);
					if (BattlePassModel.Instance.GetInTimeRange())
					{
						RequestBattlePassTask();
					}
					StartBattlePassTimer();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26557);
				}
			}
		}
	}

	public void OpenBattlePassView()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!BattlePassModel.Instance.IsRequiringViewData && !UiManager.Instance.IsViewOpen(EUiViewName.BattlePassMainView) && !UiManager.Instance.IsViewOpen(EUiViewName.BattlePassFirstOpenView))
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(DoOpenBattlePassView(), (Action)(() =>
			{
				BattlePassModel.Instance.IsRequiringViewData = false;
			})));
		}
	}

	[AsyncStateMachine(typeof(_003CDoOpenBattlePassView_003Ed__7))]
	private UniTask DoOpenBattlePassView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CDoOpenBattlePassView_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoOpenBattlePassView_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetBattlePassEnter()
	{
		BattlePassEnterPush val = BattlePassEnterPush.Create();
		Net.Instance.Send((EPushMessageId)20512, (IMessage)(object)val);
		BattlePassModel.Instance.HadEnter = true;
	}

	public void RequestTakeBattlePassReward(BattlePassType battlePassType, int level, int itemId, int gridIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		BattlePassTakeRewardRequest val = BattlePassTakeRewardRequest.Create();
		val.Type = battlePassType;
		val.Level = level;
		val.ItemId = itemId;
		Net.Instance.Call((ERequestMessageId)27378, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)ResponseAction, 0);
		BattlePassModel.Instance?.TryAssignRemindLevel(level);
		void ResponseAction(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BattlePassTakeRewardResponse val2 = (BattlePassTakeRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					BattlePassModel.Instance.OnResponseTakeReward(battlePassType, level, itemId, gridIndex);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29764);
				}
			}
		}
	}

	public void RequestTakeAllRewardResponse()
	{
		BattlePassTakeAllRewardRequest val = BattlePassTakeAllRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)21032, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			ResponseAction((BattlePassTakeAllRewardResponse)msg, status);
		}), 0);
		BattlePassModel.Instance?.TryAssignRemindLevel();
		static void ResponseAction(BattlePassTakeAllRewardResponse response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.ErrorCode == 0)
				{
					BattlePassModel.Instance.UpdateRewardDataFromBattlePassTakeAllRewardResponse(response);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 27259);
				}
			}
		}
	}

	public void RequestBattlePassTask()
	{
		BattlePassTaskRequest val = BattlePassTaskRequest.Create();
		Net.Instance.Call((ERequestMessageId)22950, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			ResponseAction((BattlePassTaskResponse)msg, status);
		}), 0);
		static void ResponseAction(BattlePassTaskResponse response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.ErrorCode == 0)
				{
					BattlePassModel.Instance.BattlePassTaskMap.Clear();
					foreach (PbBattlePassTask task in response.Tasks)
					{
						BattlePassModel.Instance.AddTaskDataFromProtocol(task);
					}
					bool p = BattlePassModel.Instance.GetWeekEndTime() != response.WeekEnd;
					BattlePassModel.Instance.SetWeekEndTime(response.WeekEnd);
					BattlePassModel.Instance.SetDayEndTime(response.DayEnd);
					EventSystem.Instance.Emit(EEventName.ReceiveBattlePassTaskEvent, p);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 27662);
				}
			}
		}
	}

	public void TryRequestTaskList(List<int> taskIdList)
	{
		BattlePassModel.Instance.TryRequestTaskList(taskIdList);
	}

	public void RequestBattlePassTaskTake(List<int> taskIdList)
	{
		BattlePassTaskTakeRequest val = BattlePassTaskTakeRequest.Create();
		val.Ids.AddRange((IEnumerable<int>)taskIdList);
		Net.Instance.Call((ERequestMessageId)29651, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			ResponseAction((BattlePassTaskTakeResponse)msg, status);
		}), 0);
		static void ResponseAction(BattlePassTaskTakeResponse response, CallbackStatus? _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (response != null)
			{
				if ((int)response.ErrorCode == 0)
				{
					BattlePassModel.Instance.UpdateTaskDataFromBattlePassTaskTakeResponse((IReadOnlyList<int>)response.Ids);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 17148);
				}
			}
		}
	}

	public void RequestBuyBattlePassLevel(int level)
	{
		BattlePassLevelUpRequest val = BattlePassLevelUpRequest.Create();
		val.Level = level;
		Net.Instance.Call((ERequestMessageId)26786, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	private void OnReceiveBattlePassTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (PbBattlePassTask task in ((BattlePassTaskUpdateNotify)msg).Tasks)
		{
			BattlePassModel.Instance.AddTaskDataFromProtocol(task);
		}
		EventSystem.Instance.Emit(EEventName.UpdateBattlePassTaskEvent);
	}

	private void OnReceiveBattlePassExpUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BattlePassExpUpdateNotify val = (BattlePassExpUpdateNotify)msg;
		BattlePassModel.Instance.UpdateExpDataFromBattlePassExpUpdateNotify(val.Level, val.Exp, val.WeeklyTotalExp);
	}

	private void OnReceiveBattlePassPaidNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		BattlePassPaidNotify val = (BattlePassPaidNotify)msg;
		if (BattlePassModel.Instance.GetInTimeRange())
		{
			BattlePassPayStatus payType = BattlePassModel.Instance.PayType;
			BattlePassModel.Instance.PayType = val.PayStatus;
			EBattlePassUnlockType eBattlePassUnlockType = (((int)val.PayStatus == 1) ? EBattlePassUnlockType.Primary : EBattlePassUnlockType.Upgrade);
			if ((int)payType == 0 && payType != val.PayStatus)
			{
				BattlePassModel.Instance.UpdateRewardDataFormFreeToPay();
				eBattlePassUnlockType = ((eBattlePassUnlockType == EBattlePassUnlockType.Upgrade) ? EBattlePassUnlockType.High : eBattlePassUnlockType);
			}
			EventSystem.Instance.Emit(EEventName.ReceiveBattlePassDataEvent);
			EventSystem.Instance.Emit(EEventName.OnReceiveBattlePassPaid);
			UiManager.Instance.OpenView(EUiViewName.BattlePassUnlockView, eBattlePassUnlockType);
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17567, (Action<IMessage, CallbackStatus>)OnReceiveBattlePassTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20892, (Action<IMessage, CallbackStatus>)OnReceiveBattlePassExpUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17219, (Action<IMessage, CallbackStatus>)OnReceiveBattlePassPaidNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17567);
		Net.Instance.UnRegister((ENotifyMessageId)20892);
		Net.Instance.UnRegister((ENotifyMessageId)17219);
	}

	private void OnFunctionUnlock(EFunctionType functionType, bool isOpen)
	{
		if ((functionType == EFunctionType.BattlePass) & isOpen)
		{
			RequestBattlePassDataForTask();
		}
	}

	private void OnEnterGameSuccess()
	{
		if (FunctionModel.Instance.IsOpen(10040))
		{
			RequestBattlePassDataForTask();
		}
	}

	private void OnDayCross()
	{
		if (FunctionModel.Instance.IsOpen(10040) && BattlePassModel.Instance.GetInTimeRange())
		{
			RequestBattlePassTask();
		}
	}

	private void StartBattlePassTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (BattlePassTimer != null)
		{
			return;
		}
		BattlePassTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (TimeUtil.Instance.GetServerTime() >= (double)BattlePassModel.Instance.GetBattlePassEndTime())
			{
				BattlePassModel.Instance.SetInTimeRange(value: false);
				EventSystem.Instance.Emit(EEventName.ReceiveBattlePassTaskEvent, p1: false);
				EventSystem.Instance.Emit(EEventName.ReceiveBattlePassDataEvent);
				EventSystem.Instance.Emit(EEventName.BattlePassHadEnterUpdate);
				EventSystem.Instance.Emit(EEventName.OnBattlePassExpireEvent);
				StopBattlePassTimer();
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	public void ShowTimePassConfirm()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BattlePassExpireTip);
		confirmBoxDataNew.SetCloseFunction(() =>
		{
			UiManager.Instance.ResetToBattleView();
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void StopBattlePassTimer()
	{
		if (BattlePassTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(BattlePassTimer);
			BattlePassTimer = null;
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionUnlock);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnDayCross);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionUnlock));
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnDayCross);
	}

	public bool TryShowUpLevelView(bool firstBuy)
	{
		if (BattlePassModel.Instance.IncreasedLevelToShow <= 0 || UiManager.Instance.IsViewOpen(EUiViewName.BattlePassUnlockView))
		{
			return false;
		}
		BattlePassUpLevelViewData param = new BattlePassUpLevelViewData
		{
			IncreasedLevel = BattlePassModel.Instance.IncreasedLevelToShow,
			FirstUnlockPass = firstBuy
		};
		UiManager.Instance.OpenView(EUiViewName.BattlePassUpLevelView, param);
		return true;
	}

	public void PopHighUnlockReward()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int value = ConfigCommonParamById.GetIntConfig("PrimaryBattlePassGiftPack").Value;
		List<RewardItemData> list = new List<RewardItemData>();
		GiftPackage value2 = GiftPackageConfig.Instance.GetGiftPackageConfig(value).Value;
		foreach (KeyValuePair<int, int> item in value2.Content())
		{
			list.Add(new RewardItemData(item.Key, item.Value));
		}
		ItemRewardController.Instance.OpenCommonRewardView(1009, list, () =>
		{
			TryShowUpLevelView(firstBuy: true);
		});
	}

	public void PayPrimaryBattlePass()
	{
		if (FeatureRestrictionTemplate.TemplateForPioneerClient.Check())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BetaDisableCharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		int primaryBattlePassGoodsId = BattlePassModel.Instance.GetPrimaryBattlePassGoodsId();
		PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(primaryBattlePassGoodsId);
		if (payShopGoodsById == null || !payShopGoodsById.InSellTime())
		{
			GenericPromptController.Instance.ShowPromptByCode("BattlePassShopNotInTime");
		}
		else if (!PayInWarningTime(primaryBattlePassGoodsId))
		{
			PayGiftController.Instance.SdkPay(payShopGoodsById.GetGoodsData().Id);
		}
	}

	public void PayHighBattlePass()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		if (FeatureRestrictionTemplate.TemplateForPioneerClient.Check())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BetaDisableCharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		BattlePassPayStatus payType = BattlePassModel.Instance.PayType;
		if ((int)payType == 0)
		{
			int highBattlePassGoodsId = BattlePassModel.Instance.GetHighBattlePassGoodsId();
			PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(highBattlePassGoodsId);
			if (payShopGoodsById == null || !payShopGoodsById.InSellTime())
			{
				GenericPromptController.Instance.ShowPromptByCode("BattlePassShopNotInTime");
			}
			else if (!PayInWarningTime(highBattlePassGoodsId))
			{
				PayGiftController.Instance.SdkPay(highBattlePassGoodsId);
			}
		}
		else if ((int)payType == 1)
		{
			int supplyBattlePassGoodsId = BattlePassModel.Instance.GetSupplyBattlePassGoodsId();
			PayShopGoods payShopGoodsById2 = PayGiftModel.Instance.GetPayShopGoodsById(supplyBattlePassGoodsId);
			if (payShopGoodsById2 == null || !payShopGoodsById2.InSellTime())
			{
				GenericPromptController.Instance.ShowPromptByCode("BattlePassShopNotInTime");
			}
			else
			{
				PayGiftController.Instance.SdkPay(supplyBattlePassGoodsId);
			}
		}
	}

	private bool PayInWarningTime(int id)
	{
		if (BattlePassModel.Instance.InBattlePassInWarningTime())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BattlePassTimeWarning);
			confirmBoxDataNew.FunctionMap.Add(2, ConfirmCallback);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return true;
		}
		return false;
		void ConfirmCallback()
		{
			PayGiftController.Instance.SdkPay(id);
		}
	}

	public void CloseView()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.BattlePassFirstOpenView))
		{
			UiManager.Instance.CloseView(EUiViewName.BattlePassMainView);
		}
	}

	public RewardData<IBattlePassExtraRewardInfo> BuildExtraRewardData(List<RewardItemData> rewardItemDataList)
	{
		RewardItemData[] extraRewardItems = BattlePassModel.Instance.GetExtraRewardItems();
		return new RewardData<IBattlePassExtraRewardInfo>(new BattlePassExtraRewardInfo
		{
			Type = ERewardInfoType.BattlePassExtra,
			ViewName = EUiViewName.BattlePassExtraRewardView,
			CommonItems = rewardItemDataList,
			ExtraItems = new List<RewardItemData>(extraRewardItems),
			LeftAction = () =>
			{
				EventSystem.Instance.Emit(EEventName.NotifyBattlePassToBuyEvent);
			},
			RightAction = () =>
			{
			}
		});
	}

	public bool IsNeedExtraRewardView()
	{
		return BattlePassModel.Instance?.RemindLevel.HasValue ?? false;
	}

	public static BattlePassController GetOrCreateInstance()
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
		_Instance = new BattlePassController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattlePassController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
