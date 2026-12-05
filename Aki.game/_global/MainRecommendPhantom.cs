using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class MainRecommendPhantom : UiPanelBase
{
	private GenericLayout<MainPhantomContent, IMainPhantomItemData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<MainPhantomContent, IMainPhantomItemData>((UUILayoutBase)(object)GetVerticalLayout(0), InitItem);
	}

	private MainPhantomContent InitItem()
	{
		return new MainPhantomContent();
	}

	public void Refresh(List<IMainPhantomItemData> data)
	{
		Layout?.RefreshByData(data);
	}
}
