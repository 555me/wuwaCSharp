using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookContentItem : UiPanelBase
{
	private class EHandBookContentItemDefine
	{
		public const int TitleText = 0;

		public const int ContentText = 1;
	}

	public HandBookContentItemData HandBookContentItemData;

	public HandBookContentItem(HandBookContentItemData handBookContentItemData, UUIItem uiItem)
	{
		HandBookContentItemData = handBookContentItemData;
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

	protected override void OnStart()
	{
		if (HandBookContentItemData != null)
		{
			UUIText text = GetText(0);
			if (!string.IsNullOrEmpty(HandBookContentItemData.Title))
			{
				((UUIItem)text).SetUIActive(true);
				text.SetText(HandBookContentItemData.Title, true);
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIText text2 = GetText(1);
			if (!string.IsNullOrEmpty(HandBookContentItemData.Desc))
			{
				((UUIItem)text2).SetUIActive(true);
				text2.SetText(HandBookContentItemData.Desc, true);
			}
			else
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
	}
}
