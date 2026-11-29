using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class ScrollViewDelegate<TProxy, TData> : IScrollViewDelegate<TProxy, TData> where TProxy : class, IGridProxy<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGridProxyAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TProxy> _003C_003Et__builder;

		public int displayIndex;

		public ScrollViewDelegate<TProxy, TData> _003C_003E4__this;

		public bool bShow;

		public AActor actor;

		private TProxy _003Cproxy_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScrollViewDelegate<TProxy, TData> scrollViewDelegate = _003C_003E4__this;
			TProxy result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0183;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f9;
				}
				if (displayIndex >= scrollViewDelegate.Proxies.Count || scrollViewDelegate.Proxies[displayIndex] == null)
				{
					_003Cproxy_003E5__2 = scrollViewDelegate.ProxyCreateFunction();
					_003Cproxy_003E5__2.ScrollViewDelegate = scrollViewDelegate;
					while (scrollViewDelegate.Proxies.Count <= displayIndex)
					{
						scrollViewDelegate.Proxies.Add(null);
						scrollViewDelegate.ProxyValidBits.Add(item: false);
					}
					scrollViewDelegate.Proxies[displayIndex] = _003Cproxy_003E5__2;
					scrollViewDelegate.ProxyValidBits[displayIndex] = false;
					UniTask val2;
					if (bShow)
					{
						val2 = _003Cproxy_003E5__2.CreateThenShowByActorAsync(actor);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridProxyAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_0183;
					}
					val2 = _003Cproxy_003E5__2.CreateByActorAsync(actor);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridProxyAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_01f9;
				}
				Log.Instance.Error((ELogModule)89, (ELogAuthor)44, "Proxy已经存在", new ReadOnlySpan<(string, object)>(("displayIndex", (object)displayIndex)));
				result = scrollViewDelegate.Proxies[displayIndex];
				goto end_IL_000e;
				IL_0200:
				scrollViewDelegate.ProxyValidBits[displayIndex] = true;
				result = _003Cproxy_003E5__2;
				goto end_IL_000e;
				IL_0183:
				val.GetResult();
				goto IL_0200;
				IL_01f9:
				val.GetResult();
				goto IL_0200;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cproxy_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cproxy_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshGridProxyAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int gridIndex;

		public ScrollViewDelegate<TProxy, TData> _003C_003E4__this;

		public int displayIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScrollViewDelegate<TProxy, TData> scrollViewDelegate = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024c;
				}
				if (gridIndex >= scrollViewDelegate.DataLength || displayIndex >= scrollViewDelegate.Proxies.Count)
				{
					Log.Instance.Warn((ELogModule)89, (ELogAuthor)44, $"参数值非法 gridIndex: {gridIndex} displayIndex: {displayIndex} Data.length: {scrollViewDelegate.DataLength} Proxies.length: {scrollViewDelegate.Proxies.Count}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					TProxy gridProxy = scrollViewDelegate.GetGridProxy(displayIndex);
					if (gridProxy != null)
					{
						bool flag = gridIndex != -1 && gridIndex == scrollViewDelegate.SelectedGridIndex;
						if (flag && scrollViewDelegate.SelectedProxy == null)
						{
							scrollViewDelegate.SelectedProxy = gridProxy;
						}
						TData data = scrollViewDelegate.GetData(gridIndex, displayIndex);
						gridProxy.GridIndex = gridIndex;
						gridProxy.DisplayIndex = displayIndex;
						UniTask val2 = gridProxy.RefreshAsync(data, flag, gridIndex);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGridProxyAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_024c;
					}
					Log.Instance.Error((ELogModule)89, (ELogAuthor)44, $"Proxy获取异常 gridIndex: {gridIndex} displayIndex: {displayIndex} Data.length: {scrollViewDelegate.DataLength} Proxies.length: {scrollViewDelegate.Proxies.Count}", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_024c:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private List<TData> Data = new List<TData>();

	private int DataLength;

	private readonly List<TProxy?> Proxies = new List<TProxy>();

	private readonly List<bool> ProxyValidBits = new List<bool>();

	private Func<TProxy>? ProxyCreateFunction;

	private Func<int, TData>? DataProxyFunction;

	private bool IsCacheProxyData;

	private int SelectedGridIndex = -1;

	private TProxy? SelectedProxy;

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
		return Data.AsReadOnly();
	}

	public void SetDataProxy(Func<int, TData> dataProxyFunction, int dataLength, bool cacheData = true)
	{
		ClearData();
		DataProxyFunction = dataProxyFunction;
		DataLength = dataLength;
		IsCacheProxyData = cacheData;
	}

	public void OnGridsUpdate(int gridIndex, int displayIndex, int startGridIndex, int endGridIndex)
	{
		if (gridIndex >= DataLength || displayIndex >= Proxies.Count)
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)44, $"参数值非法 gridIndex: {gridIndex} displayIndex: {displayIndex} Data.length: {DataLength} Proxies.length: {Proxies.Count}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (SelectedGridIndex != -1 && (SelectedGridIndex < startGridIndex || SelectedGridIndex > endGridIndex))
			{
				SelectedProxy = null;
			}
			if (displayIndex < ProxyValidBits.Count)
			{
				ProxyValidBits[displayIndex] = true;
			}
			RefreshGridProxy(gridIndex, displayIndex);
		}
	}

	public void RefreshGridProxy(int gridIndex, int displayIndex)
	{
		if (gridIndex >= DataLength || displayIndex >= Proxies.Count)
		{
			Log.Instance.Warn((ELogModule)89, (ELogAuthor)44, $"参数值非法 gridIndex: {gridIndex} displayIndex: {displayIndex} Data.length: {DataLength} Proxies.length: {Proxies.Count}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TProxy gridProxy = GetGridProxy(displayIndex);
		if (gridProxy == null)
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)44, $"Proxy获取异常 gridIndex: {gridIndex} displayIndex: {displayIndex} Data.length: {DataLength} Proxies.length: {Proxies.Count}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			bool flag = gridIndex != -1 && gridIndex == SelectedGridIndex;
			if (flag && SelectedProxy == null)
			{
				SelectedProxy = gridProxy;
			}
			TData data = GetData(gridIndex, displayIndex);
			gridProxy.GridIndex = gridIndex;
			gridProxy.DisplayIndex = displayIndex;
			gridProxy.Refresh(data, flag, gridIndex);
		}
	}

	[AsyncStateMachine(typeof(ScrollViewDelegate<, >._003CRefreshGridProxyAsync_003Ed__15))]
	public UniTask RefreshGridProxyAsync(int gridIndex, int displayIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshGridProxyAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridIndex = gridIndex;
		obj.displayIndex = displayIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshGridProxyAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TData GetData(int gridIndex, int displayIndex)
	{
		TData val = default;
		if (Data.Count > gridIndex)
		{
			val = Data[gridIndex];
		}
		if (val == null && DataProxyFunction != null)
		{
			val = DataProxyFunction(gridIndex);
			if (IsCacheProxyData && Data.Count > gridIndex)
			{
				Data[gridIndex] = val;
			}
		}
		return val;
	}

	public TData? TryGetCachedData(int gridIndex)
	{
		if (Data.Count > gridIndex)
		{
			return Data[gridIndex];
		}
		return default;
	}

	public TProxy CreateGridProxy(int displayIndex, AActor actor)
	{
		if (displayIndex < Proxies.Count && Proxies[displayIndex] != null)
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)44, "Proxy已经存在", default(ReadOnlySpan<(string, object)>));
			return Proxies[displayIndex];
		}
		TProxy val = ProxyCreateFunction();
		val.CreateThenShowByActor(actor);
		while (Proxies.Count <= displayIndex)
		{
			Proxies.Add(null);
			ProxyValidBits.Add(item: false);
		}
		Proxies[displayIndex] = val;
		ProxyValidBits[displayIndex] = false;
		val.ScrollViewDelegate = this;
		return val;
	}

	[AsyncStateMachine(typeof(ScrollViewDelegate<, >._003CCreateGridProxyAsync_003Ed__19))]
	public UniTask<TProxy> CreateGridProxyAsync(int displayIndex, AActor actor, bool bShow = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGridProxyAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<TProxy>.Create();
		obj._003C_003E4__this = this;
		obj.displayIndex = displayIndex;
		obj.actor = actor;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGridProxyAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public TProxy? GetGridProxy(int displayIndex)
	{
		if (displayIndex >= ProxyValidBits.Count || displayIndex < 0 || !ProxyValidBits[displayIndex])
		{
			return null;
		}
		if (displayIndex < Proxies.Count)
		{
			return Proxies[displayIndex];
		}
		Log.Instance.Error((ELogModule)89, (ELogAuthor)44, "无法获取Proxy", new ReadOnlySpan<(string, object)>(("DisplayIndex", (object)displayIndex)));
		return null;
	}

	public void ClearGridProxy(int gridIndex, int displayIndex)
	{
		GetGridProxy(displayIndex)?.Clear();
	}

	public void SelectGridProxy(int gridIndex, int displayIndex, bool fireEvent)
	{
		if (SelectedGridIndex != gridIndex)
		{
			DeselectCurrentGridProxy(fireEvent);
			TProxy gridProxy = GetGridProxy(displayIndex);
			if (gridProxy != null)
			{
				gridProxy.OnSelected(fireEvent);
				SelectedProxy = gridProxy;
			}
			SelectedGridIndex = gridIndex;
		}
	}

	public void DeselectCurrentGridProxy(bool fireEvent)
	{
		SelectedGridIndex = -1;
		if (SelectedProxy != null)
		{
			SelectedProxy.OnDeselected(fireEvent);
			SelectedProxy = null;
		}
	}

	public void ClearSelectInfo()
	{
		SelectedGridIndex = -1;
		SelectedProxy = null;
	}

	public TProxy? GetSelectedProxy()
	{
		return SelectedProxy;
	}

	public int GetSelectedGridIndex()
	{
		return SelectedGridIndex;
	}

	public int GetDataLength()
	{
		return DataLength;
	}

	public bool IsProxyValid(int displayIndex)
	{
		if (displayIndex < ProxyValidBits.Count)
		{
			return ProxyValidBits[displayIndex];
		}
		return false;
	}

	public void ClearData()
	{
		Data.Clear();
		DataLength = 0;
	}

	public void Destroy()
	{
		ClearData();
		foreach (TProxy proxy in Proxies)
		{
			proxy.ScrollViewDelegate = null;
		}
		Proxies.Clear();
		ProxyValidBits.Clear();
		ProxyCreateFunction = null;
		DataProxyFunction = null;
	}
}
