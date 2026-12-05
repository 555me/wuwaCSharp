using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ItemExchangeController : UiControllerBase
{
	private bool NeedPopInternal = true;

	private static ItemExchangeController? _Instance;

	public bool NeedPop => NeedPopInternal;

	public static ItemExchangeController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)ItemExchangeInfoRequest);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)ItemExchange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)ItemExchangeInfoRequest);
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)ItemExchange);
	}

	private void ItemExchange()
	{
		LoginDefine.ELoginStatus loginStatus = LoginModel.Instance.GetLoginStatus();
		if (loginStatus < LoginDefine.ELoginStatus.EnterGameRet)
		{
			Log.Instance.Warn((ELogModule)159, (ELogAuthor)8, "登录状态错误, 无法请求物品兑换数据", new ReadOnlySpan<(string, object)>(("loginStatus", (object)loginStatus)));
		}
		else
		{
			ItemExchangeInfoRequest();
		}
	}

	private void ItemExchangeInfoRequest()
	{
		ItemExchangeInfoRequest val = ItemExchangeInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)16256, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ItemExchangeInfoResponse val2 = (ItemExchangeInfoResponse)msg;
			ItemExchangeModel.Instance.InitItemExchangeTimeInfo((IEnumerable<ItemExchangeInfo>)val2.ItemExchangeInfos);
		}), 0);
	}

	private void ItemExchangeRequest(int itemId, int exchangeTimes)
	{
		ItemExchangeRequest(itemId, exchangeTimes, true, null);
	}

	public void ItemExchangeRequest(int itemId, int exchangeTimes, bool needPop = true, Action<int, int>? callback = null)
	{
		if (exchangeTimes == 0)
		{
			return;
		}
		NeedPopInternal = needPop;
		ItemExchangeRequest val = ItemExchangeRequest.Create();
		val.ItemId = itemId;
		val.ExchangeTimes = exchangeTimes;
		Net.Instance.Call((ERequestMessageId)16929, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			ItemExchangeResponse val2 = (ItemExchangeResponse)msg;
			NeedPopInternal = true;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24645);
				}
				else
				{
					ItemExchangeModel.Instance.AddExchangeTime(itemId, exchangeTimes);
					EventSystem.Instance.Emit(EEventName.ItemExChangeResponse, val2.ItemId, val2.ItemCount);
					if (callback != null)
					{
						callback(val2.ItemId, val2.ItemCount);
					}
				}
			}
		}), 0);
	}

	public void OpenExchangeViewByItemId(int itemId, Action<int, int>? confirmCallBack = null, bool confirmNoClose = false)
	{
		CommonExchangeData commonExchangeData = new CommonExchangeData();
		commonExchangeData.InitByItemId(itemId);
		commonExchangeData.ConfirmNoClose = confirmNoClose;
		commonExchangeData.ConfirmCallBack = confirmCallBack;
		if (commonExchangeData.ConfirmCallBack == null)
		{
			commonExchangeData.ConfirmCallBack = ItemExchangeRequest;
		}
		OpenExchangeViewByData(commonExchangeData);
	}

	public void OpenExchangeViewByData(CommonExchangeData data)
	{
		CommonExchangeViewData commonExchangeViewData = new CommonExchangeViewData();
		int maxExChangeTime = ItemExchangeModel.Instance.GetMaxExChangeTime(data.GetDestItemId());
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(data.GetSrcItemId());
		commonExchangeViewData.GetGainCount = (int itemId, int exchangeCount) => ItemExchangeModel.Instance.GetCurExchangeInfo(itemId, exchangeCount).GainCount;
		commonExchangeViewData.GetConsumeCount = (int itemId, int exchangeCount) => ItemExchangeModel.Instance.GetCurExchangeInfo(itemId, exchangeCount).ConsumeCount;
		commonExchangeViewData.GetConsumeTotalCount = (int consumeCount, int exchangeTime) => consumeCount * exchangeTime;
		commonExchangeViewData.CreateData(data, maxExChangeTime, itemCountByConfigId);
		UiManager.Instance.OpenView(EUiViewName.CommonExchangeView, commonExchangeViewData);
	}

	public static ItemExchangeController GetOrCreateInstance()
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
		_Instance = new ItemExchangeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemExchangeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
