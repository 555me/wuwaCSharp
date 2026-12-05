using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class ScrollBarComponentBase : HotKeyComponent
{
	private const float THRESHOLD = 0.1f;

	private float TempValue;

	protected ScrollBarComponentBase(int hotKeyMapIndex)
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
				HandleScrollBarChange(0f);
			}
		}
		else
		{
			TempValue = value;
			HandleScrollBarChange(value);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (string.IsNullOrEmpty(bindButtonTag))
		{
			Log.Instance.Error((ELogModule)150, (ELogAuthor)10, "ScrollBar需要配置tag", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TsUiNavigationBehaviorListener currentListener = viewHandle.GetScrollbarData().GetCurrentListener();
		if (currentListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (!currentListener.IsListenerActive())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		TArray<string> tagArray = currentListener.TagArray;
		if (tagArray == null || !tagArray.Contains(bindButtonTag))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}

	protected abstract void HandleScrollBarChange(float value);
}
