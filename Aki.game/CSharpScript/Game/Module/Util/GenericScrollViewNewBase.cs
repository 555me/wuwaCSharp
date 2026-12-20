using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public abstract class GenericScrollViewNewBase
{
	protected readonly UUIScrollViewWithScrollbarComponent? TargetScroll;

	public bool IsExpand
	{
		get
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			if (((UUIScrollViewComponent)TargetScroll).Horizontal)
			{
				float width = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get().Width;
				return ((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get().Width > width;
			}
			float height = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get().Height;
			return ((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get().Height > height;
		}
	}

	public Nullable ContentItem
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((UUIScrollViewComponent)TargetScroll).ContentUIItem;
		}
	}

	public float ScrollWidth
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			UUIItem val = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get();
			if (val == null)
			{
				return 0f;
			}
			return val.Width;
		}
	}

	public float ScrollHeight
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			UUIItem val = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get();
			if (val == null)
			{
				return 0f;
			}
			return val.Height;
		}
	}

	protected GenericScrollViewNewBase(UUIScrollViewWithScrollbarComponent scrollView)
	{
		TargetScroll = scrollView;
	}

	public void SetHorizontalScrollEnable(bool enable)
	{
		((UUIScrollViewComponent)TargetScroll).SetHorizontal(enable);
	}

	public void SetVerticalScrollEnable(bool enable)
	{
		((UUIScrollViewComponent)TargetScroll).SetVertical(enable);
	}

	public void ScrollTo(UUIItem uiItem, bool bTweenAnim = false)
	{
		TargetScroll.ScrollTo(uiItem, bTweenAnim);
	}

	public void ScrollToLeftByItem(UUIItem scrollItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToLeft(ref val, scrollItem, false);
	}

	public void SetActive(bool bActive)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)TargetScroll).RootUIComp.Get().SetUIActive(bActive);
	}

	public void BindScrollValueChange(Action<FVector2D> callback)
	{
		((UUIScrollViewComponent)TargetScroll).OnScrollValueChange.Bind(callback);
	}

	public void UnBindScrollValueChange()
	{
		((FScriptDelegate)((UUIScrollViewComponent)TargetScroll).OnScrollValueChange).Unbind();
	}

	public EOutOfBoundsType IsItemInViewport(UUIItem item, float tolerance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		EOutOfBoundsType result = (EOutOfBoundsType)0;
		EOutOfBoundsType result2 = (EOutOfBoundsType)0;
		TargetScroll.GetOutOfBottomBoundsType(item, ref result, ref result2, tolerance);
		if (((UUIScrollViewComponent)TargetScroll).Vertical)
		{
			return result;
		}
		return result2;
	}

	public EOutOfBoundsType IsItemFullyOutOfViewport(UUIItem item, float tolerance)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		float num = (((UUIScrollViewComponent)TargetScroll).Vertical ? item.GetHeight() : item.GetWidth());
		float tolerance2 = tolerance + num;
		return IsItemInViewport(item, tolerance2);
	}
}
