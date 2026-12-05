using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeActionStack
{
	private readonly List<UiPanelBase> Stack = new List<UiPanelBase>();

	public void Push(UiPanelBase panel)
	{
		Stack.Add(panel);
	}

	public void Pop(UiPanelBase panel)
	{
		int num = -1;
		for (int num2 = Stack.Count - 1; num2 >= 0; num2--)
		{
			if (Stack[num2] == panel)
			{
				num = num2;
				break;
			}
		}
		if (num < 0)
		{
			Log.Instance.Warn((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] ActionStack Pop: 未找到目标", new ReadOnlySpan<(string, object)>(("Panel", (object)panel.GetType().Name)));
			return;
		}
		Stack.RemoveAt(num);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Panel", panel.GetType().Name);
		buffer[1] = ("StackSize", Stack.Count);
		instance.Info((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] ActionStack Pop", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool IsTop(UiPanelBase panel)
	{
		if (Stack.Count == 0)
		{
			return false;
		}
		CleanupDestroyed();
		if (Stack.Count > 0)
		{
			return Stack[Stack.Count - 1] == panel;
		}
		return false;
	}

	public bool TryAction(UiPanelBase owner, Action action)
	{
		if (!IsTop(owner))
		{
			return false;
		}
		action();
		return true;
	}

	public void Clear()
	{
		Stack.Clear();
	}

	private void CleanupDestroyed()
	{
		while (Stack.Count > 0)
		{
			UiPanelBase uiPanelBase = Stack[Stack.Count - 1];
			AActor rootActor = uiPanelBase.GetRootActor();
			if (rootActor == null || !((UnrealObject)rootActor).IsValid())
			{
				Log.Instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] ActionStack 自动清理已销毁的栈顶", new ReadOnlySpan<(string, object)>(("Panel", (object)uiPanelBase.GetType().Name)));
				Stack.RemoveAt(Stack.Count - 1);
				continue;
			}
			break;
		}
	}
}
