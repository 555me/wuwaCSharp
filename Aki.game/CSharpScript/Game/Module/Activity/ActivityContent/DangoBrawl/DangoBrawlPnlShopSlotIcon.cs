using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPnlShopSlotIcon : UiPanelBase, IDangoBrawlDraggableView, ICombineLineOwner
{
	private enum EComponents
	{
		TogSelf,
		ContentGrid,
		TemplatePnlGrid,
		SprIcon,
		Dragable,
		ContentStar,
		TemplateStar,
		ContentLine,
		TemplateLine,
		PnlSelect,
		SprIconMask
	}

	private ActivityDangoBrawlData ActData;

	private int ItemId = -1;

	private int SlotIndex = -1;

	private bool IsSelected;

	private bool IsDragProxyActive;

	private bool IsDragging;

	private readonly List<UUIItem> GridItems = new List<UUIItem>();

	private readonly List<DangoBrawlGeneralStar> StarPanels = new List<DangoBrawlGeneralStar>();

	private UiSequencePlayer? SequencePlayer;

	private TimerHandle? GuideLineTickHandle;

	private DangoBrawlCombineGuideLineHost? GuideLineHost;

	public Func<bool>? IsRefreshFxPlaying;

	public Action? OnDragBegin;

	public Action? OnDragEnd;

	private bool RefreshFxBlocking => IsRefreshFxPlaying?.Invoke() ?? false;

	private DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	private DangoBrawlItemViewRegistry? Registry => DangoBrawlModel.Instance.GetViewRegistry();

	private UUITexture? SprIconMask => GetTexture(10);

	public int MyUid => GetSlotItem()?.Uid ?? 0;

	public int MyConfigId => GetSlotItem()?.ConfigId ?? 0;

	public EDangoBrawlTemplateType MyType => EDangoBrawlTemplateType.Item;

	public DangoBrawlItemBase? MyItemData => null;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BindEvents();
		StartLineTick();
	}

	protected override void OnBeforeDestroy()
	{
		StopLineTick();
		UnbindEvents();
		ClearCombineGuideLines();
		ClearSequencePlayer();
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagUpdated, (Action)OnLineDataDirty);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnLineBackpackModified));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnLineBackpackModified));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnLineBagOperated));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopRefreshed, (Action)OnLineDataDirty);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPointerEnter);
			extendToggle.OnPointExitCallBack.Bind((Action<EToggleState>)OnPointerExit);
		}
		UUIDraggableComponent draggable = GetDraggable(4);
		if (draggable != null)
		{
			draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnBeginDrag);
			draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
			draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnEndDrag);
		}
	}

	private void UnbindEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagUpdated, (Action)OnLineDataDirty);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnLineBackpackModified));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnLineBackpackModified));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnLineBagOperated));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopRefreshed, (Action)OnLineDataDirty);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.OnPointEnterCallBack).Unbind();
			((FScriptDelegate)extendToggle.OnPointExitCallBack).Unbind();
		}
		UUIDraggableComponent draggable = GetDraggable(4);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		}
	}

	public void BindData(int itemId, int slotIndex, ActivityDangoBrawlData actData)
	{
		if (itemId > 0)
		{
			ItemId = itemId;
			SlotIndex = slotIndex;
			ActData = actData;
			PanelPos[] posList = DangoBrawlUtil.RotatePanelPosList(itemId, EDangoBrawlRotate.Direction0);
			RefreshGrids(posList);
			RefreshSize(posList);
			RefreshIcon();
			RefreshShadow();
			InitCombineGuideLines();
			InitSequencePlayer();
			SetSelected(selected: false);
		}
	}

	private void InitCombineGuideLines()
	{
		ClearCombineGuideLines();
		UUIItem item = GetItem(8);
		UUIItem item2 = GetItem(7);
		if (item == null || item2 == null)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[ShopSlotIcon] InitCombineLines template or container null itemId={ItemId}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			GuideLineHost = new DangoBrawlCombineGuideLineHost(this, EDragSourceKind.Shop, ActData, item, item2);
			Registry?.RegisterLineOwner(MyUid, this);
			GuideLineHost.SetReason(ECombineLineShowReason.Always, !DangoBrawlViewManager.TryBlockIfLayerMode(showTips: false));
		}
	}

	private void ClearCombineGuideLines()
	{
		Registry?.UnregisterLineOwner(GuideLineHost?.GetCachedUid() ?? 0, this);
		GuideLineHost?.Destroy();
		GuideLineHost = null;
	}

	private void InitSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
			SequencePlayer.BindOnStartSequenceEvent(OnStartSequenceEvent);
			SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void SetSelected(bool selected)
	{
		if (selected)
		{
			SequencePlayer?.PlaySequencePurely("Drop");
		}
		else if (IsSelected)
		{
			SequencePlayer?.PlaySequencePurely("Unselected");
		}
		SetStarContainerActive(selected);
		IsSelected = selected;
	}

	private void SetStarContainerActive(bool val)
	{
		if (val)
		{
			PanelPos[] starPosList = DangoBrawlUtil.RotateStarPanelPosList(ItemId, EDangoBrawlRotate.Direction0);
			RefreshStars(starPosList);
		}
		GetItem(5).SetUIActive(val);
	}

	private float GetGridSize()
	{
		return GetItem(2).GetHeight();
	}

	private void RefreshGrids(PanelPos[] posList)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(1);
		float gridSize = GetGridSize();
		item.SetUIActive(false);
		for (int i = 0; i < posList.Length; i++)
		{
			PanelPos panelPos = posList[i];
			FVector uIRelativeLocation = new FVector((float)panelPos.ColIndex * gridSize, (float)(-panelPos.RowIndex) * gridSize, 0f);
			UUIItem val = ((i < GridItems.Count) ? GridItems[i] : null);
			if (val == null)
			{
				val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
				GridItems.Add(val);
			}
			val.SetUIActive(true);
			val.SetUIRelativeLocation(uIRelativeLocation);
		}
		for (int j = posList.Length; j < GridItems.Count; j++)
		{
			GridItems[j].SetUIActive(false);
		}
	}

	private void RefreshStars(PanelPos[] starPosList)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(6);
		UUIItem item2 = GetItem(5);
		float gridSize = GetGridSize();
		item.SetUIActive(false);
		for (int i = 0; i < starPosList.Length; i++)
		{
			PanelPos panelPos = starPosList[i];
			FVector2D location = new FVector2D((float)panelPos.ColIndex * gridSize, (float)(-panelPos.RowIndex) * gridSize);
			DangoBrawlGeneralStar dangoBrawlGeneralStar = ((i < StarPanels.Count) ? StarPanels[i] : null);
			if (dangoBrawlGeneralStar == null)
			{
				UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
				val.SetUIActive(true);
				DangoBrawlGeneralStar created = new DangoBrawlGeneralStar();
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(created.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()), (Action)(() =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					created.SetUiRelativeLocation(location);
					created.SetStarVisible(val: false);
				})));
				StarPanels.Add(created);
			}
			else
			{
				UUIItem? rootItem = dangoBrawlGeneralStar.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(true);
				}
				dangoBrawlGeneralStar.SetUiRelativeLocation(location);
				dangoBrawlGeneralStar.SetStarVisible(val: false);
			}
		}
		for (int num = starPosList.Length; num < StarPanels.Count; num++)
		{
			UUIItem? rootItem2 = StarPanels[num].GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(false);
			}
		}
	}

	private void RefreshShadow()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(3);
		object obj;
		if (texture == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)texture).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectShadow.StaticClass())) : null);
		}
		UUIEffectShadow val = (UUIEffectShadow)((obj is UUIEffectShadow) ? obj : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.shadowOffset = DangoBrawlUtil.GetShadowOffset(EDangoBrawlRotate.Direction0);
		}
	}

	private void RefreshIcon()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(3);
		UUIDraggableComponent draggable = GetDraggable(4);
		if (texture == null || draggable == null)
		{
			return;
		}
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ItemId);
		if (!dangoBrawlItemById.HasValue)
		{
			return;
		}
		int loadId = ItemId;
		DangoBrawlItem value = dangoBrawlItemById.Value;
		float iconShopScale = value.IconShopScale;
		((USceneComponent)texture).SetRelativeScale3D(new FVector(iconShopScale, iconShopScale, iconShopScale));
		UUITexture? sprIconMask = SprIconMask;
		if (sprIconMask != null)
		{
			((USceneComponent)sprIconMask).SetRelativeScale3D(new FVector(iconShopScale, iconShopScale, iconShopScale));
		}
		value = dangoBrawlItemById.Value;
		string iconRaycast = value.IconRaycast;
		if (string.IsNullOrEmpty(iconRaycast))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<ULGUIVertsData>(iconRaycast, (Action<ULGUIVertsData, string>)((ULGUIVertsData? vertsData, string _) =>
		{
			if (vertsData != null && ((UnrealObject)vertsData).IsValid() && loadId == ItemId)
			{
				string path = ((vertsData.SourceAsset == null) ? "" : ((UnrealUObject)vertsData.SourceAsset).GetPathName());
				SetTextureByPath(path, GetTexture(3), null, (bool suc) =>
				{
					if (suc && loadId == ItemId)
					{
						UUITexture? texture2 = GetTexture(3);
						if (texture2 != null)
						{
							((UUITextureBase)texture2).SetSizeFromTexture();
						}
					}
				});
				SetTextureByPath(path, SprIconMask, null, (bool suc) =>
				{
					if (suc && loadId == ItemId)
					{
						UUITexture? sprIconMask2 = SprIconMask;
						if (sprIconMask2 != null)
						{
							((UUITextureBase)sprIconMask2).SetSizeFromTexture();
						}
					}
				});
			}
		}), 100, "js_undefined");
	}

	private void RefreshSize(PanelPos[] posList)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < posList.Length; i++)
		{
			PanelPos panelPos = posList[i];
			if (panelPos.ColIndex > num)
			{
				num = panelPos.ColIndex;
			}
			if (panelPos.RowIndex > num2)
			{
				num2 = panelPos.RowIndex;
			}
		}
		float gridSize = GetGridSize();
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetWidth((float)(num + 1) * gridSize);
		}
		if (rootItem != null)
		{
			rootItem.SetHeight((float)(num2 + 1) * gridSize);
		}
	}

	public void ApplyLayerMode(bool isLayerMode)
	{
		GuideLineHost?.SetReason(ECombineLineShowReason.Always, !isLayerMode);
	}

	private DangoBrawlShopSlotInfo? GetSlot()
	{
		ActivityDangoBrawlData actData = ActData;
		object obj;
		if (actData == null)
		{
			obj = null;
		}
		else
		{
			DangoBrawlShopServerData shopServerData = actData.ShopServerData;
			if (shopServerData == null)
			{
				obj = null;
			}
			else
			{
				DangoBrawlShopInfo? myShopInfo = shopServerData.MyShopInfo;
				obj = ((myShopInfo != null) ? myShopInfo.Slots : null);
			}
		}
		RepeatedField<DangoBrawlShopSlotInfo> val = (RepeatedField<DangoBrawlShopSlotInfo>)obj;
		if (val == null || SlotIndex < 0 || SlotIndex >= val.Count)
		{
			return null;
		}
		return val[SlotIndex];
	}

	private (int Uid, int ConfigId)? GetSlotItem()
	{
		ActivityDangoBrawlData actData = ActData;
		object obj;
		if (actData == null)
		{
			obj = null;
		}
		else
		{
			DangoBrawlShopServerData shopServerData = actData.ShopServerData;
			if (shopServerData == null)
			{
				obj = null;
			}
			else
			{
				DangoBrawlShopInfo? myShopInfo = shopServerData.MyShopInfo;
				obj = ((myShopInfo != null) ? myShopInfo.Slots : null);
			}
		}
		RepeatedField<DangoBrawlShopSlotInfo> val = (RepeatedField<DangoBrawlShopSlotInfo>)obj;
		if (val == null || SlotIndex < 0 || SlotIndex >= val.Count)
		{
			return null;
		}
		DangoBrawlShopSlotInfo val2 = val[SlotIndex];
		DangoBrawlBaseItemInfo val3 = ((val2 != null) ? val2.Item : null);
		if (val3 == null)
		{
			return null;
		}
		return (val3.Uid, val3.ConfigId);
	}

	public void OnSell()
	{
		ClearCombineGuideLines();
		ClearSequencePlayer();
	}

	private void OnStartSequenceEvent(string sequenceStartEvent)
	{
	}

	private void OnEndSequenceEvent(string sequenceStartEvent)
	{
	}

	private void OnPointerUp(ULGUIPointerEventData? eventData)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && (int)eventData.inputType == 1)
		{
			DangoBrawlShopSlotInfo slot = GetSlot();
			if (slot != null && !DangoBrawlViewManager.TryBlockIfLayerMode() && !DangoBrawlViewManager.TryBlockIfHolding(MyUid) && !DangoBrawlViewManager.TryBlockIfNoEnoughtCoin(slot.Price))
			{
				DangoBrawlTouchController? touch = Touch;
				if (touch != null)
				{
					UniTaskExtensions.Forget(touch.OnPointerClick(EDragSourceKind.Shop, this, eventData.pointerPosition));
				}
			}
		}
		else if (!IsDragging)
		{
			OnLeftClick(eventData);
		}
	}

	private void OnBeginDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlShopSlotInfo slot = GetSlot();
		if (eventData != null && DangoBrawlUtil.IsValidDragInput(eventData) && !RefreshFxBlocking && slot != null && !DangoBrawlViewManager.TryBlockIfLayerMode() && !DangoBrawlViewManager.TryBlockIfHolding(MyUid) && !DangoBrawlViewManager.TryBlockIfNoEnoughtCoin(slot.Price) && !DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			IsDragging = true;
			DangoBrawlTouchController? touch = Touch;
			if (touch != null)
			{
				UniTaskExtensions.Forget(touch.OnPointerBeginDrag(EDragSourceKind.Shop, this, eventData.pointerPosition));
			}
		}
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && DangoBrawlUtil.IsValidDragInput(eventData) && !DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			Touch?.OnPointerDrag(eventData.pointerPosition);
		}
	}

	private void OnEndDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IsDragging = false;
		if (eventData != null && DangoBrawlUtil.IsValidDragInput(eventData) && !DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			DangoBrawlTouchController? touch = Touch;
			if (touch != null)
			{
				UniTaskExtensions.Forget(touch.OnPointerEndDrag(eventData.pointerPosition));
			}
		}
	}

	private void OnPointerEnter(EToggleState _)
	{
		DragContext dragContext = Touch?.GetContext();
		EInputPlatform? eInputPlatform = Touch?.GetInputPlatform();
		if (!RefreshFxBlocking && eInputPlatform != EInputPlatform.Mobile && !DangoBrawlViewManager.TryBlockHoverEffect())
		{
			GuideLineHost?.SetReason(ECombineLineShowReason.Hover, on: true);
			if (MyUid > 0)
			{
				dragContext?.SetHoveredItem(EDragSourceKind.Shop, MyUid);
				SetStarContainerActive(val: true);
			}
		}
	}

	private void OnPointerExit(EToggleState _)
	{
		DragContext dragContext = Touch?.GetContext();
		if (!RefreshFxBlocking)
		{
			GuideLineHost?.SetReason(ECombineLineShowReason.Hover, on: false);
			dragContext?.ClearHoveredItemIfMatch(EDragSourceKind.Shop, MyUid);
			DangoBrawlSelection dangoBrawlSelection = dragContext?.GetSelection();
			if (dangoBrawlSelection == null || dangoBrawlSelection.Source != EDragSourceKind.Shop || dangoBrawlSelection.Id != MyUid)
			{
				SetStarContainerActive(val: false);
			}
		}
	}

	private void OnLeftClick(ULGUIPointerEventData? eventData)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		bool flag = false;
		switch (Touch?.GetInputPlatform())
		{
		case EInputPlatform.Pc:
			flag = eventData != null && (int)eventData.mouseButtonType == 0;
			break;
		case EInputPlatform.Mobile:
			flag = eventData != null && eventData.pointerID == 0;
			break;
		}
		if (flag && !DangoBrawlViewManager.TryBlockIfLayerMode() && !DangoBrawlViewManager.TryBlockIfHolding(MyUid))
		{
			Touch?.GetContext().ToggleSelection(EDragSourceKind.Shop, MyUid);
		}
	}

	private void StartLineTick()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StopLineTick();
		GuideLineTickHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnLineTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	private void StopLineTick()
	{
		if (GuideLineTickHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(GuideLineTickHandle);
			GuideLineTickHandle = null;
		}
	}

	private void OnLineTick(float _)
	{
		if (IsDragProxyActive)
		{
			return;
		}
		int myUid = MyUid;
		if (myUid > 0 && GuideLineHost != null)
		{
			if (GuideLineHost.IsShowing)
			{
				Registry?.RegisterLineOwner(myUid, this);
			}
			else
			{
				Registry?.UnregisterLineOwner(myUid, this);
			}
		}
		GuideLineHost?.RefreshAnglesAndPartners();
	}

	private void OnLineDataDirty()
	{
		GuideLineHost?.RebuildShowing();
	}

	private void OnLineBackpackModified(EDangoBrawlModifyType type, int uid)
	{
		GuideLineHost?.RebuildShowing();
	}

	private void OnLineBagOperated(EBagOpKind kind, int uid)
	{
		GuideLineHost?.RebuildShowing();
	}

	public UUIItem GetDraggableRootItem()
	{
		return GetRootItem();
	}

	public void SetDraggableRotation(EDangoBrawlRotate rotate)
	{
	}

	public void SetDraggableActive(bool enabled)
	{
	}

	public void OnDragSourceBegin()
	{
		OnDragBegin?.Invoke();
		IsDragProxyActive = true;
		GuideLineHost?.SetReason(ECombineLineShowReason.Always, on: false);
	}

	public void OnDragSourceEnd()
	{
		IsDragProxyActive = false;
		if (MyUid > 0)
		{
			Registry?.RegisterLineOwner(MyUid, this);
			GuideLineHost?.SetReason(ECombineLineShowReason.Always, !DangoBrawlViewManager.TryBlockIfLayerMode(showTips: false));
		}
		OnDragEnd?.Invoke();
	}

	public int GetOwnerUid()
	{
		return MyUid;
	}

	public int GetOwnerConfigId()
	{
		return MyConfigId;
	}

	public UUIItem? GetOwnerRootItem()
	{
		return GetRootItem();
	}

	public void NotifyAsPartner(int requesterUid, bool show)
	{
		GuideLineHost?.SetPartnerReason(requesterUid, show);
	}

	public void RefreshLineAngles()
	{
		GuideLineHost?.RefreshAngles();
	}
}
