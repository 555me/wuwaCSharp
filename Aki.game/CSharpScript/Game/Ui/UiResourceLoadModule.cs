using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiResourceLoadModule
{
	private readonly Dictionary<UObject, UiResourceHandle> ResourceHandleMap = new Dictionary<UObject, UiResourceHandle>();

	protected void CancelResource(UObject obj)
	{
		if (!ResourceHandleMap.TryGetValue(obj, out UiResourceHandle value))
		{
			value = new UiResourceHandle(obj);
			ResourceHandleMap[obj] = value;
		}
		else
		{
			value.CancelResource();
		}
	}

	protected void SetResourceId(UObject obj, int resourceId, Action<int>? cancelLoad = null)
	{
		if (ResourceHandleMap.TryGetValue(obj, out UiResourceHandle value))
		{
			value.ResourceId = resourceId;
			value.CancelLoad = cancelLoad ?? new Action<int>(ResourceSystem.Instance.CancelAsyncLoad);
		}
	}

	protected void DeleteResourceHandle(UObject obj)
	{
		ResourceHandleMap.Remove(obj);
	}

	protected bool CancelAndDeleteResource(UObject obj)
	{
		if (!ResourceHandleMap.Remove(obj, out UiResourceHandle value))
		{
			return false;
		}
		value.CancelResource();
		return value.ResourceId != -1;
	}

	public virtual void Clear()
	{
		foreach (UiResourceHandle value in ResourceHandleMap.Values)
		{
			value.CancelResource();
		}
		ResourceHandleMap.Clear();
	}
}
