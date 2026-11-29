using System;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class PlotNextPageComponent : HotKeyComponent
{
	private TsUiNavigationBehaviorListener? Listener;

	public PlotNextPageComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.NavigationRefreshPlotNextPage, (Delegate)new Action<bool>(NavigationRefreshPlotNextPage));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.NavigationRefreshPlotNextPage, (Delegate)new Action<bool>(NavigationRefreshPlotNextPage));
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.ClickButton(config.BindButtonTag);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			TsUiNavigationBehaviorListener activeListenerByTag = viewHandle.GetActiveListenerByTag(bindButtonTag);
			Listener = activeListenerByTag;
			bool flag = Listener?.IsListenerActive() ?? false;
			bool canClick = PlotModel.Instance.CanClick;
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, flag & canClick);
			RefreshNewStyleAlpha();
		}
	}

	private void NavigationRefreshPlotNextPage(bool isActive)
	{
		bool flag = Listener?.IsListenerActive() ?? false;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, flag & isActive);
		RefreshNewStyleAlpha();
	}

	private void RefreshNewStyleAlpha()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool flag = PlotModel.Instance.IsNewSubtitleStyleActive();
		HotKeyMap value = GetHotKeyConfig().Value;
		HotKeyViewDefine.EHotKeyApplicableType applicableType = (HotKeyViewDefine.EHotKeyApplicableType)value.ApplicableType;
		bool flag2 = false;
		switch (applicableType)
		{
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyKeyboardTransparent:
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyKeyboardTransparentExceptLongPress:
			flag2 = Info.Instance.IsInKeyBoard();
			break;
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyHandleTransparent:
			flag2 = Info.Instance.IsInGamepad();
			break;
		case HotKeyViewDefine.EHotKeyApplicableType.KeyboardAndHandleTransparent:
			flag2 = Info.Instance.IsInKeyBoard() || Info.Instance.IsInGamepad();
			break;
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha((float)((!(flag | flag2)) ? 1 : 0));
		}
	}
}
