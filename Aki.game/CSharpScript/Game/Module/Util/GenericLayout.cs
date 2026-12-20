using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public sealed class GenericLayout<TProxy, TData> : GenericLayoutBase where TProxy : class, IGridProxy<TData>, IGridProxy
{
	private readonly List<TProxy> ProxyDisplayList = new List<TProxy>();

	private readonly Dictionary<object, TProxy> ProxyMap = new Dictionary<object, TProxy>();

	protected override IList GenericProxyDisplayList => ProxyDisplayList;

	protected override IDictionary GenericProxyMap => ProxyMap;

	public GenericLayout(UUILayoutBase layout, Func<TProxy> gridProxyCreateFunction, AUIBaseActor? gridActor = null, bool isRefreshAsync = false, bool isGridShowWhenCreate = true)
		: base(layout, gridActor, isRefreshAsync, isGridShowWhenCreate)
	{
		if (TemplateGridActor != null)
		{
			Delegate = new ScrollViewDelegate<TProxy, TData>(gridProxyCreateFunction);
		}
	}

	protected override void SetData(IEnumerable data)
	{
		((ScrollViewDelegate<TProxy, TData>)Delegate).SetData((IReadOnlyList<TData>)data);
	}

	protected override void RefreshGridProxy(int gridIndex, int displayIndex)
	{
		((ScrollViewDelegate<TProxy, TData>)Delegate).RefreshGridProxy(gridIndex, displayIndex);
	}

	protected override UniTask RefreshGridProxyAsync(int gridIndex, int displayIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return ((ScrollViewDelegate<TProxy, TData>)Delegate).RefreshGridProxyAsync(gridIndex, displayIndex);
	}

	public override object? GetKey(int gridIndex)
	{
		if (gridIndex < 0 || gridIndex >= ProxyDisplayList.Count)
		{
			return null;
		}
		IReadOnlyList<TData> datas = ((ScrollViewDelegate<TProxy, TData>)Delegate).GetDatas();
		if (gridIndex >= datas.Count)
		{
			return null;
		}
		return ProxyDisplayList[gridIndex].GetKey(datas[gridIndex], gridIndex);
	}

	protected override IGridProxy? ProxyMapTryGet(object key)
	{
		return ProxyMap.GetValueOrDefault(key);
	}

	protected override void ProxyDisplayListRemoveRange(int index, int count)
	{
		ProxyDisplayList.RemoveRange(index, count);
	}

	public UniTask<bool> RefreshByDataDirectly(IReadOnlyList<TData> data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return RefreshByDataDirectlyInternal(data, data.Count);
	}

	public bool RefreshByDataDirectlySync(IReadOnlyList<TData> data)
	{
		return RefreshByDataDirectlySyncInternal(data, data.Count);
	}

	public void RefreshByData(IReadOnlyList<TData> data, Action? callBack = null, bool playGridAnim = false)
	{
		RefreshByDataInternal(data, data.Count, callBack, playGridAnim);
	}

	public UniTask RefreshByDataAsync(IReadOnlyList<TData> data, bool playGridAnim = false, int? length = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return RefreshByDataAsyncInternal(data, length ?? data.Count, playGridAnim);
	}

	public TProxy? GetLayoutItemByKey(object key)
	{
		return ProxyMap.GetValueOrDefault(key);
	}

	public TProxy? GetLayoutItemByIndex(int index)
	{
		if (index < 0 || index >= ProxyDisplayList.Count)
		{
			return null;
		}
		return ProxyDisplayList[index];
	}

	public IReadOnlyList<TData> GetDatas()
	{
		return ((ScrollViewDelegate<TProxy, TData>)Delegate).GetDatas();
	}

	public Dictionary<object, TProxy> GetLayoutItemMap()
	{
		return ProxyMap;
	}

	public List<TProxy> GetLayoutItemList()
	{
		return ProxyDisplayList;
	}

	public TProxy? GetSelectedProxy()
	{
		return ((ScrollViewDelegate<TProxy, TData>)Delegate).GetSelectedProxy();
	}
}
