using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class TermExplanationComponent : HotKeyComponent
{
	public TermExplanationComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		TermExplanationController.Instance.OpenTermExplanationViewDirectly();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		RefreshVisible();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnTermExplanationRegisteredTextContentChange, OnTextChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnTermExplanationRegisteredTextContentChange, (Delegate)new Action<IReadOnlyList<int>>(OnTextChange));
	}

	private void RefreshVisible()
	{
		bool isActive = TermExplanationController.Instance.HasAnyTermInCurrentTexts();
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive);
	}

	private void OnTextChange(IReadOnlyList<int> readOnlyList)
	{
		RefreshVisible();
	}
}
