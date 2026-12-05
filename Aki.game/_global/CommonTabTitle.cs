using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonTabTitle : UiPanelBase
{
	private class ECommonTabTitle
	{
		public const int Icon = 0;

		public const int Title = 1;
	}

	public CommonTabTitle(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	public void UpdateIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(0), setSize: false);
	}

	public void UpdateTitle(CommonTabTitleData? titleData)
	{
		UUIText text = GetText(1);
		if (titleData != null)
		{
			((UUIItem)text).SetUIActive(true);
			if (!string.IsNullOrEmpty(titleData.RawText))
			{
				text.SetText(titleData.RawText, true);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, titleData.TextId, titleData.Args);
			}
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}
}
