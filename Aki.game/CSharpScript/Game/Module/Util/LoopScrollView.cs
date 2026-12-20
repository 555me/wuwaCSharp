using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class LoopScrollView<TProxy, TData> : LoopScrollViewBase where TProxy : class, IGridProxy<TData>
{
	public LoopScrollView(UUILoopScrollViewComponent scrollView, AUIBaseActor? gridActor, Func<TProxy> gridProxyCreateFunction, bool isAsync = false)
		: base(scrollView, gridActor, isAsync)
	{
		if (gridActor != null)
		{
			Delegate = new ScrollViewDelegate<TProxy, TData>(gridProxyCreateFunction);
		}
	}

	protected override void SetData(IEnumerable data)
	{
		((ScrollViewDelegate<TProxy, TData>)Delegate).SetData((IReadOnlyList<TData>)data);
	}

	protected override void SetDataProxy(Delegate dataProxyFunction, int dataLength, bool cacheData = true)
	{
		((ScrollViewDelegate<TProxy, TData>)Delegate).SetDataProxy((Func<int, TData>)dataProxyFunction, dataLength, cacheData);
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

	public new TProxy? UnsafeGetGridProxy(int gridIndex, bool logError = false)
	{
		return base.UnsafeGetGridProxy(gridIndex, logError) as TProxy;
	}

	[Obsolete("请使用RefreshByData或 RefreshByDataAsync")]
	public void ReloadProxyData(Func<int, TData> dataProxyFunction, int dataLength, bool cacheData = true, bool keepContentPosition = false)
	{
		ReloadProxyDataInternal(dataProxyFunction, dataLength, cacheData, keepContentPosition);
	}

	[Obsolete("请使用RefreshByData或 RefreshByDataAsync")]
	public void ReloadData(IReadOnlyList<TData> data, bool keepContentPosition = false)
	{
		ReloadDataInternal(data, data.Count, keepContentPosition);
	}

	public void UpdateData(IReadOnlyList<TData> data)
	{
		UpdateDataInternal(data, data.Count);
	}

	public TData? TryGetCachedData(int gridIndex)
	{
		return ((ScrollViewDelegate<TProxy, TData>)Delegate).TryGetCachedData(gridIndex);
	}

	public void RefreshByData(IReadOnlyList<TData> data, bool keepContentPosition = false, Action? callBack = null, bool playGridAnim = false)
	{
		RefreshByDataInternal(data, data.Count, keepContentPosition, callBack, playGridAnim);
	}

	public UniTask RefreshByDataAsync(IReadOnlyList<TData> data, bool keepContentPosition = false, bool playGridAnim = false)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return RefreshByDataAsyncInternal(data, data.Count, keepContentPosition, playGridAnim);
	}

	public UUIItem? GetGridAndScrollToByJudge(object targetData, Func<object, TData, bool> judge, bool playGridAnim = true)
	{
		if (!DataInited)
		{
			return null;
		}
		int num = 0;
		bool flag = false;
		foreach (TData data in ((ScrollViewDelegate<TProxy, TData>)Delegate).GetDatas())
		{
			if (judge(targetData, data))
			{
				flag = true;
				break;
			}
			num++;
		}
		if (!flag)
		{
			num = 0;
		}
		ScrollToGridIndex(num, playGridAnim);
		return GetGrid(num);
	}
}
