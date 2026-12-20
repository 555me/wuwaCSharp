using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

[TickController(42)]
public class ItemHintController : UiControllerBase
{
	public bool IsPrintNoRewardReason;

	private IReadOnlyDictionary<EShowBgType, EUiViewName?> showBgTypeToView = new Dictionary<EShowBgType, EUiViewName?>
	{
		{
			EShowBgType.None,
			null
		},
		{
			EShowBgType.ItemReward,
			EUiViewName.ItemRewardView
		},
		{
			EShowBgType.ItemRewardWithMouse,
			EUiViewName.ItemRewardView
		},
		{
			EShowBgType.GameplayItemReward,
			EUiViewName.SceneGameplayItemRewardView
		}
	};

	private static ItemHintController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static ItemHintController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29445, (Action<IMessage, CallbackStatus>)HandleItemRewardNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29445);
	}

	private void TryOpenItemReward(AddCountItemInfo[] addCountItemInfoList)
	{
		if (addCountItemInfoList.Length != 0 && CheckShowInItemHint())
		{
			ItemHintModel.Instance.MainInterfaceInsertItemRewardInfo(addCountItemInfoList);
		}
	}

	private bool CheckShowInItemHint()
	{
		if (CanShowHintOtherViewIsOpen(isPush: true))
		{
			return true;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.PlotView);
		if (viewByName != null && !viewByName.IsRegister)
		{
			return true;
		}
		UiViewBase viewByName2 = UiManager.Instance.GetViewByName(EUiViewName.FunctionOpenView);
		if (viewByName2 != null && !viewByName2.IsRegister)
		{
			return true;
		}
		return false;
	}

	public void HandleRecallItemRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RecallItemRewardNotify val = (RecallItemRewardNotify)msg;
		ItemRewardNotify val2 = ItemRewardNotify.Create();
		val2.DropId = val.DropId;
		val2.Reason = val.Reason;
		RewardItemInfoList val3 = RewardItemInfoList.Create();
		foreach (RewardItemInfo rewardItem in val.RewardItems)
		{
			val3.ItemList.Add(rewardItem);
		}
		val2.RewardItems.Add(0, val3);
		HandleItemRewardNotify((IMessage?)(object)val2, status);
	}

	public void HandleItemRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		ItemRewardNotify val = (ItemRewardNotify)msg;
		MapField<int, RewardItemInfoList> rewardItems = val.RewardItems;
		if (rewardItems == null)
		{
			return;
		}
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(val.DropId);
		EShowBgType? eShowBgType = null;
		DropPackage value = dropPackage.Value;
		if (!value.ShowBg)
		{
			eShowBgType = EShowBgType.None;
		}
		else
		{
			RewardItemInfoList val2 = default;
			foreach (int key in rewardItems.Keys)
			{
				if (!rewardItems.TryGetValue(key, ref val2) || val2 == null)
				{
					continue;
				}
				RepeatedField<RewardItemInfo> itemList = val2.ItemList;
				if (itemList == null)
				{
					continue;
				}
				foreach (RewardItemInfo item in itemList)
				{
					int showPlanId = item.ShowPlanId;
					Nullable dropShowPlan = RewardConfig.Instance.GetDropShowPlan(showPlanId);
					if (!dropShowPlan.HasValue)
					{
						Log.Instance.Error((ELogModule)55, (ELogAuthor)17, "缺少showPlan配置", new ReadOnlySpan<(string, object)>(("showPlanId", (object)showPlanId)));
						continue;
					}
					DropShowPlan value2 = dropShowPlan.Value;
					if (value2.ShowBg == 0 || item.Count <= 0)
					{
						continue;
					}
					if (!eShowBgType.HasValue)
					{
						value2 = dropShowPlan.Value;
						eShowBgType = (EShowBgType)value2.ShowBg;
						continue;
					}
					EShowBgType value3 = eShowBgType.Value;
					value2 = dropShowPlan.Value;
					if (value3 != (EShowBgType)value2.ShowBg)
					{
						Log.Instance.Error((ELogModule)55, (ELogAuthor)17, "一次掉落有多个不同背景的掉落组，请检查配置", new ReadOnlySpan<(string, object)>(("dropId", (object)val.DropId)));
					}
				}
			}
		}
		switch (eShowBgType)
		{
		case EShowBgType.ItemReward:
		case EShowBgType.ItemRewardWithMouse:
		case EShowBgType.GameplayItemReward:
			AddItemRewardList(val);
			break;
		}
		EventSystem.Instance.Emit<ItemRewardNotify>(EEventName.OnItemRewardNotify, val);
	}

	public static void AddItemRewardList(ItemRewardNotify itemRewardInfo)
	{
		ItemHintModel.Instance.AddItemRewardList(itemRewardInfo);
	}

	public ItemRewardInfo[] CombineAllShowItems(ItemRewardNotify inItemRewardNotify, bool needSort)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		List<ItemRewardInfo> list = new List<ItemRewardInfo>();
		Dictionary<int, ItemRewardInfo> dictionary = new Dictionary<int, ItemRewardInfo>();
		MapField<int, RewardItemInfoList> rewardItems = inItemRewardNotify.RewardItems;
		if (rewardItems == null)
		{
			return list.ToArray();
		}
		RewardItemInfoList val = default;
		foreach (int key in rewardItems.Keys)
		{
			if (!rewardItems.TryGetValue(key, ref val) || val == null)
			{
				continue;
			}
			RepeatedField<RewardItemInfo> itemList = val.ItemList;
			if (itemList == null)
			{
				continue;
			}
			foreach (RewardItemInfo item in itemList)
			{
				if (item.Count == 0)
				{
					continue;
				}
				Nullable dropShowPlan = RewardConfig.Instance.GetDropShowPlan(item.ShowPlanId);
				if (!dropShowPlan.HasValue)
				{
					Log.Instance.Error((ELogModule)55, (ELogAuthor)17, "缺少ShowPlan配置", new ReadOnlySpan<(string, object)>(("showPlanId", (object)item.ShowPlanId)));
					continue;
				}
				DropShowPlan value = dropShowPlan.Value;
				if (value.ShowBg != 0)
				{
					if (dictionary.ContainsKey(item.ItemId))
					{
						dictionary[item.ItemId].ItemCount += item.Count;
						continue;
					}
					CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(item.ItemId);
					ItemRewardInfo itemRewardInfo = new ItemRewardInfo();
					itemRewardInfo.ItemId = item.ItemId;
					itemRewardInfo.ItemCount = item.Count;
					itemRewardInfo.Quality = itemConfigData.QualityId;
					dictionary.Add(itemRewardInfo.ItemId.Value, itemRewardInfo);
				}
			}
		}
		foreach (KeyValuePair<int, ItemRewardInfo> item2 in dictionary)
		{
			list.Add(item2.Value);
		}
		if (needSort)
		{
			list.Sort((ItemRewardInfo a, ItemRewardInfo b) => (a.Quality != b.Quality) ? (a.Quality - b.Quality) : (a.ItemId.Value - b.ItemId.Value));
		}
		return list.ToArray();
	}

	public static List<TItem> ConvertRewardListToItem(List<ItemRewardInfo> itemList)
	{
		List<TItem> list = new List<TItem>();
		foreach (ItemRewardInfo item2 in itemList)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.ItemId.Value, 0), item2.ItemCount.Value);
			list.Add(item);
		}
		return list;
	}

	public Nullable GetFirstShowBgDropGroup(ItemRewardNotify inItemRewardNotify)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		MapField<int, RewardItemInfoList> rewardItems = inItemRewardNotify.RewardItems;
		if (rewardItems == null)
		{
			return null;
		}
		RewardItemInfoList val = default;
		foreach (int key in rewardItems.Keys)
		{
			if (!rewardItems.TryGetValue(key, ref val) || val == null)
			{
				continue;
			}
			RepeatedField<RewardItemInfo> itemList = val.ItemList;
			if (itemList == null)
			{
				continue;
			}
			foreach (RewardItemInfo item in itemList)
			{
				int showPlanId = item.ShowPlanId;
				Nullable dropShowPlan = RewardConfig.Instance.GetDropShowPlan(showPlanId);
				if (!dropShowPlan.HasValue)
				{
					Log.Instance.Error((ELogModule)55, (ELogAuthor)17, "缺少ShowPlan配置", new ReadOnlySpan<(string, object)>(("showPlanId", (object)item.ShowPlanId)));
					continue;
				}
				DropShowPlan value = dropShowPlan.Value;
				if (value.ShowBg == 0)
				{
					continue;
				}
				return dropShowPlan;
			}
		}
		return null;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
		EventSystem.Instance.Add<int, int, int>(EEventName.OnPlayerExpChanged, OnPlayerExpChanged);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, CheckVisibility);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, CheckVisibility);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, CheckVisibility);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, CheckVisibility);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)CheckVisibility);
		EventSystem.Instance.Add<IReadOnlyList<WeaponItem>, bool, bool>(EEventName.OnAddWeaponItemList, OnAddWeaponItemList);
		EventSystem.Instance.Add<IReadOnlyList<PhantomItem>, bool>(EEventName.OnAddPhantomItemList, OnAddPhantomItemList);
		EventSystem.Instance.Add<TItem>(EEventName.OnAddFavorItem, OnAddFavorItem);
		EventSystem.Instance.Add<TItem[]>(EEventName.OnAddOrnamentItemList, OnAddOrnamentItemList);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnPlayerLevelChanged, (Delegate)new Action<int, int, int, int, int, int, int>(OnPlayerLevelChanged));
		EventSystem.Instance.Remove(EEventName.OnPlayerExpChanged, (Delegate)new Action<int, int, int>(OnPlayerExpChanged));
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Action<PlotInfo>)((PlotInfo data) =>
		{
			CheckVisibility(data);
		}));
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Action<PlotResultInfo>)((PlotResultInfo data) =>
		{
			CheckVisibility(data);
		}));
		EventSystem.Instance.Remove(EEventName.OpenView, (Action<EUiViewName, int>)((EUiViewName name, int id) =>
		{
			CheckVisibility(name, id);
		}));
		EventSystem.Instance.Remove(EEventName.CloseView, (Action<EUiViewName, int>)((EUiViewName name, int id) =>
		{
			CheckVisibility(name, id);
		}));
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)CheckVisibility);
		EventSystem.Instance.Remove(EEventName.OnAddWeaponItemList, (Delegate)new Action<IReadOnlyList<WeaponItem>, bool, bool>(OnAddWeaponItemList));
		EventSystem.Instance.Remove(EEventName.OnAddPhantomItemList, (Delegate)new Action<IReadOnlyList<PhantomItem>, bool>(OnAddPhantomItemList));
		EventSystem.Instance.Remove(EEventName.OnAddFavorItem, (Delegate)new Action<TItem>(OnAddFavorItem));
		EventSystem.Instance.Remove<TItem[]>(EEventName.OnAddOrnamentItemList, OnAddOrnamentItemList);
	}

	private void OnPlayerLevelChanged(int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		AddCountItemInfo val = AddCountItemInfo.Create();
		val.Id = 1;
		val.Count = addExp;
		val.IncrId = 0;
		list.Add(val);
		TryOpenItemReward(list.ToArray());
	}

	private void OnPlayerExpChanged(int currentExp, int lastExp, int maxExp)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		AddCountItemInfo val = AddCountItemInfo.Create();
		val.Id = 1;
		val.Count = currentExp - lastExp;
		val.IncrId = 0;
		list.Add(val);
		TryOpenItemReward(list.ToArray());
	}

	public void AddCommonItemList(IReadOnlyList<NormalItem> normalItemList)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		InventoryModel instance = InventoryModel.Instance;
		foreach (NormalItem normalItem in normalItemList)
		{
			int id = normalItem.Id;
			if (id == 1)
			{
				continue;
			}
			CommonItemData commonItemData = instance.GetCommonItemData(id);
			if (commonItemData != null)
			{
				int lastCount = commonItemData.GetLastCount();
				int count = normalItem.Count;
				int num = ((lastCount > 0) ? (count - lastCount) : count);
				if (num >= 0)
				{
					AddCountItemInfo val = AddCountItemInfo.Create();
					val.Id = normalItem.Id;
					val.Count = num;
					val.IncrId = 0;
					list.Add(val);
				}
			}
		}
		Instance.TryOpenItemReward(list.ToArray());
	}

	public void AddCommonItemList(IReadOnlyList<ValidTimeItem> normalItemList)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		InventoryModel instance = InventoryModel.Instance;
		foreach (ValidTimeItem normalItem in normalItemList)
		{
			int id = normalItem.Id;
			if (id == 1)
			{
				continue;
			}
			CommonItemData commonItemData = instance.GetCommonItemData(id);
			if (commonItemData != null)
			{
				int lastCount = commonItemData.GetLastCount();
				int count = normalItem.Count;
				int num = ((lastCount > 0) ? (count - lastCount) : count);
				if (num >= 0)
				{
					AddCountItemInfo val = AddCountItemInfo.Create();
					val.Id = normalItem.Id;
					val.Count = num;
					val.IncrId = normalItem.IncrId;
					list.Add(val);
				}
			}
		}
		Instance.TryOpenItemReward(list.ToArray());
	}

	public void AddRecallItemList((int configId, int addCount)[] addCountList)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		for (int i = 0; i < addCountList.Length; i++)
		{
			var (num, num2) = addCountList[i];
			if (num != 1 && num2 > 0)
			{
				AddCountItemInfo val = AddCountItemInfo.Create();
				val.Id = num;
				val.Count = num2;
				val.IncrId = 0;
				list.Add(val);
			}
		}
		TryOpenItemReward(list.ToArray());
	}

	public void AddRoguelikeItemList(int itemId, int count)
	{
		AddCountItemInfo val = AddCountItemInfo.Create();
		val.Id = itemId;
		val.Count = count;
		val.IncrId = 0;
		ItemHintModel.Instance.MainInterfaceInsertItemRewardInfo(new AddCountItemInfo[1] { val });
	}

	public void AddAbyssItemList(Dictionary<int, int> dataMap)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		foreach (KeyValuePair<int, int> item in dataMap)
		{
			AddCountItemInfo val = AddCountItemInfo.Create();
			val.Id = item.Key;
			val.Count = item.Value;
			val.IncrId = 0;
			list.Add(val);
		}
		ItemHintModel.Instance.MainInterfaceInsertItemRewardInfo(list.ToArray());
	}

	public void AddItemRewardInfoList(List<(int, int)> infoList)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		foreach (var info in infoList)
		{
			AddCountItemInfo val = AddCountItemInfo.Create();
			val.Id = info.Item1;
			val.Count = info.Item2;
			val.IncrId = 0;
			list.Add(val);
		}
		ItemHintModel.Instance.MainInterfaceInsertItemRewardInfo(list.ToArray());
	}

	private void OnAddWeaponItemList(IReadOnlyList<WeaponItem> weaponItemList, bool bAddFromRole, bool bShowNewTips)
	{
		if (bAddFromRole || !bShowNewTips)
		{
			return;
		}
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		foreach (WeaponItem weaponItem in weaponItemList)
		{
			AddCountItemInfo val = AddCountItemInfo.Create();
			val.Id = weaponItem.Id;
			val.Count = 1;
			val.IncrId = 0;
			list.Add(val);
		}
		TryOpenItemReward(list.ToArray());
	}

	private void OnAddPhantomItemList(IReadOnlyList<PhantomItem> phantomItemList, bool isCatch)
	{
		if (!isCatch)
		{
			return;
		}
		foreach (PhantomItem phantomItem in phantomItemList)
		{
			ItemModel.Instance.PushWaitPhantomItem(phantomItem.IncrId);
		}
	}

	private void OnAddFavorItem(TItem item)
	{
		AddCountItemInfo val = AddCountItemInfo.Create();
		val.Id = item.ItemData.ItemId;
		val.Count = item.Count;
		val.IncrId = 0;
		TryOpenItemReward(new AddCountItemInfo[1] { val });
	}

	private void OnAddOrnamentItemList(TItem[] itemList)
	{
		List<AddCountItemInfo> list = new List<AddCountItemInfo>();
		for (int i = 0; i < itemList.Length; i++)
		{
			TItem tItem = itemList[i];
			AddCountItemInfo val = AddCountItemInfo.Create();
			val.Id = tItem.ItemData.ItemId;
			val.Count = tItem.Count;
			val.IncrId = 0;
			list.Add(val);
		}
		ItemHintModel.Instance.MainInterfaceInsertItemRewardInfo(list.ToArray());
	}

	private void CheckVisibility()
	{
		CheckVisibilityInternal();
	}

	private void CheckVisibility(PlotInfo plotInfo)
	{
		CheckVisibilityInternal();
	}

	private void CheckVisibility(PlotResultInfo plotResultInfo)
	{
		CheckVisibilityInternal();
	}

	private void CheckVisibility(EUiViewName viewName, int viewId)
	{
		CheckVisibilityInternal();
	}

	private void CheckVisibilityInternal()
	{
		bool visibility = ItemHintModel.Instance.Visibility;
		bool flag = false;
		bool flag2 = PlotModel.Instance.IsInHighLevelPlot();
		bool isLoadingView = LoadingModel.Instance.IsLoadingView;
		bool flag3 = CanShowHintOtherViewIsOpen();
		flag = !((flag2 || !flag3) | isLoadingView);
		if (flag != visibility)
		{
			ItemHintModel.Instance.Visibility = flag;
			Log.Instance.Info((ELogModule)55, (ELogAuthor)10, "奖励可视化状态改变", new ReadOnlySpan<(string, object)>(("Visibility", (object)flag)));
			EventSystem.Instance.Emit(EEventName.ItemHintVisibilityChange, flag);
		}
	}

	private bool CanShowHintOtherViewIsOpen(bool isPush = false)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.BattleView))
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DangoMonopolyMainView))
		{
			ActivityDangoMonopolyConfig instance = ActivityDangoMonopolyConfig.Instance;
			if (!isPush)
			{
				return instance.GetIsOpenHintShow();
			}
			return instance.GetIsPushHintShow();
		}
		return false;
	}

	protected override void OnTick(float delta)
	{
		CheckItemHint();
		if (ItemHintModel.Instance.Visibility)
		{
			ItemController.Instance.CheckNewItemTips();
			CheckItemReward();
		}
	}

	public void CheckItemReward()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if (ItemHintModel.Instance.IsItemRewardListEmpty)
		{
			_ = IsPrintNoRewardReason;
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.ItemRewardView) || UiManager.Instance.IsViewOpen(EUiViewName.SceneGameplayItemRewardView) || SundryModel.Instance.IsBlockTips)
		{
			_ = IsPrintNoRewardReason;
			return;
		}
		ItemRewardNotify? itemReward = ItemHintModel.Instance.PeekItemRewardListFirst().ItemReward;
		MapField<int, RewardItemInfoList> val = ((itemReward != null) ? itemReward.RewardItems : null);
		if (val == null)
		{
			ItemHintModel.Instance.ShiftItemRewardListFirst();
			_ = IsPrintNoRewardReason;
			return;
		}
		EShowBgType? eShowBgType = null;
		RewardItemInfoList val2 = default;
		foreach (int key in val.Keys)
		{
			if (!val.TryGetValue(key, ref val2) || val2 == null)
			{
				continue;
			}
			RepeatedField<RewardItemInfo> itemList = val2.ItemList;
			if (itemList == null)
			{
				continue;
			}
			foreach (RewardItemInfo item in itemList)
			{
				int showPlanId = item.ShowPlanId;
				Nullable dropShowPlan = RewardConfig.Instance.GetDropShowPlan(showPlanId);
				if (!dropShowPlan.HasValue)
				{
					Log.Instance.Error((ELogModule)55, (ELogAuthor)17, "缺少showPlan配置", new ReadOnlySpan<(string, object)>(("showPlanId", (object)showPlanId)));
					continue;
				}
				DropShowPlan value = dropShowPlan.Value;
				if (value.ShowBg == 0 || item.Count <= 0 || eShowBgType.HasValue)
				{
					continue;
				}
				value = dropShowPlan.Value;
				eShowBgType = (EShowBgType)value.ShowBg;
				break;
			}
		}
		if (eShowBgType.HasValue)
		{
			switch (eShowBgType.GetValueOrDefault())
			{
			case EShowBgType.None:
				_ = IsPrintNoRewardReason;
				break;
			case EShowBgType.ItemReward:
			case EShowBgType.ItemRewardWithMouse:
			case EShowBgType.GameplayItemReward:
				UiManager.Instance.OpenView(showBgTypeToView[eShowBgType.Value].Value);
				break;
			}
		}
	}

	public void CheckItemHint()
	{
		if (!ItemHintModel.Instance.Visibility)
		{
			_ = IsPrintNoRewardReason;
		}
		else if (ItemHintModel.Instance.IsMainInterfaceDataEmpty && ItemHintModel.Instance.IsPriorInterfaceDataEmpty)
		{
			_ = IsPrintNoRewardReason;
		}
		else if (UiManager.Instance.IsViewOpen(EUiViewName.ItemHintView))
		{
			_ = IsPrintNoRewardReason;
		}
		else if (SundryModel.Instance.IsBlockTips)
		{
			_ = IsPrintNoRewardReason;
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.ItemHintView);
		}
	}

	public static ItemHintController GetOrCreateInstance()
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
		_Instance = new ItemHintController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemHintController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
