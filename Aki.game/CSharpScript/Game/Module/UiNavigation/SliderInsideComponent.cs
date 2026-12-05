using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class SliderInsideComponent : SliderComponent
{
	protected const float INTERVAL = 0.05f;

	protected const float SLIDER_DEAD_AREA = 0.4f;

	protected const float DEAD_AREA = 0.073f;

	protected const float SETTING_INTERVAL = 0.01f;

	public SliderInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void SetValue(float value)
	{
		UiNavigationNewController.Instance.SliderInsideComponentSetValue(GetBindButtonTag(), value);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (StringUtils.IsEmpty(bindButtonTag))
		{
			return;
		}
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (!IsLinkListener(((UActorComponent)focusListener).GetOwner()))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		TsUiNavigationBehaviorListener focusListenerInsideListenerByTag = UiNavigationNewController.Instance.GetFocusListenerInsideListenerByTag(focusListener, bindButtonTag);
		if (focusListenerInsideListenerByTag == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, focusListenerInsideListenerByTag.IsListenerActive());
		}
	}
}
