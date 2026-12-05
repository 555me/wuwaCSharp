using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleContainer
{
	private readonly Dictionary<EUiViewName, List<ViewHotKeyHandle>> ViewNameViewHotKeyHandleMapping = new Dictionary<EUiViewName, List<ViewHotKeyHandle>>();

	private readonly Dictionary<EUiViewName, Action> ViewNameOpenFuncMapping = new Dictionary<EUiViewName, Action>();

	private readonly Dictionary<EUiViewName, Action> ViewNameCloseFuncMapping = new Dictionary<EUiViewName, Action>();

	public void Add(ViewHotKeyHandle viewHotKeyHandle)
	{
		EUiViewName? viewName = viewHotKeyHandle.ViewName;
		if (viewName.HasValue)
		{
			EUiViewName value = viewName.Value;
			if (ViewNameViewHotKeyHandleMapping.TryGetValue(value, out List<ViewHotKeyHandle> value2))
			{
				value2.Add(viewHotKeyHandle);
			}
			else
			{
				ViewNameViewHotKeyHandleMapping[value] = new List<ViewHotKeyHandle> { viewHotKeyHandle };
			}
			if (ViewNameOpenFuncMapping.TryGetValue(value, out Action value3))
			{
				viewHotKeyHandle.BindOpenViewCallback(value3);
			}
			if (ViewNameCloseFuncMapping.TryGetValue(value, out Action value4))
			{
				viewHotKeyHandle.BindCloseViewCallback(value4);
			}
		}
	}

	public void Remove(ViewHotKeyHandle viewHotKeyHandle)
	{
		EUiViewName? viewName = viewHotKeyHandle.ViewName;
		if (!viewName.HasValue)
		{
			return;
		}
		EUiViewName value = viewName.Value;
		if (!ViewNameViewHotKeyHandleMapping.TryGetValue(value, out List<ViewHotKeyHandle> value2))
		{
			return;
		}
		int num = value2.IndexOf(viewHotKeyHandle);
		if (num >= 0)
		{
			viewHotKeyHandle.Destroy();
			value2.RemoveAt(num);
			if (value2.Count == 0)
			{
				ViewNameViewHotKeyHandleMapping.Remove(value);
			}
		}
	}

	public void Clear()
	{
		foreach (List<ViewHotKeyHandle> value in ViewNameViewHotKeyHandleMapping.Values)
		{
			foreach (ViewHotKeyHandle item in value)
			{
				item.Destroy();
			}
		}
		ViewNameViewHotKeyHandleMapping.Clear();
	}

	public ViewHotKeyHandle[]? Get(EUiViewName viewName)
	{
		if (ViewNameViewHotKeyHandleMapping.TryGetValue(viewName, out List<ViewHotKeyHandle> value))
		{
			return value.ToArray();
		}
		return null;
	}

	public ViewHotKeyHandle[] GetAll()
	{
		List<ViewHotKeyHandle> list = new List<ViewHotKeyHandle>();
		foreach (List<ViewHotKeyHandle> value in ViewNameViewHotKeyHandleMapping.Values)
		{
			foreach (ViewHotKeyHandle item in value)
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public void ForEach(Action<ViewHotKeyHandle> callback)
	{
		foreach (List<ViewHotKeyHandle> value in ViewNameViewHotKeyHandleMapping.Values)
		{
			foreach (ViewHotKeyHandle item in value)
			{
				callback(item);
			}
		}
	}

	public bool IsDataExist(int configId)
	{
		foreach (List<ViewHotKeyHandle> value in ViewNameViewHotKeyHandleMapping.Values)
		{
			foreach (ViewHotKeyHandle item in value)
			{
				if (item.ConfigId == configId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void RegisterOpenViewFunc(EUiViewName viewName, Action @delegate)
	{
		ViewNameOpenFuncMapping[viewName] = @delegate;
	}

	public void RegisterCloseViewFunc(EUiViewName viewName, Action @delegate)
	{
		ViewNameCloseFuncMapping[viewName] = @delegate;
	}
}
