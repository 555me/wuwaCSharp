using System;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiResourceHandle
{
	public UObject Object;

	public int ResourceId = -1;

	public Action<int>? CancelLoad;

	public UiResourceHandle(UObject obj)
	{
		Object = obj;
	}

	public void CancelResource()
	{
		if (ResourceId != -1)
		{
			CancelLoad?.Invoke(ResourceId);
		}
	}
}
