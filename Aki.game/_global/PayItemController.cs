using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class PayItemController : UiControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Action _003C_003E9__13_0;

		public static Action<string> _003C_003E9__16_0;

		public static Action _003C_003E9__18_1;

		public static TSdkCheckoutProductCallback _003C_003E9__18_0;

		internal void _003CQueryProductInfoAsync_003Eb__13_0()
		{
			ReConnectController.Instance.Logout(ELogoutReason.SdkRenewAccessTokenFailed);
		}

		internal void _003CSdkPay_003Eb__16_0(string id)
		{
			Instance.SdkPayNew(id);
		}

		internal void _003CRequestSdkCheckout_003Eb__18_0(string msg, bool needReLogin, bool suc)
		{
			if (suc)
			{
				return;
			}
			if (needReLogin)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ServerMaintenance);
				confirmBoxDataNew.SetTextArgs(msg);
				confirmBoxDataNew.SetCloseFunction(() =>
				{
					ReConnectController.Instance.Logout(ELogoutReason.SdkRenewAccessTokenFailed);
				});
				ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
			}
			else
			{
				Log.Instance.Warn((ELogModule)158, (ELogAuthor)16, "RequestSdkCheckout SDK销单", new ReadOnlySpan<(string, object)>(("msg", (object)msg)));
			}
		}

		internal void _003CRequestSdkCheckout_003Eb__18_1()
		{
			ReConnectController.Instance.Logout(ELogoutReason.SdkRenewAccessTokenFailed);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CQueryPayItemInfoAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PayItemController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayItemController payItemController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					List<PayItemData>? dataList = PayItemModel.Instance.GetDataList();
					List<string> list = new List<string>();
					List<PayItemData>.Enumerator enumerator = dataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PayItemData current = enumerator.Current;
							string productIdByPayItemId = PayItemConfig.Instance.GetProductIdByPayItemId(current.PayItemId);
							if (productIdByPayItemId != null)
							{
								list.Add(productIdByPayItemId);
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
					val = payItemController.QueryProductInfoAsync(list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryPayItemInfoAsync_003Ed__11>(ref val, ref this);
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
	private struct _003CQueryProductInfoAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<string> productIds;

		private Awaiter<IQueryProductResult> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IQueryProductResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01af;
				}
				if (productIds.Count != 0)
				{
					if (PlatformSdkManagerNew.Instance.IsSdkOn)
					{
						val = PlatformSdkManagerNew.Instance.GetPlatformSdk().QueryProductInfo(productIds).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQueryProductResult>, _003CQueryProductInfoAsync_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_009b;
					}
					val2 = KuroSdkController.Instance.QueryProductByProductId(productIds.ToArray()).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryProductInfoAsync_003Ed__13>(ref val2, ref this);
						return;
					}
					goto IL_01af;
				}
				result = false;
				goto end_IL_0007;
				IL_01bc:
				result = true;
				goto end_IL_0007;
				IL_009b:
				IQueryProductResult result2 = val.GetResult();
				if (result2.DataList != null)
				{
					PayItemModel.Instance.UpdateProductInfoMap(result2.DataList);
					goto IL_01bc;
				}
				if (result2.NeedReLogin)
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ServerMaintenance);
					confirmBoxDataNew.SetTextArgs(result2.FailReason);
					confirmBoxDataNew.SetCloseFunction(() =>
					{
						ReConnectController.Instance.Logout(ELogoutReason.SdkRenewAccessTokenFailed);
					});
					ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
					result = false;
				}
				else
				{
					Log.Instance.Error((ELogModule)158, (ELogAuthor)16, "QueryProductInfoAsync failed, data is null", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				goto end_IL_0007;
				IL_01af:
				if (val2.GetResult())
				{
					goto IL_01bc;
				}
				result = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendPayItemInfoRequestAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PayInfoRequest val = PayInfoRequest.Create();
					val.Version = PayItemModel.Instance.Version;
					val2 = Net.Instance.CallAsync((ERequestMessageId)25873, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendPayItemInfoRequestAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PayInfoResponse val3 = (PayInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 16126);
					}
					if (val3.Version == null || val3.Infos == null)
					{
						result = false;
					}
					else
					{
						PayItemModel.Instance.Version = val3.Version;
						PayItemModel.Instance.InitDataListByServer((IReadOnlyList<PayItemInfo>)val3.Infos);
						EventSystem.Instance.Emit(EEventName.RefreshPayShopInstanceRedDot, PayShopDefine.EPayShopTabType.Recharge);
						result = true;
					}
				}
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

	public bool CurrentBlockIosPayState;

	public bool CurrentBlockBetaState = true;

	private TimerHandle? CheckoutDialogTimerHandle;

	private static PayItemController? _Instance;

	public static PayItemController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17043, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PayItemSuccessNotify val = (PayItemSuccessNotify)msg;
			if (val != null)
			{
				PayItemSuccess p = new PayItemSuccess
				{
					PayItemId = val.Id,
					OrderId = val.ReceiptId,
					ItemId = val.ItemId,
					ItemCount = val.ItemCount
				};
				EventSystem.Instance.Emit(EEventName.OnPayItemSuccess, p);
			}
			CutWaitPayResponseTimer();
			PayItemModel.Instance.CleanPayingItemName();
		}));
		Net.Instance.Register((ENotifyMessageId)21112, (Action<IMessage, CallbackStatus>)ResetSpecialBonusNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21112);
		Net.Instance.UnRegister((ENotifyMessageId)17043);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)OnLoginSuccess);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnGetPlayerBasicInfo, (Action)OnLoginSuccess);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
	}

	private void OnLoginSuccess()
	{
		RequestSdkCheckout((ECheckoutReason)0);
	}

	protected override bool OnClear()
	{
		CutWaitPayResponseTimer();
		return true;
	}

	private void ResetSpecialBonusNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ResetSpecialBonusNotify val = (ResetSpecialBonusNotify)msg;
		PayItemModel.Instance.ResetSpecialBonus((IReadOnlyList<int>)val.Ids);
	}

	private void SendBuyPayItemRequest(int payItemId)
	{
		PayItemRequest val = PayItemRequest.Create();
		val.Id = payItemId;
		val.Version = PayItemModel.Instance.Version;
		PayItemModel.Instance.UpdatePayingItemName(payItemId);
		Net.Instance.Call((ERequestMessageId)29947, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			PayItemResponse val2 = (PayItemResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21517);
			}
			else
			{
				Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 充值请求成功,调用SDK接口", new ReadOnlySpan<(string, object)>(("Id", (object)payItemId)));
				ISDKPayment paymentInfo = PayItemModel.Instance.CreateSdkPayment(payItemId, val2.ReceiptId, val2.CallbackUrl);
				SdkPayGetServerBillEvent logData = new SdkPayGetServerBillEvent
				{
					s_sdk_pay_order = val2.ReceiptId
				};
				LogReportController.Instance.LogReport(logData);
				KuroSdkController.Instance.SdkPay(paymentInfo);
			}
		}), 0);
	}

	private void CutWaitPayResponseTimer()
	{
		KuroSdkController.Instance.CancelCurrentWaitPayItemTimer();
	}

	[AsyncStateMachine(typeof(_003CQueryPayItemInfoAsync_003Ed__11))]
	public UniTask<bool> QueryPayItemInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryPayItemInfoAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryPayItemInfoAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendPayItemInfoRequestAsync_003Ed__12))]
	public UniTask<bool> SendPayItemInfoRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSendPayItemInfoRequestAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendPayItemInfoRequestAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CQueryProductInfoAsync_003Ed__13))]
	public UniTask<bool> QueryProductInfoAsync(List<string> productIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryProductInfoAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.productIds = productIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryProductInfoAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SdkPayNew(string productId)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		if (CheckoutDialogTimerHandle != null)
		{
			Log.Instance.Warn((ELogModule)158, (ELogAuthor)16, "SdkPayNew failed, duplicate pay request", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string productLabelByGoodsId = PayItemModel.Instance.GetProductLabelByGoodsId(productId);
		if (productLabelByGoodsId == null)
		{
			Log.Instance.Error((ELogModule)158, (ELogAuthor)16, "SdkPayNew failed, psnProductLabel is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string productChannelGoodsIdByGoodsId = PayItemModel.Instance.GetProductChannelGoodsIdByGoodsId(productId);
		bool flag = PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenCheckoutDialog(productLabelByGoodsId, productId, productChannelGoodsIdByGoodsId ?? "");
		if (!flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("psnProductId", productLabelByGoodsId);
			buffer[1] = ("result", flag);
			instance.Error((ELogModule)158, (ELogAuthor)16, "SdkPayNew failed, OpenCheckoutDialog failed", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CheckoutDialogTimerHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			ESdkDialogResult val = PlatformSdkManagerNew.Instance.GetPlatformSdk().PollCheckoutDialogResult();
			if ((int)val != 1)
			{
				if ((int)val == 2)
				{
					RequestSdkCheckout((ECheckoutReason)1);
					if (CheckoutDialogTimerHandle != null)
					{
						TimerSystem.Instance.Remove(CheckoutDialogTimerHandle);
					}
					CheckoutDialogTimerHandle = null;
					EventSystem.Instance.Emit<ESdkDialogResult>(EEventName.SdkPayEnd, (ESdkDialogResult)2);
				}
				else
				{
					if (CheckoutDialogTimerHandle != null)
					{
						TimerSystem.Instance.Remove(CheckoutDialogTimerHandle);
					}
					CheckoutDialogTimerHandle = null;
					EventSystem.Instance.Emit<ESdkDialogResult>(EEventName.SdkPayEnd, (ESdkDialogResult)0);
				}
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	public void SdkPay(int payItemId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		if (CurrentBlockBetaState && FeatureRestrictionTemplate.TemplateForPioneerClient.Check())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BetaDisableCharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (CurrentBlockIosPayState && (int)Info.Instance.PlatformType == 1)
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.IosCloseRecharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
		else if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			string productIdByPayItemId = PayItemConfig.Instance.GetProductIdByPayItemId(payItemId);
			if (productIdByPayItemId == null)
			{
				Log.Instance.Error((ELogModule)158, (ELogAuthor)16, "SdkPay failed, productId is null", default(ReadOnlySpan<(string, object)>));
				return;
			}
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (((platformSdk != null) ? new bool?(platformSdk.NeedShowSdkProductInfoBeforePay()) : ((bool?)null)) == true)
			{
				DisplayProductInfo productInfoByGoodsId = PayItemModel.Instance.GetProductInfoByGoodsId(productIdByPayItemId);
				Action<string> onClickConfirmBtn = (string id) =>
				{
					Instance.SdkPayNew(id);
				};
				SdkPayProductInformationViewData param = SdkPayProductInformationViewData.Create(productInfoByGoodsId.Name, productInfoByGoodsId.Desc, productIdByPayItemId, onClickConfirmBtn);
				UiManager.Instance.OpenView(EUiViewName.SdkPayProductInformationView, param);
				throw new NotImplementedException("SdkPay");
			}
			SdkPayNew(productIdByPayItemId);
		}
		else
		{
			SendBuyPayItemRequest(payItemId);
		}
	}

	private string GetRoleId()
	{
		if (PlayerInfoModel.Instance.GetId().HasValue && PlayerInfoModel.Instance.GetId() != 0)
		{
			return PlayerInfoModel.Instance.GetId().ToString();
		}
		if (LoginModel.Instance.GetCreatePlayerId() != 0)
		{
			return LoginModel.Instance.GetCreatePlayerId().ToString();
		}
		return "";
	}

	public void RequestSdkCheckout(ECheckoutReason reason)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		if (!PlatformSdkManagerNew.Instance.IsSdkOn || LoginModel.Instance.SdkAccessToken == "")
		{
			return;
		}
		string roleId = GetRoleId();
		if (roleId == "")
		{
			return;
		}
		ISdkRequestCheckoutProductParam val = new ISdkRequestCheckoutProductParam
		{
			AccessToken = LoginModel.Instance.SdkAccessToken,
			ServerId = LoginModel.Instance.GetServerId(),
			ServerName = LoginModel.Instance.GetServerName(),
			RoleId = roleId,
			RoleName = FunctionModel.Instance.GetPlayerName()
		};
		Log.Instance.Info((ELogModule)158, (ELogAuthor)16, "RequestSdkCheckout SDK销单", new ReadOnlySpan<(string, object)>(("param", (object)val)));
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		TSdkCheckoutProductCallback val2 = _003C_003Ec._003C_003E9__18_0;
		if (val2 == null)
		{
			TSdkCheckoutProductCallback val3 = (string msg, bool needReLogin, bool suc) =>
			{
				if (!suc)
				{
					if (needReLogin)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ServerMaintenance);
						confirmBoxDataNew.SetTextArgs(msg);
						confirmBoxDataNew.SetCloseFunction(() =>
						{
							ReConnectController.Instance.Logout(ELogoutReason.SdkRenewAccessTokenFailed);
						});
						ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
					}
					else
					{
						Log.Instance.Warn((ELogModule)158, (ELogAuthor)16, "RequestSdkCheckout SDK销单", new ReadOnlySpan<(string, object)>(("msg", (object)msg)));
					}
				}
			};
			_003C_003Ec._003C_003E9__18_0 = val3;
			val2 = val3;
		}
		platformSdk.RequestCheckoutProduct(val, val2, reason);
	}

	private void OnWorldDone()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (FunctionModel.Instance.IsOpen(10010))
		{
			SendPayItemInfoRequestAsync();
		}
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (functionType == EFunctionType.Shop && isOpen)
		{
			SendPayItemInfoRequestAsync();
		}
	}

	public static PayItemController GetOrCreateInstance()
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
		_Instance = new PayItemController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayItemController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
