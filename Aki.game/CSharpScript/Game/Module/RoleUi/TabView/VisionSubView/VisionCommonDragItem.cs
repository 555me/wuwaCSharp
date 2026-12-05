using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

public class VisionCommonDragItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTickDoCeaseAnimation_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float currentProgress;

		public VisionCommonDragItem _003C_003E4__this;

		private double _003ClerpX_003E5__2;

		private Awaiter<double> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionCommonDragItem visionCommonDragItem = _003C_003E4__this;
			try
			{
				Awaiter<double> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011d;
					}
					val = PhantomBattleController.Instance.GetProgressCurveValue(currentProgress, visionCommonDragItem.AnimationStartPos.X, visionCommonDragItem.CurrentAnimationTargetPos.X).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<double>, _003CTickDoCeaseAnimation_003Ed__121>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				double result = val.GetResult();
				_003ClerpX_003E5__2 = result;
				val = PhantomBattleController.Instance.GetProgressCurveValue(currentProgress, visionCommonDragItem.AnimationStartPos.Y, visionCommonDragItem.CurrentAnimationTargetPos.Y).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<double>, _003CTickDoCeaseAnimation_003Ed__121>(ref val, ref this);
					return;
				}
				goto IL_011d;
				IL_011d:
				double result2 = val.GetResult();
				if (visionCommonDragItem.CeaseState && visionCommonDragItem.MovingState)
				{
					UUIItem? dragItem = visionCommonDragItem.DragItem;
					FVector val2 = new FVector((float)_003ClerpX_003E5__2, (float)result2, 0f);
					dragItem.SetLGUISpaceAbsolutePosition(ref val2);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	private const int CLICKTIME = 300;

	private const int CLICKCALLGAP = 1;

	private const int MOVEPARENTDELAYTIME = 1;

	private const int HEIGHTCANVASSORT = 100;

	public CustomPromise<bool>? CeaseAnimationPromise;

	private readonly UUIDraggableComponent? DragComponent;

	private readonly int Index = -1;

	private Action<int>? OnPointerDownCallBack;

	private Action<int>? OnPointerUpCallBack;

	private Action<int>? OnOverlayCallBack;

	private Action<int>? OnUnOverlayCallBack;

	private Action<int, PhantomBattleData>? OnEndDragWhenOnScrollViewCallBack;

	private Action<int>? OnMoveToScrollViewCallBack;

	private Action<int>? OnRemoveFromScrollViewCallBack;

	private Action<int>? ClickFunction;

	private Action<int>? ClickFailFunction;

	private Action<int>? OnBeginDragFunction;

	private Action<int>? OnDragAnimationStartFunction;

	private Action<int>? OnDragAnimationEndFunction;

	private Action<VisionCommonDragItem, List<VisionCommonDragItem>, bool>? OnDragEndFunction;

	private ULGUIPointerEventData? CurrentMoveData;

	private bool CurrentClickState;

	private float CurrentRunningTime;

	private bool IfDragMove;

	private bool PlayDragSequenceState;

	private int CurrentTick = -1;

	private bool IfBeginDrag;

	private int CurrentCheckFingerTick = -1;

	private double LastClickTime;

	private readonly Vector StaticBeginVector = Vector.Create();

	private List<VisionCommonDragItem>? CheckList;

	private float SourceWidth;

	private float SourceHeight;

	private readonly Vector2D BounceX = new Vector2D(0.0, 0.0);

	private readonly Vector2D BounceY = new Vector2D(0.0, 0.0);

	private List<VisionCommonDragItem> CurrentStaying = new List<VisionCommonDragItem>();

	private bool CeaseFailAnimationState;

	private bool DragState;

	private readonly LevelSequencePlayer? LevelSequencePlayer;

	private int MoveParentDelay;

	private PhantomDataBase? CurrentData;

	private Vector2D? StartPosition;

	private Vector2D? AnimationTargetPosition;

	private readonly UUIItem? MovingParent;

	private readonly UUIItem? NormalParent;

	private readonly Nullable StretchVector;

	private readonly UUIItem? DragItem;

	private readonly UUIItem? DragParent;

	private readonly Vector2D ScrollViewBounceX = new Vector2D(0.0, 0.0);

	private readonly Vector2D ScrollViewBounceY = new Vector2D(0.0, 0.0);

	private bool IfStayInScrollView;

	private readonly Vector2D CurrentAnimationTargetPos = new Vector2D(0.0, 0.0);

	private bool CeaseState;

	private readonly Vector2D AnimationStartPos = new Vector2D(0.0, 0.0);

	private bool MovingState;

	private readonly ULGUICanvas? Canvas;

	private bool IsTrailRole;

	public VisionCommonDragItem(UUIItem normalParent, UUIDraggableComponent dragComponent, UUIItem dragParent, EPhantomItemIndex index)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		StretchVector = new FVector2D(0f, 0f);
		NormalParent = normalParent;
		DragComponent = dragComponent;
		Index = (int)index;
		MovingParent = ((ULGUIBehaviour)dragComponent).RootUIComp.Get().GetParentAsUIItem();
		DragParent = dragParent;
		dragComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
		dragComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointUp);
		dragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
		dragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		dragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnd);
		UActorComponent componentByClass = ((UActorComponent)dragComponent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		LevelSequencePlayer = new LevelSequencePlayer(DragItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null));
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
		UActorComponent componentByClass2 = ((UActorComponent)dragComponent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		Canvas = (ULGUICanvas?)(object)((componentByClass2 is ULGUICanvas) ? componentByClass2 : null);
	}

	public UUIItem GetNormalParent()
	{
		return NormalParent;
	}

	public void SetActive(bool state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent? dragComponent = DragComponent;
		if (dragComponent != null)
		{
			((ULGUIBehaviour)dragComponent).RootUIComp.Get().SetUIActive(state);
		}
	}

	public void SetScrollViewItem(UUIItem scrollView)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = new Vector2D(0.5, 0.5).ToUeVector2D(false);
		FVector lGUISpaceAbsolutePositionByPivot = scrollView.GetLGUISpaceAbsolutePositionByPivot(ref val);
		float num = scrollView.Width / 2f;
		float num2 = lGUISpaceAbsolutePositionByPivot.X - num;
		float num3 = lGUISpaceAbsolutePositionByPivot.X + num;
		ScrollViewBounceX.X = num2;
		ScrollViewBounceX.Y = num3;
		num = scrollView.Height / 2f;
		float num4 = lGUISpaceAbsolutePositionByPivot.Y - num;
		float num5 = lGUISpaceAbsolutePositionByPivot.Y + num;
		ScrollViewBounceY.X = num4;
		ScrollViewBounceY.Y = num5;
	}

	public void Refresh(PhantomDataBase? data, bool isTrialRole)
	{
		CurrentData = data;
		IsTrailRole = isTrialRole;
	}

	public void StartClickCheckTimer()
	{
		ClearFingerTick();
		Ticker val = TickSystem.Instance.Add((Action<float>)((float _) =>
		{
			if (GetCurrentFingerNum() == 0)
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

	public Vector2D? GetAnimationTargetPos()
	{
		return AnimationTargetPosition;
	}

	public void SetDragItemHierarchyMax()
	{
		DragItem.SetAsLastHierarchy();
		Canvas.SetSortOrder(101, true);
	}

	public PhantomDataBase? GetCurrentData()
	{
		return CurrentData;
	}

	public void CacheStartDragPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		FVector lGUISpaceAbsolutePosition = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetLGUISpaceAbsolutePosition();
		FVector lGUISpaceAbsolutePosition2 = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().GetLGUISpaceAbsolutePosition();
		StartPosition = new Vector2D((double)lGUISpaceAbsolutePosition2.X, (double)lGUISpaceAbsolutePosition2.Y);
		AnimationTargetPosition = new Vector2D((double)lGUISpaceAbsolutePosition.X, (double)lGUISpaceAbsolutePosition.Y);
	}

	private void BackDragItemToNormalParent()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorAlign((UIAnchorHorizontalAlign)4, (UIAnchorVerticalAlign)4);
		FVector uIItemScale = new FVector(1f, 1f, 1f);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetUIItemScale(uIItemScale);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetHorizontalStretch(StretchVector.Value);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetVerticalStretch(StretchVector.Value);
		Canvas.SetSortOrder(0, true);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetBubbleUpToParent(true);
	}

	public void StartDragState()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		CacheStartDragPosition();
		DragState = true;
		IfStayInScrollView = false;
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		SourceWidth = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().Width;
		SourceHeight = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().Height;
		MoveParentDelay = 0;
		Canvas.SetSortOrder(100, true);
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetBubbleUpToParent(false);
	}

	public void ResetPosition()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer.StopSequenceByKey("Drag", needEvent: false, toLastFrame: true);
		if (CeaseFailAnimationState)
		{
			TryDoCeaseFailSequence();
		}
		CeaseFailAnimationState = false;
		if (DragState)
		{
			BackDragItemToNormalParent();
			if (StartPosition != null)
			{
				((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorOffset(StretchVector.Value);
			}
			DragState = false;
		}
	}

	public void SetToTargetParentAndSetStretch(UUIItem? targetItem)
	{
	}

	public void SetToNormalParent()
	{
		SetToTargetParentAndSetStretch(MovingParent);
	}

	public void SetDragSuccessCallBack(Action<VisionCommonDragItem, List<VisionCommonDragItem>, bool> onFunction)
	{
		OnDragEndFunction = onFunction;
	}

	public void SetMoveToScrollViewCallBack(Action<int> callBack)
	{
		OnMoveToScrollViewCallBack = callBack;
	}

	public void SetRemoveFromScrollViewCallBack(Action<int> callBack)
	{
		OnRemoveFromScrollViewCallBack = callBack;
	}

	public void SetEndDragWhenOnScrollViewCallBack(Action<int, PhantomBattleData> callBack)
	{
		OnEndDragWhenOnScrollViewCallBack = callBack;
	}

	public void SetOnUnOverlayCallBack(Action<int> callBack)
	{
		OnUnOverlayCallBack = callBack;
	}

	public void SetOnOverlayCallBack(Action<int> callBack)
	{
		OnOverlayCallBack = callBack;
	}

	public void SetPointerDownCallBack(Action<int> dragEvent)
	{
		OnPointerDownCallBack = dragEvent;
	}

	public void SetPointerUpCallBack(Action<int> dragEvent)
	{
		OnPointerUpCallBack = dragEvent;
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

	public void SetDragCheckItem(List<VisionCommonDragItem> itemList)
	{
		CheckList = itemList;
	}

	public int GetCurrentIndex()
	{
		return Index;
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

	public void ClearStayingItem()
	{
		CurrentStaying.Clear();
	}

	public List<VisionCommonDragItem> GetStayingItem()
	{
		return CurrentStaying;
	}

	public void SetItemToPointerPosition()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (DragState)
		{
			Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
			Vector2D val = Vector2D.Create((double)pointerEventDataPosition.Value.X, (double)pointerEventDataPosition.Value.Y);
			ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
			FVector2D val2 = val.ToUeVector2D(false);
			val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
			float num = PhantomBattleConfig.Instance.GetVisionScrollerOffsetX() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetXDir();
			float num2 = PhantomBattleConfig.Instance.GetVisionScrollerOffsetY() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetYDir();
			double num3 = val.X + (double)num;
			double num4 = val.Y + (double)num2;
			if (StaticBeginVector.X != num3 || StaticBeginVector.Y != num4)
			{
				StaticBeginVector.X = num3;
				StaticBeginVector.Y = num4;
				UUIItem val3 = ((ULGUIBehaviour)DragComponent).RootUIComp.Get();
				FVector val4 = new FVector((float)num3, (float)num4, 0f);
				val3.SetLGUISpaceAbsolutePosition(ref val4);
			}
		}
	}

	private void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		if (PhantomBattleModel.Instance.CheckIfCanDrag() && !DragState)
		{
			PhantomBattleModel.Instance.SetCurrentDragIndex(Index);
			CurrentClickState = false;
			CurrentRunningTime = 0f;
			PlayDragSequenceState = false;
			IfDragMove = false;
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

	private void OnPointUp(ULGUIPointerEventData? eventData)
	{
		ClearTick();
		ClearFingerTick();
		if (!PhantomBattleModel.Instance.CheckIfCurrentDragIndex(Index))
		{
			return;
		}
		PhantomBattleModel.Instance.ClearCurrentDragIndex();
		OnPointerUpCallBack?.Invoke(Index);
		if (IsTrailRole)
		{
			if (CheckInClickGap())
			{
				TryDoClick(force: true);
			}
			else
			{
				TryDoClick();
			}
			return;
		}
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

	private void ClearFingerTick()
	{
		if (CurrentCheckFingerTick != -1)
		{
			TickSystem.Instance.Remove(CurrentCheckFingerTick);
			CurrentCheckFingerTick = -1;
		}
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		if (!IsTrailRole && PhantomBattleModel.Instance.CheckIfCurrentDragIndex(Index) && CurrentData != null)
		{
			CurrentMoveData = eventData;
			if (!(CurrentRunningTime < 300f))
			{
				TickCheckDrag();
			}
		}
	}

	private void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		if (!IsTrailRole && PhantomBattleModel.Instance.CheckIfCurrentDragIndex(Index))
		{
			if (CurrentData == null)
			{
				PhantomBattleModel.Instance.ClearCurrentDragIndex();
				return;
			}
			CurrentStaying.Clear();
			IfDragMove = true;
			IfBeginDrag = true;
		}
	}

	private void OnDragEnd(ULGUIPointerEventData? eventData)
	{
		if (IsTrailRole || CurrentData == null)
		{
			return;
		}
		if (IfDragMove)
		{
			if (CurrentRunningTime < 300f)
			{
				TryDoClick();
			}
			else if (!IfStayInScrollView)
			{
				OnDragEndFunction?.Invoke(this, CurrentStaying, IfStayInScrollView);
			}
			IfDragMove = false;
		}
		if (IfStayInScrollView)
		{
			IfStayInScrollView = false;
			CeaseFailAnimationState = false;
			OnEndDragWhenOnScrollViewCallBack?.Invoke(GetCurrentIndex(), CurrentData as PhantomBattleData);
		}
	}

	public bool CheckAndGetCurrentClickState()
	{
		return CurrentClickState;
	}

	private void ClearTick()
	{
		if (CurrentTick != -1)
		{
			TickSystem.Instance.Remove(CurrentTick);
			CurrentTick = -1;
		}
	}

	public void CancelDrag()
	{
		ClearTick();
		ClearFingerTick();
		IfDragMove = false;
		IfBeginDrag = false;
		IfStayInScrollView = false;
		CurrentStaying.Clear();
		CeaseState = false;
		MovingState = false;
		CeaseFailAnimationState = false;
		CeaseAnimationPromise?.SetResult(true);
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

	private void FinishSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Cease")
		{
			CeaseAnimationPromise.SetResult(true);
			OnDragAnimationEndFunction?.Invoke(GetCurrentIndex());
		}
	}

	public void DoCeaseSequence()
	{
		CeaseFailAnimationState = false;
		CeaseAnimationPromise = new CustomPromise<bool>();
		LevelSequencePlayer.PlayLevelSequenceByName("Cease");
	}

	public CustomPromise<bool>? GetCeaseAnimationPromise()
	{
		return CeaseAnimationPromise;
	}

	private void TryDoCeaseFailSequence()
	{
		if (CeaseFailAnimationState)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Fail");
			OnDragAnimationEndFunction?.Invoke(GetCurrentIndex());
		}
	}

	private void DoDragSequence()
	{
		if (!IsTrailRole)
		{
			TickCheckDrag();
			LevelSequencePlayer.PlayLevelSequenceByName("Drag");
			CeaseFailAnimationState = true;
			OnDragAnimationStartFunction?.Invoke(GetCurrentIndex());
		}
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

	private bool TryDoClick(bool force = false)
	{
		if (CheckIsBlockedByOther())
		{
			CurrentClickState = false;
			return false;
		}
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

	private bool CheckIsBlockedByOther()
	{
		UUIItem nowHitComponent = LguiEventSystemManager.Instance.GetNowHitComponent();
		if (nowHitComponent == null)
		{
			return false;
		}
		if (nowHitComponent == DragItem || nowHitComponent == DragParent)
		{
			return false;
		}
		return true;
	}

	private bool CheckInClickGap()
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		return TimeUtil.Instance.GetServerTime() - LastClickTime > 1.0;
	}

	private bool CheckInClickableTime()
	{
		if (CurrentRunningTime < 300f)
		{
			return CheckInClickGap();
		}
		return false;
	}

	private void CheckOnDrag()
	{
		List<VisionCommonDragItem> list = new List<VisionCommonDragItem>();
		if (CheckList != null)
		{
			foreach (VisionCommonDragItem check in CheckList)
			{
				if (!check.CheckIfSelfItem(Index) && check.CheckOverlap(GetBounceX(), GetBounceY()))
				{
					list.Add(check);
				}
			}
		}
		foreach (VisionCommonDragItem item in CurrentStaying)
		{
			if (!list.Contains(item))
			{
				item.OnUnOverlay();
			}
		}
		foreach (VisionCommonDragItem item2 in list)
		{
			if (!CurrentStaying.Contains(item2))
			{
				item2.OnOverlay();
			}
		}
		CurrentStaying = list;
		if (ScrollViewBounceX.X == 0.0)
		{
			return;
		}
		if (CheckOverlap(ScrollViewBounceX, ScrollViewBounceY))
		{
			if (!IfStayInScrollView)
			{
				OnMoveToScrollViewCallBack?.Invoke(GetCurrentIndex());
				IfStayInScrollView = true;
			}
		}
		else if (IfStayInScrollView)
		{
			OnRemoveFromScrollViewCallBack?.Invoke(GetCurrentIndex());
			IfStayInScrollView = false;
		}
	}

	public bool CheckIfSelfItem(int index)
	{
		return index == Index;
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

	private void OnUnOverlay()
	{
		OnUnOverlayCallBack?.Invoke(GetCurrentIndex());
	}

	private void OnOverlay()
	{
		OnOverlayCallBack?.Invoke(GetCurrentIndex());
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

	public static int GetOverlapIndex(VisionCommonDragItem self, List<VisionCommonDragItem> targets)
	{
		int count = targets.Count;
		(float, float) middlePosition = self.GetMiddlePosition();
		int currentIndex = targets[0].GetCurrentIndex();
		(float, float) middlePosition2 = targets[0].GetMiddlePosition();
		float num = middlePosition.Item1 * middlePosition.Item1;
		float num2 = middlePosition.Item2 * middlePosition.Item2;
		float num3 = Math.Abs(num - middlePosition2.Item1 * middlePosition2.Item1);
		float num4 = Math.Abs(num2 - middlePosition2.Item2 * middlePosition2.Item2);
		float num5 = num3 + num4;
		for (int i = 0; i < count; i++)
		{
			middlePosition2 = targets[i].GetMiddlePosition();
			float num6 = Math.Abs(num - middlePosition2.Item1 * middlePosition2.Item1);
			num4 = Math.Abs(num2 - middlePosition2.Item2 * middlePosition2.Item2);
			float num7 = num6 + num4;
			if (num5 > num7)
			{
				num5 = num7;
				currentIndex = targets[i].GetCurrentIndex();
			}
		}
		return currentIndex;
	}

	public void SetDragComponentToTargetPositionParam(Vector2D targetVec)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		CeaseState = true;
		CurrentAnimationTargetPos.X = targetVec.X;
		CurrentAnimationTargetPos.Y = targetVec.Y;
		FVector lGUISpaceAbsolutePosition = DragItem.GetLGUISpaceAbsolutePosition();
		AnimationStartPos.X = lGUISpaceAbsolutePosition.X;
		AnimationStartPos.Y = lGUISpaceAbsolutePosition.Y;
	}

	[AsyncStateMachine(typeof(_003CTickDoCeaseAnimation_003Ed__121))]
	public UniTask TickDoCeaseAnimation(float currentProgress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTickDoCeaseAnimation_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.currentProgress = currentProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTickDoCeaseAnimation_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetMovingState(bool state)
	{
		MovingState = state;
	}
}
