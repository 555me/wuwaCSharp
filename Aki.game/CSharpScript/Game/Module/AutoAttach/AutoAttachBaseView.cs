using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoAttach;

public abstract class AutoAttachBaseView<T, TAttachItem> : IAutoAttachBaseView<T> where TAttachItem : AutoAttachItem<T>
{
	protected AActor? SourceActor;

	protected UUIItem? SourceItem;

	protected float SourceItemHeight;

	protected float SourceItemWidth;

	protected AActor? ControllerActor;

	protected UUIItem? ControllerItem;

	protected float ControllerHeight;

	protected float ControllerWidth;

	protected float Gap;

	protected int ShowItemNum;

	protected int DataLength;

	protected float MoveBoundary;

	protected bool InertiaState;

	private bool CheckInertiaSelectState;

	protected bool DragState;

	protected bool VelocityMoveState;

	private Nullable BeginPlanePosition;

	private Nullable CurrentPlanePosition;

	private readonly bool SupportVelocity = true;

	private float VelocityDirection;

	protected float CurrentVelocityRunningTime;

	private readonly UCurveFloat? VelocityCurve;

	private readonly UCurveFloat? InertiaCurve;

	protected readonly UCurveFloat? BoundaryCurve;

	private readonly float FullVelocityTime;

	private readonly float FullInertiaTime;

	private float CurrentElasticMoveDelta;

	private float CurrentVelocityMoveDelta;

	private float MinusVelocityMoveDistance;

	private readonly Dictionary<EMoveType, float> CurrentMoveOffsetMap = new Dictionary<EMoveType, float>();

	protected List<TAttachItem> Items = new List<TAttachItem>();

	private TAttachItem? ForceSelectItemCache;

	protected EAttachDirection? AttachDirection;

	protected bool CurrentSelectState;

	protected int CurrentSelectItemIndex;

	protected float CurrentRunningElasticTime;

	private EAttachMode SelectItemModel = EAttachMode.EndMove;

	private int TickId = -1;

	private float MoveMultiFactor = 5f;

	private bool PageLimitState;

	private string AudioEvent = "ui_common_picker_tick";

	private int? CurrentMiddleIndex;

	protected Func<AActor, int, int, TAttachItem?> CreateItemFunction = (AActor actor, int index, int showNum) => (TAttachItem?)null;

	private bool IsMoving;

	private readonly bool IsNeedScrollCallback;

	private Action? DragBegin;

	private Action? MoveItemsCallback;

	private const float ENDMOVEFLOAT = 0.01f;

	private const float MOVEMULFACTOR = 5f;

	private const float VERYBIGDISTANCE = 99999f;

	private const float DISTANCETOMIDDLE = 0.5f;

	private const string DEFALTAUDIO = "ui_common_picker_tick";

	private int? ForceToItemIndex;

	private int OnPointerDragDelay;

	private bool NeedDelayApplyCachePointerDragData;

	private ULGUIPointerEventData? OnPointerDragCacheData;

	public AutoAttachBaseView(AActor controllerActor, bool isNeedScrollCallback = false)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		ControllerActor = controllerActor;
		UActorComponent componentByClass = controllerActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		ControllerItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
		UUIItem? controllerItem = ControllerItem;
		ControllerHeight = ((controllerItem != null) ? controllerItem.Height : 0f);
		UUIItem? controllerItem2 = ControllerItem;
		ControllerWidth = ((controllerItem2 != null) ? controllerItem2.Width : 0f);
		CurrentMoveOffsetMap[EMoveType.Velocity] = 0f;
		CurrentMoveOffsetMap[EMoveType.Inertia] = 0f;
		TickId = TickSystem.Instance.Add((Action<float>)Tick, "AutoAttachBaseView", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
		VelocityCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/UI/UIResources/Common/LevelSequence/Curve/VelocityCurve.VelocityCurve");
		InertiaCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/UI/UIResources/Common/LevelSequence/Curve/InertiaCurve.InertiaCurve");
		BoundaryCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/UI/UIResources/Common/LevelSequence/Curve/BoundaryCurve.BoundaryCurve");
		FullVelocityTime = CommonConfig.Instance.GetAutoAttachVelocityTime().GetValueOrDefault();
		FullInertiaTime = CommonConfig.Instance.GetAutoAttachInertiaTime().GetValueOrDefault();
		IsMoving = false;
		UUIItem? controllerItem3 = ControllerItem;
		AActor obj = ((controllerItem3 != null) ? ((UActorComponent)controllerItem3).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			((AUIBaseActor)obj2).OnPreDestroyed.Add((Action<AActor>)OnActorDestroy);
		}
		IsNeedScrollCallback = isNeedScrollCallback;
	}

