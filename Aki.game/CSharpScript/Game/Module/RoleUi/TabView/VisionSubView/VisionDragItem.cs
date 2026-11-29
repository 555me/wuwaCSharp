using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

public class VisionDragItem : UiPanelBase
{
	private const int CLICKTIME = 300;

	private const int CLICKCALLGAP = 1;

	private const int MOVEPARENTDELAYTIME = 1;

	public CustomPromise<bool>? CeaseAnimationPromise;

	private readonly UUIDraggableComponent? DragComponent;

	private readonly UUISprite? BgSprite;

	private readonly UUITexture? MiddleTexture;

	private readonly int Index = -1;

	private PhantomDataBase? CurrentData;

	private Action<int>? OnPointerDownCallBack;

	public Action? OnOverlayCallBack;

	public Action? OnUnOverlayCallBack;

	protected Action<int>? ClickFunction;

	protected Action<int>? ClickFailFunction;

	private Action<int>? OnBeginDragFunction;

	private readonly Vector2D BounceX = new Vector2D(0.0, 0.0);

	private readonly Vector2D BounceY = new Vector2D(0.0, 0.0);

	private readonly LevelSequencePlayer? LevelSequencePlayer;

	private Vector2D? StartPosition;

	private UUIItem? DraggingParent;

	private Vector2D? AnimationTargetPosition;

	private int CurrentTick = -1;

	private int CurrentCheckFingerTick = -1;

	private ULGUIPointerEventData? CurrentMoveData;

	private List<VisionDragItem> CurrentStaying = new List<VisionDragItem>();

	private float CurrentRunningTime;

	private List<VisionDragItem>? CheckList;

	private Action<VisionDragItem, List<VisionDragItem>>? OnDragEndFunction;

	private Action<int>? OnDragAnimationStartFunction;

	private Action<int>? OnDragAnimationEndFunction;

	private readonly UUIItem? NormalParent;

	private readonly Vector StaticBeginVector = Vector.Create();

	private readonly Vector OnDragStartVector = Vector.Create();

	private readonly UUIItem? DragItem;

	private bool DragState;

	private bool IfDragMove;

	private bool CurrentClickState;

	private double LastClickTime;

	private bool PlayDragSequenceState;

	private bool CeaseFailAnimationState;

	private readonly Nullable StretchVector;

	private readonly UUIItem? SourceItem;

	private readonly float SourceWidth;

	private readonly float SourceHeight;

	private int MoveParentDelay;

	private bool IfBeginDrag;

	public VisionDragItem(UUIItem uiItem, UUIDraggableComponent dragComponent, UUISprite bgSprite, UUITexture middleTexture, EPhantomItemIndex index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		DragComponent = dragComponent;
		UActorComponent componentByClass = ((UActorComponent)dragComponent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		DragItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
		BgSprite = bgSprite;
		MiddleTexture = middleTexture;
		Index = (int)index;
		NormalParent = uiItem;
		LevelSequencePlayer = new LevelSequencePlayer(DragItem);
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
		SourceItem = uiItem;
		StretchVector = Vector2D.Create(0.0, 0.0).ToUeVector2D(false);
		SourceWidth = uiItem.Width;
		SourceHeight = uiItem.Width;
	}

	public void Init()
	{
		CreateThenShowByActor(((UActorComponent)SourceItem).GetOwner());
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Cease")
		{
			CeaseAnimationPromise.SetResult(true);
			OnDragAnimationEndFunction?.Invoke(GetCurrentIndex());
		}
	}

	public void SetDragItemHierarchyMax()
	{
		GetDragRoot().SetAsLastHierarchy();
	}

	public UUIItem? GetDragRoot()
	{
		return DragItem;
	}

	public void SetDragCheckItem(List<VisionDragItem> itemList)
	{
		CheckList = itemList;
	}

	public void SetDraggingParent(UUIItem item)
	{
		DraggingParent = item;
	}

	public void SetOnDragAnimationStartFunction(Action<int> onFunction)
	{
		OnDragAnimationStartFunction = onFunction;
	}

	public void SetOnDragAnimationEndFunction(Action<int> onFunction)
	{
		OnDragAnimationEndFunction = onFunction;
	}

	public void SetOnClickCallBack(Action<int> onFunction)
	{
		ClickFunction = onFunction;
	}

	public void SetOnClickFailCallBack(Action<int> onFunction)
	{
		ClickFailFunction = onFunction;
	}

	public void SetOnBeginDragCall(Action<int> onFunction)
	{
		OnBeginDragFunction = onFunction;
	}

	private bool TryDoClick(bool force = false)
	{
		if (force || CheckInClickableTime())
		{
			ClickFunction?.Invoke(Index);
			LastClickTime = TimeUtil.Instance.GetServerTime();
			CurrentClickState = true;
			return true;
		}
		CurrentClickState = false;
		ClickFailFunction?.Invoke(Index);
		return false;
	}

	public bool CheckAndGetCurrentClickState()
	{
		return CurrentClickState;
	}

	public void SetDragSuccessCallBack(Action<VisionDragItem, List<VisionDragItem>> onFunction)
	{
		OnDragEndFunction = onFunction;
	}

	public Vector2D? GetAnimationTargetPos()
	{
		return AnimationTargetPosition;
	}

	public void ClearStayingItem()
	{
		CurrentStaying.Clear();
	}

	public List<VisionDragItem> GetStayingItem()
	{
		return CurrentStaying;
	}

	public void DoDragSequence()
	{
		TickCheckDrag();
		LevelSequencePlayer.PlayLevelSequenceByName("Drag");
		CeaseFailAnimationState = true;
		OnDragAnimationStartFunction?.Invoke(GetCurrentIndex());
	}

	public void DoCeaseSequence()
	{
		CeaseFailAnimationState = false;
		CeaseAnimationPromise = new CustomPromise<bool>();
		LevelSequencePlayer.PlayLevelSequenceByName("Cease");
	}

	private void TryDoCeaseFailSequence()
	{
		if (CeaseFailAnimationState)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Fail");
			OnDragAnimationEndFunction?.Invoke(GetCurrentIndex());
		}
	}

