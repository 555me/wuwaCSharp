using System;
using System.Collections.Generic;
using UnrealEngine;

public class AutoAttachExhibitionView
{
	public const int DEFAULT_ATTACH_TIME = 8;

	private Nullable BeginPlanePosition;

	private Nullable CurrentPlanePosition;

	protected EAutoAttachExhibitionViewDirection? CurrentDirection;

	public AActor? Actor;

	public UUIItem ItemActor;

	protected AActor? CreateSourceActor;

	protected UUIItem? CreateSourceUiActor;

	protected List<AutoAttachExhibitionItem> Items = new List<AutoAttachExhibitionItem>();

	public int SelectedIndex;

	protected Func<AActor, int, int, AutoAttachExhibitionItem>? CreateItemFunction;

	protected bool DragState;

	protected bool InertiaState;

	protected Number Distance = Number.op_Implicit(0);

	public Number AttachTime = Number.op_Implicit(8);

	protected Number ItemSizeX = Number.op_Implicit(0);

	protected Number ItemSizeY = Number.op_Implicit(0);

	protected Number Gap = Number.op_Implicit(0);

	protected int ShowItemNum;

	protected int DataLength;

	public int CurrentShowItemIndex;

	protected Number Width = Number.op_Implicit(0);

	protected Number Height = Number.op_Implicit(0);

	private EItemOnSelectTime ItemOnSelectTime;

	protected bool SupportVelocity = true;

	protected Number CurrentVelocity = Number.op_Implicit(0);

	protected int VelocityDirection;

	protected bool VelocityMoveState;

	protected Number CurrentVelocityTime = Number.op_Implicit(0);

	protected Number VelocityFactor = Number.op_Implicit(30);

	protected Number BoundDistance = Number.op_Implicit(0);

	protected readonly bool DebugMode;

	protected bool CurrentSelectState;

	private int FinishTick;

	private int CurrentTick;

	public EAutoAttachExhibitionViewDirection? Direction => CurrentDirection;

	public AutoAttachExhibitionView(AActor controllerActor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Actor = controllerActor;
		UActorComponent componentByClass = controllerActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		ItemActor = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
	}

	public void SetVelocitySupport(bool state)
	{
		SupportVelocity = state;
	}

	public void SetVelocityFactor(Number factor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		VelocityFactor = factor;
	}

	public void SetItemOnSelectTime(EItemOnSelectTime onSelectTime)
	{
		ItemOnSelectTime = onSelectTime;
	}

	public void SetBoundDistance(Number distance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		BoundDistance = distance;
	}

	public int GetDataLength()
	{
		return DataLength;
	}

	public void Destroy()
	{
		if (Actor != null)
		{
			ActorSystem.Instance.Put("AutoAttachExhibitionView.Destroy", Actor, (TClearFunction)null);
		}
		Actor = null;
	}

	public void CreateItems(AActor itemActor, int showItemNum, Number initGap, Func<AActor, int, int, AutoAttachExhibitionItem> createFunction, EAutoAttachExhibitionViewDirection? direction = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		AddDragEvent();
		CreateItemFunction = createFunction;
		CreateSourceActor = itemActor;
		UActorComponent componentByClass = CreateSourceActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		CreateSourceUiActor = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
		ShowItemNum = showItemNum;
		CheckItemSizeChange();
		Gap = initGap;
	}