	private void OnActorDestroy(AActor? actor)
	{
		Clear();
	}

	public virtual float GetTrueBoundary()
	{
		return 0f;
	}

	public void SetItemSelectMode(EAttachMode mode)
	{
		SelectItemModel = mode;
	}

	public void SetPageLimitState(bool state)
	{
		PageLimitState = state;
	}

	public void SetMoveMultiFactor(float value)
	{
		MoveMultiFactor = value;
	}

	public void SetDragBeginCallback(Action callback)
	{
		DragBegin = callback;
	}

	public void SetMoveItemsCallback(Action callback)
	{
		MoveItemsCallback = callback;
	}

	public void SetAudioEvent(string eventName)
	{
		AudioEvent = eventName;
	}

	public bool IsVelocityMoveState()
	{
		return VelocityMoveState;
	}

	public void CreateItems(AActor itemActor, float initGap, Func<AActor, int, int, TAttachItem> createFunction, EAttachDirection direction = EAttachDirection.Horizontal)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		EnableDragEvent();
		CreateItemFunction = createFunction;
		SourceActor = itemActor;
		UActorComponent componentByClass = SourceActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		SourceItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
		Gap = initGap;
		AttachDirection = direction;
		SourceItemHeight = SourceItem.Height;
		SourceItemWidth = SourceItem.Width;
		ShowItemNum = GetCurrentShowNum();
		MinusVelocityMoveDistance = GetItemGapSize() / 2f;
		InitDefaultMoveBoundary();
	}

	public void SetMoveBoundary(float distance)
	{
		MoveBoundary = distance;
	}

	public EAttachDirection? GetCurrentMoveDirection()
	{
		return AttachDirection;
	}

	private void InitDefaultMoveBoundary()
	{
		MoveBoundary = GetItemSize();
	}

	public void SetBoundDistance(float size)
	{
		MoveBoundary = size;
	}

	protected float GetItemGapSize()
	{
		return GetItemSize() + Gap;
	}

	private int GetCurrentShowNum()
	{
		float num = 0f;
		num = ((AttachDirection != EAttachDirection.Horizontal) ? ControllerHeight : ControllerWidth);
		float itemGapSize = GetItemGapSize();
		int num2 = (int)Math.Ceiling(num / itemGapSize);
		if (num2 % 2 != 0)
		{
			return num2;
		}
		return num2 - 1;
	}

	public void EnableDragEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (ControllerActor == null)
		{
			return;
		}
		UActorComponent componentByClass = ControllerActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		if (val != null)
		{
			val.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDrag);
			val.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallback);
			val.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragEnd);
			val.NavigateToPrevDelegate.Bind((Action)NavigateToPrev);
			val.NavigateToNextDelegate.Bind((Action)NavigateToNext);
			if (IsNeedScrollCallback)
			{
				val.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallBack);
			}
		}
	}

	public void DisableDragEvent()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ControllerActor != null)
		{
			UActorComponent componentByClass = ControllerActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
			UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
			if (val != null)
			{
				((FScriptDelegate)val.OnPointerBeginDragCallBack).Unbind();
				((FScriptDelegate)val.OnPointerDragCallBack).Unbind();
				((FScriptDelegate)val.OnPointerEndDragCallBack).Unbind();
				((FScriptDelegate)val.NavigateToPrevDelegate).Unbind();
				((FScriptDelegate)val.NavigateToNextDelegate).Unbind();
			}
		}
	}

	public void StopMovement()
	{
		DragState = false;
		InertiaState = false;
		VelocityMoveState = false;
		CheckInertiaSelectState = false;
		IsMoving = false;
		ForceToItemIndex = null;
		ForceSelectItemCache = null;
		BeginPlanePosition = null;
		CurrentPlanePosition = null;
		OnPointerDragDelay = 0;
		NeedDelayApplyCachePointerDragData = false;
		OnPointerDragCacheData = null;
		CurrentRunningElasticTime = 0f;
		CurrentVelocityRunningTime = 0f;
		CurrentVelocityMoveDelta = 0f;
		VelocityDirection = 0f;
		SetMoveTypeOffset(EMoveType.Inertia, 0f);
		SetMoveTypeOffset(EMoveType.Velocity, 0f);
		foreach (TAttachItem item in Items)
		{
			item.OnControllerDragEnd();
		}
	}

	public float GetGap()
	{
		return Gap;
	}

	public float GetItemSize()
	{
		float num = 0f;
		if (AttachDirection == EAttachDirection.Horizontal)
		{
			return SourceItemWidth;
		}
		return SourceItemHeight;
	}

	public float GetViewSize()
	{
		float num = 0f;
		if (AttachDirection == EAttachDirection.Horizontal)
		{
			return ControllerWidth;
		}
		return ControllerHeight;
	}

	protected void Tick(float delta)
	{
		USequencerManager sequencerManager = ALGUIManagerActor.GetSequencerManager((UObject)(object)GlobalData.World);
		float num = ((sequencerManager != null) ? sequencerManager.GetGlobalPlayRate() : 1f);
		float deltaTime = delta * num;
		if (ForceToItemIndex.HasValue)
		{
			MoveToShowIndexForce(ForceToItemIndex.Value);
			ForceToItemIndex = null;
		}
		if (ForceSelectItemCache != null)
		{
			MoveToItemForce(ForceSelectItemCache);
			ForceSelectItemCache = null;
		}
		if (NeedDelayApplyCachePointerDragData)
		{
			OnPointerDragDelay++;
			if (OnPointerDragDelay >= 1)
			{
				NeedDelayApplyCachePointerDragData = false;
				ApplyCachePointerDragData(OnPointerDragCacheData);
			}
		}
		if (!DragState && (InertiaState || VelocityMoveState))
		{
			if (VelocityMoveState)
			{
				DoVelocityMove(deltaTime);
			}
			else if (CurrentRunningElasticTime < FullInertiaTime)
			{
				DoElasticMove(deltaTime);
			}
			else
			{
				CheckInertiaSelectState = true;
				InertiaState = false;
			}
		}
		else
		{
			if (CheckInertiaSelectState)
			{
				CheckInertiaSelectState = false;
				CurrentRunningElasticTime = 0f;
				if (!CurrentSelectState && SelectItemModel == EAttachMode.EndMove)
				{
					int count = Items.Count;
					for (int i = 0; i < count; i++)
					{
						TAttachItem val = Items[i];
						if (val.GetCurrentShowItemIndex() == CurrentSelectItemIndex && !val.GetSelectedState())
						{
							val.Select();
							CurrentSelectState = true;
						}
					}
				}
			}
			VelocityMoveState = false;
		}
		if (IsMoving != MovingState())
		{
			IsMoving = MovingState();
			if (IsMoving)
			{
				DragBegin?.Invoke();
			}
		}
	}

	private void DoVelocityMove(float deltaTime)
	{
		float value = GetMoveTypeOffset(EMoveType.Velocity).Value;
		float num = value / FullVelocityTime;
		CurrentVelocityRunningTime += deltaTime;
		float num2 = CurrentVelocityRunningTime / FullVelocityTime;
		num2 = ((num2 > 1f) ? 1f : num2);
		float offset = num * GetCurveValue(VelocityCurve, num2) * deltaTime;
		float num3 = RecalculateMoveOffset(offset);
		if (Math.Abs(num3) < 0.01f)
		{
			num3 = 0f;
		}
		if (Math.Abs(CurrentVelocityMoveDelta + num3) > Math.Abs(value))
		{
			num3 = value - CurrentVelocityMoveDelta;
		}
		MoveItems(num3);
		CurrentVelocityMoveDelta += num3;
		if (VelocityDirection > 0f)
		{
			if (num3 <= 0f)
			{
				EndVelocityMove();
			}
		}
		else if (VelocityDirection < 0f && num3 >= 0f)
		{
			EndVelocityMove();
		}
		if (num2 >= 1f)
		{
			if (Math.Abs(CurrentVelocityMoveDelta) < Math.Abs(value))
			{
				CurrentVelocityRunningTime -= deltaTime;
			}
			else
			{
				EndVelocityMove();
			}
		}
	}

	private void DoElasticMove(float deltaTime)
	{
		float value = GetMoveTypeOffset(EMoveType.Inertia).Value;
		float num = value / FullInertiaTime;
		CurrentRunningElasticTime += deltaTime;
		float num2 = CurrentRunningElasticTime / FullInertiaTime;
		num2 = ((num2 > 1f) ? 1f : num2);
		float num3 = num * GetCurveValue(InertiaCurve, num2) * deltaTime;
		if (Math.Abs(CurrentElasticMoveDelta + num3) > Math.Abs(value))
		{
			num3 = value - CurrentElasticMoveDelta;
		}
		MoveItems(num3);
		CurrentElasticMoveDelta += num3;
		if (num2 >= 1f && Math.Abs(CurrentElasticMoveDelta) < Math.Abs(value))
		{
			CurrentRunningElasticTime -= deltaTime;
		}
	}

	protected float GetCurveValue(UCurveFloat curve, float progress)
	{
		return curve.GetFloatValue(progress);
	}

	private void EndVelocityMove()
	{
		VelocityMoveState = false;
		InertiaState = false;
		TAttachItem item = FindAutoAttachItem();
		ScrollToItem(item);
	}

	public void ReloadView(int showItemNum, T[] data, int attachTo = 0)
	{
		DataLength = showItemNum;
		ReloadItems(showItemNum, data, attachTo);
	}

	public int GetShowItemNum()
	{
		return ShowItemNum;
	}

	public int GetDataLength()
	{
		return DataLength;
	}

	public void RefreshItems()
	{
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			Items[i].RefreshItem();
		}
	}

	public TAttachItem? FindNearestMiddleItem()
	{
		if (Items.Count == 0)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)28, "列表没有数据，找不到中间物体", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		TAttachItem result = Items[0];
		float num = 0f;
		num = Math.Abs(Items[0].GetCurrentPosition());
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			float num2 = 0f;
			num2 = Math.Abs(Items[i].GetCurrentPosition());
			if (num2 < num)
			{
				result = Items[i];
				num = num2;
			}
		}
		return result;
	}

	public List<TAttachItem> GetItems()
	{
		return Items;
	}

	protected TAttachItem? GetShowIndexItem(int showIndex)
	{
		TAttachItem result = null;
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			if (Items[i].GetCurrentShowItemIndex() == showIndex)
			{
				return Items[i];
			}
		}
		return result;
	}

	public TAttachItem? GetItemByShowIndex(int showItemIndex)
	{
		foreach (TAttachItem item in Items)
		{
			if (item.GetCurrentShowItemIndex() == showItemIndex)
			{
				return item;
			}
		}
		return null;
	}

	protected void ForceUnSelectItems()
	{
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			Items[i].ForceUnSelectItem();
		}
		CurrentSelectState = false;
	}

	public virtual void ScrollToItem(TAttachItem item, bool force = false)
	{
		if (!InertiaState || force)
		{
			float currentPosition = item.GetCurrentPosition();
			SetMoveTypeOffset(EMoveType.Inertia, 0f - currentPosition);
			ForceUnSelectItems();
			CurrentSelectItemIndex = item.GetCurrentShowItemIndex();
			if (force)
			{
				ForceSelectItemCache = item;
				return;
			}
			CurrentRunningElasticTime = 0f;
			InertiaState = true;
		}
	}

	private void MoveToShowIndexForce(int showItemIndex)
	{
		TAttachItem val = FindNearestMiddleItem();
		if (val != null)
		{
			int num = showItemIndex - val.GetCurrentShowItemIndex();
			float num2 = (float)GetAutoAttachMoveMinusOffsetDirection() * GetItemGapSize() * (float)num + val.GetCurrentPosition();
			SetMoveTypeOffset(EMoveType.Inertia, 0f - num2);
			float offset = RecalculateMoveOffset(0f - num2);
			MoveItems(offset, forceMove: true);
			InertiaState = false;
			VelocityMoveState = false;
		}
	}

	private void MoveToItemForce(TAttachItem item)
	{
		float currentPosition = item.GetCurrentPosition();
		SetMoveTypeOffset(EMoveType.Inertia, 0f - currentPosition);
		float offset = RecalculateMoveOffset(0f - currentPosition);
		MoveItems(offset, forceMove: true);
		InertiaState = false;
		VelocityMoveState = false;
	}

	public void AttachToNextItem(int direction)
	{
		TAttachItem val = FindNextDirectionItem(direction);
		if (val == null)
		{
			TAttachItem val2 = FindNearestMiddleItem();
			if (val2 != null)
			{
				AttachToIndex(val2.GetCurrentShowItemIndex());
			}
		}
		else
		{
			AttachToIndex(val.GetCurrentShowItemIndex());
		}
	}

	public void AttachToIndex(int showItemIndex, bool force = false)
	{
		if (InertiaState && !force)
		{
			return;
		}
		TAttachItem showIndexItem = GetShowIndexItem(showItemIndex);
		if (showIndexItem != null)
		{
			ScrollToItem(showIndexItem, force);
		}
		else
		{
			ForceUnSelectItems();
			CurrentSelectItemIndex = showItemIndex;
			TAttachItem val = FindNearestMiddleItem();
			if (val == null)
			{
				return;
			}
			if (!force)
			{
				int num = showItemIndex - val.GetCurrentShowItemIndex();
				float num2 = (float)GetAutoAttachMoveMinusOffsetDirection() * GetItemGapSize() * (float)num - val.GetCurrentPosition();
				SetMoveTypeOffset(EMoveType.Inertia, 0f - num2);
				CurrentRunningElasticTime = 0f;
				InertiaState = true;
			}
			else
			{
				ForceToItemIndex = showItemIndex;
			}
		}
		Tick(0f);
	}

	protected int GetAutoAttachMoveMinusOffsetDirection()
	{
		if (AttachDirection == EAttachDirection.Horizontal)
		{
			return 1;
		}
		return -1;
	}

	public int GetCurrentSelectIndex()
	{
		return CurrentSelectItemIndex;
	}

	public TAttachItem GetCurrentSelectItem()
	{
		return Items[CurrentSelectItemIndex];
	}

	public bool MovingState()
	{
		if (!DragState)
		{
			return InertiaState;
		}
		return true;
	}

	private void OnPointerDragCallback(ULGUIPointerEventData? eventData)
	{
		OnPointerDrag(eventData);
	}

	private void OnPointerDragEnd(ULGUIPointerEventData? eventData)
	{
		OnPointerEndDrag(eventData);
	}

	private void OnPointerBeginDrag(ULGUIPointerEventData? eventData)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		DragState = true;
		InertiaState = false;
		CheckInertiaSelectState = false;
		VelocityMoveState = false;
		BeginPlanePosition = ((eventData != null) ? new Nullable(eventData.GetWorldPointInPlane()) : ((Nullable)null));
		CurrentPlanePosition = ((eventData != null) ? new Nullable(eventData.GetWorldPointInPlane()) : ((Nullable)null));
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			Items[i].OnControllerDragStart();
		}
		DragBegin?.Invoke();
	}

	private void NavigateToPrev()
	{
		AttachToNextItem(-1);
	}

	private void NavigateToNext()
	{
		AttachToNextItem(1);
	}

	private void OnPointerScrollCallBack(ULGUIPointerEventData? eventData)
	{
		float? num = ((eventData != null) ? new float?(eventData.scrollAxisValue) : ((float?)null));
		if (num.HasValue && num != 0f)
		{
			int num2 = (int)((!(num > 0f)) ? (num - 0.5f) : (num + 0.5f)).Value;
			AttachToNextItem(-num2);
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		OnPointerDragDelay = 0;
		NeedDelayApplyCachePointerDragData = true;
		OnPointerDragCacheData = eventData;
		FVector worldPointInPlane = eventData.GetWorldPointInPlane();
		Nullable beginPlanePosition = BeginPlanePosition;
		if (beginPlanePosition.HasValue)
		{
			float num = GetVectorPositionByMoveDirection(worldPointInPlane) - GetVectorPositionByMoveDirection(beginPlanePosition.Value);
			if (num != 0f)
			{
				SetMoveTypeOffset(EMoveType.Inertia, num);
				float offset = RecalculateMoveOffset(num);
				MoveItems(offset);
				BeginPlanePosition = worldPointInPlane;
			}
		}
	}

	private void ApplyCachePointerDragData(ULGUIPointerEventData? eventData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentPlanePosition = eventData.GetWorldPointInPlane();
	}

	private void OnPointerEndDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			Items[i].OnControllerDragEnd();
		}
		DragState = false;
		CurrentRunningElasticTime = 0f;
		CurrentVelocityMoveDelta = 0f;
		CurrentElasticMoveDelta = 0f;
		if (SupportVelocity)
		{
			FVector worldPointInPlane = eventData.GetWorldPointInPlane();
			float num = 0f;
			if (CurrentPlanePosition.HasValue)
			{
				num = (GetVectorPositionByMoveDirection(worldPointInPlane) - GetVectorPositionByMoveDirection(CurrentPlanePosition.Value)) * MoveMultiFactor;
			}
			if (Math.Abs(num) < MinusVelocityMoveDistance)
			{
				TAttachItem val = FindAutoAttachItem();
				AttachToIndex(val.GetCurrentShowItemIndex());
				return;
			}
			if (PageLimitState && Math.Abs(num) > GetItemGapSize())
			{
				int direction = ((!(num > 0f)) ? 1 : (-1));
				AttachToNextItem(direction);
				return;
			}
			VelocityMoveState = true;
			SetMoveTypeOffset(EMoveType.Velocity, num);
			VelocityDirection = ((num > 0f) ? 1 : (-1));
			CurrentVelocityRunningTime = 0f;
		}
		else
		{
			TAttachItem val2 = FindAutoAttachItem();
			AttachToIndex(val2.GetCurrentShowItemIndex());
		}
	}

	private float GetVectorPositionByMoveDirection(FVector vector)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (AttachDirection == EAttachDirection.Horizontal)
		{
			return vector.X;
		}
		return vector.Z;
	}

	protected float? GetMoveTypeOffset(EMoveType type)
	{
		if (!CurrentMoveOffsetMap.TryGetValue(type, out var value))
		{
			return null;
		}
		return value;
	}

	protected void SetMoveTypeOffset(EMoveType type, float offset)
	{
		CurrentMoveOffsetMap[type] = offset;
		if (type == EMoveType.Inertia)
		{
			CurrentElasticMoveDelta = 0f;
		}
	}

	private void MoveItems(float offset, bool forceMove = false)
	{
		float num = 99999f;
		int? num2 = null;
		int count = Items.Count;
		for (int i = 0; i < count; i++)
		{
			TAttachItem val = Items[i];
			val.MoveItem(offset);
			if (((!CurrentSelectState && SelectItemModel == EAttachMode.OnMoving) | forceMove) && val.GetCurrentShowItemIndex() == CurrentSelectItemIndex && !val.GetSelectedState())
			{
				val.Select();
				CurrentSelectState = true;
			}
			float num3 = Math.Abs(val.GetCurrentMovePercentage() - 0.5f);
			if (num3 < num)
			{
				num = num3;
				num2 = val.GetItemIndex();
			}
		}
		if (CurrentMiddleIndex != num2)
		{
			CurrentMiddleIndex = num2;
			if (!forceMove)
			{
				AudioSystem.Instance.PostEvent(AudioEvent);
			}
		}
		if (SelectItemModel == EAttachMode.OnMovingNearest && !forceMove)
		{
			TAttachItem val2 = FindAutoAttachItem();
			if (val2 != null && !val2.GetSelectedState())
			{
				ForceUnSelectItems();
				CurrentSelectItemIndex = val2.GetCurrentShowItemIndex();
				val2.Select();
				CurrentSelectState = true;
			}
		}
		MoveItemsCallback?.Invoke();
	}

	public abstract TAttachItem FindAutoAttachItem();

	protected abstract float RecalculateMoveOffset(float offset);

	protected abstract void ReloadItems(int showItemNum, T[] data, int attachTo = 0);

	public abstract bool GetIfCircle();

	protected abstract TAttachItem? FindNextDirectionItem(int direction);

	public void Clear()
	{
		foreach (TAttachItem item in Items)
		{
			item.Destroy();
		}
		Items = new List<TAttachItem>();
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}
}
