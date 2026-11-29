using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

internal class RoleVisionDescScroller : UiPanelBase
{
	private GenericScrollView<RoleVisionFetterDescScrollerItem>? Scroller;

	public RoleVisionDescScroller(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Scroller = new GenericScrollView<RoleVisionFetterDescScrollerItem>(GetScrollViewWithScrollbar(0), InitFettersItem);
	}

	private ILayoutItem<RoleVisionFetterDescScrollerItem>? InitFettersItem(object? data, UUIItem item, int index)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		RoleVisionFetterDescScrollerItem roleVisionFetterDescScrollerItem = new RoleVisionFetterDescScrollerItem(item);
		roleVisionFetterDescScrollerItem.Update((PhantomFetter)data);
		return new LayoutItem<RoleVisionFetterDescScrollerItem>
		{
			Key = index,
			Value = roleVisionFetterDescScrollerItem
		};
	}

	public void Update(IReadOnlyList<PhantomFetter> data)
	{
		Scroller.RefreshByData(new List<PhantomFetter>(data));
	}

	protected override void OnBeforeDestroy()
	{
		Scroller.ClearChildren();
	}
}
