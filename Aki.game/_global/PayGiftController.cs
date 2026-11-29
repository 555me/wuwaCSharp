using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class PayGiftController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CQueryPayGiftInfoAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					List<PayPackageData> dataList = PayGiftModel.Instance.GetDataList();
					List<string> list = new List<string>();
					List<PayPackageData>.Enumerator enumerator = dataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PayPackageData current = enumerator.Current;
							list.Add(current.ProductId);
							string oriProductId = current.OriProductId;
							if (!string.IsNullOrWhiteSpace(oriProductId) && !list.Contains(oriProductId))
							{
								list.Add(oriProductId);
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
					val = PayItemController.Instance.QueryProductInfoAsync(list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryPayGiftInfoAsync_003Ed__8>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendPayGiftInfoRequestAsync_003Ed__9 : IAsyncStateMachine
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
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PayGiftInfoRequest val = PayGiftInfoRequest.Create();
					val.Version = PayGiftModel.Instance.Version;
					val2 = Net.Instance.CallAsync((ERequestMessageId)15050, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendPayGiftInfoRequestAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PayGiftInfoResponse val3 = (PayGiftInfoResponse)val2.GetResult();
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
					if (val3.Version == "" || val3.Infos == null)
					{
						result = false;
					}
					else
					{
						PayGiftModel.Instance.Version = val3.Version;
						PayGiftModel.Instance.InitDataByServer((IReadOnlyList<PayGiftInfo>)val3.Infos);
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

	private static PayGiftController? _Instance;

	public static PayGiftController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21355, (Action<IMessage, CallbackStatus>)PayGiftSuccessNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21355);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<ESdkDialogResult>(EEventName.SdkPayEnd, OnSdkPayEnd);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<ESdkDialogResult>(EEventName.SdkPayEnd, OnSdkPayEnd);
	}

	private void OnSdkPayEnd(ESdkDialogResult result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)result == 0)
		{
			PayShopModel.Instance.ConsoleExtraPerformancePayGiftId = 0;
		}
	}

	public void OnShopInfoNotify(PayShopInfoNotify message)
	{
		PayGiftModel.Instance.Version = message.PayGiftShopInfo.Version;
		PayGiftModel.Instance.InitDataByServer((IReadOnlyList<PayGiftInfo>)message.PayGiftShopInfo.Gifts);
	}

	public void OnShopInfoReceive(PayGiftShopInfo? message)
	{
		if (message != null)
		{
			PayGiftModel.Instance.Version = message.Version;
			PayGiftModel.Instance.InitDataByServer((IReadOnlyList<PayGiftInfo>)message.Gifts);
		}
	}

	private void PayGiftSuccessNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PayGiftSuccessNotify val = (PayGiftSuccessNotify)msg;
		KuroSdkController.Instance.CancelCurrentWaitPayItemTimer();
		PayItemSuccess p = new PayItemSuccess
		{
			PayItemId = val.Id,
			OrderId = val.ReceiptId,
			ItemId = val.ItemId,
			ItemCount = val.ItemCount
		};
		PayGiftModel.Instance.GetPayGiftDataById(val.PayGiftInfo.Id).Phrase(val.PayGiftInfo);
		KuroSdkReport.Instance.OnPayShopDirectBuy(val.Id);
		EventSystem.Instance.Emit(EEventName.OnPayItemSuccess, p);
	}

	[AsyncStateMachine(typeof(_003CQueryPayGiftInfoAsync_003Ed__8))]
	public UniTask QueryPayGiftInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryPayGiftInfoAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryPayGiftInfoAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendPayGiftInfoRequestAsync_003Ed__9))]
	public UniTask<bool> SendPayGiftInfoRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSendPayGiftInfoRequestAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendPayGiftInfoRequestAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendPayGiftInfoRequest(bool needRefreshEvent = false)
	{
		PayGiftInfoRequest val = PayGiftInfoRequest.Create();
		val.Version = PayGiftModel.Instance.Version;
		Net.Instance.Call((ERequestMessageId)15050, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			PayGiftInfoResponse val2 = (PayGiftInfoResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16126);
				}
				if (!(val2.Version == "") && val2.Infos != null)
				{
					PayGiftModel.Instance.Version = val2.Version;
					PayGiftModel.Instance.InitDataByServer((IReadOnlyList<PayGiftInfo>)val2.Infos, needRefreshEvent);
					List<PayPackageData> dataList = PayGiftModel.Instance.GetDataList();
					List<string> list = new List<string>();
					foreach (PayPackageData item in dataList)
					{
						list.Add(item.ProductId);
						string oriProductId = item.OriProductId;
						if (!string.IsNullOrWhiteSpace(oriProductId) && !list.Contains(oriProductId))
						{
							list.Add(oriProductId);
						}
					}
					PayItemController.Instance.QueryProductInfoAsync(list);
				}
			}
		}), 0);
	}

	private void SendPayGiftRequest(int payGiftId)
	{
		PayGiftRequest val = PayGiftRequest.Create();
		val.Id = payGiftId;
		val.Version = PayGiftModel.Instance.Version;
		Net.Instance.Call((ERequestMessageId)20233, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Invalid comparison between Unknown and I4
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			PayGiftResponse val2 = (PayGiftResponse)msg;
			PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(payGiftId);
			if ((int)val2.ErrorCode == 0)
			{
				string itemName = ItemConfig.Instance.GetItemName(payShopGoodsById.GetGoodsData().ItemId);
				string itemDesc = ItemConfig.Instance.GetItemDesc(payShopGoodsById.GetGoodsData().ItemId);
				SdkPayGetServerBillEvent logData = new SdkPayGetServerBillEvent
				{
					s_sdk_pay_order = val2.ReceiptId
				};
				LogReportController.Instance.LogReport(logData);
				KuroSdkController.Instance.SdkPay(payShopGoodsById.GetGetPayGiftData().PayId, val2.ReceiptId, itemName, itemDesc, val2.CallbackUrl);
			}
			else if ((int)val2.ErrorCode == 400065)
			{
				SendPayGiftInfoRequest();
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27853);
			}
		}), 0);
	}

	public void SdkPay(int payGiftId)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		if (PayItemController.Instance.CurrentBlockBetaState && CommonConfig.Instance.GetBetaBlockRecharge() == true)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BetaDisableCharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		if (FeatureRestrictionTemplate.TemplateForPioneerClient.Check() && payGiftId == 42)
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.BetaDisableCharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
			return;
		}
		if (PayItemController.Instance.CurrentBlockIosPayState && (int)Info.Instance.PlatformType == 1)
		{
			ConfirmBoxDataNew confirmBoxDataNew3 = new ConfirmBoxDataNew(EConfirmBoxConfigId.IosCloseRecharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew3);
		}
		PayPackageData? payGiftDataById = PayGiftModel.Instance.GetPayGiftDataById(payGiftId);
		if (payGiftDataById != null && payGiftDataById.NeedConsoleRulePrompt && Info.Instance.IsHomeConsolePlatform())
		{
			PayShopModel.Instance.ConsoleExtraPerformancePayGiftId = payGiftId;
		}
		else
		{
			PayShopModel.Instance.ConsoleExtraPerformancePayGiftId = 0;
		}
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			string text = PayGiftModel.Instance.GetPayShopGoodsById(payGiftId)?.GetGetPayGiftData()?.ProductId;
			if (text == null)
			{
				Log.Instance.Error((ELogModule)158, (ELogAuthor)16, "PayGiftController SdkPay failed, productId is null", default(ReadOnlySpan<(string, object)>));
				return;
			}
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (((platformSdk != null) ? new bool?(platformSdk.NeedShowSdkProductInfoBeforePay()) : ((bool?)null)) == true)
			{
				DisplayProductInfo productInfoByGoodsId = PayItemModel.Instance.GetProductInfoByGoodsId(text);
				Action<string> onClickConfirmBtn = (string id) =>
				{
					PayItemController.Instance.SdkPayNew(id);
				};
				SdkPayProductInformationViewData param = SdkPayProductInformationViewData.Create(productInfoByGoodsId.Name, productInfoByGoodsId.Desc, text, onClickConfirmBtn);
				UiManager.Instance.OpenView(EUiViewName.SdkPayProductInformationView, param);
			}
			else
			{
				PayItemController.Instance.SdkPayNew(text);
			}
		}
		else
		{
			SendPayGiftRequest(payGiftId);
		}
	}

	public static PayGiftController GetOrCreateInstance()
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
		_Instance = new PayGiftController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayGiftController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
