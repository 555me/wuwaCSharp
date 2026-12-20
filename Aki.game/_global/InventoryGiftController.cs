using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class InventoryGiftController : UiControllerBase
{
	private static InventoryGiftController? _Instance;

	public static InventoryGiftController Instance => _Instance;

	public void SendItemGiftUseRequest(int configId, int count, int[]? selectedId)
	{
		ItemGiftUseRequest val = ItemGiftUseRequest.Create();
		val.ItemId = configId;
		val.Count = count;
		if (selectedId != null)
		{
			val.SelectedId.Add((IEnumerable<int>)selectedId);
		}
		CommonItemData? commonItemData = InventoryModel.Instance.GetCommonItemData(configId);
		TItemConfig config = commonItemData.GetConfig();
		if (!config.Parameters.TryGetValue(2, out var _))
		{
			config.Parameters.TryGetValue(4, out var _);
		}
		int count2 = commonItemData.GetCount();
		int remainCount = count2 - count;
		Net.Instance.Call((ERequestMessageId)17468, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ItemGiftUseResponse val2 = (ItemGiftUseResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18369);
				}
				else
				{
					if (UiManager.Instance.IsViewShow(EUiViewName.InventoryGiftView))
					{
						UiManager.Instance.CloseView(EUiViewName.InventoryGiftView);
					}
					AcquireData acquireData = InventoryModel.Instance.GetAcquireData();
					if (acquireData != null)
					{
						TItem item = new TItem(new InventoryDefine.GetItemData(configId, 0), remainCount);
						acquireData.SetRemainItemCount(remainCount);
						acquireData.SetMaxAmount(remainCount);
						acquireData.SetItemData(new List<TItem> { item });
						ShowAcquireView(acquireData);
					}
				}
			}
		}), 0);
	}

	public void SendGiftPackPreviewRequest(int itemId, GiftPackage giftConfig, int? selectedId, int selectedCount = 1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		GiftPackPreviewRequest val = GiftPackPreviewRequest.Create();
		val.GiftPackId = giftConfig.Id;
		Net.Instance.Call((ERequestMessageId)22449, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			GiftPackPreviewResponse val2 = (GiftPackPreviewResponse)msg;
			if (val2 != null)
			{
				List<GiftItemData> list = new List<GiftItemData>();
				PhantomItem phantomItemData = default;
				foreach (KeyValuePair<int, int> item in giftConfig.Content())
				{
					int key = item.Key;
					int value = item.Value;
					GiftItemData giftItemData = new GiftItemData(key, value, 0);
					if (val2.PhantomPreview.TryGetValue(key, ref phantomItemData))
					{
						giftItemData.SetPhantomItemData(phantomItemData);
					}
					list.Add(giftItemData);
				}
				InventoryGiftData param = new InventoryGiftData(itemId, list.ToArray(), giftConfig, selectedId, selectedCount);
				UiManager.Instance.OpenView(EUiViewName.InventoryGiftView, param);
			}
		}), 0);
	}

	public void ShowAcquireView(AcquireData acquireData)
	{
		InventoryModel.Instance.SetAcquireData(acquireData);
		if (UiManager.Instance.IsViewShow(EUiViewName.AcquireView))
		{
			EventSystem.Instance.Emit(EEventName.RefreshAcquireView, acquireData);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.AcquireView, acquireData);
		}
	}

	public void ShowRewardViewWithCountAndId(int rewardId, int rewardCount)
	{
		AcquireData acquireData = new AcquireData();
		acquireData.SetAcquireViewType(EAcquireViewType.ShowReward);
		List<TItem> list = new List<TItem>();
		TItem item = new TItem(new InventoryDefine.GetItemData(rewardId, 0), rewardCount);
		list.Add(item);
		acquireData.SetItemData(list);
		ShowAcquireView(acquireData);
	}

	public void ShowRewardViewWithList(List<TItem> rewardList)
	{
		AcquireData acquireData = new AcquireData();
		acquireData.SetAcquireViewType(EAcquireViewType.ShowReward);
		acquireData.SetItemData(rewardList);
		ShowAcquireView(acquireData);
	}

	public void CloseAcquireView()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.AcquireView))
		{
			UiManager.Instance.CloseView(EUiViewName.AcquireView);
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27892, (Action<IMessage, CallbackStatus>)ItemGiftUseNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27892);
	}

	public void ItemGiftUseNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ItemGiftUseNotify val = (ItemGiftUseNotify)msg;
		int id = val.Id;
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(id);
		if (!giftPackageConfig.HasValue)
		{
			return;
		}
		GiftPackage value = giftPackageConfig.Value;
		if (value.ShowType == 1)
		{
			return;
		}
		value = giftPackageConfig.Value;
		if (value.ShowType == 0)
		{
			int count = val.Infos.Count;
			List<TItem> list = new List<TItem>();
			for (int i = 0; i < count; i++)
			{
				AddCountItemInfo val2 = val.Infos[i];
				int id2 = val2.Id;
				int count2 = val2.Count;
				list.Add(new TItem(new InventoryDefine.GetItemData(id2, 0), count2));
			}
			AcquireData acquireData = new AcquireData();
			acquireData.SetAcquireViewType(EAcquireViewType.ShowReward);
			acquireData.SetItemData(list);
			ShowAcquireView(acquireData);
		}
	}

	public static InventoryGiftController GetOrCreateInstance()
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
		_Instance = new InventoryGiftController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InventoryGiftController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
