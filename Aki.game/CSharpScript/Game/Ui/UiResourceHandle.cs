using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiResourceHandle
{
	public UObject Object;

	public int ResourceId = -1;

	public UiResourceHandle(UObject obj)
	{
		Object = obj;
	}

	public void CancelResource()
	{
		if (ResourceId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(ResourceId);
		}
	}
}