	private void CheckItemSizeChange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		ItemSizeX = Number.op_Implicit(CreateSourceUiActor.GetWidth());
		ItemSizeY = Number.op_Implicit(CreateSourceUiActor.GetHeight());
		Width = Number.op_Implicit(ItemActor.GetWidth());
		Height = Number.op_Implicit(ItemActor.GetHeight());
		if (CurrentDirection == EAutoAttachExhibitionViewDirection.Horizontal)
		{
			BoundDistance = ItemSizeX;
		}
		else
		{
			BoundDistance = ItemSizeY;
		}
	}

	public void ReloadView(int showItemNum, object data)
	{
	}

	public void DisableDragEvent()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Actor != null)
		{
			UActorComponent componentByClass = Actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
			UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
			if (val != null)
			{
				((FScriptDelegate)val.OnPointerBeginDragCallBack).Unbind();
				((FScriptDelegate)val.OnPointerDragCallBack).Unbind();
				((FScriptDelegate)val.OnPointerEndDragCallBack).Unbind();
			}
		}
	}

	public void AddDragEvent()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Actor == null)
		{
			return;
		}
		UActorComponent componentByClass = Actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		if (val != null)
		{
			val.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData eventData) =>
			{
				OnPointerBeginDrag(eventData);
			}));
			val.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData eventData) =>
			{
				OnPointerDrag(eventData);
			}));
			val.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData eventData) =>
			{
				OnPointerEndDrag(eventData);
			}));
		}
	}

	protected void SetData(object data)
	{
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].SetData(data);
		}
	}

	protected void InitItems()
	{
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].Init(this);
		}
		RefreshItemsView();
	}

	protected void ForceUnSelectItems()
	{
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].ForceUnSelectItem();
		}
		CurrentSelectState = false;
	}

	public void SetAttachTime(Number attachTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AttachTime = attachTime;
	}

	protected void RefreshItemsView()
	{
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].RefreshItem();
		}
	}

	public AutoAttachExhibitionItem? FindNearestMiddleItem()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		AutoAttachExhibitionItem autoAttachExhibitionItem = Items[0];
		if (autoAttachExhibitionItem == null)
		{
			return null;
		}
		Number val = Number.op_Implicit(0);
		val = ((CurrentDirection != EAutoAttachExhibitionViewDirection.Horizontal) ? Number.op_Implicit(Math.Abs(Number.op_Implicit(Items[0].GetItemPositionY()))) : Number.op_Implicit(Math.Abs(Number.op_Implicit(Items[0].GetItemPositionX()))));
		for (int i = 0; i < Items.Count; i++)
		{
			Number val2 = Number.op_Implicit(0);
			val2 = ((CurrentDirection != EAutoAttachExhibitionViewDirection.Horizontal) ? Number.op_Implicit(Math.Abs(Number.op_Implicit(Items[i].GetItemPositionY()))) : Number.op_Implicit(Math.Abs(Number.op_Implicit(Items[i].GetItemPositionX()))));
			if (val2 < val)
			{
				autoAttachExhibitionItem = Items[i];
				val = val2;
			}
		}
		return autoAttachExhibitionItem;
	}

	public List<AutoAttachExhibitionItem> GetItems()
	{
		return Items;
	}

	public AutoAttachExhibitionItem? GetItemByShowIndex(int showItemIndex)
	{
		foreach (AutoAttachExhibitionItem item in Items)
		{
			if (item.ShowItemIndex == showItemIndex)
			{
				return item;
			}
		}
		return null;
	}

	public void ScrollToItem(int finishTick, AutoAttachExhibitionItem item)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!InertiaState)
		{
			Number val = Number.op_Implicit(0);
			val = ((CurrentDirection != EAutoAttachExhibitionViewDirection.Horizontal) ? item.GetItemPositionY() : item.GetItemPositionX());
			Distance = Number.op_Implicit(-Number.op_Implicit(val));
			for (int i = 0; i < Items.Count; i++)
			{
				Items[i].UnSelect();
			}
			CurrentSelectState = false;
			CurrentShowItemIndex = item.ShowItemIndex;
			if (finishTick == 0)
			{
				MoveItems(Number.op_Implicit(-Number.op_Implicit(val)));
				return;
			}
			CurrentTick = 0;
			FinishTick = finishTick;
			InertiaState = true;
		}
	}

	protected void ScrollToIndex(int finishTick, int itemIndex)
	{
		AttachToIndex(finishTick, itemIndex);
	}

	public void AttachToIndex(int finishTick, int showItemIndex)
	{
		AttachToIndex2(finishTick, showItemIndex);
	}

	private void AttachToIndex2(int finishTick, int showItemIndex)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (InertiaState)
		{
			return;
		}
		AutoAttachExhibitionItem showIndexItem = GetShowIndexItem(showItemIndex);
		if (showIndexItem != null)
		{
			ScrollToItem(finishTick, showIndexItem);
			return;
		}
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].UnSelect();
		}
		CurrentSelectState = false;
		CurrentShowItemIndex = showItemIndex;
		AutoAttachExhibitionItem autoAttachExhibitionItem = FindNearestMiddleItem();
		if (autoAttachExhibitionItem != null)
		{
			int num = showItemIndex - autoAttachExhibitionItem.ShowItemIndex;
			Number val = Number.op_Implicit(0);
			val = ((CurrentDirection != EAutoAttachExhibitionViewDirection.Horizontal) ? (Number.op_Implicit(-1) * ((ItemSizeY + Gap) * Number.op_Implicit(num) - autoAttachExhibitionItem.GetItemPositionY())) : ((ItemSizeX + Gap) * Number.op_Implicit(num) - autoAttachExhibitionItem.GetItemPositionX()));
			Distance = Number.op_Implicit(-Number.op_Implicit(val));
			if (finishTick == 0)
			{
				MoveItems(Number.op_Implicit(-Number.op_Implicit(val)));
				return;
			}
			CurrentTick = 0;
			FinishTick = finishTick;
			InertiaState = true;
		}
	}

	public void Tick(Number deltaTime)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!DragState && (InertiaState || VelocityMoveState))
		{
			if (VelocityMoveState)
			{
				CurrentVelocity = ReCalculateOffset(CurrentVelocity);
				DoVelocityMove(deltaTime);
			}
			else if (CurrentTick < FinishTick)
			{
				DoElasticMove();
			}
			else
			{
				InertiaState = false;
			}
			return;
		}
		if (InertiaState)
		{
			InertiaState = false;
			CurrentTick = 0;
			if (!CurrentSelectState && ItemOnSelectTime == EItemOnSelectTime.EndMove)
			{
				for (int i = 0; i < Items.Count; i++)
				{
					AutoAttachExhibitionItem autoAttachExhibitionItem = Items[i];
					if (autoAttachExhibitionItem.ShowItemIndex == CurrentShowItemIndex && !autoAttachExhibitionItem.GetSelectState())
					{
						autoAttachExhibitionItem.Select();
						CurrentSelectState = true;
					}
				}
			}
		}
		VelocityMoveState = false;
	}

	private void DoVelocityMove(Number deltaTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		CurrentVelocityTime += deltaTime / Number.op_Implicit(100);
		if (VelocityDirection > 0)
		{
			MoveItems(CurrentVelocity);
			CurrentVelocity -= VelocityFactor * CurrentVelocityTime;
			if (CurrentVelocity <= Number.op_Implicit(0))
			{
				EndVelocityMove();
			}
		}
		else if (VelocityDirection < 0)
		{
			MoveItems(CurrentVelocity);
			CurrentVelocity += VelocityFactor * CurrentVelocityTime;
			if (CurrentVelocity >= Number.op_Implicit(0))
			{
				EndVelocityMove();
			}
		}
	}

	protected Number ReCalculateOffset(Number offset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return offset;
	}

	protected void EndVelocityMove()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		VelocityMoveState = false;
		InertiaState = false;
		AutoAttachExhibitionItem autoAttachExhibitionItem = FindAutoAttachItem();
		ScrollToIndex(Number.op_Implicit(AttachTime), autoAttachExhibitionItem.ShowItemIndex);
	}

	private void DoElasticMove()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		MoveItems(Distance / Number.op_Implicit(FinishTick));
		CurrentTick++;
	}

	protected void MoveItems(Number offset)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Items.Count; i++)
		{
			AutoAttachExhibitionItem autoAttachExhibitionItem = Items[i];
			autoAttachExhibitionItem.MoveItem(offset);
			_ = DebugMode;
			if (!CurrentSelectState && ItemOnSelectTime == EItemOnSelectTime.OnMoving && autoAttachExhibitionItem.ShowItemIndex == CurrentShowItemIndex && !autoAttachExhibitionItem.GetSelectState())
			{
				autoAttachExhibitionItem.Select();
				CurrentSelectState = true;
			}
		}
	}

	public bool MovingState()
	{
		if (!DragState)
		{
			return InertiaState;
		}
		return true;
	}

	protected void OnPointerBeginDrag(ULGUIPointerEventData eventData)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		DragState = true;
		InertiaState = false;
		VelocityMoveState = false;
		BeginPlanePosition = eventData.GetWorldPointInPlane();
		CurrentPlanePosition = eventData.GetWorldPointInPlane();
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].OnControllerDragStart();
		}
	}

	protected void OnPointerDrag(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		FVector worldPointInPlane = eventData.GetWorldPointInPlane();
		CurrentPlanePosition = eventData.GetWorldPointInPlane();
		Number val = Number.op_Implicit(0);
		val = ((CurrentDirection != EAutoAttachExhibitionViewDirection.Horizontal) ? Number.op_Implicit(worldPointInPlane.Z - BeginPlanePosition.Value.Z) : Number.op_Implicit(worldPointInPlane.X - BeginPlanePosition.Value.X));
		if (val != Number.op_Implicit(0))
		{
			MoveItems(val);
			BeginPlanePosition = worldPointInPlane;
		}
	}

	protected void OnPointerEndDrag(ULGUIPointerEventData eventData)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].OnControllerDragEnd();
		}
		DragState = false;
		CurrentTick = 0;
		if (SupportVelocity)
		{
			FVector worldPointInPlane = eventData.GetWorldPointInPlane();
			Number val = Number.op_Implicit(0);
			val = ((CurrentDirection != EAutoAttachExhibitionViewDirection.Horizontal) ? Number.op_Implicit(worldPointInPlane.Z - CurrentPlanePosition.Value.Z) : Number.op_Implicit(worldPointInPlane.X - CurrentPlanePosition.Value.X));
			if (Number.op_Implicit(Math.Abs(Number.op_Implicit(val))) < VelocityFactor)
			{
				AutoAttachExhibitionItem autoAttachExhibitionItem = FindAutoAttachItem();
				ScrollToIndex(Number.op_Implicit(AttachTime), autoAttachExhibitionItem.ShowItemIndex);
				return;
			}
			VelocityMoveState = true;
			CurrentVelocity = val;
			VelocityDirection = ((CurrentVelocity > Number.op_Implicit(0)) ? 1 : (-1));
			CurrentVelocityTime = Number.op_Implicit(0);
		}
		else
		{
			AutoAttachExhibitionItem autoAttachExhibitionItem2 = FindAutoAttachItem();
			ScrollToIndex(Number.op_Implicit(AttachTime), autoAttachExhibitionItem2.ShowItemIndex);
		}
	}

	protected AutoAttachExhibitionItem? GetShowIndexItem(int showIndex)
	{
		AutoAttachExhibitionItem result = null;
		for (int i = 0; i < Items.Count; i++)
		{
			if (Items[i].ShowItemIndex == showIndex)
			{
				result = Items[i];
				break;
			}
		}
		return result;
	}

	public AutoAttachExhibitionItem? AttachItem(int direction)
	{
		return null;
	}

	protected AutoAttachExhibitionItem FindAutoAttachItem()
	{
		return FindNearestMiddleItem();
	}

	public Number GetWidth()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Width;
	}

	public Number GetHeight()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Height;
	}

	public void Clear()
	{
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].Clear();
		}
	}
}
