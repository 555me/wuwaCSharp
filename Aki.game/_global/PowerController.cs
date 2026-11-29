using System;
using System.Buffers;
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
public class PowerController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public int itemId;

		public int num;

		internal void _003CTryExchangePowerRecoveryItem_003Eb__0()
		{
			PowerItemInfo powerItemInfos = PowerModel.Instance.GetPowerItemInfos(itemId);
			ScrollingTipsController.Instance.ShowTipsById("PowerBuySucceed", (powerItemInfos.RenewValue * num).ToString());
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public PowerController _003C_003E4__this;

		public EPowerRecoveryItem powerRecoveryItemId;

		public int powerRecoveryRenewValue;

		internal void _003COpenPowerRecoveryExchangeView_003Eb__0(int itemId, int exChangeTime)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			_003C_003E4__this.TryExchangePowerRecoveryItem((int)powerRecoveryItemId, exChangeTime);
		}

		internal int _003COpenPowerRecoveryExchangeView_003Eb__1(int itemId, int exchangeCount)
		{
			return exchangeCount * powerRecoveryRenewValue;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenPowerRecoveryExchangeView_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PowerController _003C_003E4__this;

		public EPowerRecoveryItem powerRecoveryItemId;

		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PowerController powerController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass21_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.powerRecoveryItemId = powerRecoveryItemId;
					UniTask val = powerController.UpdatePowerShopData();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenPowerRecoveryExchangeView_003Ed__21>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				PowerItemInfo powerItemInfos = PowerModel.Instance.GetPowerItemInfos((int)_003C_003E8__1.powerRecoveryItemId);
				if (powerItemInfos != null)
				{
					int powerChargeLimit = PowerConfig.Instance.GetPowerChargeLimit();
					int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId((int)_003C_003E8__1.powerRecoveryItemId);
					_003C_003E8__1.powerRecoveryRenewValue = powerItemInfos.RenewValue;
					double num2 = Math.Min(Math.Floor((float)(powerChargeLimit - PowerModel.Instance.PowerCount) / (float)_003C_003E8__1.powerRecoveryRenewValue), itemCountByConfigId);
					if (PowerModel.Instance.PowerCount + _003C_003E8__1.powerRecoveryRenewValue > powerChargeLimit)
					{
						ScrollingTipsController.Instance.ShowTipsById("PowerBound");
					}
					else
					{
						CommonExchangeData commonExchangeData = new CommonExchangeData();
						commonExchangeData.InitBySrcAndDestItemId((int)_003C_003E8__1.powerRecoveryItemId, 5, (int)num2, _003C_003E8__1.powerRecoveryRenewValue);
						commonExchangeData.ConfirmCallBack = (int itemId, int exChangeTime) =>
						{
							//IL_000d: Unknown result type (might be due to invalid IL or missing references)
							_003C_003E8__1._003C_003E4__this.TryExchangePowerRecoveryItem((int)_003C_003E8__1.powerRecoveryItemId, exChangeTime);
						};
						CommonExchangeViewData commonExchangeViewData = new CommonExchangeViewData
						{
							GetGainCount = (int itemId, int exchangeCount) => exchangeCount * _003C_003E8__1.powerRecoveryRenewValue,
							GetConsumeCount = (int itemId, int exchangeCount) => exchangeCount,
							GetConsumeTotalCount = (int consumeCount, int exchangeTime) => exchangeTime,
							ShowCurrencyList = new List<int>(2)
							{
								(int)_003C_003E8__1.powerRecoveryItemId,
								5
							}
						};
						if (PowerModel.Instance.CurrentNeedPower > 0)
						{
							int num3 = itemCountByConfigId * _003C_003E8__1.powerRecoveryRenewValue;
							if (PowerModel.Instance.CurrentNeedPower <= num3)
							{
								commonExchangeViewData.StartSliderValue = (int)Math.Ceiling((float)PowerModel.Instance.CurrentNeedPower / (float)_003C_003E8__1.powerRecoveryRenewValue);
							}
						}
						commonExchangeViewData.CreateData(commonExchangeData, (int)num2, itemCountByConfigId);
						UiManager.Instance.OpenView(EUiViewName.CommonExchangeView, commonExchangeViewData);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CTryExchangePowerRecoveryItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public int num;

		public PowerController _003C_003E4__this;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PowerController powerController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c3;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
				_003C_003E8__1.itemId = itemId;
				_003C_003E8__1.num = this.num;
				if (FunctionModel.Instance.IsOpen(10017))
				{
					UniTask val2 = powerController.UpdatePowerShopData();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryExchangePowerRecoveryItem_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00c3;
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("Function_notopen_tili");
				goto end_IL_000e;
				IL_00c3:
				val.GetResult();
				PowerItemInfo powerItemInfos = PowerModel.Instance.GetPowerItemInfos(_003C_003E8__1.itemId);
				if (PowerModel.Instance.PowerCount + powerItemInfos.RenewValue * _003C_003E8__1.num > PowerConfig.Instance.GetPowerChargeLimit())
				{
					ScrollingTipsController.Instance.ShowTipsById("PowerBound");
				}
				else
				{
					ShopController.Instance.SendShopBuyRequest(powerItemInfos.ShopId, powerItemInfos.GoodsId, powerItemInfos.ItemId, _003C_003E8__1.num, () =>
					{
						PowerItemInfo powerItemInfos2 = PowerModel.Instance.GetPowerItemInfos(_003C_003E8__1.itemId);
						ScrollingTipsController.Instance.ShowTipsById("PowerBuySucceed", (powerItemInfos2.RenewValue * _003C_003E8__1.num).ToString());
					});
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CUpdatePowerShopData_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private UniTask[] _003Ctasks_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00a0;
					}
					val = ShopController.Instance.SendShopInfoRequest(ShopModel.Instance.VersionId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdatePowerShopData_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				HashSet<int> powerShopIds = PowerConfig.Instance.GetPowerShopIds();
				_003Ctasks_003E5__2 = ArrayPool<UniTask>.Shared.Rent(powerShopIds.Count);
				goto IL_00a0;
				IL_00a0:
				try
				{
					Awaiter val3;
					if (num != 1)
					{
						int num2 = 0;
						HashSet<int>.Enumerator enumerator = powerShopIds.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								_003Ctasks_003E5__2[num2++] = ShopController.Instance.SendShopUpdateRequestAsync(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val2 = UniTask.WhenAll(_003Ctasks_003E5__2);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdatePowerShopData_003Ed__14>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						ArrayPool<UniTask>.Shared.Return(_003Ctasks_003E5__2);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctasks_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctasks_003E5__2 = null;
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
	private struct _003CUseSinglePowerRecoveryItem_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUseSinglePowerRecoveryItem_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private const int DEFAULTEXCHANGETIME = 60;

	private const int REQUESTPOWERGAP = 1;

	private const int CHECKPOWERGAP = 500;

	private TimerHandle? CheckPowerTimer;

	private double CurrentRequestPowerTime;

	private readonly Action OnBackLoginView = () =>
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.PowerView))
		{
			UiManager.Instance.CloseView(EUiViewName.PowerView);
		}
	};

	private static PowerController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static PowerController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)15434, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			EnergyUpdateNotify val = (EnergyUpdateNotify)msg;
			EnergyInfo[] array = new EnergyInfo[val.UpdateInfoList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = val.UpdateInfoList[i];
			}
			PowerModel.Instance.UpdatePowerData(array);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15434);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.BackLoginView, OnBackLoginView);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BackLoginView, OnBackLoginView);
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	public void OpenPowerView(EPowerMenuType powerMenuType = EPowerMenuType.Supply, int requirePower = 0)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!FunctionModel.Instance.IsOpen(10017) || UiManager.Instance.IsViewOpen(EUiViewName.PowerView))
		{
			return;
		}
		if (PowerModel.Instance.PowerCount >= PowerConfig.Instance.GetPowerChargeLimit())
		{
			ScrollingTipsController.Instance.ShowTipsById("PowerBound");
			return;
		}
		UniTaskExtensions.ContinueWith(UpdatePowerShopData(), (Action)(() =>
		{
			bool flag = requirePower == 0;
			PowerModel.Instance.CurrentNeedPower = (flag ? 60 : requirePower);
			int autoClosePowerCount = (flag ? PowerConfig.Instance.GetPowerChargeLimit() : (requirePower + PowerModel.Instance.PowerCount));
			PowerConfirmBoxData param = new PowerConfirmBoxData(PowerModel.Instance.PowerCount, powerMenuType, !flag, autoClosePowerCount);
			UiManager.Instance.OpenView(EUiViewName.PowerView, param);
		}));
	}

	[AsyncStateMachine(typeof(_003CTryExchangePowerRecoveryItem_003Ed__13))]
	private UniTask TryExchangePowerRecoveryItem(int itemId, int num)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryExchangePowerRecoveryItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj.num = num;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryExchangePowerRecoveryItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdatePowerShopData_003Ed__14))]
	private UniTask UpdatePowerShopData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdatePowerShopData_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdatePowerShopData_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		SendUpdatePowerRequest(PowerModel.Instance.PowerItemKeyArray);
		CancelTimer();
		CheckPowerTimer = TimerSystem.Instance.Forever((TTimerAction)OnPowerTimer, 500f, 1f, (Stat)null, (string)null, true);
	}

	private void CancelTimer()
	{
		if (CheckPowerTimer != null)
		{
			TimerSystem.Instance.Remove(CheckPowerTimer);
			CheckPowerTimer = null;
		}
	}

	private void OnPowerTimer(float _)
	{
		PowerModel.Instance.UpdatePowerRenewTimer();
	}

	public bool GetIfCanRequestNewPower()
	{
		return TimeUtil.Instance.GetServerTime() - CurrentRequestPowerTime > 1.0;
	}

	public void SendUpdatePowerRequest(int[] itemList)
	{
		EnergySyncRequest val = EnergySyncRequest.Create();
		val.Ids.AddRange((IEnumerable<int>)itemList);
		CurrentRequestPowerTime = TimeUtil.Instance.GetServerTime();
		Net.Instance.Call((ERequestMessageId)16179, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			EnergySyncResponse val2 = (EnergySyncResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode == 0)
				{
					EnergyInfo[] array = new EnergyInfo[val2.SyncInfoList.Count];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = val2.SyncInfoList[i];
					}
					PowerModel.Instance.UpdatePowerData(array);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 23716);
				}
			}
		}), 0);
	}

	public void OpenOverPowerExchangeView()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		PowerData powerDataById = PowerModel.Instance.GetPowerDataById(5);
		PowerData powerDataById2 = PowerModel.Instance.GetPowerDataById(6);
		int num = PowerConfig.Instance.GetPowerChargeLimit() - powerDataById.GetCurrentPower();
		if (num == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("PowerMaxCannotExchange", (string)null));
			return;
		}
		if (powerDataById2.GetCurrentPower() == 0)
		{
			ItemInfo value = ConfigItemInfoById.GetConfig(6, true).Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("PowerPropsCannotExchange", (string)null), new string[1] { localTextNew });
			ScrollingTipsController.Instance.ShowTipsByText(text);
			return;
		}
		CommonExchangeData commonExchangeData = new CommonExchangeData();
		commonExchangeData.InitBySrcAndDestItemId(6, 5, powerDataById2.GetCurrentPower(), powerDataById.GetCurrentPower());
		commonExchangeData.ConfirmCallBack = (int itemId, int exChangeTime) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ShopFixed value2 = PowerModel.Instance.GetOverPowerShopConfig().Value;
			int moneyId = 6;
			if (value2.PriceLength > 0)
			{
				DicIntInt value3 = value2.Price(0).Value;
				moneyId = value3.Key;
			}
			ShopController.Instance.SendShopBuyRequest(value2.ShopId, value2.Id, moneyId, exChangeTime, () =>
			{
				ScrollingTipsController.Instance.ShowTipsById("PowerBuySucceed", exChangeTime.ToString());
			});
		};
		CommonExchangeViewData commonExchangeViewData = new CommonExchangeViewData();
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(commonExchangeData.GetSrcItemId());
		commonExchangeViewData.GetGainCount = (int itemId, int exchangeCount) => exchangeCount;
		commonExchangeViewData.GetConsumeCount = (int itemId, int exchangeCount) => exchangeCount;
		commonExchangeViewData.GetConsumeTotalCount = (int consumeCount, int exchangeTime) => exchangeTime;
		int num2 = 2;
		List<int> list = new List<int>(num2);
		CollectionsMarshal.SetCount(list, num2);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num3 = 0;
		span[num3] = 6;
		num3++;
		span[num3] = 5;
		commonExchangeViewData.ShowCurrencyList = list;
		if (PowerModel.Instance.CurrentNeedPower > 0)
		{
			commonExchangeViewData.StartSliderValue = ((PowerModel.Instance.CurrentNeedPower <= powerDataById2.GetCurrentPower()) ? PowerModel.Instance.CurrentNeedPower : powerDataById2.GetCurrentPower());
		}
		int num4 = PowerConfig.Instance.GetSingleTimeExchangePowerLimit();
		if (num < PowerConfig.Instance.GetSingleTimeExchangePowerLimit())
		{
			num4 = num;
		}
		if (num4 > powerDataById2.GetCurrentPower())
		{
			num4 = powerDataById2.GetCurrentPower();
		}
		commonExchangeViewData.StartSliderValue = ((commonExchangeViewData.StartSliderValue > num4) ? num4 : commonExchangeViewData.StartSliderValue);
		commonExchangeViewData.CreateData(commonExchangeData, num4, itemCountByConfigId);
		UiManager.Instance.OpenView(EUiViewName.CommonExchangeView, commonExchangeViewData);
	}

	[AsyncStateMachine(typeof(_003COpenPowerRecoveryExchangeView_003Ed__21))]
	public UniTask OpenPowerRecoveryExchangeView(EPowerRecoveryItem powerRecoveryItemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenPowerRecoveryExchangeView_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.powerRecoveryItemId = powerRecoveryItemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenPowerRecoveryExchangeView_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUseSinglePowerRecoveryItem_003Ed__22))]
	public UniTask UseSinglePowerRecoveryItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUseSinglePowerRecoveryItem_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUseSinglePowerRecoveryItem_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ExchangePower(PowerItemInfo itemInfo, int costCount, Action? callback = null)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		switch (itemInfo.ItemId)
		{
		case 6:
			OpenOverPowerExchangeView();
			break;
		case 10800:
			OpenPowerRecoveryExchangeView((EPowerRecoveryItem)itemInfo.ItemId);
			break;
		default:
			ShopController.Instance.SendShopBuyRequest(itemInfo.ShopId, itemInfo.GoodsId, itemInfo.ItemId, costCount, callback);
			break;
		}
	}

	public override bool Clear()
	{
		CancelTimer();
		return base.Clear();
	}

	public static PowerController GetOrCreateInstance()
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
		_Instance = new PowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PowerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
