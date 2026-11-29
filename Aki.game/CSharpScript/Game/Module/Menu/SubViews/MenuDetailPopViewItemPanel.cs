using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class MenuDetailPopViewItemPanel : UiPanelBase
{
	private const string VIDEO_NAME = "MenuDetailPopViewItemPanel";

	private MenuDetailPopViewItemView? View;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		View = new MenuDetailPopViewItemView(GetText(1), GetTexture(0), (string path, UUITexture texture) =>
		{
			SetTextureByPath(path, texture);
		});
		return UniTask.CompletedTask;
	}

	public void RefreshByData(MenuDetailPopItemData data)
	{
		View?.RefreshByData(data);
	}

	protected override void OnBeforeDestroy()
	{
		View?.Clear();
		View = null;
	}
}
