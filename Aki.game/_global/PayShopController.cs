using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class PayShopController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendRequestPayShopInfo_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int timeoutMs;

		public bool needErrorCode;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:ShopItem 请求商品信息", default(ReadOnlySpan<(string, object)>));
					PayShopInfoRequest val = PayShopInfoRequest.Create();
					val.Version = PayShopModel.Instance.Version;
					val2 = Net.Instance.CallAsync((ERequestMessageId)25033, (IMessage)(object)val, timeoutMs).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendRequestPayShopInfo_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PayShopInfoResponse val3 = (PayShopInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode == 0)
				{
					if (PayShopModel.Instance.Version != val3.Version)
					{
						PayShopModel.Instance.ClearData();
					}
					RepeatedField<PayShopInfo> infos = val3.Infos;
					PayShopModel.Instance.Version = val3.Version;
					PayShopModel.Instance.SetPayShopInfoList((IEnumerable<PayShopInfo>)infos);
					PayShopModel.Instance.SetPayShopTabData((IReadOnlyList<PayShopTabConfigInfo>)val3.PayShopTabConfigs);
					PayShopModel.Instance.SetPayShopRecommendData((IEnumerable<PayShopRecommendConfigInfo>)val3.PayShopRecommends);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("version", val3.Version);
					buffer[1] = ("info", infos);
					instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:ShopItem 请求商品信息结束", (ReadOnlySpan<(string, object)>)buffer);
					PayGiftController.Instance.OnShopInfoReceive((val3 != null) ? val3.PayGiftShopInfo : null);
					result = true;
				}
				else
				{
					if (needErrorCode)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26257);
					}
					result = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendRequestPayShopUpdateAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PayShopUpdateResponse> _003C_003Et__builder;

		public PayShopController _003C_003E4__this;

		public PayShopDefine.EPayShopTabType payShopId;

		public bool isSwitch;

		private Awaiter<PayShopUpdateResponse?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopController payShopController = _003C_003E4__this;
			PayShopUpdateResponse result;
			try
			{
				Awaiter<PayShopUpdateResponse> val;
				if (num != 0)
				{
					CustomPromise<PayShopUpdateResponse?> customPromise = new CustomPromise<PayShopUpdateResponse>();
					payShopController.SendRequestPayShopUpdate(payShopId, isSwitch, (PayShopUpdateResponse? response) =>
					{
						customPromise.SetResult(response);
					});
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PayShopUpdateResponse>, _003CSendRequestPayShopUpdateAsync_003Ed__12>(ref val, ref this);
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

	private static PayShopController? _Instance;

	public static PayShopController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18283, (Action<IMessage, CallbackStatus>)NotifyPayShopInfo);
		Net.Instance.Register((ENotifyMessageId)24369, (Action<IMessage, CallbackStatus>)NotifyPayShopUnlock);
		Net.Instance.Register((ENotifyMessageId)27929, (Action<IMessage, CallbackStatus>)NotifyPayShopUpdate);
		Net.Instance.Register((ENotifyMessageId)22268, (Action<IMessage, CallbackStatus>)NotifyPayShopDirectBuy);
		Net.Instance.Register((ENotifyMessageId)28222, (Action<IMessage, CallbackStatus>)NotifyPayShopConditionFinish);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18283);
		Net.Instance.UnRegister((ENotifyMessageId)24369);
		Net.Instance.UnRegister((ENotifyMessageId)27929);
		Net.Instance.UnRegister((ENotifyMessageId)22268);
		Net.Instance.UnRegister((ENotifyMessageId)28222);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
	}

	private static void NotifyPayShopInfo(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PayShopInfoNotify val = (PayShopInfoNotify)msg;
		Log.Instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:ShopItem NotifyPayShopInfo 接收到商品信息更新", new ReadOnlySpan<(string, object)>(("version", (object)val.Version)));
		RepeatedField<PayShopInfo> infos = val.Infos;
		PayShopModel.Instance.Version = val.Version;
		PayShopModel.Instance.SetPayShopInfoList((IEnumerable<PayShopInfo>)infos);
		PayShopModel.Instance.SetPayShopTabData((IReadOnlyList<PayShopTabConfigInfo>)val.PayShopTabConfigs);
		PayShopModel.Instance.SetPayShopRecommendData((IEnumerable<PayShopRecommendConfigInfo>)val.PayShopRecommends);
		PayGiftController.Instance.OnShopInfoNotify(val);
	}

	private static void NotifyPayShopUnlock(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> unlockList = ((PayShopUnlockNotify)msg).UnlockList;
		PayShopModel.Instance.UnLockPayShopGoods((IEnumerable<int>)unlockList);
	}

	private static void NotifyPayShopUpdate(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PayShopUpdateNotify val = (PayShopUpdateNotify)msg;
		PayShopModel.Instance.RefreshPayShopGoodsList((IEnumerable<PayShopItem>)val.Items);
	}

	private static void NotifyPayShopConditionFinish(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<PayShopItem> items = ((PayShopConditionFinishNotify)msg).Items;
		PayShopModel.Instance.SetPayShopGoodsList((IEnumerable<PayShopItem>)items);
		Log.Instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:ShopItem NotifyPayShopConditionFinish 接收到商品信息更新", default(ReadOnlySpan<(string, object)>));
		EventSystem.Instance.Emit(EEventName.OnPayShopConditionFinish, new List<PayShopItem>((IEnumerable<PayShopItem>)items));
	}

	private static void NotifyPayShopDirectBuy(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PayShopDirectBuyNotify val = (PayShopDirectBuyNotify)msg;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("id", val.ShopItemId);
		buffer[1] = ("count", val.ItemCount);
		instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:ShopItem NotifyPayShopDirectBuy 接收到直购结构", (ReadOnlySpan<(string, object)>)buffer);
		KuroSdkReport.Instance.OnPayShopDirectBuy(val.ShopItemId);
		int shopItemId = val.ShopItemId;
		if (val.ShopItemId != 0)
		{
			PayShopModel.Instance.UpdatePayShopGoodsCount(val.ShopItemId, val.ItemCount);
		}
		if (val.ShopItemId != 42 && val.ShopItemId != 43 && val.ShopItemId != 44)
		{
			int shopItemId2 = val.ShopItemId;
			int num = 45;
		}
		EventSystem.Instance.Emit(EEventName.PayShopGoodsBuy);
	}

	private void OnWorldDone()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (FunctionModel.Instance.IsOpen(10010))
		{
			SendRequestPayShopInfo(needErrorCode: false);
		}
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (functionType == EFunctionType.Shop && isOpen)
		{
			SendRequestPayShopInfo(needErrorCode: false);
		}
	}

	[AsyncStateMachine(typeof(_003CSendRequestPayShopInfo_003Ed__11))]
	public UniTask<bool> SendRequestPayShopInfo(bool needErrorCode = true, int timeoutMs = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSendRequestPayShopInfo_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.needErrorCode = needErrorCode;
		obj.timeoutMs = timeoutMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendRequestPayShopInfo_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendRequestPayShopUpdateAsync_003Ed__12))]
	public UniTask<PayShopUpdateResponse?> SendRequestPayShopUpdateAsync(PayShopDefine.EPayShopTabType payShopId, bool isSwitch)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSendRequestPayShopUpdateAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PayShopUpdateResponse>.Create();
		obj._003C_003E4__this = this;
		obj.payShopId = payShopId;
		obj.isSwitch = isSwitch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendRequestPayShopUpdateAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendRequestPayShopUpdate(PayShopDefine.EPayShopTabType payShopId, bool isSwitch, Action<PayShopUpdateResponse?>? responseCallback = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ShopId", payShopId);
		buffer[1] = ("IsSwitch", isSwitch);
		instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:Root 请求刷新商城数据", (ReadOnlySpan<(string, object)>)buffer);
		PayShopUpdateRequest val = PayShopUpdateRequest.Create();
		val.Id = (int)payShopId;
		Net.Instance.Call((ERequestMessageId)21325, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			PayShopUpdateResponse response = (PayShopUpdateResponse)msg;
			if (response == null)
			{
				responseCallback?.Invoke(null);
			}
			else if ((int)response.ErrorCode == 0)
			{
				PayShopInfo payShopInfo = response.Info;
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ShopId", payShopId);
				buffer2[1] = ("IsSwitch", isSwitch);
				instance2.Info((ELogModule)67, (ELogAuthor)10, "PayShop:Root 请求刷新商城数据成功", (ReadOnlySpan<(string, object)>)buffer2);
				PayShopModel.Instance.SetPayShopInfo(payShopInfo);
				bool ifNeedQueryProductInfoForce = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce();
				Action callback = () =>
				{
					if (isSwitch)
					{
						EventSystem.Instance.Emit(EEventName.SwitchPayShopView, (PayShopDefine.EPayShopTabType)payShopInfo.Id);
					}
					else
					{
						EventSystem.Instance.Emit(EEventName.RefreshPayShop, payShopInfo.Id, p2: true);
					}
					responseCallback?.Invoke(response);
				};
				if (ifNeedQueryProductInfoForce)
				{
					List<string> shopQueryProductIdArray = GetShopQueryProductIdArray(payShopId);
					if (shopQueryProductIdArray != null && shopQueryProductIdArray.Count > 0)
					{
						UniTaskExtensions.ContinueWith<bool>(PayItemController.Instance.QueryProductInfoAsync(shopQueryProductIdArray), (Action<bool>)((bool flag) =>
						{
							callback();
						}));
					}
					else
					{
						callback();
					}
				}
				else
				{
					callback();
				}
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 16998);
				responseCallback?.Invoke(response);
			}
		}), 0);
	}

	private List<string> GetShopQueryProductIdArray(PayShopDefine.EPayShopTabType payShopId)
	{
		List<string> list = new List<string>();
		if (payShopId == PayShopDefine.EPayShopTabType.Recharge)
		{
			foreach (PayItemData data in PayItemModel.Instance.GetDataList())
			{
				list.Add(data.ProductId);
			}
		}
		if (PayShopDefine.payGiftRoutedShopSet.Contains(payShopId))
		{
			foreach (PayPackageData payGiftData in PayGiftModel.Instance.GetPayGiftDataList())
			{
				list.Add(payGiftData.ProductId);
			}
		}
		return list;
	}

	public void OpenBuySkinDetailView(PayShopGoods good)
	{
		if (!good.IsDirect())
		{
			OpenBuyViewByGoodsId(good);
			return;
		}
		int id = good.GetGoodsData().Id;
		PayGiftController.Instance.SdkPay(id);
		OnOpenGiftPackageDetailsViewLogEvent onOpenGiftPackageDetailsViewLogEvent = new OnOpenGiftPackageDetailsViewLogEvent();
		onOpenGiftPackageDetailsViewLogEvent.i_id = id;
		onOpenGiftPackageDetailsViewLogEvent.i_shop_id = (int)good.PayShopId;
		onOpenGiftPackageDetailsViewLogEvent.i_tab_id = good.GetGoodsData().TabId;
		onOpenGiftPackageDetailsViewLogEvent.i_buy_through_third_party = (good.IfPayGift() ? 1 : 0);
		onOpenGiftPackageDetailsViewLogEvent.i_position_id = 2;
		LogReportController.Instance.LogReport(onOpenGiftPackageDetailsViewLogEvent);
	}

	public void SendRequestPayShopItemUpdate(int[] goodsIdList)
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:ShopItem 请求刷新商品列表", new ReadOnlySpan<(string, object)>(("goodsIdList", (object)goodsIdList)));
		PayShopItemUpdateRequest val = PayShopItemUpdateRequest.Create();
		val.ShopItemIds.AddRange((IEnumerable<int>)goodsIdList);
		Net.Instance.Call((ERequestMessageId)16104, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			PayShopItemUpdateResponse val2 = (PayShopItemUpdateResponse)msg;
			if ((int)val2.ErrorCode == 0)
			{
				RepeatedField<PayShopItem> items = val2.Items;
				PayShopModel.Instance.SetPayShopGoodsList((IEnumerable<PayShopItem>)items);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25037);
			}
		}), 0);
	}

	public void SendRequestPayShopBuy(int goodsId, int count = 1)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Id", goodsId);
		buffer[1] = ("Count", count);
		instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 请求购买商品", (ReadOnlySpan<(string, object)>)buffer);
		PayShopGoodsData goodsData = PayShopModel.Instance.GetPayShopGoods(goodsId).GetGoodsData();
		SendRequestPayShopNormalBuy(goodsId, count, goodsData);
	}

	protected void SendRequestPayShopNormalBuy(int goodsId, int buyCount, PayShopGoodsData payShopData)
	{
		PayShopBuyRequest val = PayShopBuyRequest.Create();
		val.Id = goodsId;
		val.Count = buyCount;
		val.Version = PayShopModel.Instance.Version;
		Net.Instance.Call((ERequestMessageId)17574, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Invalid comparison between Unknown and I4
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			PayShopBuyResponse val2 = (PayShopBuyResponse)msg;
			if ((int)val2.ErrorCode == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", goodsId);
				buffer[1] = ("Count", buyCount);
				instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 购买商品成功", (ReadOnlySpan<(string, object)>)buffer);
				PayShopModel.Instance.UpdatePayShopGoodsCount(val2.Id, val2.Count);
				EventSystem.Instance.Emit(EEventName.PayShopGoodsBuy);
			}
			else if ((int)val2.ErrorCode == 400065)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Id", goodsId);
				buffer2[1] = ("Count", buyCount);
				instance2.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 商品数据不同步,通知versioncode变化", (ReadOnlySpan<(string, object)>)buffer2);
				EventSystem.Instance.Emit(EEventName.RefreshPayShop, payShopData.ShopId, p2: false);
				EventSystem.Instance.Emit(EEventName.ShopVersionCodeChange);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16089);
			}
		}), 0);
	}

	public void ActivityPayShopBuyRequest(List<ActivityBuyItem> buyItems, Action<bool, List<ActivityBuyItem>?>? callback = null)
	{
		if (buyItems.Count != 0)
		{
			int id = buyItems[0].Id;
			PayShopGoodsData goodsData = PayShopModel.Instance.GetPayShopGoods(id).GetGoodsData();
			ActivityPayShopBuyRequestInternal(buyItems, goodsData, callback);
		}
	}

	private void ActivityPayShopBuyRequestInternal(List<ActivityBuyItem> buyItems, PayShopGoodsData payShopData, Action<bool, List<ActivityBuyItem>?>? callback = null)
	{
		ActivityPayShopBuyRequest val = ActivityPayShopBuyRequest.Create();
		val.BuyItems.AddRange((IEnumerable<ActivityBuyItem>)buyItems);
		val.Version = PayShopModel.Instance.Version;
		Net.Instance.Call((ERequestMessageId)18336, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			ActivityPayShopBuyResponse val2 = (ActivityPayShopBuyResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(arg1: false, null);
			}
			else
			{
				RepeatedField<ActivityBuyItem> buyItems2 = val2.BuyItems;
				bool flag = buyItems2.Count != buyItems.Count;
				if (flag)
				{
					Log.Instance.Info((ELogModule)67, (ELogAuthor)44, "[PayShop] 部分活动商品购买失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					Log.Instance.Info((ELogModule)67, (ELogAuthor)44, "[PayShop] 活动商品购买成功", default(ReadOnlySpan<(string, object)>));
				}
				foreach (ActivityBuyItem buyItem in buyItems)
				{
					PayShopModel.Instance.UpdateActivityPayShopGoodsCount(buyItem.Id, buyItem.Count);
				}
				EventSystem.Instance.Emit(EEventName.ActivityPayShopGoodsBuy, payShopData.ShopId, (IReadOnlyList<ActivityBuyItem>)buyItems, PayShopModel.Instance.Version);
				if (flag)
				{
					List<ActivityBuyItem> list = new List<ActivityBuyItem>();
					foreach (ActivityBuyItem buyItem2 in buyItems)
					{
						bool flag2 = false;
						foreach (ActivityBuyItem item in buyItems2)
						{
							if (item.Id == buyItem2.Id)
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							list.Add(buyItem2);
						}
					}
					callback?.Invoke(arg1: true, list);
				}
				else
				{
					callback?.Invoke(arg1: true, null);
				}
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15413);
				}
			}
		}), 0);
	}

	public void OpenGiftDetailsView(PayShopGoods good)
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 打开礼包界面", default(ReadOnlySpan<(string, object)>));
		ExchangePopData exchangePopData = new ExchangePopData();
		exchangePopData.PayShopGoods = good;
		UiManager.Instance.OpenView(EUiViewName.GiftPackageDetailsView, exchangePopData);
		if (PayShopDefine.payGiftRoutedShopSet.Contains(good.PayShopId) || good.PayShopId == PayShopDefine.EPayShopTabType.SkinShop)
		{
			OnOpenGiftPackageDetailsViewLogEvent onOpenGiftPackageDetailsViewLogEvent = new OnOpenGiftPackageDetailsViewLogEvent();
			onOpenGiftPackageDetailsViewLogEvent.i_id = good.GetGoodsData().Id;
			onOpenGiftPackageDetailsViewLogEvent.i_shop_id = (int)good.PayShopId;
			onOpenGiftPackageDetailsViewLogEvent.i_tab_id = good.GetGoodsData().TabId;
			onOpenGiftPackageDetailsViewLogEvent.i_buy_through_third_party = (good.IfPayGift() ? 1 : 0);
			LogReportController.Instance.LogReport(onOpenGiftPackageDetailsViewLogEvent);
		}
	}

	public void OpenExchangePopView(int goodsId, PayShopExchangeExtraData? extraData = null)
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 打开兑换界面", default(ReadOnlySpan<(string, object)>));
		ExchangePopData exchangePopData = new ExchangePopData();
		PayShopGoods payShopGoods = (exchangePopData.PayShopGoods = PayShopModel.Instance.GetPayShopGoods(goodsId));
		exchangePopData.ShopItemResource = "UiItem_ShopItem";
		exchangePopData.GetMaxBuyCount = extraData?.GetMaxBuyCount;
		exchangePopData.CheckIfCanBuy = extraData?.CheckIfCanBuy;
		UiManager.Instance.OpenView(EUiViewName.ExchangePopView, exchangePopData);
		if ((payShopGoods != null && payShopGoods.PayShopId == PayShopDefine.EPayShopTabType.ExchangeEntry) || (payShopGoods != null && payShopGoods.PayShopId == PayShopDefine.EPayShopTabType.ActivityShop))
		{
			OnClickPayShopItemLogEvent onClickPayShopItemLogEvent = new OnClickPayShopItemLogEvent();
			onClickPayShopItemLogEvent.i_id = goodsId;
			onClickPayShopItemLogEvent.i_shop_id = (int)payShopGoods.PayShopId;
			onClickPayShopItemLogEvent.i_tab_id = payShopGoods.GetGoodsData().TabId;
			LogReportController.Instance.LogReport(onClickPayShopItemLogEvent);
		}
	}

	public void OpenBuyViewByGoodsId(PayShopGoods good, PayShopExchangeExtraData? extraData = null)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		int id = good.GetGoodsData().Id;
		good.SaveRemindState((long)TimeUtil.Instance.GetServerTime());
		if (good.CheckIfMonthCardItem())
		{
			OpenGiftDetailsView(good);
		}
		else if (good.GetGoodsData().GetRewardItemType() == InventoryDefine.EItemType.Gift)
		{
			int? giftId = good.GetGoodsData().GetGiftId();
			if (giftId.HasValue)
			{
				Nullable val = GiftPackageConfig.Instance?.GetGiftPackageConfig(giftId.Value);
				if (val.HasValue)
				{
					GiftPackage valueOrDefault = val.GetValueOrDefault();
					if ((int)valueOrDefault.Type == 0)
					{
						OpenGiftDetailsView(good);
						return;
					}
				}
			}
			OpenExchangePopView(id, extraData);
		}
		else
		{
			OpenExchangePopView(id, extraData);
		}
	}

	public void OpenPayShopView(PayShopViewData? data = null, TOpenViewCallBack? finishCallback = null)
	{
		if (!FunctionModel.Instance.IsOpen(10010))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.PayShopRootView, data, finishCallback);
		}
	}

	public void OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType tab, int switchId)
	{
		if (!FunctionModel.Instance.IsOpen(10010))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
		}
		else if (!UiManager.Instance.IsViewOpen(EUiViewName.PayShopRootView))
		{
			PayShopViewData payShopViewData = new PayShopViewData();
			payShopViewData.PayShopId = tab;
			payShopViewData.SwitchId = switchId;
			OpenPayShopView(payShopViewData);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.SwitchPayShopTabItem, tab, switchId);
		}
	}

	public void OpenPayShopViewWithTabResolver(Func<PayShopJumpParam> tabResolver)
	{
		if (!FunctionModel.Instance.IsOpen(10010))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
		}
		else if (!UiManager.Instance.IsViewOpen(EUiViewName.PayShopRootView))
		{
			PayShopViewData payShopViewData = new PayShopViewData();
			payShopViewData.JumpTabResolver = tabResolver;
			OpenPayShopView(payShopViewData);
		}
		else
		{
			PayShopJumpParam payShopJumpParam = tabResolver();
			EventSystem.Instance.Emit(EEventName.SwitchPayShopTabItem, payShopJumpParam.PayShopId, payShopJumpParam.SwitchId);
		}
	}

	public void OpenPayShopViewToRecharge()
	{
		if (PayItemController.Instance.CurrentBlockBetaState && FeatureRestrictionTemplate.TemplateForPioneerClient.Check())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BetaDisableCharge);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (!UiManager.Instance.IsViewShow(EUiViewName.PayShopRootView))
		{
			PayShopViewData payShopViewData = new PayShopViewData();
			payShopViewData.PayShopId = PayShopDefine.EPayShopTabType.Recharge;
			OpenPayShopView(payShopViewData);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.SwitchPayShopTabItem, PayShopDefine.EPayShopTabType.Recharge, 1);
		}
	}

	public void ClosePayShopGoodDetailPopView()
	{
		foreach (EUiViewName item in new List<EUiViewName>
		{
			EUiViewName.ExchangePopView,
			EUiViewName.GiftPackageDetailsView
		})
		{
			if (UiManager.Instance.IsViewOpen(item))
			{
				UiManager.Instance.CloseView(item);
			}
		}
	}

	public void SendSkinTabGiftClickLogData(int id, int shopId, int tabId, bool isDirect)
	{
		OnOpenGiftPackageDetailsViewLogEvent onOpenGiftPackageDetailsViewLogEvent = new OnOpenGiftPackageDetailsViewLogEvent();
		onOpenGiftPackageDetailsViewLogEvent.i_id = id;
		onOpenGiftPackageDetailsViewLogEvent.i_shop_id = shopId;
		onOpenGiftPackageDetailsViewLogEvent.i_tab_id = tabId;
		onOpenGiftPackageDetailsViewLogEvent.i_buy_through_third_party = (isDirect ? 1 : 0);
		onOpenGiftPackageDetailsViewLogEvent.i_position_id = 1;
		LogReportController.Instance.LogReport(onOpenGiftPackageDetailsViewLogEvent);
	}

	public static PayShopController GetOrCreateInstance()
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
		_Instance = new PayShopController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayShopController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
