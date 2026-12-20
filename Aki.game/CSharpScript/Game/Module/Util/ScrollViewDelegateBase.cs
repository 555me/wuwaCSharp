using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public abstract class ScrollViewDelegateBase : IScrollViewDelegate
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGridProxyAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IGridProxy> _003C_003Et__builder;

		public int displayIndex;

		public ScrollViewDelegateBase _003C_003E4__this;

		public bool bShow;

		public AActor actor;

		private IGridProxy _003Cproxy_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScrollViewDelegateBase scrollViewDelegateBase = _003C_003E4__this;
			IGridProxy result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016b;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d9;
				}
				if (displayIndex >= scrollViewDelegateBase.Proxies.Count || scrollViewDelegateBase.Proxies[displayIndex] == null)
				{
					_003Cproxy_003E5__2 = scrollViewDelegateBase.ProxyCreateFunction();
					_003Cproxy_003E5__2.ScrollViewDelegate = scrollViewDelegateBase;
					while (scrollViewDelegateBase.Proxies.Count <= displayIndex)
					{
						scrollViewDelegateBase.Proxies.Add(null);
						scrollViewDelegateBase.ProxyValidBits.Add(item: false);
					}
					scrollViewDelegateBase.Proxies[displayIndex] = _003Cproxy_003E5__2;
					scrollViewDelegateBase.ProxyValidBits[displayIndex] = false;
					UniTask val2;
					if (bShow)
					{
						val2 = _003Cproxy_003E5__2.CreateThenShowByActorAsync(actor);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridProxyAsync_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_016b;
					}
					val2 = _003Cproxy_003E5__2.CreateByActorAsync(actor);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridProxyAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_01d9;
				}
				Log.Instance.Error((ELogModule)89, (ELogAuthor)44, "Proxy已经存在", new ReadOnlySpan<(string, object)>(("displayIndex", (object)displayIndex)));
				result = scrollViewDelegateBase.Proxies[displayIndex];
				goto end_IL_000e;
				IL_01e0:
				scrollViewDelegateBase.ProxyValidBits[displayIndex] = true;
				result = _003Cproxy_003E5__2;
				goto end_IL_000e;
				IL_016b:
				val.GetResult();
				goto IL_01e0;
				IL_01d9:
				val.GetResult();
				goto IL_01e0;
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

	protected int DataLength;

	protected Delegate? DataProxyFunction;

	protected readonly List<IGridProxy?> Proxies = new List<IGridProxy>();

	protected readonly List<bool> ProxyValidBits = new List<bool>();

	protected Func<IGridProxy>? ProxyCreateFunction;

	protected bool IsCacheProxyData;

	protected int SelectedGridIndex = -1;

	protected IGridProxy? SelectedProxy;

	protected abstract IList GenericData { get; }

	protected abstract void RefreshGridProxyImpl(IGridProxy proxy, bool isSelected, int gridIndex, int displayIndex);

	protected abstract UniTask RefreshGridProxyAsyncImpl(IGridProxy proxy, bool isSelected, int gridIndex, int displayIndex);

	protected void SetDataProxyInternal(Delegate dataProxyFunction, int dataLength, bool cacheData)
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

	protected (IGridProxy?, bool) RefreshGridProxyInternal(int gridIndex, int displayIndex)
	{
		if (gridIndex >= DataLength || displayIndex >= Proxies.Count)
		{
			Log.Instance.Warn((ELogModule)89, (ELogAuthor)44, $"参数值非法 gridIndex: {gridIndex} displayIndex: {displayIndex} Data.length: {DataLength} Proxies.length: {Proxies.Count}", default(ReadOnlySpan<(string, object)>));
			return default;
		}
		IGridProxy gridProxy = GetGridProxy(displayIndex);
		if (gridProxy == null)
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)44, $"Proxy获取异常 gridIndex: {gridIndex} displayIndex: {displayIndex} Data.length: {DataLength} Proxies.length: {Proxies.Count}", default(ReadOnlySpan<(string, object)>));
			return default;
		}
		bool flag = gridIndex != -1 && gridIndex == SelectedGridIndex;
		if (flag && SelectedProxy == null)
		{
			SelectedProxy = gridProxy;
		}
		gridProxy.GridIndex = gridIndex;
		gridProxy.DisplayIndex = displayIndex;
		return (gridProxy, flag);
	}

	public void RefreshGridProxy(int gridIndex, int displayIndex)
	{
		var (gridProxy, isSelected) = RefreshGridProxyInternal(gridIndex, displayIndex);
		if (gridProxy != null)
		{
			RefreshGridProxyImpl(gridProxy, isSelected, gridIndex, displayIndex);
		}
	}

	public UniTask RefreshGridProxyAsync(int gridIndex, int displayIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		var (gridProxy, isSelected) = RefreshGridProxyInternal(gridIndex, displayIndex);
		if (gridProxy != null)
		{
			return RefreshGridProxyAsyncImpl(gridProxy, isSelected, gridIndex, displayIndex);
		}
		return UniTask.CompletedTask;
	}

	public IGridProxy CreateGridProxy(int displayIndex, AActor actor)
	{
		if (displayIndex < Proxies.Count && Proxies[displayIndex] != null)
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)44, "Proxy已经存在", default(ReadOnlySpan<(string, object)>));
			return Proxies[displayIndex];
		}
		IGridProxy gridProxy = ProxyCreateFunction();
		gridProxy.CreateThenShowByActor(actor);
		while (Proxies.Count <= displayIndex)
		{
			Proxies.Add(null);
			ProxyValidBits.Add(item: false);
		}
		Proxies[displayIndex] = gridProxy;
		ProxyValidBits[displayIndex] = false;
		gridProxy.ScrollViewDelegate = this;
		return gridProxy;
	}

	[AsyncStateMachine(typeof(_003CCreateGridProxyAsync_003Ed__18))]
	public UniTask<IGridProxy> CreateGridProxyAsync(int displayIndex, AActor actor, bool bShow = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGridProxyAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IGridProxy>.Create();
		obj._003C_003E4__this = this;
		obj.displayIndex = displayIndex;
		obj.actor = actor;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGridProxyAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public IGridProxy? GetGridProxy(int displayIndex)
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
			IGridProxy gridProxy = GetGridProxy(displayIndex);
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
		GenericData.Clear();
		DataLength = 0;
	}

	public void Destroy()
	{
		ClearData();
		foreach (IGridProxy proxy in Proxies)
		{
			proxy.ScrollViewDelegate = null;
		}
		Proxies.Clear();
		ProxyValidBits.Clear();
		ProxyCreateFunction = null;
		DataProxyFunction = null;
	}
}
