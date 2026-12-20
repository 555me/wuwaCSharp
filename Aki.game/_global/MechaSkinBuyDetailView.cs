using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class MechaSkinBuyDetailView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponent
	{
		BtnMask,
		UiToggleHide,
		UiToggleCloseUp,
		TxtUiToggleCloseUp,
		UiItemCaption,
		PanelHide,
		TxtTitle,
		TxtType,
		PnlDelTime,
		TxtDelTime,
		PnlReward01,
		RewardContent01,
		RewardItem01,
		PnlReward02,
		RewardContent02,
		RewardItem02,
		PnlMechaApplicationScope,
		TxtApplicationScopeTips,
		PnlHaveNot,
		BtnHelpHaveNot,
		TxtDescription,
		PnlBuy,
		BtnConfirmB,
		PnlHor,
		TxtPriceNow,
		TxtPricePre,
		PnlHave,
		BtnLeft,
		BtnRight,
		PnlLeftMecha
	}

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private const int MECHA_SHOP_HELP_ID = 722;

	private const int MECHA_OBTAIN_GROUPID = 14001401;

	private MechaSkinBuyDetailViewData? ViewData;

	private MechaSkinBuyDetailViewData? ReturnViewData;

	private EToggleState ReturnCloseUpState = (EToggleState)1;

	private int CurrentPayItemId;

	public MechaCameraComponent MechaCameraComponent = new MechaCameraComponent();

	private string? WaitCameraId;

	private PopupCaptionItem? CaptionItem;

	private bool CurrentDiscountState;

	private bool CanLoadModel;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? MainRewardLayout;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ExRewardLayout;

	private LeftMechaItem? LeftMechaPanel;

	private bool IsObserving;

	private int CurrentGoodsId;

	private int CurrentModelId;

	private int CurrentGiftPackageId;

	private EMechaStateType CurrentMechaState = EMechaStateType.MechaDiy;

	private EMechaStateType DefaultMechaState = EMechaStateType.MechaDiy;

	private bool HasSpecialState = true;

	private double LastClickButtonTime;

	public MechaSkinBuyDetailViewData? GetViewData()
	{
		return ViewData;
	}

	public bool TryGetRewardMechaModelId(IReadOnlyList<RewardItemData> rewards, out int modelId)
	{
		modelId = CurrentModelId;
		ShopMechaSkinData shopMechaSkinData = ViewData?.GetCurrentGoodsData();
		if (IsDestroyOrDestroying || shopMechaSkinData == null || shopMechaSkinData.GetIsPreviewOnly() || !MechaSystemModel.Instance.GetDiyData().IsModelOwned(modelId) || MechaSystemModel.Instance.GetMechaData(modelId).IsTrialMecha())
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (TItem item in shopMechaSkinData.GetMainReward())
		{
			AppendPreviewItemIds(item.ItemData.ItemId, list, new HashSet<int>());
		}
		List<int> list2 = new List<int>();
		foreach (RewardItemData reward in rewards)
		{
			if (reward.Count > 0)
			{
				AppendPreviewItemIds(reward.ConfigId, list2, new HashSet<int>());
			}
		}
		foreach (int item2 in list2)
		{
			if (list.Contains(item2))
			{
				return true;
			}
		}
		return false;
	}

	public void EnterItemPreview(MechaSkinBuyDetailViewData preViewData)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShow)
		{
			return;
		}
		ShopMechaSkinData? currentGoodsData = preViewData.GetCurrentGoodsData();
		if (currentGoodsData == null || !currentGoodsData.GetIsPreviewOnly())
		{
			return;
		}
		if (ReturnViewData == null)
		{
			ShopMechaSkinData? currentGoodsData2 = ViewData.GetCurrentGoodsData();
			if (currentGoodsData2 != null && !currentGoodsData2.GetIsPreviewOnly())
			{
				ReturnViewData = ViewData;
				ReturnCloseUpState = GetExtendToggle(2).GetToggleState();
			}
		}
		ViewData = preViewData;
		SwitchGoods();
	}

	protected override void OnRegisterComponent()
	{
		int num = 30;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (24, typeof(UUIText));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (28, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 6;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickUiToggleHide));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnClickUiToggleCloseUp));
		num++;
		span2[num] = (19, new Action(OnClickedNotHaveButton));
		num++;
		span2[num] = (22, new Action(OnClickBtnConfirmB));
		num++;
		span2[num] = (27, new Action(OnClickBtnLeft));
		num++;
		span2[num] = (28, new Action(OnClickBtnRight));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	protected override void OnStart()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(4));
		CaptionItem.SetCloseCallBack(OnCloseView);
		ViewData = OpenParam as MechaSkinBuyDetailViewData;
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetHelpCallBack(OnClickedHelpButton);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		}
		MainRewardLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(11), InitGridItem);
		ExRewardLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(14), InitGridItem);
		LeftMechaPanel = new LeftMechaItem(GetItem(29));
		CurrentGoodsId = (ViewData.GetCurrentGoodsData()?.GetCurrentGoodsData()?.GetGoodsId()).GetValueOrDefault();
	}

	private SkinRewardItemGrid InitGridItem()
	{
		return new SkinRewardItemGrid();
	}

	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!MechaSystemUtil.CreateMecha(ref VehicleSkeletalHandle))
		{
			return UniTask.CompletedTask;
		}
		MechaSystemUtil.AlignMechaToSceneCase(VehicleSkeletalHandle);
		MechaCameraComponent.SetModelHandle(VehicleSkeletalHandle);
		InitMechaModel();
		InitCameraInputData();
		return UniTask.CompletedTask;
	}

	private void InitMechaModel()
	{
		RefreshMechaTarget();
		LoadMechaModel();
	}

	private void RefreshMechaTarget()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		ShopMechaSkinData shopMechaSkinData = ViewData?.GetCurrentGoodsData();
		List<TItem> obj = shopMechaSkinData?.GetMainReward() ?? new List<TItem>();
		int currentModelId = 90700009;
		EMechaPartType? eMechaPartType = null;
		foreach (TItem item in obj)
		{
			var (num, eMechaPartType2) = GetModelAndPartTypeByItemId(item.ItemData.ItemId);
			if (eMechaPartType2.HasValue)
			{
				currentModelId = num;
				eMechaPartType = eMechaPartType2;
				break;
			}
		}
		CurrentModelId = currentModelId;
		CurrentGiftPackageId = GetGiftPackageId(shopMechaSkinData);
		DefaultMechaState = EMechaStateType.MechaDiy;
		CurrentMechaState = EMechaStateType.MechaDiy;
		HasSpecialState = true;
		if (CurrentGiftPackageId > 0)
		{
			Nullable mechaGiftDescriptionConfig = SkinConfig.Instance.GetMechaGiftDescriptionConfig(CurrentGiftPackageId);
			int defaultMechaState;
			MechaGiftDescription valueOrDefault;
			if (!mechaGiftDescriptionConfig.HasValue)
			{
				defaultMechaState = 2;
			}
			else
			{
				valueOrDefault = mechaGiftDescriptionConfig.GetValueOrDefault();
				defaultMechaState = valueOrDefault.DefaultState;
			}
			DefaultMechaState = (EMechaStateType)defaultMechaState;
			int hasSpecialState;
			if (!mechaGiftDescriptionConfig.HasValue)
			{
				hasSpecialState = 0;
			}
			else
			{
				valueOrDefault = mechaGiftDescriptionConfig.GetValueOrDefault();
				hasSpecialState = (valueOrDefault.HaveSpecialState ? 1 : 0);
			}
			HasSpecialState = (byte)hasSpecialState != 0;
			int currentMechaState;
			if (!HasSpecialState)
			{
				currentMechaState = (int)DefaultMechaState;
			}
			else if (!mechaGiftDescriptionConfig.HasValue)
			{
				currentMechaState = (int)DefaultMechaState;
			}
			else
			{
				valueOrDefault = mechaGiftDescriptionConfig.GetValueOrDefault();
				currentMechaState = valueOrDefault.SpecialState;
			}
			CurrentMechaState = (EMechaStateType)currentMechaState;
		}
		else if (shopMechaSkinData != null && shopMechaSkinData.GetIsPreviewOnly() && eMechaPartType.HasValue)
		{
			EMechaStateType partStateType = MechaSystemUtil.GetPartStateType(eMechaPartType.Value);
			CurrentMechaState = ((partStateType == EMechaStateType.None) ? EMechaStateType.MechaIdle : partStateType);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		EToggleState val = (EToggleState)(HasSpecialState ? 1 : 0);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(HasSpecialState && CurrentMechaState != DefaultMechaState);
		}
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		RefreshCloseUpText(val);
	}

	private static int GetGiftPackageId(ShopMechaSkinData? shopMechaSkinData)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (shopMechaSkinData == null)
		{
			return 0;
		}
		if (!shopMechaSkinData.GetIsPreviewOnly())
		{
			return shopMechaSkinData.GetCurrentGoodsData()?.GetPackageRewardId() ?? 0;
		}
		List<TItem> mainReward = shopMechaSkinData.GetMainReward();
		if (mainReward.Count == 0)
		{
			return 0;
		}
		int itemId = mainReward[0].ItemData.ItemId;
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) != InventoryDefine.EItemDataType.CommonItem)
		{
			return 0;
		}
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.ItemType == 11)
			{
				value = itemConfig.Value;
				Dictionary<int, int> dictionary = value.Parameters();
				if (!dictionary.TryGetValue(2, out var value2) && !dictionary.TryGetValue(4, out value2))
				{
					return 0;
				}
				return value2;
			}
		}
		return 0;
	}

	private void RefreshCloseUpText(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		string text = (((int)toggleState == 1) ? "MechaGiftCloseUpCamera" : "MechaGiftOverviewCamera");
		LguiUtil.Instance.SetLocalTextNew(GetText(3), text ?? "");
	}

	private void LoadMechaModel()
	{
		MechaSystemUtil.LoadMecha(VehicleSkeletalHandle, BuildPreviewLoadParam());
	}

	private MechaModelLoadParam BuildPreviewLoadParam()
	{
		MechaModelLoadParam mechaModelLoadParam = MechaSystemUtil.BuildLoadParam(MechaSystemUtil.BuildDefaultSuitData(CurrentModelId));
		Dictionary<int, MechaPartLoadParam> dictionary = new Dictionary<int, MechaPartLoadParam>(5);
		if (mechaModelLoadParam.Parts != null)
		{
			for (int i = 0; i < mechaModelLoadParam.Parts.Count; i++)
			{
				dictionary[mechaModelLoadParam.Parts[i].PartTypeId] = mechaModelLoadParam.Parts[i];
			}
		}
		List<TItem> obj = ViewData?.GetCurrentGoodsData()?.GetMainReward() ?? new List<TItem>();
		List<int> list = new List<int>();
		HashSet<int> expandingGiftIds = new HashSet<int>();
		foreach (TItem item in obj)
		{
			AppendPreviewItemIds(item.ItemData.ItemId, list, expandingGiftIds);
		}
		foreach (int item2 in list)
		{
			ApplyPreviewPart(dictionary, item2);
		}
		foreach (int item3 in list)
		{
			ApplyPreviewDyeColor(dictionary, item3);
		}
		foreach (int item4 in list)
		{
			ApplyPreviewChroma(dictionary, item4);
		}
		List<MechaPartLoadParam> list2 = new List<MechaPartLoadParam>(dictionary.Count);
		foreach (KeyValuePair<int, MechaPartLoadParam> item5 in dictionary)
		{
			list2.Add(item5.Value);
		}
		return mechaModelLoadParam with
		{
			Parts = list2
		};
	}

	private static void ApplyPreviewPart(Dictionary<int, MechaPartLoadParam> partMap, int itemId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) == InventoryDefine.EItemDataType.MechaPartItem)
		{
			Nullable config = ConfigMechaPartById.GetConfig(itemId, true);
			if (config.HasValue)
			{
				MechaPart value = config.Value;
				int partTypeId = value.PartTypeId;
				MechaPartLoadParam mechaPartLoadParam = new MechaPartLoadParam
				{
					PartTypeId = partTypeId
				};
				value = config.Value;
				mechaPartLoadParam.PartId = value.Id;
				partMap[partTypeId] = mechaPartLoadParam;
			}
		}
	}

	private static void ApplyPreviewDyeColor(Dictionary<int, MechaPartLoadParam> partMap, int itemId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) != InventoryDefine.EItemDataType.MechaDyeColorItem)
		{
			return;
		}
		Nullable config = ConfigMechaDyeColorById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			return;
		}
		MechaDyeColor value = config.Value;
		int num = value.ZoneId - 1;
		if (num >= 0 && num < 4)
		{
			value = config.Value;
			int partTypeId = value.PartTypeId;
			value = config.Value;
			int previewPaintPartType = GetPreviewPaintPartType(partMap, partTypeId, value.GetLimitPartIdsArray());
			if (partMap.TryGetValue(previewPaintPartType, out MechaPartLoadParam value2))
			{
				int[] array = CopyZoneColors(value2.ZoneColors);
				array[num] = itemId;
				partMap[previewPaintPartType] = value2 with
				{
					ChromaId = 0,
					ZoneColors = array
				};
			}
		}
	}

	private void ApplyPreviewChroma(Dictionary<int, MechaPartLoadParam> partMap, int itemId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) != InventoryDefine.EItemDataType.MechaChromaItem)
		{
			return;
		}
		for (int i = 1; i <= 5; i++)
		{
			if (partMap.TryGetValue(i, out MechaPartLoadParam value))
			{
				Nullable config = ConfigMechaPartById.GetConfig(value.PartId, true);
				if (config.HasValue && MechaSystemUtil.CanChromaPart(CurrentModelId, config) && MechaSystemUtil.IsChromaAvailable(CurrentModelId, config.Value, itemId))
				{
					partMap[i] = value with
					{
						ChromaId = itemId,
						ZoneColors = null
					};
				}
			}
		}
	}

	private static int GetPreviewPaintPartType(Dictionary<int, MechaPartLoadParam> partMap, int configPartTypeId, int[] limitPartIds)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (configPartTypeId != 0)
		{
			return configPartTypeId;
		}
		foreach (KeyValuePair<int, MechaPartLoadParam> item in partMap)
		{
			if (Array.IndexOf(limitPartIds, item.Value.PartId) >= 0)
			{
				return item.Key;
			}
		}
		if (limitPartIds.Length != 0)
		{
			Nullable config = ConfigMechaPartById.GetConfig(limitPartIds[0], true);
			if (config.HasValue)
			{
				MechaPart value = config.Value;
				return value.PartTypeId;
			}
		}
		return 0;
	}

	private static int[] CopyZoneColors(int[]? source)
	{
		int[] array = new int[4];
		if (source == null)
		{
			return array;
		}
		int num = Math.Min(source.Length, 4);
		for (int i = 0; i < num; i++)
		{
			array[i] = source[i];
		}
		return array;
	}

	private void RefreshMechaStateAndCamera(bool blend)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		EMechaStateType eMechaStateType = ((HasSpecialState && (int)GetExtendToggle(2).GetToggleState() == 1) ? CurrentMechaState : DefaultMechaState);
		MechaSystemUtil.SetMechaState(VehicleSkeletalHandle, (EPerformanceMechaState)eMechaStateType);
		MechaCameraComponent.SwitchCamera(MechaSystemUtil.GetMechaCameraId(CurrentModelId, eMechaStateType), blend);
	}

	public void InitCameraInputData()
	{
		MechaCameraComponent.Init(GetDraggable(0));
	}

	private static void AppendPreviewItemIds(int itemId, List<int> itemIds, HashSet<int> expandingGiftIds)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId))
		{
		case InventoryDefine.EItemDataType.MechaPartItem:
		case InventoryDefine.EItemDataType.MechaDyeColorItem:
		case InventoryDefine.EItemDataType.MechaChromaItem:
			itemIds.Add(itemId);
			break;
		case InventoryDefine.EItemDataType.CommonItem:
		{
			Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
			if (!itemConfig.HasValue)
			{
				break;
			}
			ItemInfo value = itemConfig.Value;
			if (value.ItemType != 11)
			{
				break;
			}
			value = itemConfig.Value;
			Dictionary<int, int> dictionary = value.Parameters();
			if (!dictionary.TryGetValue(2, out var value2) && !dictionary.TryGetValue(4, out value2))
			{
				break;
			}
			Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(value2);
			if (!giftPackageConfig.HasValue || !expandingGiftIds.Add(value2))
			{
				break;
			}
			GiftPackage value3 = giftPackageConfig.Value;
			foreach (DicIntInt item in value3.ContentIter())
			{
				DicIntInt current = item;
				AppendPreviewItemIds(current.Key, itemIds, expandingGiftIds);
			}
			expandingGiftIds.Remove(value2);
			break;
		}
		}
	}

	private static (int ModelId, EMechaPartType? PartType) GetModelAndPartTypeByItemId(int itemId)
	{
		List<int> list = new List<int>();
		AppendPreviewItemIds(itemId, list, new HashSet<int>());
		foreach (int item in list)
		{
			(int, EMechaPartType?) modelAndPartTypeByMechaItemId = GetModelAndPartTypeByMechaItemId(item);
			if (item == itemId || modelAndPartTypeByMechaItemId.Item2.HasValue)
			{
				return modelAndPartTypeByMechaItemId;
			}
		}
		return (ModelId: 90700009, PartType: null);
	}

	private static (int ModelId, EMechaPartType? PartType) GetModelAndPartTypeByMechaItemId(int itemId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId);
		Nullable val = ((itemDataTypeByConfigId == InventoryDefine.EItemDataType.MechaPartItem) ? ConfigMechaPartById.GetConfig(itemId, true) : ((Nullable)null));
		MechaPart value;
		if (val.HasValue)
		{
			value = val.Value;
			int item;
			if (value.LimitModelsLength <= 0)
			{
				item = 90700009;
			}
			else
			{
				value = val.Value;
				item = value.LimitModels(0);
			}
			value = val.Value;
			return (ModelId: item, PartType: (EMechaPartType)value.PartTypeId);
		}
		Nullable val2 = ((itemDataTypeByConfigId == InventoryDefine.EItemDataType.MechaDyeColorItem) ? ConfigMechaDyeColorById.GetConfig(itemId, true) : ((Nullable)null));
		if (val2.HasValue)
		{
			MechaDyeColor value2 = val2.Value;
			int item2;
			if (value2.LimitModelsLength <= 0)
			{
				item2 = 90700009;
			}
			else
			{
				value2 = val2.Value;
				item2 = value2.LimitModels(0);
			}
			value2 = val2.Value;
			return (ModelId: item2, PartType: (EMechaPartType)value2.PartTypeId);
		}
		Nullable val3 = ((itemDataTypeByConfigId == InventoryDefine.EItemDataType.MechaChromaItem) ? ConfigMechaChromaById.GetConfig(itemId, true) : ((Nullable)null));
		if (val3.HasValue)
		{
			MechaChroma value3 = val3.Value;
			int item3;
			if (value3.LimitModelsLength <= 0)
			{
				item3 = 90700009;
			}
			else
			{
				value3 = val3.Value;
				item3 = value3.LimitModels(0);
			}
			EMechaPartType? item4 = null;
			value3 = val3.Value;
			if (value3.LimitPartIdsLength > 0)
			{
				value3 = val3.Value;
				Nullable config = ConfigMechaPartById.GetConfig(value3.LimitPartIds(0), true);
				if (config.HasValue)
				{
					value = config.Value;
					item4 = (EMechaPartType)value.PartTypeId;
				}
			}
			return (ModelId: item3, PartType: item4);
		}
		return (ModelId: 90700009, PartType: null);
	}

	protected override void OnBeforeShow()
	{
		MechaSystemUtil.ShowMecha(VehicleSkeletalHandle, isShow: true);
		RefreshMechaStateAndCamera(blend: false);
		MechaCameraComponent.SetInputEnabled(isEnabled: true);
		MechaCameraComponent.SetHideUiMode(isHideUi: true);
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		MechaSkinBuyDetailViewData viewData = ViewData;
		ShopMechaSkinData shopMechaSkinData = viewData?.GetCurrentGoodsData();
		if (viewData == null || shopMechaSkinData == null)
		{
			return;
		}
		bool uIActive = viewData.CheckIfHaveMutiGood();
		((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(28)).RootUIComp.Get().SetUIActive(uIActive);
		if (shopMechaSkinData.GetIsPreviewOnly())
		{
			CaptionItem?.SetHelpBtnActive(state: false);
			RefreshPreviewOnlyView(shopMechaSkinData);
			return;
		}
		CaptionItem?.SetHelpBtnActive(state: true);
		Nullable val = shopMechaSkinData.GetMechaSkinData()?.GetMechaSkinShow();
		if (!val.HasValue)
		{
			return;
		}
		GetItem(21).SetUIActive(true);
		GetItem(29).SetUIActive(true);
		GetItem(10).SetUIActive(true);
		GetItem(13).SetUIActive(true);
		shopMechaSkinData.GetCurrentGoodsData().SaveRemindState((long)TimeUtil.Instance.GetServerTime());
		bool ifCanBuy = shopMechaSkinData.GetIfCanBuy();
		((UUIItem)GetText(24)).SetUIActive(ifCanBuy);
		((ULGUIBehaviour)GetButton(22)).RootUIComp.Get().SetUIActive(ifCanBuy);
		GetItem(26).SetUIActive(!ifCanBuy);
		GetItem(18).SetUIActive(!MechaSystemModel.Instance.IsMechaOwned(CurrentModelId));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(6);
		MechaSkinShow value = val.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(7);
		value = val.Value;
		instance2.SetLocalTextNew(text2, value.TypeDescription);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text3 = GetText(20);
		value = val.Value;
		instance3.SetLocalTextNew(text3, value.Desc ?? "");
		RefreshLefTime(viewData);
		if (viewData.GetIfDirect())
		{
			GetText(24).SetText(viewData.GetDirectPriceText(), true);
		}
		else
		{
			IPriceData priceData = viewData.GetPriceData();
			if (priceData != null)
			{
				GetText(24).SetText(priceData.NowPrice.ToString(), true);
			}
		}
		string originalPriceText = shopMechaSkinData.GetOriginalPriceText();
		bool flag = !string.IsNullOrWhiteSpace(originalPriceText) & ifCanBuy;
		UUIText? text4 = GetText(25);
		((UUIItem)text4).SetUIActive(flag);
		text4.SetText(flag ? ("<s>" + originalPriceText + "</s>") : "", true);
		RefreshMainReward(ViewData);
		RefreshExtraReward(ViewData);
		value = val.Value;
		RefreshMechaTips(value.Id);
		RefreshLeftMechaItem(ViewData);
	}

	private void RefreshPreviewOnlyView(ShopMechaSkinData shopMechaSkinData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		GetItem(21).SetUIActive(false);
		UUIItem val = ((ULGUIBehaviour)GetButton(22)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(false);
		}
		GetItem(10).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetItem(26).SetUIActive(false);
		GetItem(18).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(29).SetUIActive(false);
		((UUIItem)GetText(25)).SetUIActive(false);
		List<TItem> mainReward = shopMechaSkinData.GetMainReward();
		ItemConfig itemConfig = ((mainReward.Count > 0) ? InventoryConfig.Instance.GetItemConfigData(mainReward[0].ItemData.ItemId) : null);
		if (itemConfig == null)
		{
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), itemConfig?.Name ?? "");
		LguiUtil.Instance.SetLocalTextNew(GetText(7), itemConfig?.TypeDescription ?? "");
		LguiUtil.Instance.SetLocalTextNew(GetText(20), itemConfig?.AttributesDescription ?? "");
		LeftMechaPanel?.RefreshPreview(itemConfig?.Icon ?? "");
		if (itemConfig != null && itemConfig.ItemType == InventoryDefine.EItemType.Gift)
		{
			if (CurrentGiftPackageId > 0)
			{
				RefreshMechaTips(CurrentGiftPackageId);
				return;
			}
			UUIText? text = GetText(17);
			if (text != null)
			{
				text.SetText("", true);
			}
			return;
		}
		int[] array;
		switch (itemConfig.ItemDataType)
		{
		case InventoryDefine.EItemDataType.MechaPartItem:
		{
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(itemConfig.Id);
			object obj3;
			if (!partConfig.HasValue)
			{
				obj3 = null;
			}
			else
			{
				MechaPart valueOrDefault3 = partConfig.GetValueOrDefault();
				obj3 = valueOrDefault3.GetLimitModelsArray();
			}
			array = (int[])obj3;
			break;
		}
		case InventoryDefine.EItemDataType.MechaDyeColorItem:
		{
			Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(itemConfig.Id);
			object obj2;
			if (!dyeColorConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				MechaDyeColor valueOrDefault2 = dyeColorConfig.GetValueOrDefault();
				obj2 = valueOrDefault2.GetLimitModelsArray();
			}
			array = (int[])obj2;
			break;
		}
		case InventoryDefine.EItemDataType.MechaChromaItem:
		{
			Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(itemConfig.Id);
			object obj;
			if (!chromaConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MechaChroma valueOrDefault = chromaConfig.GetValueOrDefault();
				obj = valueOrDefault.GetLimitModelsArray();
			}
			array = (int[])obj;
			break;
		}
		default:
			array = null;
			break;
		}
		int[] array2 = array;
		UUIText text2 = GetText(17);
		if (array2 == null)
		{
			if (text2 != null)
			{
				text2.SetText("", true);
			}
			return;
		}
		if (array2.Length == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "MechaUniversalKey");
			return;
		}
		List<string> list = new List<string>();
		array = array2;
		foreach (int mechaConfigId in array)
		{
			Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(mechaConfigId);
			object obj4;
			if (!mechaModelConfig.HasValue)
			{
				obj4 = null;
			}
			else
			{
				MechaModel valueOrDefault4 = mechaModelConfig.GetValueOrDefault();
				obj4 = valueOrDefault4.Name;
			}
			string text3 = (string)obj4;
			if (!string.IsNullOrEmpty(text3))
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(text3, (string)null);
				if (!string.IsNullOrEmpty(localTextNew))
				{
					list.Add(localTextNew);
				}
			}
		}
		if (list.Count == 0)
		{
			if (text2 != null)
			{
				text2.SetText("", true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "MechaExclusiveKey", new _003C_003Ez__ReadOnlySingleElementList<object>(string.Join("、", list)));
		}
	}

	private void RefreshLefTime(MechaSkinBuyDetailViewData data)
	{
		long valueOrDefault = (data.GetCurrentGoodsData()?.GetCurrentGoodsData()?.GetGetPayGiftData()?.ShowEndTime).GetValueOrDefault();
		GetItem(8).SetUIActive(valueOrDefault > 0);
		if (valueOrDefault > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "MechaGiftTimeKey", new _003C_003Ez__ReadOnlySingleElementList<object>(PayShopGoods.GetEndTimeShowText(valueOrDefault)));
		}
	}

	private void RefreshMainReward(MechaSkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			return;
		}
		List<TItem> mainReward = data.GetCurrentGoodsData().GetMainReward();
		List<SkinRewardData> list = new List<SkinRewardData>();
		foreach (TItem item in mainReward)
		{
			SkinRewardData skinRewardData = new SkinRewardData();
			skinRewardData.ItemData = item;
			skinRewardData.FinishState = !data.GetCurrentGoodsData().GetIfCanBuy();
			list.Add(skinRewardData);
		}
		MainRewardLayout?.RefreshByData(list);
	}

	private void RefreshExtraReward(MechaSkinBuyDetailViewData? data)
	{
		if (data != null && data.GetCurrentGoodsData() != null)
		{
			TItem? otherReward = data.GetCurrentGoodsData().GetOtherReward();
			if (!otherReward.HasValue)
			{
				ExRewardLayout?.SetActive(bActive: false);
				return;
			}
			SkinRewardData skinRewardData = new SkinRewardData();
			skinRewardData.ItemData = otherReward.Value;
			skinRewardData.FinishState = !data.GetCurrentGoodsData().GetIfCanBuy();
			ExRewardLayout?.RefreshByData(new List<SkinRewardData> { skinRewardData });
		}
	}

	private void RefreshMechaTips(int giftId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaGiftDescriptionConfig = SkinConfig.Instance.GetMechaGiftDescriptionConfig(giftId);
		int? num;
		if (!mechaGiftDescriptionConfig.HasValue)
		{
			num = null;
		}
		else
		{
			MechaGiftDescription valueOrDefault = mechaGiftDescriptionConfig.GetValueOrDefault();
			num = valueOrDefault.DescriptionType;
		}
		int? num2 = num;
		string text = (num2.HasValue ? SkinConfig.Instance.GetGiftTipsKey(num2.Value) : null);
		LguiUtil.Instance.SetLocalTextNew(GetText(17), text ?? "");
	}

	private void RefreshLeftMechaItem(MechaSkinBuyDetailViewData? data)
	{
		LeftMechaPanel?.Refresh(data?.GetCurrentGoodsData());
	}

	protected override void OnTick(float delta)
	{
		PayShopGoods payShopGoods = ViewData?.GetCurrentGoodsData()?.GetCurrentGoodsData();
		if (payShopGoods == null)
		{
			return;
		}
		if (payShopGoods.NeedDown())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
			Action value = () =>
			{
				CloseMe();
			};
			confirmBoxDataNew.FunctionMap[1] = value;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		if (CurrentPayItemId != payShopGoods.GetGoodsData()?.Id)
		{
			CurrentPayItemId = payShopGoods.GetGoodsData().Id;
			CurrentDiscountState = payShopGoods.HasDiscount();
			return;
		}
		bool flag = payShopGoods.HasDiscount();
		if (CurrentDiscountState != flag && CurrentPayItemId == payShopGoods.GetGoodsData()?.Id)
		{
			CurrentDiscountState = flag;
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
			confirmBoxDataNew2.FunctionMap[2] = RefreshView;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
	}

	protected override void OnBeforeHide()
	{
		MechaSystemUtil.ShowMecha(VehicleSkeletalHandle, isShow: false);
		MechaCameraComponent.SetInputEnabled(isEnabled: false);
	}

	protected override void OnBeforeDestroy()
	{
		MechaCameraComponent.End();
		MechaSystemUtil.DestroyMecha(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	private void OnCloseView()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (ReturnViewData != null)
		{
			ViewData = ReturnViewData;
			ReturnViewData = null;
			SwitchGoods(ReturnCloseUpState);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickBtnConfirmB()
	{
		ShopMechaSkinData shopMechaSkinData = ViewData?.GetCurrentGoodsData();
		if (shopMechaSkinData != null && !shopMechaSkinData.GetIsPreviewOnly())
		{
			if (!MechaSystemModel.Instance.IsMechaOwned(CurrentModelId))
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.NoMechaBuySkin);
				confirmBoxDataNew.FunctionMap[2] = StartBuyProcess;
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				StartBuyProcess();
			}
		}
	}

	private void StartBuyProcess()
	{
		PayShopController.Instance.OpenBuySkinDetailView(ViewData.GetCurrentGoodsData().GetCurrentGoodsData());
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (handleData.GetHandleName() == WaitCameraId)
		{
			WaitCameraId = null;
			if (!CanLoadModel)
			{
				CanLoadModel = true;
			}
		}
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(722);
	}

	private void OnClickedNotHaveButton()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(CurrentModelId);
		object obj;
		if (!mechaModelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
			obj = valueOrDefault.GetItemAccessArray();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		foreach (int num in array)
		{
			Nullable configById = GetWayConfig.Instance.GetConfigById(num);
			if (configById.HasValue)
			{
				ActivityConditionData activityConditionData = new ActivityConditionData
				{
					ConditionId = num
				};
				AccessPath value = configById.Value;
				activityConditionData.ConditionTextId = value.Description;
				activityConditionData.IsFinished = false;
				activityConditionData.AccessId = num;
				value = configById.Value;
				activityConditionData.AccessType = value.SkipName;
				ActivityConditionData item = activityConditionData;
				list.Add(item);
			}
		}
		ConditionGroupData param = new ConditionGroupData(14001401, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private void OnClickUiToggleHide(EToggleState toggleState)
	{
		IsObserving = !IsObserving;
		bool state = IsObserving;
		if (!state)
		{
			GetItem(5).SetUIActive(!state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
			return;
		}
		PlaySequence("UiOut", () =>
		{
			if (!IsDestroyOrDestroying)
			{
				GetItem(5).SetUIActive(!state);
			}
		}, blockClick: true);
	}

	private void OnClickUiToggleCloseUp(EToggleState toggleState)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		RefreshMechaStateAndCamera(blend: true);
		RefreshCloseUpText(toggleState);
	}

	private void OnClickBtnLeft()
	{
		if (CheckSwitchGap())
		{
			ViewData.SwitchToPreGoods();
			SwitchGoods();
		}
	}

	private void OnClickBtnRight()
	{
		if (CheckSwitchGap())
		{
			ViewData.SwitchToNextGoods();
			SwitchGoods();
		}
	}

	private bool CheckSwitchGap()
	{
		if (ViewData == null || !ViewData.CheckIfHaveMutiGood())
		{
			return false;
		}
		return TimeUtil.Instance.GetServerTimeStamp() - LastClickButtonTime >= (double)SkinConfig.Instance.GetSkinDetailButtonGap();
	}

	private void SwitchGoods(Nullable closeUpState = null)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		LastClickButtonTime = TimeUtil.Instance.GetServerTimeStamp();
		CurrentGoodsId = (ViewData.GetCurrentGoodsData()?.GetCurrentGoodsData()?.GetGoodsId()).GetValueOrDefault();
		RefreshMechaTarget();
		LoadMechaModel();
		if (closeUpState.HasValue && HasSpecialState)
		{
			GetExtendToggle(2).SetToggleState(closeUpState.Value, false, false, false);
			RefreshCloseUpText(closeUpState.Value);
		}
		RefreshMechaStateAndCamera(blend: true);
		RefreshView();
		PlaySequence("Switch", null, blockClick: true);
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		RefreshView();
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		if (goodsId == ViewData?.GetCurrentGoodsData()?.GetCurrentGoodsData()?.GetGoodsId())
		{
			RefreshView();
		}
	}
}
