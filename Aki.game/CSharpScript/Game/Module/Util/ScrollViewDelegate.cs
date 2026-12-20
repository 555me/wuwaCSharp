using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Util;

public class ScrollViewDelegate<TProxy, TData> : ScrollViewDelegateBase where TProxy : class, IGridProxy<TData>, IGridProxy
{
	private readonly List<TData> Data = new List<TData>();

	protected override IList GenericData => Data;

	public ScrollViewDelegate(Func<TProxy> proxyCreateFunction)
	{
		ProxyCreateFunction = proxyCreateFunction;
	}

	public void SetData(IReadOnlyList<TData> data)
	{
		ClearData();
		Data.AddRange(data);
		DataLength = Data.Count;
	}

	public IReadOnlyList<TData> GetDatas()
	{
		return Data;
	}

	public void SetDataProxy(Func<int, TData> dataProxyFunction, int dataLength, bool cacheData = true)
	{
		SetDataProxyInternal(dataProxyFunction, dataLength, cacheData);
	}

	protected override void RefreshGridProxyImpl(IGridProxy proxy, bool isSelected, int gridIndex, int displayIndex)
	{
		TData data = GetData(gridIndex, displayIndex);
		((IGridProxy<TData>)proxy).Refresh(data, isSelected, gridIndex);
	}

	protected override UniTask RefreshGridProxyAsyncImpl(IGridProxy proxy, bool isSelected, int gridIndex, int displayIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TData data = GetData(gridIndex, displayIndex);
		return ((IGridProxy<TData>)proxy).RefreshAsync(data, isSelected, gridIndex);
	}

	private TData GetData(int gridIndex, int displayIndex)
	{
		TData val = default;
		List<TData> data = Data;
		if (data.Count > gridIndex)
		{
			val = data[gridIndex];
		}
		if (val == null && (object)DataProxyFunction != null)
		{
			val = ((Func<int, TData>)DataProxyFunction)(gridIndex);
			if (IsCacheProxyData && data.Count > gridIndex)
			{
				data[gridIndex] = val;
			}
		}
		return val;
	}

	public TData? TryGetCachedData(int gridIndex)
	{
		List<TData> data = Data;
		if (data.Count > gridIndex)
		{
			return data[gridIndex];
		}
		return default;
	}

	public TProxy? GetSelectedProxy()
	{
		return SelectedProxy as TProxy;
	}
}
