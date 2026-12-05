using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

internal class RoleVisionFetterDescScrollerItem : UiPanelBase
{
	public RoleVisionFetterDescScrollerItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public void Update(PhantomFetter data)
	{
		GetText(0).ShowTextNew(data.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.EffectDescription, data.EffectDescriptionParam());
	}
}
