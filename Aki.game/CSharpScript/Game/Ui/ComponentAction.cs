using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class ComponentAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseMeAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = componentAction.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseMeAsync_003Ed__61>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CCreateAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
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
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0230;
				}
				if (componentAction.IsCreateOrCreating)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("ComponentState", Enum.GetName(componentAction.ComponentState));
					buffer[1] = ("ComponentName", componentAction.GetType().Name);
					buffer[2] = ("ComponentId", componentAction.ComponentId);
					instance.Warn((ELogModule)17, (ELogAuthor)16, "Enter CreateAsync failed, Duplicate call", (ReadOnlySpan<(string, object)>)buffer);
					componentAction.AsyncExecuteSet.Add(EComponentState.Create);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAsync_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_0112;
				}
				if (componentAction.IsRegister)
				{
					componentAction.ComponentState = EComponentState.Creating;
					_ = OpenLog;
					val2 = componentAction.OnCreateAsyncImplement().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateAsync_003Ed__53>(ref val2, ref this);
						return;
					}
					goto IL_0230;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("ComponentState", Enum.GetName(componentAction.ComponentState));
				buffer2[1] = ("ComponentName", componentAction.GetType().Name);
				buffer2[2] = ("ComponentId", componentAction.ComponentId);
				instance2.Error((ELogModule)17, (ELogAuthor)16, "Enter CreateAsync failed", (ReadOnlySpan<(string, object)>)buffer2);
				result = false;
				goto end_IL_000e;
				IL_0112:
				val.GetResult();
				componentAction.AsyncExecuteSet.Remove(EComponentState.Create);
				result = true;
				goto end_IL_000e;
				IL_0230:
				if (!val2.GetResult())
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
					buffer3[0] = ("ComponentState", Enum.GetName(componentAction.ComponentState));
					buffer3[1] = ("ComponentName", componentAction.GetType().Name);
					buffer3[2] = ("ComponentId", componentAction.ComponentId);
					instance3.Error((ELogModule)17, (ELogAuthor)16, "Creating failed", (ReadOnlySpan<(string, object)>)buffer3);
					result = false;
				}
				else
				{
					componentAction.ComponentState = EComponentState.Create;
					_ = OpenLog;
					result = true;
				}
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
	private struct _003CDestroyAsync_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (componentAction.WaitToDestroy)
				{
					result = false;
				}
				else
				{
					componentAction.WaitToDestroy = true;
					componentAction.ActionLinkedList.RemoveAllNodeWithoutHead();
					if (!componentAction.IsBusy)
					{
						val = componentAction.DestroyAsyncImplement().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyAsync_003Ed__60>(ref val, ref this);
							return;
						}
						goto IL_009c;
					}
					result = componentAction.TryCacheAction(EActionCommandType.Destroy);
				}
				goto end_IL_000e;
				IL_009c:
				bool result2 = val.GetResult();
				componentAction.ActionLinkedList.RemoveAllNodeWithoutHead();
				result = result2;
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
	private struct _003CDestroyAsyncImplement_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if ((uint)(num - 1) > 1u && componentAction.IsDestroyOrDestroying)
				{
					componentAction.AsyncExecuteSet.Add(EComponentState.Destroy);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyAsyncImplement_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				try
				{
					Awaiter<bool> val2;
					if (num != 1)
					{
						if (num == 2)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_018c;
						}
						if (!componentAction.IsShowOrShowing)
						{
							goto IL_011c;
						}
						val2 = componentAction.HideAsyncImplement().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyAsyncImplement_003Ed__62>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
					goto IL_011c;
					IL_018c:
					val.GetResult();
					componentAction.ComponentState = EComponentState.Destroy;
					_ = OpenLog;
					goto end_IL_00a6;
					IL_011c:
					componentAction.WaitToDestroy = false;
					_ = OpenLog;
					componentAction.ComponentState = EComponentState.Destroying;
					UniTask val3 = componentAction.OnDestroyAsyncImplement();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyAsyncImplement_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_018c;
					end_IL_00a6:;
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)23, (ELogAuthor)16, "Enter DestroyAsyncImplement Exception", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
				}
				finally
				{
					if (num < 0)
					{
						_ = OpenLog;
						if (!componentAction.DeadPromise.IsFulfilled)
						{
							componentAction.DeadPromise.SetResult();
						}
					}
				}
				result = true;
				goto end_IL_000e;
				IL_0089:
				val.GetResult();
				componentAction.AsyncExecuteSet.Remove(EComponentState.Destroy);
				result = true;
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
	private struct _003CExecuteCachedActions_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private LinkedNode<ActionCommandNode> _003Cnode_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
					_003Cnode_003E5__2 = componentAction.ActionLinkedList.GetHeadNextNode();
					goto IL_022f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018a;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ec;
					}
					IL_022f:
					if (_003Cnode_003E5__2 == null || _003Cnode_003E5__2.Element.Processed)
					{
						break;
					}
					switch (_003Cnode_003E5__2.Element.ActionCommand)
					{
					case EActionCommandType.Start:
						break;
					case EActionCommandType.Show:
						goto IL_00cd;
					case EActionCommandType.Hide:
						goto IL_0132;
					case EActionCommandType.Destroy:
						goto IL_0194;
					default:
						goto IL_01f4;
					}
					val = componentAction.StartAsyncImplement().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCachedActions_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_00c0;
					IL_00cd:
					val = componentAction.ShowAsyncImplement().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCachedActions_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_0125;
					IL_01f4:
					_003Cnode_003E5__2.Element.Processed = true;
					_003Cnode_003E5__2 = _003Cnode_003E5__2.Next;
					if (_003Cnode_003E5__2 == null)
					{
						_003Cnode_003E5__2 = componentAction.ActionLinkedList.GetHeadNextNode();
					}
					goto IL_022f;
					IL_0194:
					val = componentAction.DestroyAsyncImplement().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCachedActions_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_01ec;
					IL_0125:
					val.GetResult();
					goto IL_01f4;
					IL_01ec:
					val.GetResult();
					goto IL_01f4;
					IL_0132:
					val = componentAction.HideAsyncImplement().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCachedActions_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_018a;
					IL_00c0:
					val.GetResult();
					goto IL_01f4;
					IL_018a:
					val.GetResult();
					goto IL_01f4;
				}
				componentAction.ActionLinkedList.RemoveAllNodeWithoutHead();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cnode_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cnode_003E5__2 = null;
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
	private struct _003CHideAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (componentAction.IsHideAndIdle)
				{
					result = true;
				}
				else
				{
					if (!componentAction.IsBusy)
					{
						val = componentAction.HideAsyncImplement().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideAsync_003Ed__58>(ref val, ref this);
							return;
						}
						goto IL_0087;
					}
					result = componentAction.TryCacheAction(EActionCommandType.Hide);
				}
				goto end_IL_000e;
				IL_0087:
				bool result2 = val.GetResult();
				componentAction.ExecuteCachedActions();
				result = result2;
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
	private struct _003CHideAsyncImplement_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				}
				if (componentAction.IsHideOrHiding)
				{
					componentAction.AsyncExecuteSet.Add(EComponentState.Hide);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideAsyncImplement_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				if (componentAction.IsStartOrStarting || componentAction.IsShowOrShowing)
				{
					componentAction.ComponentState = EComponentState.Hiding;
					_ = OpenLog;
					UniTask val2 = componentAction.OnHideAsyncImplement();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideAsyncImplement_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_01a9;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ComponentState", Enum.GetName(componentAction.ComponentState));
				buffer[1] = ("ComponentName", componentAction.GetType().Name);
				buffer[2] = ("ComponentId", componentAction.ComponentId);
				instance.Error((ELogModule)17, (ELogAuthor)16, "Enter HideAsyncImplement failed", (ReadOnlySpan<(string, object)>)buffer);
				result = false;
				goto end_IL_000e;
				IL_01a9:
				val.GetResult();
				componentAction.ComponentState = EComponentState.Hide;
				_ = OpenLog;
				result = true;
				goto end_IL_000e;
				IL_0083:
				val.GetResult();
				componentAction.AsyncExecuteSet.Remove(EComponentState.Hide);
				result = true;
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
	private struct _003COnCreateAsyncImplement_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UniTask.FromResult<bool>(true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnCreateAsyncImplement_003Ed__66>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CShowAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (componentAction.IsShowAndIdle)
				{
					result = true;
				}
				else
				{
					if (!componentAction.IsBusy)
					{
						val = componentAction.ShowAsyncImplement().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowAsync_003Ed__56>(ref val, ref this);
							return;
						}
						goto IL_0087;
					}
					result = componentAction.TryCacheAction(EActionCommandType.Show);
				}
				goto end_IL_000e;
				IL_0087:
				bool result2 = val.GetResult();
				componentAction.ExecuteCachedActions();
				result = result2;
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
	private struct _003CShowAsyncImplement_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				}
				if (componentAction.IsShowOrShowing)
				{
					componentAction.AsyncExecuteSet.Add(EComponentState.Show);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowAsyncImplement_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				if (componentAction.IsStartOrStarting || componentAction.IsHideOrHiding)
				{
					componentAction.ComponentState = EComponentState.Showing;
					_ = OpenLog;
					UniTask val2 = componentAction.OnShowAsyncImplement();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowAsyncImplement_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_01a9;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ComponentState", Enum.GetName(componentAction.ComponentState));
				buffer[1] = ("ComponentName", componentAction.GetType().Name);
				buffer[2] = ("ComponentId", componentAction.ComponentId);
				instance.Error((ELogModule)17, (ELogAuthor)16, "Enter ShowAsyncImplement failed", (ReadOnlySpan<(string, object)>)buffer);
				result = false;
				goto end_IL_000e;
				IL_01a9:
				val.GetResult();
				componentAction.ComponentState = EComponentState.Show;
				_ = OpenLog;
				componentAction.OnFinishShow();
				result = true;
				goto end_IL_000e;
				IL_0083:
				val.GetResult();
				componentAction.AsyncExecuteSet.Remove(EComponentState.Show);
				result = true;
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
	private struct _003CStartAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				if (!componentAction.IsBusy)
				{
					val = componentAction.StartAsyncImplement().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartAsync_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				result = componentAction.TryCacheAction(EActionCommandType.Start);
				goto end_IL_000e;
				IL_0078:
				bool result2 = val.GetResult();
				componentAction.ExecuteCachedActions();
				result = result2;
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
	private struct _003CStartAsyncImplement_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComponentAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComponentAction componentAction = _003C_003E4__this;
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
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022d;
				}
				if (componentAction.IsStartOrStarting)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("ComponentState", Enum.GetName(componentAction.ComponentState));
					buffer[1] = ("ComponentName", componentAction.GetType().Name);
					buffer[2] = ("ComponentId", componentAction.ComponentId);
					instance.Warn((ELogModule)17, (ELogAuthor)16, "Enter StartAsyncImplement failed, Duplicate call", (ReadOnlySpan<(string, object)>)buffer);
					componentAction.AsyncExecuteSet.Add(EComponentState.Start);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAsyncImplement_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_0112;
				}
				if (componentAction.IsCreate)
				{
					componentAction.ComponentState = EComponentState.Starting;
					_ = OpenLog;
					UniTask val2 = componentAction.OnStartAsyncImplement();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAsyncImplement_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_022d;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("ComponentState", Enum.GetName(componentAction.ComponentState));
				buffer2[1] = ("ComponentName", componentAction.GetType().Name);
				buffer2[2] = ("ComponentId", componentAction.ComponentId);
				instance2.Error((ELogModule)17, (ELogAuthor)16, "Enter StartAsyncImplement failed", (ReadOnlySpan<(string, object)>)buffer2);
				result = false;
				goto end_IL_000e;
				IL_022d:
				val.GetResult();
				componentAction.ComponentState = EComponentState.Start;
				_ = OpenLog;
				result = true;
				goto end_IL_000e;
				IL_0112:
				val.GetResult();
				componentAction.AsyncExecuteSet.Remove(EComponentState.Start);
				result = true;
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

	[StaticVariableRuleIgnore]
	public static bool OpenLog = true;

	[StaticVariableRuleIgnore]
	public static bool SwitchCheckSameTypeLogic = true;

	public int ComponentId;

	private EComponentState ComponentState;

	public bool WaitToDestroy;

	public CustomPromise DeadPromise = new CustomPromise();

	private HashSet<EComponentState> AsyncExecuteSet = new HashSet<EComponentState>();

	private readonly LinkedList<ActionCommandNode> ActionLinkedList = new LinkedList<ActionCommandNode>(new ActionCommandNode
	{
		ActionCommand = EActionCommandType.Default,
		Processed = true
	});

	private bool IsAsyncExecuting => AsyncExecuteSet.Count > 0;

	public bool IsRegister => ComponentState == EComponentState.Register;

	public bool IsCreating => ComponentState == EComponentState.Creating;

	public bool IsCreate => ComponentState == EComponentState.Create;

	public bool IsCreateOrCreating
	{
		get
		{
			if (!IsCreating)
			{
				return IsCreate;
			}
			return true;
		}
	}

	public bool IsStarting => ComponentState == EComponentState.Starting;

	public bool IsStart => ComponentState == EComponentState.Start;

	public bool IsStartOrStarting
	{
		get
		{
			if (!IsStarting)
			{
				return IsStart;
			}
			return true;
		}
	}

	public bool IsShowing => ComponentState == EComponentState.Showing;

	public bool IsShow => ComponentState == EComponentState.Show;

	public bool IsShowOrShowing
	{
		get
		{
			if (!IsShowing)
			{
				return IsShow;
			}
			return true;
		}
	}

	public bool IsHiding => ComponentState == EComponentState.Hiding;

	public bool IsHide => ComponentState == EComponentState.Hide;

	public bool IsHideOrHiding
	{
		get
		{
			if (!IsHiding)
			{
				return IsHide;
			}
			return true;
		}
	}

	public bool IsDestroying => ComponentState == EComponentState.Destroying;

	public bool IsDestroy => ComponentState == EComponentState.Destroy;

	public bool IsDestroyOrDestroying
	{
		get
		{
			if (!IsDestroy)
			{
				return IsDestroying;
			}
			return true;
		}
	}

	public bool IsBusy
	{
		get
		{
			if (!IsCreating && !IsStarting && !IsShowing && !IsHiding && !IsDestroying)
			{
				return IsAsyncExecuting;
			}
			return true;
		}
	}

	private bool HasPendingAction => ActionLinkedList.GetHeadNextNode() != null;

	private bool IsShowAndIdle
	{
		get
		{
			if (IsShow && !IsBusy)
			{
				return !HasPendingAction;
			}
			return false;
		}
	}

	private bool IsHideAndIdle
	{
		get
		{
			if (IsHide && !IsBusy)
			{
				return !HasPendingAction;
			}
			return false;
		}
	}

	public bool IsPendingDestroy
	{
		get
		{
			for (LinkedNode<ActionCommandNode> val = ActionLinkedList.GetHeadNextNode(); val != null; val = val.Next)
			{
				if (val.Element.ActionCommand == EActionCommandType.Destroy && !val.Element.Processed)
				{
					return true;
				}
			}
			return false;
		}
	}

	public ComponentAction()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		ComponentId = ++ComponentActionId.Instance.SelfIncrementId;
	}

	public static void SyncComponentId(int id)
	{
		ComponentActionId.Instance.SelfIncrementId = id;
	}

	[AsyncStateMachine(typeof(_003CCreateAsync_003Ed__53))]
	public UniTask<bool> CreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAsync_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAsync_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartAsync_003Ed__54))]
	public UniTask<bool> StartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAsync_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAsync_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartAsyncImplement_003Ed__55))]
	private UniTask<bool> StartAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAsyncImplement_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAsyncImplement_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowAsync_003Ed__56))]
	public UniTask<bool> ShowAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowAsyncImplement_003Ed__57))]
	private UniTask<bool> ShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowAsyncImplement_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowAsyncImplement_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideAsync_003Ed__58))]
	public UniTask<bool> HideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideAsyncImplement_003Ed__59))]
	private UniTask<bool> HideAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideAsyncImplement_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideAsyncImplement_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyAsync_003Ed__60))]
	public UniTask<bool> DestroyAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyAsync_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyAsync_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseMeAsync_003Ed__61))]
	public virtual UniTask<bool> CloseMeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseMeAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseMeAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyAsyncImplement_003Ed__62))]
	private UniTask<bool> DestroyAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyAsyncImplement_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyAsyncImplement_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Show(Action? callback = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowAndIdle)
		{
			callback?.Invoke();
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(ShowAsync(), (Action<bool>)((bool task) =>
		{
			callback?.Invoke();
		}));
	}

	public void Hide(Action? callback = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (IsHideAndIdle)
		{
			callback?.Invoke();
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(HideAsync(), (Action<bool>)((bool task) =>
		{
			callback?.Invoke();
		}));
	}

	public void Destroy(Action? callback = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(DestroyAsync(), (Action<bool>)((bool task) =>
		{
			callback?.Invoke();
		}));
	}

	[AsyncStateMachine(typeof(_003COnCreateAsyncImplement_003Ed__66))]
	protected virtual UniTask<bool> OnCreateAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsyncImplement_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsyncImplement_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UniTask OnStartAsyncImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual UniTask OnShowAsyncImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnFinishShow()
	{
	}

	protected virtual UniTask OnHideAsyncImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual UniTask OnDestroyAsyncImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	private static bool IsPair(EActionCommandType? actionTypeA, EActionCommandType? actionTypeB)
	{
		if (actionTypeA != actionTypeB && (actionTypeA != EActionCommandType.Show || actionTypeB != EActionCommandType.Hide))
		{
			if (actionTypeA == EActionCommandType.Hide)
			{
				return actionTypeB == EActionCommandType.Show;
			}
			return false;
		}
		return true;
	}

	private EActionCommandType GetCurrentActionType()
	{
		switch (ComponentState)
		{
		case EComponentState.Starting:
		case EComponentState.Start:
			return EActionCommandType.Start;
		case EComponentState.Showing:
		case EComponentState.Show:
			return EActionCommandType.Show;
		case EComponentState.Hiding:
		case EComponentState.Hide:
			return EActionCommandType.Hide;
		case EComponentState.Destroying:
		case EComponentState.Destroy:
			return EActionCommandType.Destroy;
		default:
			return EActionCommandType.Default;
		}
	}

	private void HandleCacheActionFailIfIsPair(EActionCommandType actionTypeA, EActionCommandType actionTypeB)
	{
		if (actionTypeA != actionTypeB && actionTypeB == EActionCommandType.Show)
		{
			HandleCacheShowActionFailIfIsPair();
		}
	}

	private bool TryCacheAction(EActionCommandType actionType)
	{
		if (!SwitchCheckSameTypeLogic && GetCurrentActionType() == actionType)
		{
			return false;
		}
		LinkedNode<ActionCommandNode> tailNode = ActionLinkedList.TailNode;
		EActionCommandType actionCommand = tailNode.Element.ActionCommand;
		if (actionCommand == actionType)
		{
			return false;
		}
		if (actionCommand == EActionCommandType.Destroy)
		{
			return false;
		}
		if (IsPair(actionCommand, actionType))
		{
			HandleCacheActionFailIfIsPair(actionCommand, actionType);
			ActionLinkedList.RemoveNode(tailNode);
			return false;
		}
		if (SwitchCheckSameTypeLogic && GetCurrentActionType() == actionType)
		{
			return false;
		}
		ActionCommandNode actionCommandNode = new ActionCommandNode
		{
			ActionCommand = actionType,
			Processed = false
		};
		ActionLinkedList.AddTail(actionCommandNode);
		return true;
	}

	[AsyncStateMachine(typeof(_003CExecuteCachedActions_003Ed__77))]
	private UniTask ExecuteCachedActions()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCachedActions_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCachedActions_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void HandleCacheShowActionFailIfIsPair()
	{
	}

	protected virtual void OnStartImplementCompatible()
	{
	}

	protected virtual void OnShowImplementCompatible()
	{
	}

	protected virtual void OnHideImplementCompatible()
	{
	}

	protected virtual void OnDestroyImplementCompatible()
	{
	}

	public void StartCompatible()
	{
		ComponentState = EComponentState.Starting;
		OnStartImplementCompatible();
		ComponentState = EComponentState.Start;
	}

	public void ShowCompatible()
	{
		ComponentState = EComponentState.Showing;
		OnShowImplementCompatible();
		ComponentState = EComponentState.Show;
	}

	public void HideCompatible()
	{
		ComponentState = EComponentState.Hiding;
		OnHideImplementCompatible();
		ComponentState = EComponentState.Hide;
	}

	public void DestroyCompatible()
	{
		if (IsShowOrShowing)
		{
			HideCompatible();
		}
		ComponentState = EComponentState.Destroying;
		OnDestroyImplementCompatible();
		ComponentState = EComponentState.Destroy;
		DeadPromise.SetResult();
	}
}
