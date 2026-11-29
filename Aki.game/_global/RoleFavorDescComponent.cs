using System;
using System.Collections.Generic;
using UnrealEngine;

public class RoleFavorDescComponent : RoleFavorViewComponentBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnRefreshView()
	{
		if (ContentData != null)
		{
			UUIText? text = GetText(1);
			UUIText text2 = GetText(2);
			string title = ContentData.Title;
			string content = ContentData.Content;
			if (text != null)
			{
				text.SetText(title, true);
			}
			if (text2 != null)
			{
				text2.SetText(content, true);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
		}
	}

	protected override void OnStart()
	{
		UUIText text = GetText(2);
		if (!TermExplanationController.Instance.IsUiTextRegistered(text))
		{
			TermExplanationController.Instance.RegisterTextHyperlink(text, ETermExplanationViewType.Side, ETermExplanationReportType.RoleInfo, ETermExplanationViewAttachDirection.Left);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIText text = GetText(2);
		if (TermExplanationController.Instance.IsUiTextRegistered(text))
		{
			TermExplanationController.Instance.UnRegisterTextHyperlink(text);
		}
	}
}
