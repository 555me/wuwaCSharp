using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomInteractDetailSpecialContent : UiPanelBase, IDetailContent
{
	private enum EComponent
	{
		TxtName,
		TexPix,
		TxtDescTitle,
		TxtDesc,
		SvDesc
	}

	private bool ScrollListenerActive;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIScrollViewWithScrollbarComponent))
		};
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PhantomDisplay_SpecialSkillTitle");
	}

	public void Refresh(PhantomInteractDetailViewModel viewModel)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), viewModel.SkillDescription);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), viewModel.SkillName);
		UUITexture texture = GetTexture(1);
		if (viewModel.SkillPicturePath != null && texture != null)
		{
			SetTextureByPath(viewModel.SkillPicturePath, texture);
		}
	}

	public void SetScrollListenerActive(bool active)
	{
		if (!Info.Instance.IsPcPlatform() || ScrollListenerActive == active)
		{
			return;
		}
		ULGUIEventSystem lguiEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
		if (lguiEventSystem != null)
		{
			ScrollListenerActive = active;
			if (active)
			{
				lguiEventSystem.OnScrollTriggeredDelegate.Bind((Action<ULGUIPointerEventData>)OnGlobalScrollTriggered);
			}
			else
			{
				((FScriptDelegate)lguiEventSystem.OnScrollTriggeredDelegate).Unbind();
			}
		}
	}

	private void OnGlobalScrollTriggered(ULGUIPointerEventData? eventData)
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar != null && ((UnrealObject)scrollViewWithScrollbar).IsValid())
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).TriggerScrollEventManually(eventData);
		}
	}
}
