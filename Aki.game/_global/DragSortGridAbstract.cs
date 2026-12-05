using System;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class DragSortGridAbstract<TData> : GridProxyAbstract<TData>
{
	public Action<DragSortGridAbstract<TData>>? OnDragCallback;

	public Action<DragSortGridAbstract<TData>>? OnDragBeginCallback;

	public Action<DragSortGridAbstract<TData>>? OnDragEndCallback;

	public Action<DragSortGridAbstract<TData>>? OnPointerDownCallback;

	public Action<DragSortGridAbstract<TData>>? OnPointerUpCallback;

	public DragSortGridData? DragData;

	protected abstract UUIDraggableComponent? GetDraggableComp();

	protected override void OnStart()
	{
		UUIDraggableComponent draggableComp = GetDraggableComp();
		if (draggableComp != null)
		{
			draggableComp.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
			draggableComp.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
			draggableComp.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnd);
			draggableComp.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
			draggableComp.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			draggableComp.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerCancel);
		}
		OnStartImplement();
	}

	private void OnDragBegin(ULGUIPointerEventData? data)
	{
		OnDragBeginCallback?.Invoke(this);
	}

	private void OnDragEnd(ULGUIPointerEventData? data)
	{
		OnDragEndCallback?.Invoke(this);
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		OnDragCallback?.Invoke(this);
	}

	private void OnPointerDown(ULGUIPointerEventData? data)
	{
		OnPointerDownCallback?.Invoke(this);
	}

	private void OnPointerUp(ULGUIPointerEventData? data)
	{
		OnPointerUpCallback?.Invoke(this);
	}

	private void OnPointerCancel(ULGUIPointerEventData? data)
	{
		OnPointerUpCallback?.Invoke(this);
	}

	public void RefreshDragPosition()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		Vector2D val = Vector2D.Create((double)(pointerEventDataPosition?.X ?? 0f), (double)(pointerEventDataPosition?.Y ?? 0f));
		if (UiLayer.Instance.UiRootItem != null && UiLayer.Instance.UiRootItem.GetRootCanvas() != null)
		{
			ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
			FVector2D val2 = val.ToUeVector2D(false);
			val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
		}
		float num = (float)val.Y;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			FVector val3 = new FVector(RootItem.GetLGUISpaceAbsolutePosition().X, num, 0f);
			rootItem.SetLGUISpaceAbsolutePosition(ref val3);
		}
	}
}
