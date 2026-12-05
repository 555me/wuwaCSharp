using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class DraggableComponent(int hotKeyMapIndex) : HotKeyComponent(hotKeyMapIndex)
{
	private const float TRIGGER_TIME = 20f;

	private int TickHandle = -1;

	private float TickTime = 20f;

	protected override void OnPress(HotKeyMap config)
	{
		RemoveTickHandle();
		AddTickHandle();
	}

	protected override void OnRelease(HotKeyMap config)
	{
		RemoveTickHandle();
	}

	private void AddTickHandle()
	{
		TickTime = 20f;
		TickHandle = TickSystem.Instance.Add((Action<float>)OnTick, "NavigationDraggableComponent", (ETickingGroup)0, true, 0, true).Id;
	}

	private void RemoveTickHandle()
	{
		if (TickHandle != -1)
		{
			TickSystem.Instance.Remove(TickHandle);
			TickHandle = -1;
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, viewHandle.GetActiveListenerByTag(bindButtonTag)?.IsListenerActive() ?? false);
		}
	}

	private void OnTick(float deltaTime)
	{
		TickTime += deltaTime;
		if (TickTime > 20f)
		{
			TickTime -= 20f;
			TriggerEvent();
		}
	}

	protected virtual void TriggerEvent()
	{
	}

	protected override void OnUnRegisterMe()
	{
		RemoveTickHandle();
	}
}
