using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

public class RoleFetterVisionDesc : UiPanelBase
{
	private enum EComponent
	{
		Title,
		DescScrollerItem
	}

	private readonly RoleVisionDescScroller? RoleVisionDescScroller;

	public RoleFetterVisionDesc(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem))
		};
	}

	public void Refresh(IReadOnlyList<PhantomFetter> data)
	{
		RoleVisionDescScroller.SetActive(data.Count > 0);
		RoleVisionDescScroller.Update(data);
	}

	protected override void OnBeforeDestroy()
	{
		RoleVisionDescScroller.Destroy();
	}
}
