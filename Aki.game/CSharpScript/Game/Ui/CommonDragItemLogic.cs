using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class CommonDragItemLogic<TItem, TData> where TItem : CommonDragLogicDataItem<TData> where TData : class
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTickDoCeaseAnimation_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float currentProgress;

		public CommonDragItemLogic<TItem, TData> _003C_003E4__this;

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
			CommonDragItemLogic<TItem, TData> commonDragItemLogic = _003C_003E4__this;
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
					val = PhantomBattleController.Instance.GetProgressCurveValue(currentProgress, commonDragItemLogic.AnimationStartPos.X, commonDragItemLogic.CurrentAnimationTargetPos.X).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<double>, _003CTickDoCeaseAnimation_003Ed__102>(ref val, ref this);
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
				val = PhantomBattleController.Instance.GetProgressCurveValue(currentProgress, commonDragItemLogic.AnimationStartPos.Y, commonDragItemLogic.CurrentAnimationTargetPos.Y).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<double>, _003CTickDoCeaseAnimation_003Ed__102>(ref val, ref this);
					return;
				}
				goto IL_011d;
				IL_011d:
				double result2 = val.GetResult();
				if (commonDragItemLogic.CeaseState && commonDragItemLogic.MovingState)
				{
					UUIItem? dragItem = commonDragItemLogic.DragItem;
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

	public CustomPromise<bool>? CeaseAnimationPromise;

	private readonly TItem? Delegate;

	private readonly UUIDraggableComponent? DragComponent;

	private readonly int Index = -1;

	protected Action<int>? OnPointerDownCallBack;

	protected Action<int, TData>? OnEndDragWhenOnScrollViewCallBack;

	protected Action<int>? OnMoveToScrollViewCallBack;

	protected Action<int>? OnRemoveFromScrollViewCallBack;

	protected Action<int>? ClickFunction;

	protected Action<int>? ClickFailFunction;

	protected Action<int>? OnBeginDragFunction;

	protected Action<int>? OnDragAnimationStartFunction;

	protected Action<int>? OnDragAnimationEndFunction;

	protected Action<TItem, TItem?, bool>? OnDragEndFunction;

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

	protected List<TItem>? CheckList;

	protected TItem? CurrentStaying;

	private bool CeaseFailAnimationState;

	private bool DragState;

	private readonly LevelSequencePlayer? LevelSequencePlayer;

	private float MoveParentDelay;

	private Vector2D? StartPosition;

	private Vector2D? AnimationTargetPosition;

	private readonly UUIItem? MovingParent;

	private readonly UUIItem? NormalParent;

	private readonly Nullable StretchVector;

	private readonly UUIItem? DragItem;

	private readonly Vector2D ScrollViewBounceX = new Vector2D(0.0, 0.0);

	private readonly Vector2D ScrollViewBounceY = new Vector2D(0.0, 0.0);

	private bool IfStayInScrollView;

	private readonly Vector2D CurrentAnimationTargetPos = new Vector2D(0.0, 0.0);

	private bool CeaseState;

	private readonly Vector2D AnimationStartPos = new Vector2D(0.0, 0.0);

	private bool MovingState;

	private readonly ULGUICanvas? Canvas;

	private const float CLICKCALLGAP = 0.1f;

	private const int MOVEPARENTDELAYTIME = 1;

	private const int HEIGHTCANVASSORT = 100;

	public CommonDragItemLogic(UUIItem normalParent, UUIDraggableComponent dragComponent, int index, Func<TItem> delegateCreateFunction)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		StretchVector = new FVector2D(0f, 0f);
		NormalParent = normalParent;
		DragComponent = dragComponent;
		Index = index;
		MovingParent = ((ULGUIBehaviour)dragComponent).RootUIComp.Get().GetParentAsUIItem();
		dragComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
		dragComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointUp);
		dragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
		dragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		dragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnd);
		UActorComponent componentByClass = ((UActorComponent)((ULGUIBehaviour)dragComponent).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		LevelSequencePlayer = new LevelSequencePlayer(DragItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null));
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
		UActorComponent componentByClass2 = ((UActorComponent)((ULGUIBehaviour)dragComponent).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		Canvas = (ULGUICanvas?)(object)((componentByClass2 is ULGUICanvas) ? componentByClass2 : null);
		Delegate = delegateCreateFunction();
		Delegate.SetDragComponent(dragComponent);
		Delegate.SetCurrentIndex(index);
	}

	public UUIItem GetNormalParent()
	{
		return NormalParent;
	}

	public TItem GetItem()
	{
		return Delegate;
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

	public void Refresh(TData? data)
	{
		Delegate.SetCurrentData(data);
	}

	public void StartClickCheckTimer()
	{
		ClearFingerTick();
		CurrentCheckFingerTick = TickSystem.Instance.Add((Action<float>)((float _) =>
		{
			if (GetCurrentFingerNum() == 0)
			{
				OnPointUp(null);
				ClearFingerTick();
			}
		}), "DragTick", (ETickingGroup)0, true, 0, true).Id;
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

	public TData? GetCurrentData()
	{
		return Delegate.GetCurrentData();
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		CacheStartDragPosition();
		DragState = true;
		IfStayInScrollView = false;
		((ULGUIBehaviour)DragComponent).RootUIComp.Get().SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		MoveParentDelay = 0f;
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

	public virtual void SetToTargetParentAndSetStretch(UUIItem? targetItem)
	{
	}

	public void SetToNormalParent()
	{
		SetToTargetParentAndSetStretch(MovingParent);
	}

	public void SetDragSuccessCallBack(Action<TItem, TItem?, bool> onFunction)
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

	public void SetEndDragWhenOnScrollViewCallBack(Action<int, TData> callBack)
	{
		OnEndDragWhenOnScrollViewCallBack = callBack;
	}

	public void SetOnUnOverlayCallBack(Action<int> callBack)
	{
		Delegate.SetOnUnOverlayCallBack(callBack);
	}

	public void SetOnOverlayCallBack(Action<int> callBack)
	{
		Delegate.SetOnOverlayCallBack(callBack);
	}

	public void SetPointerDownCallBack(Action<int> dragEvent)
	{
		OnPointerDownCallBack = dragEvent;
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

	public void SetDragCheckItem(List<CommonDragItemLogic<TItem, TData>> itemList)
	{
		List<TItem> list = new List<TItem>();
		foreach (CommonDragItemLogic<TItem, TData> item in itemList)
		{
			list.Add(item.GetItem());
		}
		CheckList = list;
	}

	public int GetCurrentIndex()
	{
		return Index;
	}

	public void TickCheckDrag()
	{
		if (MoveParentDelay <= 1f)
		{
			MoveParentDelay++;
			return;
		}
		SetItemToPointerPosition();
		CheckOnDrag();
	}

	public void ClearStayingItem()
	{
		CurrentStaying = null;
	}

	public TItem? GetStayingItem()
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
		if (Delegate.CheckIfCanDrag() && !DragState)
		{
			Delegate.SetCurrentDragIndex(Index);
			CurrentClickState = false;
			CurrentRunningTime = 0f;
			PlayDragSequenceState = false;
			IfDragMove = false;
			CurrentMoveData = null;
			IfBeginDrag = false;
			CurrentTick = TickSystem.Instance.Add((Action<float>)((float _) =>
			{
				CheckTimeForDoDrag();
				CurrentRunningTime += Time.Instance.DeltaTime;
			}), "DragTick", (ETickingGroup)0, true, 0, true).Id;
			if (Delegate.GetCurrentData() != null)
			{
				OnPointerDownCallBack?.Invoke(GetCurrentIndex());
			}
		}
	}

	private void OnPointUp(ULGUIPointerEventData? eventData)
	{
		ClearTick();
		ClearFingerTick();
		if (!Delegate.CheckIfCurrentDragIndex(Index))
		{
			return;
		}
		Delegate.ClearCurrentDragIndex();
		if (Delegate.GetCurrentData() == null)
		{
			if (CheckInClickableTime())
			{
				TryDoClick(force: true);
			}
			return;
		}
		_ = CurrentRunningTime;
		Delegate.GetClickTime();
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
		if (Delegate.CheckIfCurrentDragIndex(Index) && Delegate.GetCurrentData() != null)
		{
			CurrentMoveData = eventData;
			if (!(CurrentRunningTime < Delegate.GetClickTime()))
			{
				TickCheckDrag();
			}
		}
	}

	private void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		if (Delegate.CheckIfCurrentDragIndex(Index))
		{
			if (Delegate.GetCurrentData() == null)
			{
				Delegate.ClearCurrentDragIndex();
				return;
			}
			CurrentStaying = null;
			IfDragMove = true;
			IfBeginDrag = true;
		}
	}

	private void OnDragEnd(ULGUIPointerEventData? eventData)
	{
		if (Delegate.GetCurrentData() == null)
		{
			return;
		}
		if (IfDragMove)
		{
			if (CurrentRunningTime < Delegate.GetClickTime())
			{
				TryDoClick();
			}
			else if (!IfStayInScrollView)
			{
				OnDragEndFunction?.Invoke(Delegate, CurrentStaying, IfStayInScrollView);
			}
			IfDragMove = false;
		}
		if (IfStayInScrollView)
		{
			IfStayInScrollView = false;
			CeaseFailAnimationState = false;
			OnEndDragWhenOnScrollViewCallBack?.Invoke(GetCurrentIndex(), Delegate.GetCurrentData());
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
		TickCheckDrag();
		LevelSequencePlayer.PlayLevelSequenceByName("Drag");
		CeaseFailAnimationState = true;
		OnDragAnimationStartFunction?.Invoke(GetCurrentIndex());
	}

	private void CheckTimeForDoDrag()
	{
		if (GetCurrentFingerNum() >= 2 || GetCurrentFingerNum() == 0)
		{
			ClearTick();
		}
		else
		{
			if (!(CurrentRunningTime >= Delegate.GetClickTime()))
			{
				return;
			}
			ClearTick();
			if (Delegate.GetCurrentData() != null)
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

	private bool CheckInClickGap()
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		return TimeUtil.Instance.GetServerTime() - LastClickTime > 0.10000000149011612;
	}

	private bool CheckInClickableTime()
	{
		if (CurrentRunningTime < Delegate.GetClickTime())
		{
			return CheckInClickGap();
		}
		return false;
	}

	private void CheckOnDrag()
	{
		List<CommonDragLogicDataItem<TData>> newOverlayTmp = new List<CommonDragLogicDataItem<TData>>();
		TItem val = null;
		CheckList?.ForEach((TItem value) =>
		{
			if (!value.CheckIfSelfItem(Index) && value.CheckOverlap(Delegate.GetBounceX(), Delegate.GetBounceY()))
			{
				newOverlayTmp.Add(value);
			}
		});
		int overlapIndex = Delegate.GetOverlapIndex(newOverlayTmp);
		if (CheckList != null && overlapIndex >= 0)
		{
			val = CheckList[overlapIndex];
		}
		if (CurrentStaying != val)
		{
			CurrentStaying?.OnUnOverlay();
			val?.OnOverlay();
		}
		CurrentStaying = val;
		if (ScrollViewBounceX.X == 0.0)
		{
			return;
		}
		if (Delegate.CheckOverlap(ScrollViewBounceX, ScrollViewBounceY))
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

	[AsyncStateMachine(typeof(CommonDragItemLogic<, >._003CTickDoCeaseAnimation_003Ed__102))]
	public UniTask TickDoCeaseAnimation(float currentProgress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTickDoCeaseAnimation_003Ed__102 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.currentProgress = currentProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTickDoCeaseAnimation_003Ed__102>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetMovingState(bool state)
	{
		MovingState = state;
	}
}
