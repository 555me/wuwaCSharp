using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class GenericLayout<TProxy, TData> : IGridPreserver where TProxy : class, IGridProxy<TData>
{
	private class OperationParam
	{
		public IReadOnlyList<TData>? Data;

		public Action? CallBack;

		public bool PlayGridAnim;

		public OperationParam(IReadOnlyList<TData>? data = null, Action? callBack = null, bool playGridAnim = false)
		{
			Data = data;
			CallBack = callBack;
			PlayGridAnim = playGridAnim;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadGrid_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericLayout<TProxy, TData> _003C_003E4__this;

		public bool bShow;

		public int length;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayout<TProxy, TData> genericLayout = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = genericLayout.GridItemList.Count; i < length; i++)
					{
						UUIItem val = genericLayout.CreateGrid();
						if (val != null)
						{
							genericLayout.GridItemList.Add(val);
							list.Add(UniTask<TProxy>.op_Implicit(genericLayout.Delegate.CreateGridProxyAsync(i, ((UActorComponent)val).GetOwner(), bShow)));
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadGrid_003Ed__24>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshByDataAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? length;

		public IReadOnlyList<TData> data;

		public GenericLayout<TProxy, TData> _003C_003E4__this;

		public bool playGridAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayout<TProxy, TData> genericLayout = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int num2 = length ?? data.Count;
					UniTask val = genericLayout.UpdateDataInternal(data, num2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataAsync_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (playGridAnim && genericLayout.GridsController != null)
				{
					genericLayout.GridsController.PlayGridAnim(genericLayout.GetDisplayGridNum());
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshByDataDirectly_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IReadOnlyList<TData> data;

		public GenericLayout<TProxy, TData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayout<TProxy, TData> genericLayout = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0112;
				}
				int count = data.Count;
				if (count <= genericLayout.GridItemList.Count)
				{
					genericLayout.Delegate.SetData(data);
					genericLayout.Delegate.ClearSelectInfo();
					genericLayout.ProxyMap.Clear();
					for (int i = genericLayout.GridDisplayItemList.Count; i < count; i++)
					{
						UUIItem val2 = genericLayout.GridItemList[i];
						val2.SetUIActive(true);
						genericLayout.GridDisplayItemList.Add(val2);
						genericLayout.ProxyDisplayList.Add(genericLayout.Delegate.GetGridProxy(i));
					}
					if (genericLayout.IsRefreshAsync)
					{
						UniTask val3 = genericLayout.RefreshDisplayProxyListAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataDirectly_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_0112;
					}
					genericLayout.RefreshDisplayProxyListSync();
					goto IL_0121;
				}
				result = false;
				goto end_IL_000e;
				IL_0121:
				result = true;
				goto end_IL_000e;
				IL_0112:
				val.GetResult();
				goto IL_0121;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRefreshDisplayProxyInternalAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericLayout<TProxy, TData> _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayout<TProxy, TData> genericLayout = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = genericLayout.Delegate.RefreshGridProxyAsync(index, index);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDisplayProxyInternalAsync_003Ed__33>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				TProxy value = genericLayout.ProxyDisplayList[index];
				object key = genericLayout.GetKey(index);
				if (key != null)
				{
					genericLayout.ProxyMap[key] = value;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDisplayProxyListAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericLayout<TProxy, TData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayout<TProxy, TData> genericLayout = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				if (genericLayout.GridDisplayItemList.Count != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < genericLayout.GridDisplayItemList.Count; i++)
					{
						list.Add(genericLayout.RefreshDisplayProxyInternalAsync(i));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDisplayProxyListAsync_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateDataInternal_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int length;

		public GenericLayout<TProxy, TData> _003C_003E4__this;

		public IReadOnlyList<TData> data;

		private int _003CgridNum_003E5__2;

		private int _003ColdGridNum_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0440: Unknown result type (might be due to invalid IL or missing references)
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayout<TProxy, TData> genericLayout = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list;
				switch (num)
				{
				default:
				{
					_003CgridNum_003E5__2 = length;
					genericLayout.Delegate.SetData(data);
					genericLayout.Delegate.ClearSelectInfo();
					genericLayout.ProxyMap.Clear();
					int count = genericLayout.GridDisplayItemList.Count;
					if (_003CgridNum_003E5__2 <= count)
					{
						for (int i = _003CgridNum_003E5__2; i < count; i++)
						{
							genericLayout.GridItemList[i].SetUIActive(false);
						}
						genericLayout.GridDisplayItemList.RemoveRange(_003CgridNum_003E5__2, count - _003CgridNum_003E5__2);
						genericLayout.ProxyDisplayList.RemoveRange(_003CgridNum_003E5__2, count - _003CgridNum_003E5__2);
						if (genericLayout.IsRefreshAsync)
						{
							val2 = genericLayout.RefreshDisplayProxyListAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__34>(ref val, ref this);
								return;
							}
							goto IL_0130;
						}
						genericLayout.RefreshDisplayProxyListSync();
					}
					else
					{
						if (genericLayout.GridItemList.Count < _003CgridNum_003E5__2)
						{
							_003ColdGridNum_003E5__3 = genericLayout.GridItemList.Count;
							for (int j = count; j < _003ColdGridNum_003E5__3; j++)
							{
								UUIItem val3 = genericLayout.GridItemList[j];
								val3.SetUIActive(true);
								genericLayout.GridDisplayItemList.Add(val3);
								genericLayout.ProxyDisplayList.Add(genericLayout.Delegate.GetGridProxy(j));
							}
							if (genericLayout.IsRefreshAsync)
							{
								val2 = genericLayout.RefreshDisplayProxyListAsync();
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__34>(ref val, ref this);
									return;
								}
								goto IL_02e7;
							}
							genericLayout.RefreshDisplayProxyListSync();
							goto IL_02f6;
						}
						for (int k = count; k < _003CgridNum_003E5__2; k++)
						{
							UUIItem val4 = genericLayout.GridItemList[k];
							val4.SetUIActive(true);
							genericLayout.GridDisplayItemList.Add(val4);
							genericLayout.ProxyDisplayList.Add(genericLayout.Delegate.GetGridProxy(k));
						}
						if (genericLayout.IsRefreshAsync)
						{
							val2 = genericLayout.RefreshDisplayProxyListAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__34>(ref val, ref this);
								return;
							}
							goto IL_020e;
						}
						genericLayout.RefreshDisplayProxyListSync();
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0130;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020e;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02e7;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_035d;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0130:
					val.GetResult();
					goto end_IL_000e;
					IL_020e:
					val.GetResult();
					goto end_IL_000e;
					IL_02f6:
					val2 = genericLayout.LoadGrid(_003CgridNum_003E5__2, genericLayout.IsGridShowWhenCreate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_035d;
					IL_02e7:
					val.GetResult();
					goto IL_02f6;
					IL_035d:
					val.GetResult();
					list = (genericLayout.IsRefreshAsync ? new List<UniTask>() : null);
					for (int l = _003ColdGridNum_003E5__3; l < genericLayout.GridItemList.Count; l++)
					{
						UUIItem val5 = genericLayout.GridItemList[l];
						val5.SetUIActive(true);
						genericLayout.GridDisplayItemList.Add(val5);
						genericLayout.ProxyDisplayList.Add(genericLayout.Delegate.GetGridProxy(l));
						if (genericLayout.IsRefreshAsync)
						{
							list.Add(genericLayout.RefreshDisplayProxyInternalAsync(l));
						}
						else
						{
							genericLayout.RefreshDisplayProxyInternalSync(l);
						}
					}
					if (genericLayout.IsRefreshAsync && list != null && list.Count > 0)
					{
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__34>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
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

	private readonly UUILayoutBase? Layout;

	private readonly ScrollViewDelegate<TProxy, TData>? Delegate;

	private GridAppearAnimationBase? GridsController;

	public UUIInturnAnimController? AnimControllerComponent;

	private readonly List<UUIItem> GridItemList = new List<UUIItem>();

	private readonly List<UUIItem> GridDisplayItemList = new List<UUIItem>();

	private readonly List<TProxy> ProxyDisplayList = new List<TProxy>();

	private readonly Dictionary<object, TProxy> ProxyMap = new Dictionary<object, TProxy>();

	private readonly AUIBaseActor? TemplateGridActor;

	private readonly Queue<OperationParam> OperationQueue = (Queue<OperationParam>)(object)new Queue<GenericLayout<OperationParam, _003F>.OperationParam>(4);

	private bool Operating;

	public readonly bool IsRefreshAsync;

	public readonly bool IsGridShowWhenCreate = true;

	public bool IsLock => Operating;

	public GenericLayout(UUILayoutBase layout, Func<TProxy> gridProxyCreateFunction, AUIBaseActor? gridActor = null, bool isRefreshAsync = false, bool isGridShowWhenCreate = true)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		IsRefreshAsync = isRefreshAsync;
		IsGridShowWhenCreate = isGridShowWhenCreate;
		Layout = layout;
		AActor owner = ((UActorComponent)Layout).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		if (obj != null)
		{
			((AUIBaseActor)obj).OnPreDestroyed.Add((Action<AActor>)OnDestroy);
		}
		if (gridActor == null)
		{
			UUIItem attachUIChild = ((ULGUIBehaviour)layout).RootUIComp.Get().GetAttachUIChild(0);
			AActor obj2 = ((attachUIChild != null) ? ((UActorComponent)attachUIChild).GetOwner() : null);
			TemplateGridActor = (AUIBaseActor?)(object)((obj2 is AUIBaseActor) ? obj2 : null);
		}
		else
		{
			TemplateGridActor = gridActor;
		}
		if (TemplateGridActor != null)
		{
			TemplateGridActor.GetUIItem().SetUIActive(false);
			Delegate = new ScrollViewDelegate<TProxy, TData>(gridProxyCreateFunction);
			GridsController = new InTurnGridAppearAnimation(this);
			GridsController.RegisterAnimController();
		}
	}

	private void Lock()
	{
		Operating = true;
	}

	private void Unlock()
	{
		Operating = false;
		if (((Queue<GenericLayout<OperationParam, _003F>.OperationParam>)(object)OperationQueue).Size > 0)
		{
			OperationParam operationParam = (OperationParam)(object)((Queue<GenericLayout<OperationParam, _003F>.OperationParam>)(object)OperationQueue).Pop();
			RefreshByData(operationParam.Data, operationParam.CallBack, operationParam.PlayGridAnim);
		}
	}

	public UUIItem? GetRootUiItem()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUILayoutBase? layout = Layout;
		Nullable val = ((layout != null) ? new Nullable(((ULGUIBehaviour)layout).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}

	private UUIItem? CreateGrid()
	{
		return LguiUtil.Instance.CopyItem(TemplateGridActor.GetUIItem(), (USceneComponent?)(object)GetRootUiItem());
	}

	public object? GetKey(int gridIndex)
	{
		if (gridIndex < 0 || gridIndex >= ProxyDisplayList.Count)
		{
			return null;
		}
		TProxy val = ProxyDisplayList[gridIndex];
		IReadOnlyList<TData> datas = Delegate.GetDatas();
		if (gridIndex >= datas.Count)
		{
			return null;
		}
		return val.GetKey(datas[gridIndex], gridIndex);
	}

	public int? GetGridIndexByKey<T>(T key)
	{
		if (ProxyMap.TryGetValue(key, out var value))
		{
			return value.GridIndex;
		}
		return null;
	}

	public void ClearChildren()
	{
		foreach (UUIItem gridItem in GridItemList)
		{
			AActor owner = ((UActorComponent)gridItem).GetOwner();
			if (owner != null && ((UnrealObject)owner).IsValid())
			{
				ULGUIBPLibrary.DestroyActorWithHierarchy(owner, true);
			}
		}
		GridItemList.Clear();
		GridDisplayItemList.Clear();
		ProxyDisplayList.Clear();
		ProxyMap.Clear();
	}

	[AsyncStateMachine(typeof(GenericLayout<, >._003CLoadGrid_003Ed__24))]
	public UniTask LoadGrid(int length, bool bShow = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadGrid_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.length = length;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadGrid_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(GenericLayout<, >._003CRefreshByDataDirectly_003Ed__25))]
	public UniTask<bool> RefreshByDataDirectly(IReadOnlyList<TData> data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataDirectly_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataDirectly_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool RefreshByDataDirectlySync(IReadOnlyList<TData> data)
	{
		int count = data.Count;
		if (count > GridItemList.Count)
		{
			return false;
		}
		Delegate.SetData(data);
		Delegate.ClearSelectInfo();
		ProxyMap.Clear();
		int count2 = GridDisplayItemList.Count;
		if (count > count2)
		{
			for (int i = count2; i < count; i++)
			{
				UUIItem val = GridItemList[i];
				val.SetUIActive(true);
				GridDisplayItemList.Add(val);
				ProxyDisplayList.Add(Delegate.GetGridProxy(i));
			}
		}
		for (int j = count; j < GridItemList.Count; j++)
		{
			GridItemList[j].SetUIActive(false);
		}
		if (GridDisplayItemList.Count > count)
		{
			GridDisplayItemList.RemoveRange(count, GridDisplayItemList.Count - count);
		}
		if (ProxyDisplayList.Count > count)
		{
			ProxyDisplayList.RemoveRange(count, ProxyDisplayList.Count - count);
		}
		RefreshDisplayProxyListSync();
		return true;
	}

	public void RefreshByData(IReadOnlyList<TData> data, Action? callBack = null, bool playGridAnim = false)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(data, callBack, playGridAnim);
			((Queue<GenericLayout<OperationParam, _003F>.OperationParam>)(object)OperationQueue).Push((GenericLayout<OperationParam, _003F>.OperationParam)(object)operationParam);
			return;
		}
		Lock();
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RefreshByDataAsync(data, playGridAnim), (Action)(() =>
		{
			callBack?.Invoke();
			Unlock();
		})));
	}

	[AsyncStateMachine(typeof(GenericLayout<, >._003CRefreshByDataAsync_003Ed__28))]
	public UniTask RefreshByDataAsync(IReadOnlyList<TData> data, bool playGridAnim = false, int? length = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.playGridAnim = playGridAnim;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshWithoutDataSync()
	{
		RefreshDisplayProxyListSync();
	}

	private void RefreshDisplayProxyListSync()
	{
		if (GridDisplayItemList.Count != 0)
		{
			for (int i = 0; i < GridDisplayItemList.Count; i++)
			{
				RefreshDisplayProxyInternalSync(i);
			}
		}
	}

	[AsyncStateMachine(typeof(GenericLayout<, >._003CRefreshDisplayProxyListAsync_003Ed__31))]
	private UniTask RefreshDisplayProxyListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDisplayProxyListAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDisplayProxyListAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDisplayProxyInternalSync(int index)
	{
		Delegate.RefreshGridProxy(index, index);
		TProxy value = ProxyDisplayList[index];
		object key = GetKey(index);
		if (key != null)
		{
			ProxyMap[key] = value;
		}
	}

	[AsyncStateMachine(typeof(GenericLayout<, >._003CRefreshDisplayProxyInternalAsync_003Ed__33))]
	private UniTask RefreshDisplayProxyInternalAsync(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDisplayProxyInternalAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDisplayProxyInternalAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(GenericLayout<, >._003CUpdateDataInternal_003Ed__34))]
	private UniTask UpdateDataInternal(IReadOnlyList<TData> data, int length)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDataInternal_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDataInternal_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetItemByIndex(int index)
	{
		if (index < 0 || index >= GridDisplayItemList.Count)
		{
			return null;
		}
		return GridDisplayItemList[index];
	}

	public UUIItem? GetItemByKey(object key)
	{
		TProxy layoutItemByKey = GetLayoutItemByKey(key);
		return GridDisplayItemList[layoutItemByKey.GridIndex];
	}

	public TProxy? GetLayoutItemByKey(object key)
	{
		if (ProxyMap.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<object, TProxy> GetLayoutItemMap()
	{
		return ProxyMap;
	}

	public List<TProxy> GetLayoutItemList()
	{
		return ProxyDisplayList;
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
		return Delegate.GetDatas();
	}

	public void SelectGridProxy(int gridIndex, bool fireEvent = false)
	{
		Delegate.SelectGridProxy(gridIndex, gridIndex, fireEvent);
	}

	public void SelectGridProxyByKey(object key, bool fireEvent = false)
	{
		int? gridIndexByKey = GetGridIndexByKey(key);
		if (gridIndexByKey.HasValue)
		{
			SelectGridProxy(gridIndexByKey.Value, fireEvent);
		}
	}

	public void DeselectCurrentGridProxy()
	{
		Delegate.DeselectCurrentGridProxy(fireEvent: false);
	}

	public int GetSelectedGridIndex()
	{
		return Delegate.GetSelectedGridIndex();
	}

	public TProxy? GetSelectedProxy()
	{
		return Delegate.GetSelectedProxy();
	}

	public void BindLateUpdate(Action<float> callBack)
	{
		((ULGUIBehaviour)Layout).OnLateUpdate.Bind(callBack);
	}

	public void UnBindLateUpdate()
	{
		((FScriptDelegate)((ULGUIBehaviour)Layout).OnLateUpdate).Unbind();
	}

	public void SetActive(bool bActive)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUILayoutBase? layout = Layout;
		if (layout != null)
		{
			((ULGUIBehaviour)layout).RootUIComp.Get().SetUIActive(bActive);
		}
	}

	private void OnDestroy(AActor? actor)
	{
		UnBindLateUpdate();
	}

	public int GetDisplayGridNum()
	{
		return ProxyDisplayList.Count;
	}

	public int GetPreservedGridNum()
	{
		return GridItemList.Count;
	}

	public int GetDisplayGridStartIndex()
	{
		return 0;
	}

	public int GetDisplayGridEndIndex()
	{
		return GetDisplayGridNum() - 1;
	}

	public UUIItem GetGrid(int gridIndex)
	{
		if (gridIndex < 0 || gridIndex >= GridDisplayItemList.Count)
		{
			return null;
		}
		return GridDisplayItemList[gridIndex];
	}

	public UUIItem GetGridByDisplayIndex(int displayIndex)
	{
		return GetGrid(displayIndex);
	}

	public float GetGridAnimationInterval()
	{
		return Layout.GetGridAnimationInterval();
	}

	public float GetGridAnimationStartTime()
	{
		return Layout.GetGridAnimationStartTime();
	}

	public void NotifyAnimationStart()
	{
		Layout.SetInAnimation(true);
	}

	public void NotifyAnimationEnd()
	{
		Layout.SetInAnimation(false);
	}

	public UUIInturnAnimController? GetUiAnimController()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (AnimControllerComponent == null)
		{
			UUILayoutBase? layout = Layout;
			UActorComponent obj = ((layout != null) ? ((UActorComponent)layout).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
			AnimControllerComponent = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
		}
		return AnimControllerComponent;
	}

	public void PlayGridAnim()
	{
		if (GridsController != null)
		{
			GridsController.PlayGridAnim(GetDisplayGridNum());
		}
	}

	public void RefreshGridProxyByKey<T>(T key)
	{
		int? gridIndexByKey = GetGridIndexByKey(key);
		if (gridIndexByKey.HasValue)
		{
			Delegate.RefreshGridProxy(gridIndexByKey.Value, gridIndexByKey.Value);
		}
	}
}
