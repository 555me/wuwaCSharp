using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Item;

[Controller(0)]
public class ItemController : UiControllerBase
{
	public double? LastItemHintAudioPlayedTime;

	public int LastItemHintAudioLevel;

	public bool IsPrintNoRewardReason;

	private static ItemController? _Instance;

	public static ItemController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Add<IProto_NormalItem, bool>(EEventName.OnAddCommonItem, OnAddCommonItem);
		EventSystem.Instance.Add<WeaponItem, bool, bool>(EEventName.OnAddWeaponItem, OnAddWeaponItem);
		EventSystem.Instance.Add<TItem[]>(EEventName.OnAddOrnamentItemList, OnAddOrnamentItemList);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Remove(EEventName.OnAddCommonItem, (Delegate)new Action<IProto_NormalItem, bool>(OnAddCommonItem));
		EventSystem.Instance.Remove(EEventName.OnAddWeaponItem, (Delegate)new Action<WeaponItem, bool, bool>(OnAddWeaponItem));
		EventSystem.Instance.Remove<TItem[]>(EEventName.OnAddOrnamentItemList, OnAddOrnamentItemList);
	}

	private void OnDataDone()
	{
		ItemModel.Instance.LoadGetItemConfigIdList();
	}

	private void OnAddCommonItem(IProto_NormalItem normalItem, bool isShowNewTips)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ItemModel instance = ItemModel.Instance;
		int id = normalItem.Id;
		if (instance.IsGotItem(id))
		{
			return;
		}
		Nullable config = ItemConfig.Instance.GetConfig(id);
		if (config.HasValue)
		{
			ItemInfo valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.ObtainedShow == 0)
			{
				return;
			}
		}
		if (isShowNewTips)
		{
			AddNewItemTip(id);
		}
		instance.AddGetItemConfigIdList(id);
	}

	private void OnAddWeaponItem(WeaponItem weaponItem, bool bAddFromRole, bool isShowNewTips)
	{
		int id = weaponItem.Id;
		ItemModel instance = ItemModel.Instance;
		if (!instance.IsGotItem(id))
		{
			if (isShowNewTips)
			{
				AddNewItemTip(id);
			}
			instance.AddGetItemConfigIdList(id);
		}
	}

	private void OnAddOrnamentItemList(TItem[] itemList)
	{
		ItemModel instance = ItemModel.Instance;
		for (int i = 0; i < itemList.Length; i++)
		{
			int itemId = itemList[i].ItemData.ItemId;
			if (!instance.IsGotItem(itemId))
			{
				AddNewItemTip(itemId);
				instance.AddGetItemConfigIdList(itemId);
			}
		}
	}

	public void OpenItemTipsByItemId(int itemId, bool canSkip = true, TOpenViewCallBack? finishCallback = null, bool hideNum = false)
	{
		ItemTipsParam itemTipsParam = new ItemTipsParam();
		itemTipsParam.ItemId = itemId;
		itemTipsParam.CanSkip = canSkip;
		itemTipsParam.HideNum = hideNum;
		EventSystem.Instance.Emit(EEventName.CsSyncItemTipsData, itemId, canSkip);
		UiManager.Instance.OpenView(EUiViewName.ItemTipsView, itemTipsParam, finishCallback);
	}

	public void OpenTitleTipsByItemId(int titleId)
	{
		ItemTipsParam itemTipsParam = new ItemTipsParam();
		itemTipsParam.ItemId = titleId;
		itemTipsParam.CanSkip = true;
		itemTipsParam.ExtraParam = "OpenTitlePreviewView";
		UiManager.Instance.OpenView(EUiViewName.ItemTipsView, itemTipsParam);
	}

	public void OpenItemTipsByItemUid(int itemUid, int itemConfigId, bool canSkip = true, TOpenViewCallBack? finishCallback = null)
	{
		ItemTipsParam itemTipsParam = new ItemTipsParam();
		itemTipsParam.ItemUid = itemUid;
		itemTipsParam.ItemId = itemConfigId;
		itemTipsParam.CanSkip = canSkip;
		UiManager.Instance.OpenView(EUiViewName.ItemTipsView, itemTipsParam, finishCallback);
	}

	public void OpenItemTipsByExtraParam(int itemUid, int itemConfigId, object? extraParam, bool canSkip = true, TOpenViewCallBack? finishCallback = null)
	{
		ItemTipsParam itemTipsParam = new ItemTipsParam();
		itemTipsParam.ItemUid = itemUid;
		itemTipsParam.ItemId = itemConfigId;
		itemTipsParam.ExtraParam = extraParam;
		itemTipsParam.CanSkip = canSkip;
		UiManager.Instance.OpenView(EUiViewName.ItemTipsView, itemTipsParam, finishCallback);
	}

	public void AddNewItemTip(int itemId)
	{
		ItemModel.Instance.PushWaitItemList(itemId);
	}

	public void CheckNewItemTips()
	{
		if (ItemModel.Instance.IsWaitItemListEmpty() && ItemModel.Instance.IsWaitPhantomListEmpty() && ItemModel.Instance.IsWaitVillageInfrTreeListEmpty())
		{
			_ = IsPrintNoRewardReason;
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.NewItemTipsView) || UiManager.Instance.IsViewOpen(EUiViewName.PhantomTipsView) || UiManager.Instance.IsViewOpen(EUiViewName.VillageInfrNewTipsView) || !UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			_ = IsPrintNoRewardReason;
			return;
		}
		if (SundryModel.Instance.IsBlockTips)
		{
			_ = IsPrintNoRewardReason;
			return;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("next_new_item_show_time");
		if (!(TimeUtil.Instance.GetServerTimeStamp() < ItemModel.Instance.LastCloseTimeStamp + (double?)intConfig))
		{
			if (!ItemModel.Instance.IsWaitItemListEmpty())
			{
				int? num = ItemModel.Instance.ShiftWaitItemList();
				UiManager.Instance.OpenView(EUiViewName.NewItemTipsView, num);
			}
			else if (!ItemModel.Instance.IsWaitPhantomListEmpty())
			{
				int? num2 = ItemModel.Instance.ShiftWaitPhantomList();
				UiManager.Instance.OpenView(EUiViewName.PhantomTipsView, num2);
			}
			else if (!ItemModel.Instance.IsWaitVillageInfrTreeListEmpty())
			{
				int? num3 = ItemModel.Instance.ShiftWaitVillageInfrTree();
				UiManager.Instance.OpenView(EUiViewName.VillageInfrNewTipsView, num3);
			}
			AudioSystem.Instance.PostEvent("play_ui_item_hint_get_item_first_time");
			LastItemHintAudioPlayedTime = Time.Instance.Now;
			LastItemHintAudioLevel = 3;
			Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[Item] 播放新物品提示音效", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static ItemController GetOrCreateInstance()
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
		_Instance = new ItemController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
