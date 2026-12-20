using System;

namespace CSharpScript.Game.Module.UiNavigation;

public class ScrollBarInsideComponent : HotKeyComponent
{
	private const float THRESHOLD = 0.1f;

	private float TempValue;

	public ScrollBarInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (Math.Abs(value) <= 0.1f)
		{
			if (TempValue != 0f)
			{
				TempValue = 0f;
				UiNavigationNewController.Instance.ScrollbarInsideComponentSetValue(GetBindButtonTag(), 0f);
			}
		}
		else
		{
			TempValue = value;
			UiNavigationNewController.Instance.ScrollbarInsideComponentSetValue(GetBindButtonTag(), value);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (string.IsNullOrEmpty(bindButtonTag))
		{
			Log.Instance.Error((ELogModule)153, (ELogAuthor)10, "ScrollBar需要配置tag", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, UiNavigationNewController.Instance.GetFocusListenerInsideListenerByTag(focusListener, bindButtonTag)?.IsListenerActive() ?? false);
		}
	}
}