	public void ResetPositionThenStartDragState()
	{
		ResetPosition();
		StartDragState();
	}

	public void CacheStartDragPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		FVector lGUISpaceAbsolutePosition = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetLGUISpaceAbsolutePosition();
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetUIParent(DraggingParent, true);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetLGUISpaceAbsolutePosition(ref lGUISpaceAbsolutePosition);
		FVector lGUISpaceAbsolutePosition2 = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetLGUISpaceAbsolutePosition();
		StartPosition = new Vector2D((double)lGUISpaceAbsolutePosition2.X, (double)lGUISpaceAbsolutePosition2.Y);
		AnimationTargetPosition = new Vector2D((double)lGUISpaceAbsolutePosition.X, (double)lGUISpaceAbsolutePosition.Y);
		BackDragItemToNormalParent();
		FVector uIItemScale = new FVector(1f, 1f, 1f);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetUIItemScale(uIItemScale);
	}

	public void StartDragState()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		DragState = true;
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		FVector lGUISpaceAbsolutePosition = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetLGUISpaceAbsolutePosition();
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetUIParent(DraggingParent, true);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetLGUISpaceAbsolutePosition(ref lGUISpaceAbsolutePosition);
		MoveParentDelay = 0;
	}

	public void SetItemToSourceSize()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetWidth(SourceWidth);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetHeight(SourceHeight);
	}

	public void StartClickCheckTimer()
	{
		ClearFingerTick();
		Ticker val = TickSystem.Instance.Add((Action<float>)((float _) =>
		{
			if (GetCurrentFinger() == 0)
			{
				OnPointUp(null);
				ClearFingerTick();
			}
		}), "DragTick", (ETickingGroup)0, true, 0, true);
		if (val != null)
		{
			CurrentCheckFingerTick = val.Id;
		}
	}

	public void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomBattleModel.Instance.CheckIfCurrentDragIndex(Index))
		{
			OnDragStartVector.X = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetAnchorOffsetX();
			OnDragStartVector.Y = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetAnchorOffsetY();
			CurrentStaying.Clear();
			IfDragMove = true;
			OnBeginDrag();
		}
	}

	public void SetPointerDownCallBack(Action<int> dragEvent)
	{
		OnPointerDownCallBack = dragEvent;
	}

	public void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		if (PhantomBattleModel.Instance.CheckIfCanDrag())
		{
			if (PhantomBattleModel.Instance.CheckIfCanDrag())
			{
				PhantomBattleModel.Instance.SetCurrentDragIndex(Index);
			}
			CurrentClickState = false;
			CurrentRunningTime = 0f;
			PlayDragSequenceState = false;
			IfDragMove = false;
			CeaseAnimationPromise = null;
			CurrentMoveData = null;
			IfBeginDrag = false;
			Ticker val = TickSystem.Instance.Add((Action<float>)((float _) =>
			{
				CheckTimeForDoDrag();
				CurrentRunningTime += Time.Instance.DeltaTime;
			}), "DragTick", (ETickingGroup)0, true, 0, true);
			if (val != null)
			{
				CurrentTick = val.Id;
			}
			if (CurrentData != null)
			{
				OnPointerDownCallBack?.Invoke(GetCurrentIndex());
			}
		}
	}

	private int GetCurrentFingerNum()
	{
		bool flag = LguiEventSystemManager.Instance.IsPressComponentIsValid(0);
		bool flag2 = LguiEventSystemManager.Instance.IsPressComponentIsValid(1);
		int num = 0;
		if (flag)
		{
			num++;
		}
		if (flag2)
		{
			num++;
		}
		return num;
	}

	private void CheckTimeForDoDrag()
	{
		if (GetCurrentFingerNum() >= 2 || GetCurrentFingerNum() == 0)
		{
			ClearTick();
		}
		else
		{
			if (!(CurrentRunningTime >= 300f))
			{
				return;
			}
			ClearTick();
			if (CurrentData != null)
			{
				if (!PlayDragSequenceState)
				{
					DoDragSequence();
					PlayDragSequenceState = true;
				}
				if (OnBeginDragFunction != null)
				{
					OnBeginDragFunction(Index);
				}
				if (CurrentMoveData != null)
				{
					OnDrag(CurrentMoveData);
				}
			}
		}
	}

	private int GetCurrentFinger()
	{
		bool flag = LguiEventSystemManager.Instance.IsPressComponentIsValid(0);
		bool flag2 = LguiEventSystemManager.Instance.IsPressComponentIsValid(1);
		int num = 0;
		if (flag)
		{
			num++;
		}
		if (flag2)
		{
			num++;
		}
		return num;
	}

	public void SetToTargetParentAndSetStretch(UUIItem? targetItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorAlign((UIAnchorHorizontalAlign)4, (UIAnchorVerticalAlign)4);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetUIParent(targetItem, true);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetVerticalStretch(StretchVector.Value);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetHorizontalStretch(StretchVector.Value);
	}

	public void SetToNormalParent()
	{
		SetToTargetParentAndSetStretch(NormalParent);
	}

	public void ResetPosition()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (CeaseFailAnimationState)
		{
			TryDoCeaseFailSequence();
		}
		CeaseFailAnimationState = false;
		if (DragState)
		{
			EndDragState();
			if (StartPosition != null)
			{
				((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorOffset(StretchVector.Value);
			}
			DragState = false;
		}
	}

	private void EndDragState()
	{
		BackDragItemToNormalParent();
	}

	private void BackDragItemToNormalParent()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorAlign((UIAnchorHorizontalAlign)4, (UIAnchorVerticalAlign)4);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetUIParent(NormalParent, true);
		FVector uIItemScale = new FVector(1f, 1f, 1f);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetUIItemScale(uIItemScale);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetHorizontalStretch(StretchVector.Value);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetVerticalStretch(StretchVector.Value);
	}

	public void OnPointUp(ULGUIPointerEventData? eventData)
	{
		ClearTick();
		ClearFingerTick();
		if (!PhantomBattleModel.Instance.CheckIfCurrentDragIndex(Index))
		{
			return;
		}
		PhantomBattleModel.Instance.ClearCurrentDragIndex();
		if (CurrentData == null)
		{
			if (CheckInClickableTime())
			{
				TryDoClick(force: true);
			}
			return;
		}
		_ = CurrentRunningTime;
		if (!IfBeginDrag)
		{
			TryDoClick();
		}
	}

	private bool CheckInClickableTime()
	{
		if (CurrentRunningTime < 300f)
		{
			return CheckInClickGap();
		}
		return false;
	}

	private bool CheckInClickGap()
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		return TimeUtil.Instance.GetServerTime() - LastClickTime > 1.0;
	}

	protected void OnBeginDrag()
	{
		IfBeginDrag = true;
	}

	private void ClearFingerTick()
	{
		if (CurrentCheckFingerTick != -1)
		{
			TickSystem.Instance.Remove(CurrentCheckFingerTick);
			CurrentCheckFingerTick = -1;
		}
	}

	private void ClearTick()
	{
		if (CurrentTick != -1)
		{
			TickSystem.Instance.Remove(CurrentTick);
			CurrentTick = -1;
		}
	}

	public void OnDragEnd(ULGUIPointerEventData? eventData)
	{
		if (CurrentData != null && IfDragMove)
		{
			if (CurrentRunningTime < 300f)
			{
				TryDoClick();
			}
			else
			{
				OnDragEndFunction?.Invoke(this, CurrentStaying);
			}
			IfDragMove = false;
		}
	}

	public void SetItemToPointerPosition()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (DragState)
		{
			FVector worldPointInPlane = LguiEventSystemManager.Instance.GetPointerEventData(0).GetWorldPointInPlane();
			float num = PhantomBattleConfig.Instance.GetVisionScrollerOffsetX() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetXDir();
			float num2 = PhantomBattleConfig.Instance.GetVisionScrollerOffsetY() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetYDir();
			float num3 = worldPointInPlane.X + num;
			float num4 = worldPointInPlane.Z + num2;
			if (StaticBeginVector.X != (double)num3 || StaticBeginVector.Y != (double)num4)
			{
				StaticBeginVector.X = num3;
				StaticBeginVector.Y = num4;
				((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorOffsetX((float)StaticBeginVector.X);
				((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorOffsetY((float)StaticBeginVector.Y);
			}
		}
	}

	public void TickCheckDrag()
	{
		if (MoveParentDelay <= 1)
		{
			MoveParentDelay++;
			return;
		}
		SetItemToPointerPosition();
		CheckOnDrag();
	}

	public (float, float) GetMiddlePosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return (((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetLGUISpaceCenterAbsolutePosition().X, ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetLGUISpaceCenterAbsolutePosition().Y);
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		if (PhantomBattleModel.Instance.CheckIfCurrentDragIndex(Index) && CurrentData != null)
		{
			CurrentMoveData = eventData;
			if (!(CurrentRunningTime < 300f))
			{
				TickCheckDrag();
			}
		}
	}

	private void CheckOnDrag()
	{
		List<VisionDragItem> list = new List<VisionDragItem>();
		if (CheckList != null)
		{
			foreach (VisionDragItem check in CheckList)
			{
				if (!check.CheckIfSelfItem(Index) && check.CheckOverlap(GetBounceX(), GetBounceY()))
				{
					list.Add(check);
				}
			}
		}
		foreach (VisionDragItem item in CurrentStaying)
		{
			if (!list.Contains(item))
			{
				item.OnUnOverlay();
			}
		}
		foreach (VisionDragItem item2 in list)
		{
			if (!CurrentStaying.Contains(item2))
			{
				item2.OnOverlay();
			}
		}
		CurrentStaying = list;
	}

	public bool CheckIfSelfItem(int index)
	{
		return index == Index;
	}

	public int GetCurrentIndex()
	{
		return Index;
	}

	public void Refresh(PhantomDataBase? data)
	{
		CurrentData = data;
		RefreshIcon(data);
		RefreshQuality(data);
	}

	public PhantomDataBase? GetCurrentData()
	{
		return CurrentData;
	}

	protected void OnUnOverlay()
	{
		OnUnOverlayCallBack?.Invoke();
	}

	protected void OnOverlay()
	{
		OnOverlayCallBack?.Invoke();
	}

	public bool CheckOverlap(Vector2D inX, Vector2D inY)
	{
		double x = inX.X;
		double y = inX.Y;
		double x2 = inY.X;
		double y2 = inY.Y;
		double x3 = GetBounceX().X;
		double y3 = GetBounceX().Y;
		double x4 = GetBounceY().X;
		double y4 = GetBounceY().Y;
		if (x < y3 && x3 < y && x2 < y4)
		{
			return x4 < y2;
		}
		return false;
	}

	private void RefreshIcon(PhantomDataBase? data)
	{
		((UUIItem)MiddleTexture).SetUIActive(data != null);
		if (data != null)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(data.GetConfigId(useSkin: true));
			SetTextureByPath(itemConfigData.IconMiddle, MiddleTexture, EUiViewName.VisionEquipmentView);
		}
	}

	private void RefreshQuality(PhantomDataBase? data)
	{
		((UUIItem)BgSprite).SetUIActive(data != null);
	}

	private Vector2D GetBounceX()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)DragComponent).RootUIComp.Get();
		float num = SourceWidth / 2f;
		float num2 = val.GetLGUISpaceCenterAbsolutePosition().X - num;
		float num3 = val.GetLGUISpaceCenterAbsolutePosition().X + num;
		BounceX.X = num2;
		BounceX.Y = num3;
		return BounceX;
	}

	private Vector2D GetBounceY()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)DragComponent).RootUIComp.Get();
		float num = SourceHeight / 2f;
		float num2 = val.GetLGUISpaceCenterAbsolutePosition().Y - num;
		float num3 = val.GetLGUISpaceCenterAbsolutePosition().Y + num;
		BounceY.X = num2;
		BounceY.Y = num3;
		return BounceY;
	}
}
