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

public abstract class GenericLayoutBase : IGridPreserver
{
	protected class OperationParam(IEnumerable? data = null, int dataLength = 0, Action? callBack = null, bool playGridAnim = false)
	{
		public IEnumerable? Data = data;

		public int DataLength = dataLength;

		public Action? CallBack = callBack;

		public bool PlayGridAnim = playGridAnim;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadGrid_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericLayoutBase _003C_003E4__this;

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
			GenericLayoutBase genericLayoutBase = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = genericLayoutBase.GridItemList.Count; i < length; i++)
					{
						UUIItem val = genericLayoutBase.CreateGrid();
						if (val != null)
						{
							genericLayoutBase.GridItemList.Add(val);
							list.Add(UniTask<IGridProxy>.op_Implicit(genericLayoutBase.Delegate.CreateGridProxyAsync(i, ((UActorComponent)val).GetOwner(), bShow)));
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadGrid_003Ed__31>(ref val3, ref this);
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
	private struct _003CRefreshByDataAsyncInternal_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericLayoutBase _003C_003E4__this;

		public IEnumerable data;

		public int dataLength;

		public bool playGridAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayoutBase genericLayoutBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = genericLayoutBase.UpdateDataInternal(data, dataLength);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataAsyncInternal_003Ed__35>(ref val2, ref this);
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
				if (playGridAnim && genericLayoutBase.GridsController != null)
				{
					genericLayoutBase.GridsController.PlayGridAnim(genericLayoutBase.GetDisplayGridNum());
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
	private struct _003CRefreshByDataDirectlyInternal_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int gridNum;

		public GenericLayoutBase _003C_003E4__this;

		public IEnumerable data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayoutBase genericLayoutBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0106;
				}
				if (gridNum <= genericLayoutBase.GridItemList.Count)
				{
					genericLayoutBase.SetData(data);
					genericLayoutBase.Delegate.ClearSelectInfo();
					genericLayoutBase.GenericProxyMap.Clear();
					for (int i = genericLayoutBase.GridDisplayItemList.Count; i < gridNum; i++)
					{
						UUIItem val2 = genericLayoutBase.GridItemList[i];
						val2.SetUIActive(true);
						genericLayoutBase.GridDisplayItemList.Add(val2);
						genericLayoutBase.GenericProxyDisplayList.Add(genericLayoutBase.Delegate.GetGridProxy(i));
					}
					if (genericLayoutBase.IsRefreshAsync)
					{
						UniTask val3 = genericLayoutBase.RefreshDisplayProxyListAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataDirectlyInternal_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_0106;
					}
					genericLayoutBase.RefreshDisplayProxyListSync();
					goto IL_0115;
				}
				result = false;
				goto end_IL_000e;
				IL_0115:
				result = true;
				goto end_IL_000e;
				IL_0106:
				val.GetResult();
				goto IL_0115;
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
	private struct _003CRefreshDisplayProxyInternalAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericLayoutBase _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayoutBase genericLayoutBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = genericLayoutBase.RefreshGridProxyAsync(index, index);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDisplayProxyInternalAsync_003Ed__40>(ref val2, ref this);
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
				object key = genericLayoutBase.GetKey(index);
				if (key != null)
				{
					genericLayoutBase.GenericProxyMap[key] = genericLayoutBase.GenericProxyDisplayList[index];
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
	private struct _003CRefreshDisplayProxyListAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericLayoutBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayoutBase genericLayoutBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				if (genericLayoutBase.GridDisplayItemList.Count != 0)
				{
					UniTask[] array = new UniTask[genericLayoutBase.GridDisplayItemList.Count];
					for (int i = 0; i < genericLayoutBase.GridDisplayItemList.Count; i++)
					{
						array[i] = genericLayoutBase.RefreshDisplayProxyInternalAsync(i);
					}
					UniTask val2 = UniTask.WhenAll(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDisplayProxyListAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_00b3:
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
	private struct _003CUpdateDataInternal_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int length;

		public GenericLayoutBase _003C_003E4__this;

		public IEnumerable data;

		private int _003CgridNum_003E5__2;

		private IList _003CgenericProxyDisplayList_003E5__3;

		private int _003ColdGridNum_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0457: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0425: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericLayoutBase genericLayoutBase = _003C_003E4__this;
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
					genericLayoutBase.SetData(data);
					genericLayoutBase.Delegate.ClearSelectInfo();
					genericLayoutBase.GenericProxyMap.Clear();
					int count = genericLayoutBase.GridDisplayItemList.Count;
					if (_003CgridNum_003E5__2 <= count)
					{
						for (int i = _003CgridNum_003E5__2; i < count; i++)
						{
							genericLayoutBase.GridItemList[i].SetUIActive(false);
						}
						genericLayoutBase.GridDisplayItemList.RemoveRange(_003CgridNum_003E5__2, count - _003CgridNum_003E5__2);
						genericLayoutBase.ProxyDisplayListRemoveRange(_003CgridNum_003E5__2, count - _003CgridNum_003E5__2);
						if (genericLayoutBase.IsRefreshAsync)
						{
							val2 = genericLayoutBase.RefreshDisplayProxyListAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__41>(ref val, ref this);
								return;
							}
							goto IL_0126;
						}
						genericLayoutBase.RefreshDisplayProxyListSync();
					}
					else
					{
						_003CgenericProxyDisplayList_003E5__3 = genericLayoutBase.GenericProxyDisplayList;
						if (genericLayoutBase.GridItemList.Count < _003CgridNum_003E5__2)
						{
							_003ColdGridNum_003E5__4 = genericLayoutBase.GridItemList.Count;
							for (int j = count; j < _003ColdGridNum_003E5__4; j++)
							{
								UUIItem val3 = genericLayoutBase.GridItemList[j];
								val3.SetUIActive(true);
								genericLayoutBase.GridDisplayItemList.Add(val3);
								_003CgenericProxyDisplayList_003E5__3.Add(genericLayoutBase.Delegate.GetGridProxy(j));
							}
							if (genericLayoutBase.IsRefreshAsync)
							{
								val2 = genericLayoutBase.RefreshDisplayProxyListAsync();
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__41>(ref val, ref this);
									return;
								}
								goto IL_02eb;
							}
							genericLayoutBase.RefreshDisplayProxyListSync();
							goto IL_02fa;
						}
						for (int k = count; k < _003CgridNum_003E5__2; k++)
						{
							UUIItem val4 = genericLayoutBase.GridItemList[k];
							val4.SetUIActive(true);
							genericLayoutBase.GridDisplayItemList.Add(val4);
							_003CgenericProxyDisplayList_003E5__3.Add(genericLayoutBase.Delegate.GetGridProxy(k));
						}
						if (genericLayoutBase.IsRefreshAsync)
						{
							val2 = genericLayoutBase.RefreshDisplayProxyListAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__41>(ref val, ref this);
								return;
							}
							goto IL_0211;
						}
						genericLayoutBase.RefreshDisplayProxyListSync();
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0126;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0211;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02eb;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0361;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0126:
					val.GetResult();
					goto end_IL_000e;
					IL_0211:
					val.GetResult();
					goto end_IL_000e;
					IL_02fa:
					val2 = genericLayoutBase.LoadGrid(_003CgridNum_003E5__2, genericLayoutBase.IsGridShowWhenCreate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_0361;
					IL_02eb:
					val.GetResult();
					goto IL_02fa;
					IL_0361:
					val.GetResult();
					list = (genericLayoutBase.IsRefreshAsync ? new List<UniTask>(genericLayoutBase.GridItemList.Count - _003ColdGridNum_003E5__4) : null);
					for (int l = _003ColdGridNum_003E5__4; l < genericLayoutBase.GridItemList.Count; l++)
					{
						UUIItem val5 = genericLayoutBase.GridItemList[l];
						val5.SetUIActive(true);
						genericLayoutBase.GridDisplayItemList.Add(val5);
						_003CgenericProxyDisplayList_003E5__3.Add(genericLayoutBase.Delegate.GetGridProxy(l));
						if (genericLayoutBase.IsRefreshAsync)
						{
							list.Add(genericLayoutBase.RefreshDisplayProxyInternalAsync(l));
						}
						else
						{
							genericLayoutBase.RefreshDisplayProxyInternalSync(l);
						}
					}
					if (genericLayoutBase.IsRefreshAsync && list != null && list.Count > 0)
					{
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataInternal_003Ed__41>(ref val, ref this);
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
				_003CgenericProxyDisplayList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgenericProxyDisplayList_003E5__3 = null;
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

	protected readonly UUILayoutBase? Layout;

	protected ScrollViewDelegateBase? Delegate;

	protected GridAppearAnimationBase? GridsController;

	public UUIInturnAnimController? AnimControllerComponent;

	protected readonly List<UUIItem> GridItemList = new List<UUIItem>();

	protected readonly List<UUIItem> GridDisplayItemList = new List<UUIItem>();

	protected readonly AUIBaseActor? TemplateGridActor;

	protected readonly Queue<OperationParam> OperationQueue = new Queue<OperationParam>(4);

	protected bool Operating;

	public readonly bool IsRefreshAsync;

	public readonly bool IsGridShowWhenCreate;

	protected abstract IList GenericProxyDisplayList { get; }

	protected abstract IDictionary GenericProxyMap { get; }

	public bool IsLock => Operating;

	protected GenericLayoutBase(UUILayoutBase layout, AUIBaseActor? gridActor = null, bool isRefreshAsync = false, bool isGridShowWhenCreate = true)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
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
			GridsController = new InTurnGridAppearAnimation(this);
			GridsController.RegisterAnimController();
		}
	}

	protected abstract void SetData(IEnumerable data);

	protected abstract void RefreshGridProxy(int gridIndex, int displayIndex);

	protected abstract UniTask RefreshGridProxyAsync(int gridIndex, int displayIndex);

	public abstract object? GetKey(int gridIndex);

	protected abstract IGridProxy? ProxyMapTryGet(object key);

	protected abstract void ProxyDisplayListRemoveRange(int index, int count);

	private void Lock()
	{
		Operating = true;
	}

	private void Unlock()
	{
		Operating = false;
		if (OperationQueue.Size > 0)
		{
			OperationParam operationParam = OperationQueue.Pop();
			RefreshByDataInternal(operationParam.Data, operationParam.DataLength, operationParam.CallBack, operationParam.PlayGridAnim);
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

	public int? GetGridIndexByKey(object key)
	{
		return ProxyMapTryGet(key)?.GridIndex;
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
		GenericProxyDisplayList.Clear();
		GenericProxyMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadGrid_003Ed__31))]
	public UniTask LoadGrid(int length, bool bShow = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadGrid_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.length = length;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadGrid_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshByDataDirectlyInternal_003Ed__32))]
	protected UniTask<bool> RefreshByDataDirectlyInternal(IEnumerable data, int gridNum)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataDirectlyInternal_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.gridNum = gridNum;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataDirectlyInternal_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected bool RefreshByDataDirectlySyncInternal(IEnumerable data, int gridNum)
	{
		if (gridNum > GridItemList.Count)
		{
			return false;
		}
		SetData(data);
		Delegate.ClearSelectInfo();
		GenericProxyMap.Clear();
		IList genericProxyDisplayList = GenericProxyDisplayList;
		int count = GridDisplayItemList.Count;
		if (gridNum > count)
		{
			for (int i = count; i < gridNum; i++)
			{
				UUIItem val = GridItemList[i];
				val.SetUIActive(true);
				GridDisplayItemList.Add(val);
				genericProxyDisplayList.Add(Delegate.GetGridProxy(i));
			}
		}
		for (int j = gridNum; j < GridItemList.Count; j++)
		{
			GridItemList[j].SetUIActive(false);
		}
		if (GridDisplayItemList.Count > gridNum)
		{
			GridDisplayItemList.RemoveRange(gridNum, GridDisplayItemList.Count - gridNum);
		}
		if (genericProxyDisplayList.Count > gridNum)
		{
			ProxyDisplayListRemoveRange(gridNum, genericProxyDisplayList.Count - gridNum);
		}
		RefreshDisplayProxyListSync();
		return true;
	}

	protected void RefreshByDataInternal(IEnumerable data, int length, Action? callBack = null, bool playGridAnim = false)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(data, length, callBack, playGridAnim);
			OperationQueue.Push(operationParam);
			return;
		}
		Lock();
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RefreshByDataAsyncInternal(data, length, playGridAnim), (Action)(() =>
		{
			callBack?.Invoke();
			Unlock();
		})));
	}

	[AsyncStateMachine(typeof(_003CRefreshByDataAsyncInternal_003Ed__35))]
	protected UniTask RefreshByDataAsyncInternal(IEnumerable data, int dataLength, bool playGridAnim = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataAsyncInternal_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.dataLength = dataLength;
		obj.playGridAnim = playGridAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataAsyncInternal_003Ed__35>(ref obj);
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

	[AsyncStateMachine(typeof(_003CRefreshDisplayProxyListAsync_003Ed__38))]
	private UniTask RefreshDisplayProxyListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDisplayProxyListAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDisplayProxyListAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDisplayProxyInternalSync(int index)
	{
		RefreshGridProxy(index, index);
		object key = GetKey(index);
		if (key != null)
		{
			GenericProxyMap[key] = GenericProxyDisplayList[index];
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDisplayProxyInternalAsync_003Ed__40))]
	private UniTask RefreshDisplayProxyInternalAsync(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDisplayProxyInternalAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDisplayProxyInternalAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateDataInternal_003Ed__41))]
	private UniTask UpdateDataInternal(IEnumerable data, int length)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDataInternal_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDataInternal_003Ed__41>(ref obj);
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
		IGridProxy gridProxy = ProxyMapTryGet(key);
		return GridDisplayItemList[gridProxy.GridIndex];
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
		return GenericProxyDisplayList.Count;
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

	public UUIItem? GetGrid(int gridIndex)
	{
		if (gridIndex < 0 || gridIndex >= GridDisplayItemList.Count)
		{
			return null;
		}
		return GridDisplayItemList[gridIndex];
	}

	public UUIItem? GetGridByDisplayIndex(int displayIndex)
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

	public void RefreshGridProxyByKey(object key)
	{
		int? gridIndexByKey = GetGridIndexByKey(key);
		if (gridIndexByKey.HasValue)
		{
			RefreshGridProxy(gridIndexByKey.Value, gridIndexByKey.Value);
		}
	}
}
