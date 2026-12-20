using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public abstract class GenericScrollViewBase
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

	public TWeakObjectPtr<UUIItem> ContentItem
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
			return ((ULGUIBehaviour)TargetScroll).RootUIComp.Get().Width;
		}
	}

	protected GenericScrollViewBase(UUIScrollViewWithScrollbarComponent scrollView)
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

	public void ScrollTo(UUIItem uiItem)
	{
		TargetScroll.ScrollTo(uiItem, false);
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
}
