using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class CommonDragLogicDataItem<T> where T : class
{
	private UUIDraggableComponent? DragComponent;

	private int Index = -1;

	private T? CurrentData;

	private readonly Vector2D BounceX = new Vector2D(0.0, 0.0);

	private readonly Vector2D BounceY = new Vector2D(0.0, 0.0);

	private float SourceWidth;

	private float SourceHeight;

	private Action<int>? OnOverlayCallBack;

	private Action<int>? OnUnOverlayCallBack;

	public void SetCurrentData(T? data)
	{
		CurrentData = data;
	}

	public T? GetCurrentData()
	{
		return CurrentData;
	}

	public void SetDragComponent(UUIDraggableComponent drag)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		DragComponent = drag;
		SourceWidth = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().Width;
		SourceHeight = ((ULGUIBehaviour)DragComponent).RootUIComp.Get().Height;
	}

	public void SetCurrentIndex(int index)
	{
		Index = index;
	}

	public int GetCurrentIndex()
	{
		return Index;
	}

	public virtual bool CheckIfCanDrag()
	{
		return true;
	}

	public virtual bool CheckIfCurrentDragIndex(int index)
	{
		return true;
	}

	public virtual void SetCurrentDragIndex(int index)
	{
	}

	public virtual void ClearCurrentDragIndex()
	{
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

	public Vector2D GetBounceX()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		float num = PhantomBattleConfig.Instance.GetVisionScrollerOffsetX() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetXDir();
		TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)DragComponent).RootUIComp;
		float num2 = SourceWidth / 2f;
		float num3 = rootUIComp.Get().GetLGUISpaceCenterAbsolutePosition().X - num2;
		float num4 = rootUIComp.Get().GetLGUISpaceCenterAbsolutePosition().X + num2;
		BounceX.X = num3 - num;
		BounceX.Y = num4 - num;
		return BounceX;
	}

	public Vector2D GetBounceY()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		float num = PhantomBattleConfig.Instance.GetVisionScrollerOffsetY() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetYDir();
		TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)DragComponent).RootUIComp;
		float num2 = SourceHeight / 2f;
		float num3 = rootUIComp.Get().GetLGUISpaceCenterAbsolutePosition().Y - num2;
		float num4 = rootUIComp.Get().GetLGUISpaceCenterAbsolutePosition().Y + num2;
		BounceY.X = num3 - num;
		BounceY.Y = num4 - num;
		return BounceY;
	}

	public void SetOnUnOverlayCallBack(Action<int> callBack)
	{
		OnUnOverlayCallBack = callBack;
	}

	public void SetOnOverlayCallBack(Action<int> callBack)
	{
		OnOverlayCallBack = callBack;
	}

	public void OnUnOverlay()
	{
		OnUnOverlayCallBack?.Invoke(GetCurrentIndex());
	}

	public void OnOverlay()
	{
		OnOverlayCallBack?.Invoke(GetCurrentIndex());
	}

	public int GetOverlapIndex(List<CommonDragLogicDataItem<T>> targets)
	{
		int count = targets.Count;
		if (count == 0)
		{
			return -1;
		}
		(float, float) middlePosition = GetMiddlePosition();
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

	public virtual float GetClickTime()
	{
		return 300f;
	}

	public CommonDragLogicDataItem()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
	}
}
