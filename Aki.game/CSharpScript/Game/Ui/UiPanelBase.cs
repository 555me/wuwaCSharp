using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Ui.Base;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiPanelBase : ComponentAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConstructorAsync_003Ed__232 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string resourceId;

		public UUIItem parentItem;

		public bool usePool;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase.CreateThenShowByResourceIdAsync(resourceId, parentItem, usePool);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CConstructorAsync_003Ed__232>(ref val2, ref this);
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
	private struct _003CCreateByActorAsync_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public AActor actor;

		public object parameters;

		public bool usePool;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e0;
					}
					UniTask val2 = uiPanelBase.OnlyCreateByActorAsync(actor, parameters, usePool);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByActorAsync_003Ed__71>(ref val3, ref this);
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
				val = uiPanelBase.StartAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateByActorAsync_003Ed__71>(ref val, ref this);
					return;
				}
				goto IL_00e0;
				IL_00e0:
				val.GetResult();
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
	private struct _003CCreateByPathAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIItem parentItem;

		public bool usePool;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e0;
					}
					UniTask val2 = uiPanelBase.OnlyCreateByPathAsync(path, parentItem, usePool);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByPathAsync_003Ed__67>(ref val3, ref this);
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
				val = uiPanelBase.StartAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateByPathAsync_003Ed__67>(ref val, ref this);
					return;
				}
				goto IL_00e0;
				IL_00e0:
				val.GetResult();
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
	private struct _003CCreateByResourceIdAsync_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string resourceId;

		public UiPanelBase _003C_003E4__this;

		public UUIItem parentItem;

		public bool usePool;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					UniTask val = uiPanelBase.CreateByPathAsync(resourcePath, parentItem, usePool);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByResourceIdAsync_003Ed__66>(ref val2, ref this);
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
	private struct _003CCreateThenShowByActorAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public AActor actor;

		public object parameters;

		public bool usePool;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e0;
					}
					UniTask val2 = uiPanelBase.CreateByActorAsync(actor, parameters, usePool);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByActorAsync_003Ed__70>(ref val3, ref this);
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
				val = uiPanelBase.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateThenShowByActorAsync_003Ed__70>(ref val, ref this);
					return;
				}
				goto IL_00e0;
				IL_00e0:
				val.GetResult();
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
	private struct _003CCreateThenShowByPathAsync_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIItem parentItem;

		public bool usePool;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e0;
					}
					UniTask val2 = uiPanelBase.CreateByPathAsync(path, parentItem, usePool);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByPathAsync_003Ed__69>(ref val3, ref this);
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
				val = uiPanelBase.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateThenShowByPathAsync_003Ed__69>(ref val, ref this);
					return;
				}
				goto IL_00e0;
				IL_00e0:
				val.GetResult();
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
	private struct _003CCreateThenShowByResourceIdAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string resourceId;

		public UiPanelBase _003C_003E4__this;

		public UUIItem parentItem;

		public bool usePool;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					UniTask val = uiPanelBase.CreateThenShowByPathAsync(resourcePath, parentItem, usePool);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByResourceIdAsync_003Ed__65>(ref val2, ref this);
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
	private struct _003CLoadPrefabAsync_003Ed__182 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIItem parent;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = uiPanelBase._uiPrefabLoadModule.LoadPrefabAsync(path, parent).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadPrefabAsync_003Ed__182>(ref val, ref this);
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
	private struct _003CLoadRootActorAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		private string _003Cpath_003E5__2;

		private AActor _003Cactor_003E5__3;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter<AActor?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<UiPoolActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				}
				Awaiter<AActor> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015b;
				}
				_003Cpath_003E5__2 = uiPanelBase._actorPath;
				if (!string.IsNullOrEmpty(_003Cpath_003E5__2))
				{
					_003Cactor_003E5__3 = null;
					if (uiPanelBase.UsePool)
					{
						val = UiActorPool.Instance.GetAsync(_003Cpath_003E5__2, uiPanelBase.ParentUiItem).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CLoadRootActorAsync_003Ed__78>(ref val, ref this);
							return;
						}
						goto IL_00b6;
					}
					val2 = uiPanelBase.LoadPrefabAsync(_003Cpath_003E5__2, uiPanelBase.ParentUiItem).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadRootActorAsync_003Ed__78>(ref val2, ref this);
						return;
					}
					goto IL_015b;
				}
				goto end_IL_000e;
				IL_016c:
				if (_003Cactor_003E5__3 != null && ((UnrealObject)_003Cactor_003E5__3).IsValid())
				{
					if (uiPanelBase.IsDestroy)
					{
						Log.Instance.Error((ELogModule)17, (ELogAuthor)10, "当前Actor创建完成,界面已经处于销毁状态", new ReadOnlySpan<(string, object)>(("path", (object)_003Cpath_003E5__2)));
					}
					uiPanelBase.SetActor(_003Cactor_003E5__3);
				}
				goto end_IL_000e;
				IL_00b6:
				UiPoolActor result = val.GetResult();
				if (result != null)
				{
					uiPanelBase.UiPoolActorNew = result;
					UiActorPool.Instance.SetKeepWhileCleaning(_003Cpath_003E5__2, uiPanelBase._isPermanent);
					_003Cactor_003E5__3 = uiPanelBase.UiPoolActorNew.Actor;
				}
				goto IL_016c;
				IL_015b:
				AActor result2 = val2.GetResult();
				_003Cactor_003E5__3 = result2;
				goto IL_016c;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpath_003E5__2 = null;
				_003Cactor_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpath_003E5__2 = null;
			_003Cactor_003E5__3 = null;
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
	private struct _003COnCreateAsyncImplement_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		private bool _003CallLoaded_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					uiPanelBase.OnBeforeCreateImplement();
					uiPanelBase.OnBeforeCreate();
					_003CallLoaded_003E5__2 = true;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>
						{
							uiPanelBase.LoadRootActorAsync(),
							uiPanelBase.OnCreateAsyncImplementImplement(),
							uiPanelBase.OnCreateAsync()
						};
						List<UiBehaviorBaseProxy>.Enumerator enumerator = uiPanelBase.UiBehaviorProxies.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								UiBehaviorBaseProxy current = enumerator.Current;
								list.Add(UniTask<bool>.op_Implicit(current.CreateAsync()));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						List<UiPanelBase>.Enumerator enumerator2 = uiPanelBase.Children.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								UiPanelBase current2 = enumerator2.Current;
								list.Add(UniTask<bool>.op_Implicit(current2.CreateAsync()));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsyncImplement_003Ed__51>(ref val2, ref this);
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
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("component", uiPanelBase.GetType().Name);
					buffer[1] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)17, (ELogAuthor)16, "[OnCreateAsyncImplement] 加载失败", ex, (ReadOnlySpan<(string, object)>)buffer);
					_003CallLoaded_003E5__2 = false;
				}
				uiPanelBase.OnAfterCreateImplement();
				result = _003CallLoaded_003E5__2;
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
	private struct _003COnDestroyAsyncImplement_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018a;
					}
					uiPanelBase.RestoreAllSwitchers();
					uiPanelBase.CancelAllAsyncTask();
					uiPanelBase.OnBeforeDestroy();
					uiPanelBase.OnBeforeDestroyImplement();
					List<UniTask> list = new List<UniTask>();
					List<UiBehaviorBaseProxy>.Enumerator enumerator = new List<UiBehaviorBaseProxy>(uiPanelBase.UiBehaviorProxies).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UiBehaviorBaseProxy current = enumerator.Current;
							list.Add(UniTask<bool>.op_Implicit(current.DestroyAsync()));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<UiPanelBase>.Enumerator enumerator2 = new List<UiPanelBase>(uiPanelBase.Children).GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							UiPanelBase current2 = enumerator2.Current;
							list.Add(UniTask<bool>.op_Implicit(current2.CloseMeAsync()));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplement_003Ed__60>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = uiPanelBase.OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplement_003Ed__60>(ref val, ref this);
					return;
				}
				goto IL_018a;
				IL_018a:
				val.GetResult();
				uiPanelBase.DestroyPrivate();
				uiPanelBase.OnAfterDestroy();
				uiPanelBase.OnAfterDestroyImplement();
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
	private struct _003COnHideAsyncImplement_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0178;
					}
					val2 = uiPanelBase.OnBeforeHideAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplement_003Ed__57>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				uiPanelBase.OnBeforeHide();
				uiPanelBase.OnBeforeHideImplement();
				List<UniTask> list = new List<UniTask>();
				List<UiBehaviorBaseProxy>.Enumerator enumerator = uiPanelBase.UiBehaviorProxies.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						UiBehaviorBaseProxy current = enumerator.Current;
						list.Add(UniTask<bool>.op_Implicit(current.HideAsync()));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<UiPanelBase>.Enumerator enumerator2 = uiPanelBase.Children.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						UiPanelBase current2 = enumerator2.Current;
						list.Add(UniTask<bool>.op_Implicit(current2.HideAsync()));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				list.Add(uiPanelBase.OnHideAsyncImplementImplement());
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplement_003Ed__57>(ref val, ref this);
					return;
				}
				goto IL_0178;
				IL_0178:
				val.GetResult();
				if (!uiPanelBase.WaitToDestroy)
				{
					uiPanelBase.SetUiActive(visibility: false);
				}
				uiPanelBase.OnAfterHide();
				uiPanelBase.OnAfterHideImplement();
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
	private struct _003COnShowAsyncImplement_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017f;
					}
					val2 = uiPanelBase.OnBeforeShowAsyncImplement();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplement_003Ed__54>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				uiPanelBase.OnBeforeShowImplement();
				uiPanelBase.OnBeforeShow();
				uiPanelBase.SetUiActive(visibility: true);
				List<UniTask> list = new List<UniTask> { uiPanelBase.OnShowAsyncImplementImplement() };
				List<UiBehaviorBaseProxy>.Enumerator enumerator = uiPanelBase.UiBehaviorProxies.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						UiBehaviorBaseProxy current = enumerator.Current;
						list.Add(UniTask<bool>.op_Implicit(current.ShowAsync()));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<UiPanelBase>.Enumerator enumerator2 = uiPanelBase.Children.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						UiPanelBase current2 = enumerator2.Current;
						list.Add(UniTask<bool>.op_Implicit(current2.ShowAsync()));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplement_003Ed__54>(ref val, ref this);
					return;
				}
				goto IL_017f;
				IL_017f:
				val.GetResult();
				uiPanelBase.OnAfterShowImplement();
				uiPanelBase.OnAfterShow();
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
	private struct _003COnStartAsyncImplement_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016c;
					}
					val2 = uiPanelBase.OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnStartAsyncImplement_003Ed__52>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				uiPanelBase.OnStartImplement();
				uiPanelBase.OnStart();
				List<UniTask> list = new List<UniTask>();
				List<UiBehaviorBaseProxy>.Enumerator enumerator = uiPanelBase.UiBehaviorProxies.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						UiBehaviorBaseProxy current = enumerator.Current;
						list.Add(UniTask<bool>.op_Implicit(current.StartAsync()));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<UiPanelBase>.Enumerator enumerator2 = uiPanelBase.Children.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						UiPanelBase current2 = enumerator2.Current;
						list.Add(UniTask<bool>.op_Implicit(current2.StartAsync()));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnStartAsyncImplement_003Ed__52>(ref val, ref this);
					return;
				}
				goto IL_016c;
				IL_016c:
				val.GetResult();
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
	private struct _003COnlyCreateByActorAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public bool usePool;

		public object parameters;

		public AActor actor;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					uiPanelBase.UsePool = usePool;
					if (parameters != null)
					{
						uiPanelBase.OpenParam = parameters;
					}
					uiPanelBase.SetActor(actor);
					val = uiPanelBase.CreateAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnlyCreateByActorAsync_003Ed__72>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003COnlyCreateByPathAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIItem parentItem;

		public bool usePool;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					uiPanelBase.SetRootActorLoadInfoByPath(path, parentItem, usePool);
					val = uiPanelBase.CreateAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnlyCreateByPathAsync_003Ed__68>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CRunAsyncTask_003Ed__185 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public UiAsyncTask task;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (uiPanelBase.TaskManager == null)
					{
						uiPanelBase.TaskManager = new UiAsyncTaskManager();
					}
					val = uiPanelBase.TaskManager.RunTask(task).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunAsyncTask_003Ed__185>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CSetExtendToggleSpriteTransitionByPath_003Ed__161 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Nullable state;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected I4, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EToggleTransitionState[] stateList = new EToggleTransitionState[1] { (EToggleTransitionState)(int)(((Nullable)state) ?? 9) };
					UniTask val = uiPanelBase._uiImageSettingModule.SetExtendToggleSpriteTransitionByPath(path, uiExtendToggleSpriteTransition, stateList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetExtendToggleSpriteTransitionByPath_003Ed__161>(ref val2, ref this);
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
	private struct _003CSetExtendToggleSpriteTransitionByStateList_003Ed__162 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition;

		public EToggleTransitionState[] states;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetExtendToggleSpriteTransitionByPath(path, uiExtendToggleSpriteTransition, states);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetExtendToggleSpriteTransitionByStateList_003Ed__162>(ref val2, ref this);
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
	private struct _003CSetExtendToggleTextureTransitionByPath_003Ed__158 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIExtendToggleTextureTransition uiExtendToggleTextureTransition;

		public EToggleTransitionState state;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetExtendToggleTextureTransitionByPath(path, uiExtendToggleTextureTransition, state);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetExtendToggleTextureTransitionByPath_003Ed__158>(ref val2, ref this);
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
	private struct _003CSetExtendToggleTextureTransitionGroupByPath_003Ed__159 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUIExtendToggleTextureTransition uiExtendToggleTextureTransition;

		public EToggleTransitionState[] states;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetExtendToggleTextureTransitionGroupByPath(path, uiExtendToggleTextureTransition, states);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetExtendToggleTextureTransitionGroupByPath_003Ed__159>(ref val2, ref this);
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
	private struct _003CSetItemIconAsync_003Ed__167 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public UUITexture texture;

		public int itemId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetItemIconTextureAsync(texture, itemId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetItemIconAsync_003Ed__167>(ref val2, ref this);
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
	private struct _003CSetNiagaraSystemByPathAsync_003Ed__178 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string niagaraPath;

		public UUINiagara niagara;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiNiagaraSettingModule.SetNiagaraByPathAsync(niagaraPath, niagara);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetNiagaraSystemByPathAsync_003Ed__178>(ref val2, ref this);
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
	private struct _003CSetSpineAssetByPath_003Ed__179 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string atlasPath;

		public string skeletonPath;

		public USpineSkeletonAnimationComponent spine;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiSpineLoadModule.LoadSpineAssetAsync(atlasPath, skeletonPath, spine);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetSpineAssetByPath_003Ed__179>(ref val2, ref this);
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
	private struct _003CSetSpriteAsync_003Ed__164 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUISprite uiSprite;

		public bool setSize;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetSpriteAsync(path, uiSprite, setSize);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetSpriteAsync_003Ed__164>(ref val2, ref this);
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
	private struct _003CSetSpriteTransitionByPath_003Ed__153 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUISpriteTransition uiSpriteTransition;

		public EUISelectableSelectionState state;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetSpriteTransitionByPath(path, uiSpriteTransition, state);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetSpriteTransitionByPath_003Ed__153>(ref val2, ref this);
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
	private struct _003CSetTextureAsync_003Ed__163 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUITexture uiTexture;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetTextureAsync(path, uiTexture);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTextureAsync_003Ed__163>(ref val2, ref this);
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
	private struct _003CSetTextureCustomMaterialAsync_003Ed__160 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string materialPath;

		public UUITexture uiTexture;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetTextureCustomMaterialAsync(materialPath, uiTexture);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTextureCustomMaterialAsync_003Ed__160>(ref val2, ref this);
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
	private struct _003CSetTextureTransitionByPath_003Ed__157 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiPanelBase _003C_003E4__this;

		public string path;

		public UUITextureTransitionComponent uiTextureTransition;

		public EUISelectableSelectionState state;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPanelBase uiPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiPanelBase._uiImageSettingModule.SetTextureTransitionByPath(path, uiTextureTransition, state);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTextureTransitionByPath_003Ed__157>(ref val2, ref this);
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

	protected UUIItem? RootItem;

	protected AUIBaseActor? RootActor;

	private AUIBaseActor? _originalActor;

	private UUIItem? _originalItem;

	protected UUIItem? ParentUiItem;

	protected bool UsePool;

	protected string MemoryTag = "js_undefined";

	private bool _isPermanent;

	public object? OpenParam;

	private string _actorPath = "";

	private readonly List<UiBehaviorBaseProxy> UiBehaviorProxies = new List<UiBehaviorBaseProxy>();

	private readonly List<UiPanelBase> Children = new List<UiPanelBase>();

	public UiPanelBase? Parent;

	private readonly Dictionary<int, Tuple<Type, UActorComponent>> BaseComponentMap = new Dictionary<int, Tuple<Type, UActorComponent>>();

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<Type, Func<UClassStackOnlyPtr>> StaticClassGetters = new Dictionary<Type, Func<UClassStackOnlyPtr>>
	{
		{
			typeof(UUIItem),
			(Func<UClassStackOnlyPtr>)UUIItem.StaticClass
		},
		{
			typeof(UUIText),
			(Func<UClassStackOnlyPtr>)UUIText.StaticClass
		},
		{
			typeof(UUIArtText),
			(Func<UClassStackOnlyPtr>)UUIArtText.StaticClass
		},
		{
			typeof(UUIButtonComponent),
			(Func<UClassStackOnlyPtr>)UUIButtonComponent.StaticClass
		},
		{
			typeof(UUIToggleComponent),
			(Func<UClassStackOnlyPtr>)UUIToggleComponent.StaticClass
		},
		{
			typeof(UUIExtendToggle),
			(Func<UClassStackOnlyPtr>)UUIExtendToggle.StaticClass
		},
		{
			typeof(UUIExtendToggleGroup),
			(Func<UClassStackOnlyPtr>)UUIExtendToggleGroup.StaticClass
		},
		{
			typeof(UUISliderComponent),
			(Func<UClassStackOnlyPtr>)UUISliderComponent.StaticClass
		},
		{
			typeof(UUITextInputComponent),
			(Func<UClassStackOnlyPtr>)UUITextInputComponent.StaticClass
		},
		{
			typeof(UUIDropdownComponent),
			(Func<UClassStackOnlyPtr>)UUIDropdownComponent.StaticClass
		},
		{
			typeof(UUIDraggableComponent),
			(Func<UClassStackOnlyPtr>)UUIDraggableComponent.StaticClass
		},
		{
			typeof(UUIScrollViewComponent),
			(Func<UClassStackOnlyPtr>)UUIScrollViewComponent.StaticClass
		},
		{
			typeof(UUIScrollbarComponent),
			(Func<UClassStackOnlyPtr>)UUIScrollbarComponent.StaticClass
		},
		{
			typeof(UUILoopScrollViewComponent),
			(Func<UClassStackOnlyPtr>)UUILoopScrollViewComponent.StaticClass
		},
		{
			typeof(UUIMultiTemplateScrollViewComponent),
			(Func<UClassStackOnlyPtr>)UUIMultiTemplateScrollViewComponent.StaticClass
		},
		{
			typeof(UUIDynScrollViewComponent),
			(Func<UClassStackOnlyPtr>)UUIDynScrollViewComponent.StaticClass
		},
		{
			typeof(UUIScrollViewWithScrollbarComponent),
			(Func<UClassStackOnlyPtr>)UUIScrollViewWithScrollbarComponent.StaticClass
		},
		{
			typeof(UUILayoutBase),
			(Func<UClassStackOnlyPtr>)UUILayoutBase.StaticClass
		},
		{
			typeof(UUIVerticalLayout),
			(Func<UClassStackOnlyPtr>)UUIVerticalLayout.StaticClass
		},
		{
			typeof(UUIHorizontalLayout),
			(Func<UClassStackOnlyPtr>)UUIHorizontalLayout.StaticClass
		},
		{
			typeof(UUIGridLayout),
			(Func<UClassStackOnlyPtr>)UUIGridLayout.StaticClass
		},
		{
			typeof(UUIMultiTemplateLayout),
			(Func<UClassStackOnlyPtr>)UUIMultiTemplateLayout.StaticClass
		},
		{
			typeof(UUISizeControlByOther),
			(Func<UClassStackOnlyPtr>)UUISizeControlByOther.StaticClass
		},
		{
			typeof(UUISprite),
			(Func<UClassStackOnlyPtr>)UUISprite.StaticClass
		},
		{
			typeof(UUITexture),
			(Func<UClassStackOnlyPtr>)UUITexture.StaticClass
		},
		{
			typeof(UUIRenderableMask),
			(Func<UClassStackOnlyPtr>)UUIRenderableMask.StaticClass
		},
		{
			typeof(UUIExtendToggleSpriteTransition),
			(Func<UClassStackOnlyPtr>)UUIExtendToggleSpriteTransition.StaticClass
		},
		{
			typeof(UUIExtendToggleTextureTransition),
			(Func<UClassStackOnlyPtr>)UUIExtendToggleTextureTransition.StaticClass
		},
		{
			typeof(UUIExtendToggleTextTransition),
			(Func<UClassStackOnlyPtr>)UUIExtendToggleTextTransition.StaticClass
		},
		{
			typeof(UUISpriteTransition),
			(Func<UClassStackOnlyPtr>)UUISpriteTransition.StaticClass
		},
		{
			typeof(UUITextTransition),
			(Func<UClassStackOnlyPtr>)UUITextTransition.StaticClass
		},
		{
			typeof(UUITextureTransitionComponent),
			(Func<UClassStackOnlyPtr>)UUITextureTransitionComponent.StaticClass
		},
		{
			typeof(UUINiagara),
			(Func<UClassStackOnlyPtr>)UUINiagara.StaticClass
		},
		{
			typeof(USpineSkeletonAnimationComponent),
			(Func<UClassStackOnlyPtr>)USpineSkeletonAnimationComponent.StaticClass
		},
		{
			typeof(UUISelectableStateHolder),
			(Func<UClassStackOnlyPtr>)UUISelectableStateHolder.StaticClass
		},
		{
			typeof(UUIInteractionGroup),
			(Func<UClassStackOnlyPtr>)UUIInteractionGroup.StaticClass
		},
		{
			typeof(UUIDynamicBatchMesh),
			(Func<UClassStackOnlyPtr>)UUIDynamicBatchMesh.StaticClass
		},
		{
			typeof(UUIInturnAnimController),
			(Func<UClassStackOnlyPtr>)UUIInturnAnimController.StaticClass
		},
		{
			typeof(UUI2DLineRaw),
			(Func<UClassStackOnlyPtr>)UUI2DLineRaw.StaticClass
		},
		{
			typeof(UUILangTexture),
			(Func<UClassStackOnlyPtr>)UUILangTexture.StaticClass
		},
		{
			typeof(UUIEffectTextAnimation),
			(Func<UClassStackOnlyPtr>)UUIEffectTextAnimation.StaticClass
		},
		{
			typeof(ULGUIPlayTweenComponent),
			(Func<UClassStackOnlyPtr>)ULGUIPlayTweenComponent.StaticClass
		}
	};

	protected List<(int, Type)> ComponentRegisterInfos = new List<(int, Type)>();

	protected List<(int, Delegate)> BtnBindInfo = new List<(int, Delegate)>();

	private UGuideHookRegistry? _guideRegistry;

	protected UiPoolActor? UiPoolActorNew;

	private readonly UiImageSettingModule _uiImageSettingModule = new UiImageSettingModule();

	private readonly UiNiagaraSettingModule _uiNiagaraSettingModule = new UiNiagaraSettingModule();

	private readonly UiSpineLoadModule _uiSpineLoadModule = new UiSpineLoadModule();

	private readonly UiPrefabLoadModule _uiPrefabLoadModule = new UiPrefabLoadModule();

	protected UiAsyncTaskManager? TaskManager;

	private List<UiSwitcherBase>? Switchers;

	private Dictionary<string, UiCommandSwitcher>? CommandSwitchers;

	public bool SkipDestroyActor { get; set; }

	protected List<(int, Type)> ComponentsRegisterInfo
	{
		get
		{
			return ComponentRegisterInfos;
		}
		set
		{
			ComponentRegisterInfos = value;
		}
	}

	public UiPanelBase()
	{
		MemoryTag = GetType().Name;
	}

	protected virtual void OnRegisterComponent()
	{
	}

	protected virtual void OnBeforeCreate()
	{
	}

	protected virtual UniTask OnCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual UniTask OnBeforeStartAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnBeforeShow()
	{
	}

	protected virtual void OnAfterShow()
	{
	}

	protected virtual UniTask OnBeforeHideAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnBeforeHide()
	{
	}

	protected virtual void OnAfterHide()
	{
	}

	protected virtual void OnBeforeDestroy()
	{
	}

	protected virtual void OnAfterDestroy()
	{
	}

	protected virtual void OnAutoDestroy()
	{
	}

	protected virtual void OnBeforeCreateImplement()
	{
	}

	protected virtual UniTask OnCreateAsyncImplementImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnAfterCreateImplement()
	{
	}

	protected virtual void OnStartImplement()
	{
	}

	protected virtual UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnBeforeShowImplement()
	{
	}

	protected virtual void OnAfterShowImplement()
	{
	}

	protected virtual UniTask OnShowAsyncImplementImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual UniTask OnHideAsyncImplementImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnBeforeHideImplement()
	{
	}

	protected virtual void OnAfterHideImplement()
	{
	}

	protected virtual void OnBeforeDestroyImplement()
	{
	}

	protected virtual void OnAfterDestroyImplement()
	{
	}

	[AsyncStateMachine(typeof(_003COnCreateAsyncImplement_003Ed__51))]
	protected override UniTask<bool> OnCreateAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsyncImplement_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsyncImplement_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnStartAsyncImplement_003Ed__52))]
	protected override UniTask OnStartAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnStartAsyncImplement_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnStartAsyncImplement_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStartImplementCompatible()
	{
		OnStartImplement();
		OnStart();
		foreach (UiBehaviorBaseProxy uiBehaviorProxy in UiBehaviorProxies)
		{
			uiBehaviorProxy.StartCompatible();
		}
		foreach (UiPanelBase child in Children)
		{
			child.StartCompatible();
		}
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplement_003Ed__54))]
	protected override UniTask OnShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplement_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplement_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void OnShowAsyncImplementImplementCompatible()
	{
	}

	protected override void OnShowImplementCompatible()
	{
		OnBeforeShowImplement();
		OnBeforeShow();
		SetUiActive(visibility: true);
		OnShowAsyncImplementImplementCompatible();
		foreach (UiBehaviorBaseProxy uiBehaviorProxy in UiBehaviorProxies)
		{
			uiBehaviorProxy.ShowCompatible();
		}
		foreach (UiPanelBase child in Children)
		{
			child.ShowCompatible();
		}
		OnAfterShowImplement();
		OnAfterShow();
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplement_003Ed__57))]
	protected override UniTask OnHideAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplement_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplement_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void OnHideAsyncImplementImplementCompatible()
	{
	}

	protected override void OnHideImplementCompatible()
	{
		OnBeforeHide();
		OnBeforeHideImplement();
		foreach (UiBehaviorBaseProxy uiBehaviorProxy in UiBehaviorProxies)
		{
			uiBehaviorProxy.HideCompatible();
		}
		foreach (UiPanelBase child in Children)
		{
			child.HideCompatible();
		}
		OnHideAsyncImplementImplementCompatible();
		SetUiActive(visibility: false);
		OnAfterHide();
		OnAfterHideImplement();
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplement_003Ed__60))]
	protected override UniTask OnDestroyAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplement_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplement_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void OnDestroyAsyncImplementImplementCompatible()
	{
	}

	protected override void OnDestroyImplementCompatible()
	{
		RestoreAllSwitchers();
		CancelAllAsyncTask();
		OnBeforeDestroy();
		OnBeforeDestroyImplement();
		foreach (UiBehaviorBaseProxy uiBehaviorProxy in UiBehaviorProxies)
		{
			uiBehaviorProxy.DestroyCompatible();
		}
		foreach (UiPanelBase item in new List<UiPanelBase>(Children))
		{
			item.DestroyCompatible();
		}
		OnDestroyAsyncImplementImplementCompatible();
		DestroyPrivate();
		OnAfterDestroy();
		OnAfterDestroyImplement();
	}

	public void SetRootActorLoadInfoByPath(string actorPath, UUIItem? parentItem = null, bool usePool = false, bool isPermanent = false)
	{
		_actorPath = actorPath;
		ParentUiItem = parentItem;
		UsePool = usePool;
		_isPermanent = isPermanent;
	}

	public void SetRootActorLoadInfo(string resourceId, UUIItem? parentItem = null, bool usePool = false, bool isPermanent = false)
	{
		_actorPath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		ParentUiItem = parentItem;
		UsePool = usePool;
		_isPermanent = isPermanent;
	}

	[AsyncStateMachine(typeof(_003CCreateThenShowByResourceIdAsync_003Ed__65))]
	public UniTask CreateThenShowByResourceIdAsync(string resourceId, UUIItem? parentItem = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateThenShowByResourceIdAsync_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateThenShowByResourceIdAsync_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateByResourceIdAsync_003Ed__66))]
	public UniTask CreateByResourceIdAsync(string resourceId, UUIItem? parentItem = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateByResourceIdAsync_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateByResourceIdAsync_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateByPathAsync_003Ed__67))]
	public UniTask CreateByPathAsync(string path, UUIItem? parentItem = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateByPathAsync_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateByPathAsync_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnlyCreateByPathAsync_003Ed__68))]
	public UniTask OnlyCreateByPathAsync(string path, UUIItem? parentItem = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnlyCreateByPathAsync_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnlyCreateByPathAsync_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateThenShowByPathAsync_003Ed__69))]
	public UniTask CreateThenShowByPathAsync(string path, UUIItem? parentItem = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateThenShowByPathAsync_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateThenShowByPathAsync_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateThenShowByActorAsync_003Ed__70))]
	public UniTask CreateThenShowByActorAsync(AActor actor, object? parameters = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateThenShowByActorAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj.parameters = parameters;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateThenShowByActorAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateByActorAsync_003Ed__71))]
	public UniTask CreateByActorAsync(AActor actor, object? parameters = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateByActorAsync_003Ed__71 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj.parameters = parameters;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateByActorAsync_003Ed__71>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnlyCreateByActorAsync_003Ed__72))]
	public UniTask OnlyCreateByActorAsync(AActor actor, object? parameters = null, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnlyCreateByActorAsync_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj.parameters = parameters;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnlyCreateByActorAsync_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void SetActive(bool visibility)
	{
		if (visibility)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	public bool GetActive()
	{
		if (RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return false;
		}
		return RootItem.IsUIActiveSelf();
	}

	public bool IsUiActiveInHierarchy()
	{
		if (RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return false;
		}
		return RootItem.IsUIActiveInHierarchy();
	}

	public virtual void SetUiActive(bool visibility)
	{
		if (RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			RootItem.SetUIActive(visibility);
		}
	}

	public bool InAsyncLoading()
	{
		return IsCreating;
	}

	[AsyncStateMachine(typeof(_003CLoadRootActorAsync_003Ed__78))]
	private UniTask LoadRootActorAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRootActorAsync_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRootActorAsync_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool SetActor(AActor actor)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor val = (AUIBaseActor)(object)((actor is AUIBaseActor) ? actor : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("uiActor", (val != null) ? ((UnrealUObject)val).GetName() : null);
			buffer[1] = ("path", LguiUtil.Instance.GetActorFullPath((AActor?)(object)val));
			instance.Error((ELogModule)17, (ELogAuthor)16, "[SetActor] actor is not UIBaseActor", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		_originalActor = val;
		UActorComponent componentByClass = ((AActor)_originalActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		_originalItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
		InitRootActorAndComponentRegistry();
		InitGuideRegistry();
		BindOnClickEvents();
		SetUiActive(visibility: false);
		_originalActor.OnPreDestroyed.Add((Action<AActor>)AutoDestroy);
		if (RootActor != _originalActor)
		{
			AUIBaseActor? rootActor = RootActor;
			if (rootActor != null)
			{
				rootActor.OnPreDestroyed.Add((Action<AActor>)DestroyCheck);
			}
		}
		return true;
	}

	private void RefreshMemoryTag()
	{
		if (_originalItem != null && ((UnrealObject)_originalItem).IsValid())
		{
			MemoryTag = LguiUtil.Instance.GetRootActorMemoryTag(_originalItem);
		}
	}

	private void InitRootActorAndComponentRegistry()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		OnRegisterComponent();
		RootActor = FindInitedComponentRegistryActor() ?? _originalActor;
		AUIBaseActor? rootActor = RootActor;
		UActorComponent obj = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		RootItem = (UUIItem?)(object)((obj is UUIItem) ? obj : null);
	}

	private AUIBaseActor? FindInitedComponentRegistryActor()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor originalActor = _originalActor;
		ULGUIComponentsRegistry componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)originalActor);
		AUIBaseActor val = originalActor;
		if (componentsRegistry == null)
		{
			if (originalActor != null)
			{
				val = LguiUtil.Instance.GetChildActorByHierarchyIndex(originalActor);
			}
			if (val != null)
			{
				componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val);
				if (componentsRegistry == null)
				{
					val = LguiUtil.Instance.GetChildActorByHierarchyIndex(val);
					if (val != null)
					{
						componentsRegistry = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val);
					}
				}
			}
		}
		if (componentsRegistry == null)
		{
			return null;
		}
		int num = componentsRegistry.Components.Num();
		foreach (var componentRegisterInfo in ComponentRegisterInfos)
		{
			var (num2, _) = componentRegisterInfo;
			if (num2 >= num)
			{
				continue;
			}
			AActor val2 = componentsRegistry.Components.Get(num2);
			UActorComponent val3 = null;
			if (StaticClassGetters.TryGetValue(componentRegisterInfo.Item2, out Func<UClassStackOnlyPtr> value))
			{
				val3 = ((val2 != null) ? val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(value())) : null);
				if (val3 == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("节点全路径为", LguiUtil.Instance.GetActorFullPath((AActor?)(object)val));
					buffer[1] = ("缺失组件的索引为", componentRegisterInfo.Item1);
					buffer[2] = ("缺失的组件类型为", componentRegisterInfo.Item2.Name);
					instance.Error((ELogModule)17, (ELogAuthor)16, "[FindInitedComponentRegistryActor]请该UI负责人和程序检查以下路径的LGUIComponentsRegistry组件, 检查是否缺失以下类型的组件", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					BaseComponentMap[componentRegisterInfo.Item1] = new Tuple<Type, UActorComponent>(((object)val3).GetType(), val3);
					BindAudioEvents(((object)val3).GetType(), val3);
				}
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("节点全路径为", LguiUtil.Instance.GetActorFullPath((AActor?)(object)val));
				buffer2[1] = ("组件的索引为", componentRegisterInfo.Item1);
				buffer2[2] = ("未注册的组件类型为", componentRegisterInfo.Item2.Name);
				buffer2[3] = ("TsClassName", GetType().Name);
				instance2.Error((ELogModule)17, (ELogAuthor)16, "[FindInitedComponentRegistryActor] C#环境下, 组件类型未在StaticClassGetters中注册, 请在UiPanelBase.StaticClassGetters中补充该类型", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		return val;
	}

	protected virtual bool DestroyOverride()
	{
		return false;
	}

	private void DestroyPrivate()
	{
		UnBindOnClickEvents();
		UnBindAllAudioEvents();
		ClearUiResourceLoadModule();
		ClearUiPrefabLoadModule();
		BaseComponentMap.Clear();
		BtnBindInfo.Clear();
		Children.Clear();
		RemoveFromParent();
		UiBehaviorProxies.Clear();
		OpenParam = null;
		DestroyActor();
	}

	private void DestroyActor()
	{
		AUIBaseActor? originalActor = _originalActor;
		if (originalActor != null && ((UnrealObject)originalActor).IsValid())
		{
			_originalActor.OnPreDestroyed.Remove((Action<AActor>)AutoDestroy);
		}
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null && ((UnrealObject)rootActor).IsValid())
		{
			RootActor.OnPreDestroyed.Remove((Action<AActor>)DestroyCheck);
		}
		if (SkipDestroyActor)
		{
			return;
		}
		if (!DestroyOverride())
		{
			if (UsePool)
			{
				RecycleAsyncLoad();
			}
			else if (_originalActor != null && ((UnrealObject)_originalActor).IsValid())
			{
				ULGUIBPLibrary.DestroyActorWithHierarchy((AActor)(object)_originalActor, true);
			}
		}
		_originalActor = null;
		RootActor = null;
		RootItem = null;
	}

	private void AutoDestroy(AActor? aActor)
	{
		if (!IsDestroyOrDestroying)
		{
			OnAutoDestroy();
			Destroy();
		}
	}

	private void DestroyCheck(AActor? aActor)
	{
		if (!IsDestroyOrDestroying && !WaitToDestroy)
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)38, "对象已销毁,生命周期不同步请检查", new ReadOnlySpan<(string, object)>(("Ts类名", (object)GetType().Name)));
		}
	}

	public UUIItem? GetRootItem()
	{
		return RootItem;
	}

	public AActor? GetRootActor()
	{
		return (AActor?)(object)RootActor;
	}

	public AActor? GetOriginalActor()
	{
		return (AActor?)(object)_originalActor;
	}

	public virtual UUIItem? GetOriginalItem()
	{
		return _originalItem;
	}

	public virtual CustomPromise? GetClosePromiseImplement()
	{
		return null;
	}

	private void RecycleAsyncLoad()
	{
		UiActorPool.Instance.RecycleAsync(UiPoolActorNew, _actorPath);
		UiPoolActorNew = null;
	}

	private void BindAudioEvents(Type type, UActorComponent component)
	{
		if (type == typeof(UUIButtonComponent))
		{
			UActorComponent obj = ((component is UUIButtonComponent) ? component : null);
			if (obj != null)
			{
				((UUIButtonComponent)obj).OnPostAudioEvent.Bind((Action<string>)PostClickAudioEvent);
			}
			if (obj != null)
			{
				((UUIButtonComponent)obj).OnPostAudioStateEvent.Bind((Action<EButtonAudioStateTransferType, string>)((EButtonAudioStateTransferType state, string eventPath) =>
				{
					PostClickAudioEvent(eventPath);
				}));
			}
		}
		else
		{
			if (!(type == typeof(UUIExtendToggle)))
			{
				return;
			}
			UActorComponent obj2 = ((component is UUIExtendToggle) ? component : null);
			if (obj2 != null)
			{
				((UUIExtendToggle)obj2).OnPostAudioEvent.Bind((Action<string>)PostClickAudioEvent);
			}
			if (obj2 != null)
			{
				((UUIExtendToggle)obj2).OnPostAudioStateEvent.Bind((Action<EToggleAudioTransitionState, string>)((EToggleAudioTransitionState state, string eventPath) =>
				{
					PostClickAudioEvent(eventPath);
				}));
			}
		}
	}

	private void UnBindAllAudioEvents()
	{
		foreach (KeyValuePair<int, Tuple<Type, UActorComponent>> item3 in BaseComponentMap)
		{
			Type item = item3.Value.Item1;
			UActorComponent item2 = item3.Value.Item2;
			if (item == typeof(UUIButtonComponent))
			{
				UActorComponent obj = ((item2 is UUIButtonComponent) ? item2 : null);
				if (obj != null)
				{
					((FScriptDelegate)((UUIButtonComponent)obj).OnPostAudioEvent).Unbind();
				}
				if (obj != null)
				{
					((FScriptDelegate)((UUIButtonComponent)obj).OnPostAudioStateEvent).Unbind();
				}
			}
			else if (item == typeof(UUIExtendToggle))
			{
				UActorComponent obj2 = ((item2 is UUIExtendToggle) ? item2 : null);
				if (obj2 != null)
				{
					((FScriptDelegate)((UUIExtendToggle)obj2).OnPostAudioEvent).Unbind();
				}
				if (obj2 != null)
				{
					((FScriptDelegate)((UUIExtendToggle)obj2).OnPostAudioStateEvent).Unbind();
				}
			}
		}
	}

	protected void BindOnClickEvents()
	{
		foreach (var item in BtnBindInfo)
		{
			if (BaseComponentMap.ContainsKey(item.Item1))
			{
				BindOnClickEvent(item.Item1, item.Item2);
				continue;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Name", GetType().Name);
			buffer[1] = ("ComponentId", item.Item1);
			instance.Error((ELogModule)71, (ELogAuthor)21, "检查BtnBindInfo中的项是否没有在ComponentsRegisterInfo中注册", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected void BindOnClickEvent(int name, Delegate fn)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return;
		}
		UActorComponent item = value.Item2;
		UUIButtonComponent val = (UUIButtonComponent)(object)((item is UUIButtonComponent) ? item : null);
		if (val == null)
		{
			UUIToggleComponent val2 = (UUIToggleComponent)(object)((item is UUIToggleComponent) ? item : null);
			if (val2 == null)
			{
				UUIExtendToggle val3 = (UUIExtendToggle)(object)((item is UUIExtendToggle) ? item : null);
				if (val3 == null)
				{
					UUISliderComponent val4 = (UUISliderComponent)(object)((item is UUISliderComponent) ? item : null);
					if (val4 == null)
					{
						UUITextInputComponent val5 = (UUITextInputComponent)(object)((item is UUITextInputComponent) ? item : null);
						if (val5 == null)
						{
							throw new NotImplementedException($"未支持的事件绑定组件类型: {value.Item1.Name} (组件ID: {name})");
						}
						UiComponentActionBinder.BindClickEvent(name, val5, fn);
					}
					else
					{
						UiComponentActionBinder.BindClickEvent(name, val4, fn);
					}
				}
				else
				{
					UiComponentActionBinder.BindClickEvent(name, val3, fn);
				}
			}
			else
			{
				UiComponentActionBinder.BindClickEvent(name, val2, fn);
			}
		}
		else
		{
			UiComponentActionBinder.BindClickEvent(name, val, fn);
		}
	}

	protected void UnBindOnClickEvents()
	{
		foreach (var item in BtnBindInfo)
		{
			UnBindOnClickEvent(item.Item1);
		}
	}

	protected void UnBindOnClickEvent(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return;
		}
		UActorComponent item = value.Item2;
		UUIButtonComponent val = (UUIButtonComponent)(object)((item is UUIButtonComponent) ? item : null);
		if (val == null)
		{
			UUIToggleComponent val2 = (UUIToggleComponent)(object)((item is UUIToggleComponent) ? item : null);
			if (val2 == null)
			{
				UUIExtendToggle val3 = (UUIExtendToggle)(object)((item is UUIExtendToggle) ? item : null);
				if (val3 == null)
				{
					UUISliderComponent val4 = (UUISliderComponent)(object)((item is UUISliderComponent) ? item : null);
					if (val4 == null)
					{
						UUITextInputComponent val5 = (UUITextInputComponent)(object)((item is UUITextInputComponent) ? item : null);
						if (val5 == null)
						{
							throw new NotImplementedException($"未支持的取消事件绑定组件类型: {value.Item1.Name} (组件ID: {name})");
						}
						((FScriptDelegate)val5.OnInputActivateDelegate).Unbind();
					}
					else
					{
						((FScriptDelegate)val4.OnValueChangeCb).Unbind();
					}
				}
				else
				{
					((FMulticastScriptDelegate)val3.OnStateChange).Clear();
					((FScriptDelegate)val3.CanExecuteChange).Unbind();
				}
			}
			else
			{
				((FScriptDelegate)val2.OnToggleEvent).Unbind();
			}
		}
		else
		{
			((FScriptDelegate)val.OnClickCallBack).Unbind();
		}
	}

	protected void PostClickAudioEvent(string eventPath)
	{
		string text = AudioSystem.Instance.parseAudioEventPath(eventPath);
		if (text != null)
		{
			AudioSystem.Instance.PostEvent(text);
		}
	}

	protected UUIButtonComponent? GetButton(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIButtonComponent?)(object)((item is UUIButtonComponent) ? item : null);
	}

	protected UUIItem? GetItem(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIItem?)(object)((item is UUIItem) ? item : null);
	}

	protected USpineSkeletonAnimationComponent? GetSpine(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (USpineSkeletonAnimationComponent?)(object)((item is USpineSkeletonAnimationComponent) ? item : null);
	}

	protected UUIInteractionGroup? GetInteractionGroup(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIInteractionGroup?)(object)((item is UUIInteractionGroup) ? item : null);
	}

	protected UUIText? GetText(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIText?)(object)((item is UUIText) ? item : null);
	}

	protected UUIArtText? GetArtText(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIArtText?)(object)((item is UUIArtText) ? item : null);
	}

	protected UUISprite? GetSprite(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUISprite?)(object)((item is UUISprite) ? item : null);
	}

	protected UUITexture? GetTexture(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUITexture?)(object)((item is UUITexture) ? item : null);
	}

	protected UUIRenderableMask? GetRenderableMask(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIRenderableMask?)(object)((item is UUIRenderableMask) ? item : null);
	}

	protected UUILangTexture? GetLangTexture(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUILangTexture?)(object)((item is UUILangTexture) ? item : null);
	}

	protected UUISliderComponent? GetSlider(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUISliderComponent?)(object)((item is UUISliderComponent) ? item : null);
	}

	protected UUIToggleComponent? GetToggle(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIToggleComponent?)(object)((item is UUIToggleComponent) ? item : null);
	}

	protected UUIExtendToggle? GetExtendToggle(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIExtendToggle?)(object)((item is UUIExtendToggle) ? item : null);
	}

	protected UUIExtendToggleGroup? GetExtendToggleGroup(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIExtendToggleGroup?)(object)((item is UUIExtendToggleGroup) ? item : null);
	}

	protected UUIScrollViewWithScrollbarComponent? GetScrollViewWithScrollbar(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIScrollViewWithScrollbarComponent?)(object)((item is UUIScrollViewWithScrollbarComponent) ? item : null);
	}

	protected UUIDynScrollViewComponent? GetUIDynScrollViewComponent(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIDynScrollViewComponent?)(object)((item is UUIDynScrollViewComponent) ? item : null);
	}

	protected UUIScrollbarComponent? GetScrollScrollbar(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIScrollbarComponent?)(object)((item is UUIScrollbarComponent) ? item : null);
	}

	protected UUIScrollViewComponent? GetScrollView(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIScrollViewComponent?)(object)((item is UUIScrollViewComponent) ? item : null);
	}

	protected UUILoopScrollViewComponent? GetLoopScrollViewComponent(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUILoopScrollViewComponent?)(object)((item is UUILoopScrollViewComponent) ? item : null);
	}

	protected UUIMultiTemplateScrollViewComponent? GetMultiTemplateScrollViewComponent(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIMultiTemplateScrollViewComponent?)(object)((item is UUIMultiTemplateScrollViewComponent) ? item : null);
	}

	protected UUIDropdownComponent? GetDropdown(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIDropdownComponent?)(object)((item is UUIDropdownComponent) ? item : null);
	}

	protected UUITextInputComponent? GetInputText(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUITextInputComponent?)(object)((item is UUITextInputComponent) ? item : null);
	}

	protected UUIDraggableComponent? GetDraggable(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIDraggableComponent?)(object)((item is UUIDraggableComponent) ? item : null);
	}

	protected UUINiagara? GetUiNiagara(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUINiagara?)(object)((item is UUINiagara) ? item : null);
	}

	protected UUIVerticalLayout? GetVerticalLayout(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIVerticalLayout?)(object)((item is UUIVerticalLayout) ? item : null);
	}

	protected UUIHorizontalLayout? GetHorizontalLayout(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIHorizontalLayout?)(object)((item is UUIHorizontalLayout) ? item : null);
	}

	protected UUIMultiTemplateLayout? GetMultiTemplateLayout(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIMultiTemplateLayout?)(object)((item is UUIMultiTemplateLayout) ? item : null);
	}

	protected UUIGridLayout? GetGridLayout(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIGridLayout?)(object)((item is UUIGridLayout) ? item : null);
	}

	protected UUILayoutBase? GetLayoutBase(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUILayoutBase?)(object)((item is UUILayoutBase) ? item : null);
	}

	protected UUITextTransition? GetUITextTransition(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUITextTransition?)(object)((item is UUITextTransition) ? item : null);
	}

	protected UUITextureTransitionComponent? GetUiTextureTransitionComponent(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUITextureTransitionComponent?)(object)((item is UUITextureTransitionComponent) ? item : null);
	}

	protected UUISpriteTransition? GetUiSpriteTransition(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUISpriteTransition?)(object)((item is UUISpriteTransition) ? item : null);
	}

	protected UUIExtendToggleSpriteTransition? GetUiExtendToggleSpriteTransition(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIExtendToggleSpriteTransition?)(object)((item is UUIExtendToggleSpriteTransition) ? item : null);
	}

	protected UUIExtendToggleTextureTransition? GetUiExtendToggleTextureTransition(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIExtendToggleTextureTransition?)(object)((item is UUIExtendToggleTextureTransition) ? item : null);
	}

	protected UUIExtendToggleTextTransition? GetUiExtendToggleTextTransition(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIExtendToggleTextTransition?)(object)((item is UUIExtendToggleTextTransition) ? item : null);
	}

	protected UUISizeControlByOther? GetUiSizeControlByOther(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUISizeControlByOther?)(object)((item is UUISizeControlByOther) ? item : null);
	}

	protected UUIDynamicBatchMesh? GetDynamicBatchMesh(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIDynamicBatchMesh?)(object)((item is UUIDynamicBatchMesh) ? item : null);
	}

	protected UUIInturnAnimController? GetUiInturnAnimController(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIInturnAnimController?)(object)((item is UUIInturnAnimController) ? item : null);
	}

	protected UUI2DLineRaw? GetUiLineRaw(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUI2DLineRaw?)(object)((item is UUI2DLineRaw) ? item : null);
	}

	protected UUIEffectTextAnimation? GetUIEffectTextAnimation(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (UUIEffectTextAnimation?)(object)((item is UUIEffectTextAnimation) ? item : null);
	}

	protected ULGUIPlayTweenComponent? GetTween(int name)
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return null;
		}
		UActorComponent item = value.Item2;
		return (ULGUIPlayTweenComponent?)(object)((item is ULGUIPlayTweenComponent) ? item : null);
	}

	private void InitGuideRegistry()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UGuideHookRegistry.StaticClass())) : null);
		_guideRegistry = (UGuideHookRegistry?)(object)((obj is UGuideHookRegistry) ? obj : null);
	}

	public UUIItem? GetGuideUiItem(string name)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (_guideRegistry == null)
		{
			return null;
		}
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<string, TWeakObjectPtr<AActor>>((IReadOnlyDictionary<string, TWeakObjectPtr<AActor>>)_guideRegistry.GuideHookComponents, name);
		if (!valueOrNull.HasValue)
		{
			return null;
		}
		AActor val = valueOrNull.Value.Get();
		AActor obj = ((val is AUIBaseActor) ? val : null);
		if (obj == null)
		{
			return null;
		}
		return ((AUIBaseActor)obj).GetUIItem();
	}

	public virtual UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "引导步骤已配置的聚焦界面未实现GetGuideUiItemEx函数", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public virtual UUIScrollViewComponent? GetGuideScrollViewToLock()
	{
		return null;
	}

	protected void SetButtonUiActive(int name, bool value)
	{
		UUIButtonComponent button = GetButton(name);
		if (button == null)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)16, "设置Button可见性错误，Button组件为空！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
		if (rootComponent != null)
		{
			rootComponent.SetUIActive(value);
		}
	}

	protected virtual void SetSpriteByPath(string path, UUISprite uiSprite, bool setSize, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		EUiViewName? eUiViewName = syncLoadViewName;
		if (!string.IsNullOrEmpty(eUiViewName.HasValue ? ((string)eUiViewName.GetValueOrDefault()) : null))
		{
			_uiImageSettingModule.SetSpriteByPathSync(path, uiSprite, setSize, syncLoadViewName.Value, callback);
		}
		else
		{
			_uiImageSettingModule.SetSpriteByPathAsync(path, uiSprite, setSize, callback);
		}
	}

	protected bool CancelSpriteLoad(UUISprite uiSprite)
	{
		return _uiImageSettingModule.CancelSpriteLoad(uiSprite);
	}

	protected void TrySetSpriteByPath(string? path, UUISprite? uiSprite, bool setSize, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		if (path == null || uiSprite == null)
		{
			if (uiSprite != null)
			{
				((UUIItem)uiSprite).SetUIActive(false);
			}
		}
		else
		{
			((UUIItem)uiSprite).SetUIActive(true);
			SetSpriteByPath(path, uiSprite, setSize, syncLoadViewName, callback);
		}
	}

	[AsyncStateMachine(typeof(_003CSetSpriteTransitionByPath_003Ed__153))]
	protected UniTask SetSpriteTransitionByPath(string path, UUISpriteTransition uiSpriteTransition, EUISelectableSelectionState state = (EUISelectableSelectionState)5)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSpriteTransitionByPath_003Ed__153 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiSpriteTransition = uiSpriteTransition;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSpriteTransitionByPath_003Ed__153>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void SetTextureByPath(string path, UUITexture? uiTexture, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetTextureByPathSync(path, uiTexture, syncLoadViewName.Value, callback);
		}
		else
		{
			_uiImageSettingModule.SetTextureByPathAsync(path, uiTexture, callback);
		}
	}

	protected void SetRenderableMaskTextureByPath(string path, UUIRenderableMask? renderableMask, Action<bool>? callback = null)
	{
		_uiImageSettingModule.SetRenderableMaskTextureByPathAsync(path, renderableMask, callback);
	}

	protected void TrySetTextureByPath(string? path, UUITexture? uiTexture, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		if (path == null)
		{
			if (uiTexture != null)
			{
				((UUIItem)uiTexture).SetUIActive(false);
			}
			return;
		}
		if (uiTexture != null)
		{
			((UUIItem)uiTexture).SetUIActive(true);
		}
		SetTextureByPath(path, uiTexture, syncLoadViewName, callback);
	}

	[AsyncStateMachine(typeof(_003CSetTextureTransitionByPath_003Ed__157))]
	protected UniTask SetTextureTransitionByPath(string path, UUITextureTransitionComponent uiTextureTransition, EUISelectableSelectionState state = (EUISelectableSelectionState)5)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTextureTransitionByPath_003Ed__157 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiTextureTransition = uiTextureTransition;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTextureTransitionByPath_003Ed__157>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetExtendToggleTextureTransitionByPath_003Ed__158))]
	protected UniTask SetExtendToggleTextureTransitionByPath(string path, UUIExtendToggleTextureTransition uiExtendToggleTextureTransition, EToggleTransitionState state = (EToggleTransitionState)9)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetExtendToggleTextureTransitionByPath_003Ed__158 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiExtendToggleTextureTransition = uiExtendToggleTextureTransition;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetExtendToggleTextureTransitionByPath_003Ed__158>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetExtendToggleTextureTransitionGroupByPath_003Ed__159))]
	protected UniTask SetExtendToggleTextureTransitionGroupByPath(string path, UUIExtendToggleTextureTransition uiExtendToggleTextureTransition, EToggleTransitionState[] states)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetExtendToggleTextureTransitionGroupByPath_003Ed__159 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiExtendToggleTextureTransition = uiExtendToggleTextureTransition;
		obj.states = states;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetExtendToggleTextureTransitionGroupByPath_003Ed__159>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetTextureCustomMaterialAsync_003Ed__160))]
	protected UniTask SetTextureCustomMaterialAsync(string materialPath, UUITexture? uiTexture)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTextureCustomMaterialAsync_003Ed__160 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.materialPath = materialPath;
		obj.uiTexture = uiTexture;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTextureCustomMaterialAsync_003Ed__160>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetExtendToggleSpriteTransitionByPath_003Ed__161))]
	protected UniTask SetExtendToggleSpriteTransitionByPath(string path, UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition, Nullable state = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetExtendToggleSpriteTransitionByPath_003Ed__161 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiExtendToggleSpriteTransition = uiExtendToggleSpriteTransition;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetExtendToggleSpriteTransitionByPath_003Ed__161>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetExtendToggleSpriteTransitionByStateList_003Ed__162))]
	protected UniTask SetExtendToggleSpriteTransitionByStateList(string path, UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition, EToggleTransitionState[] states)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetExtendToggleSpriteTransitionByStateList_003Ed__162 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiExtendToggleSpriteTransition = uiExtendToggleSpriteTransition;
		obj.states = states;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetExtendToggleSpriteTransitionByStateList_003Ed__162>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetTextureAsync_003Ed__163))]
	protected UniTask SetTextureAsync(string path, UUITexture uiTexture)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTextureAsync_003Ed__163 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiTexture = uiTexture;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTextureAsync_003Ed__163>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetSpriteAsync_003Ed__164))]
	protected UniTask SetSpriteAsync(string path, UUISprite uiSprite, bool setSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSpriteAsync_003Ed__164 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiSprite = uiSprite;
		obj.setSize = setSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSpriteAsync_003Ed__164>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void SetTextureShowUntilLoaded(string path, UUITexture? uiTexture, Action<bool>? callback = null)
	{
		if (uiTexture == null)
		{
			return;
		}
		((UUIItem)uiTexture).SetUIActive(false);
		_uiImageSettingModule.SetTextureByPathAsync(path, uiTexture, (bool result) =>
		{
			((UUIItem)uiTexture).SetUIActive(true);
			if (callback != null)
			{
				callback(result);
			}
		});
	}

	protected void SetItemIcon(UUITexture texture, int itemId, EUiViewName? syncLoadViewName = null, Action<bool>? action = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetItemIconSync(texture, itemId, syncLoadViewName.Value, action);
		}
		else
		{
			_uiImageSettingModule.SetItemIconAsync(texture, itemId, action);
		}
	}

	[AsyncStateMachine(typeof(_003CSetItemIconAsync_003Ed__167))]
	protected UniTask SetItemIconAsync(UUITexture texture, int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetItemIconAsync_003Ed__167 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.texture = texture;
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetItemIconAsync_003Ed__167>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void SetQualityIconById(UUISprite sprite, int qualityId, EUiViewName? syncLoadViewName = null, Nullable type = null, Action<bool>? action = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		EQualityIconType valueOrDefault = type.GetValueOrDefault();
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetQualityIconByIdSync(sprite, qualityId, syncLoadViewName.Value, valueOrDefault, action);
		}
		else
		{
			_uiImageSettingModule.SetQualityIconByIdAsync(sprite, qualityId, valueOrDefault, action);
		}
	}

	protected void SetItemQualityIcon(UUISprite sprite, int itemId, EUiViewName? syncLoadViewName = null, EQualityIconType type = (EQualityIconType)0, Action<bool>? action = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetItemQualityIconSync(sprite, itemId, syncLoadViewName.Value, type, action);
		}
		else
		{
			_uiImageSettingModule.SetItemQualityIconAsync(sprite, itemId, type, action);
		}
	}

	protected void SetRoleIcon(string path, UUITexture texture, int roleId, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetRoleIconSync(path, texture, roleId, syncLoadViewName.Value, callback);
		}
		else
		{
			_uiImageSettingModule.SetRoleIconAsync(path, texture, roleId, callback);
		}
	}

	protected void SetRoleSkinIcon(string path, UUITexture texture, int skinId, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetRoleSkinIconSync(path, texture, skinId, syncLoadViewName.Value, callback);
		}
		else
		{
			_uiImageSettingModule.SetRoleSkinIconAsync(path, texture, skinId, callback);
		}
	}

	protected void SetRoleIconByRoleIdOrSkinId(string path, UUITexture texture, int roleId, int? skinId = null, Action<bool>? callback = null, EUiViewName? syncLoadViewName = null)
	{
		if (!skinId.HasValue || skinId <= 0)
		{
			SetRoleIcon(path, texture, roleId, syncLoadViewName, callback);
		}
		else
		{
			SetRoleSkinIcon(path, texture, skinId.Value, syncLoadViewName, callback);
		}
	}

	protected void SetElementIcon(string path, UUITexture texture, int elementId, EUiViewName? syncLoadViewName = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetElementIconSync(path, texture, elementId, syncLoadViewName.Value);
		}
		else
		{
			_uiImageSettingModule.SetElementIcon(path, texture, elementId);
		}
	}

	protected void SetMonsterIcon(string path, UUITexture texture, int monsterInfoId, EUiViewName? syncLoadViewName = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetMonsterIconSync(path, texture, monsterInfoId, syncLoadViewName.Value);
		}
		else
		{
			_uiImageSettingModule.SetMonsterIconAsync(path, texture, monsterInfoId);
		}
	}

	protected void SetDungeonEntranceIconSync(string path, UUITexture texture, int entranceId, EUiViewName? syncLoadViewName = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetDungeonEntranceIconSync(path, texture, entranceId, syncLoadViewName.Value);
		}
		else
		{
			_uiImageSettingModule.SetDungeonEntranceIconAsync(path, texture, entranceId);
		}
	}

	protected void SetNiagaraTextureByPath(string iconPath, UUINiagara niagara, string emitterName, string variableName, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		if (syncLoadViewName.HasValue)
		{
			_uiImageSettingModule.SetNiagaraTextureSync(iconPath, niagara, emitterName, variableName, syncLoadViewName.Value, callback);
		}
		else
		{
			_uiImageSettingModule.SetNiagaraTextureAsync(iconPath, niagara, emitterName, variableName, callback);
		}
	}

	protected void SetNiagaraSystemByPath(string niagaraPath, UUINiagara niagara, Action<bool>? callback = null)
	{
		_uiNiagaraSettingModule.SetNiagaraByPath(niagaraPath, niagara, callback);
	}

	[AsyncStateMachine(typeof(_003CSetNiagaraSystemByPathAsync_003Ed__178))]
	protected UniTask SetNiagaraSystemByPathAsync(string niagaraPath, UUINiagara niagara)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetNiagaraSystemByPathAsync_003Ed__178 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.niagaraPath = niagaraPath;
		obj.niagara = niagara;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetNiagaraSystemByPathAsync_003Ed__178>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetSpineAssetByPath_003Ed__179))]
	protected UniTask SetSpineAssetByPath(string atlasPath, string skeletonPath, USpineSkeletonAnimationComponent spine)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSpineAssetByPath_003Ed__179 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.atlasPath = atlasPath;
		obj.skeletonPath = skeletonPath;
		obj.spine = spine;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSpineAssetByPath_003Ed__179>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearUiResourceLoadModule()
	{
		_uiImageSettingModule.Clear();
		_uiNiagaraSettingModule.Clear();
		_uiSpineLoadModule.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadPrefabAsync_003Ed__182))]
	public UniTask<AActor?> LoadPrefabAsync(string path, UUIItem? parent = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPrefabAsync_003Ed__182 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPrefabAsync_003Ed__182>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void ClearUiPrefabLoadModule()
	{
		_uiPrefabLoadModule.Clear();
	}

	[AsyncStateMachine(typeof(_003CRunAsyncTask_003Ed__185))]
	protected UniTask RunAsyncTask(UiAsyncTask task)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAsyncTask_003Ed__185 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAsyncTask_003Ed__185>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void CancelAllAsyncTask()
	{
		TaskManager?.CancelAllTask();
	}

	protected bool ApplyCommandSwitcher(string commandName, int value, int? restoreValue = null, Action<string>? executeCommand = null)
	{
		return ApplyCommandSwitcher(new UiIntCommandSwitcher(commandName, value, restoreValue, executeCommand));
	}

	protected bool ApplyCommandSwitcher(string commandName, float value, float? restoreValue = null, Action<string>? executeCommand = null)
	{
		return ApplyCommandSwitcher(new UiFloatCommandSwitcher(commandName, value, restoreValue, executeCommand));
	}

	protected bool ApplyCommandSwitcher(string commandName, bool value, bool? restoreValue = null, Action<string>? executeCommand = null)
	{
		return ApplyCommandSwitcher(new UiBoolCommandSwitcher(commandName, value, restoreValue, executeCommand));
	}

	protected bool ApplySeqCommandSwitcher(string commandName, int value, int? restoreValue = null)
	{
		return ApplySeqCommandSwitcher(new UiIntCommandSwitcher(commandName, value, restoreValue, (Action<string>?)UKuroSequencePerformanceManager.SimpleExecuteCommand));
	}

	protected bool ApplySeqCommandSwitcher(string commandName, float value, float? restoreValue = null)
	{
		return ApplySeqCommandSwitcher(new UiFloatCommandSwitcher(commandName, value, restoreValue, (Action<string>?)UKuroSequencePerformanceManager.SimpleExecuteCommand));
	}

	protected bool ApplySeqCommandSwitcher(string commandName, bool value, bool? restoreValue = null)
	{
		return ApplySeqCommandSwitcher(new UiBoolCommandSwitcher(commandName, value, restoreValue, (Action<string>?)UKuroSequencePerformanceManager.SimpleExecuteCommand));
	}

	private bool ApplySeqCommandSwitcher(UiCommandSwitcher switcher)
	{
		if (UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.AllowSequencePerformance") != 1)
		{
			return false;
		}
		return ApplyCommandSwitcher(switcher);
	}

	private bool ApplyCommandSwitcher(UiCommandSwitcher switcher)
	{
		if (WaitToDestroy || IsDestroyOrDestroying)
		{
			return false;
		}
		if (CommandSwitchers != null && CommandSwitchers.TryGetValue(switcher.CommandName, out UiCommandSwitcher value))
		{
			if (!value.IsSameRequest(switcher))
			{
				throw new InvalidOperationException("Command " + switcher.CommandName + " is already applied with a different configuration. Restore it before applying a new configuration.");
			}
			value.Reapply();
			return true;
		}
		if (CommandSwitchers == null)
		{
			CommandSwitchers = new Dictionary<string, UiCommandSwitcher>(StringComparer.OrdinalIgnoreCase);
		}
		CommandSwitchers.Add(switcher.CommandName, switcher);
		return ApplySwitcher(switcher);
	}

	protected bool RestoreCommandSwitcher(string commandName)
	{
		if (CommandSwitchers != null && CommandSwitchers.TryGetValue(commandName, out UiCommandSwitcher value))
		{
			return RestoreSwitcher(value);
		}
		return false;
	}

	protected bool ApplySwitcher(UiSwitcherBase switcher)
	{
		if (WaitToDestroy || IsDestroyOrDestroying || switcher.IsApplied)
		{
			return false;
		}
		if (Switchers == null)
		{
			Switchers = new List<UiSwitcherBase>();
		}
		Switchers.Add(switcher);
		return switcher.Apply(this);
	}

	protected bool RestoreSwitcher(UiSwitcherBase switcher)
	{
		if (Switchers == null || !Switchers.Contains(switcher))
		{
			return false;
		}
		if (!switcher.Restore(this))
		{
			return false;
		}
		Switchers.Remove(switcher);
		if (switcher is UiCommandSwitcher uiCommandSwitcher && CommandSwitchers != null && CommandSwitchers.TryGetValue(uiCommandSwitcher.CommandName, out UiCommandSwitcher value) && value == switcher)
		{
			CommandSwitchers.Remove(uiCommandSwitcher.CommandName);
		}
		return true;
	}

	protected void RestoreAllSwitchers()
	{
		if (Switchers == null || Switchers.Count == 0)
		{
			return;
		}
		UiSwitcherBase[] array = Switchers.ToArray();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			UiSwitcherBase uiSwitcherBase = array[num];
			try
			{
				RestoreSwitcher(uiSwitcherBase);
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PanelName", GetType().Name);
				buffer[1] = ("SwitcherName", uiSwitcherBase.Name);
				buffer[2] = ("error", ex.ToString());
				instance.Error((ELogModule)17, (ELogAuthor)44, "[UiSwitcher] 恢复失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void AddUiBehavior(IUiBehavior behavior)
	{
		AddUiBehaviorProxy(new UiBehaviorBaseProxy(behavior));
	}

	public void AddUiBehaviorProxy(UiBehaviorBaseProxy proxy)
	{
		UiBehaviorProxies.Add(proxy);
	}

	public void AddChild(UiPanelBase child)
	{
		Children.Add(child);
		child.Parent = this;
	}

	private void RemoveFromParent()
	{
		if (Parent != null)
		{
			int num = Parent.Children.IndexOf(this);
			if (num >= 0)
			{
				Parent.Children.RemoveAt(num);
				Parent = null;
			}
		}
	}

	public UiPanelBase? GetLastChild()
	{
		int count = Children.Count;
		if (count == 0)
		{
			return null;
		}
		return Children[count - 1];
	}

	public void Register()
	{
	}

	protected void Begin()
	{
	}

	protected virtual void OnBegin(object? parameters = null)
	{
	}

	protected virtual void OnChangeComponentActiveState(bool visibility)
	{
	}

	protected virtual void OnRegister()
	{
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnHide()
	{
	}

	protected virtual void OnPrepareHide(bool inClose = false)
	{
	}

	protected virtual void OnEnd()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	protected virtual void OnStartSequenceFinish()
	{
	}

	protected virtual void OnSequenceEvent(string sequenceName, string eventName)
	{
	}

	protected virtual bool OnPlayCloseSequence()
	{
		return false;
	}

	protected virtual void OnStackShow()
	{
	}

	protected virtual void OnShowSequenceFinish()
	{
	}

	protected virtual void OnActiveSequenceFinish()
	{
	}

	protected virtual bool OnCheckLoadSceneCondition()
	{
		return true;
	}

	protected virtual bool OnCheckReleaseSceneCondition()
	{
		return true;
	}

	public void Start()
	{
	}

	public void End()
	{
	}

	protected void InitParam()
	{
	}

	protected void InitComponentsData()
	{
	}

	protected void OnClearComponentsData()
	{
	}

	public void Create()
	{
	}

	public bool ClearComponentsData()
	{
		Destroy();
		return true;
	}

	[AsyncStateMachine(typeof(_003CConstructorAsync_003Ed__232))]
	public UniTask ConstructorAsync(string resourceId, UUIItem parentItem, bool usePool = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CConstructorAsync_003Ed__232 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.usePool = usePool;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConstructorAsync_003Ed__232>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRootActor(AActor actor, bool isBegin = true)
	{
		if (isBegin)
		{
			CreateThenShowByActor(actor);
		}
		else
		{
			CreateByActor(actor);
		}
	}

	public void CreateThenShowByActor(AActor actor, object? parameters = null)
	{
		if (parameters != null)
		{
			OpenParam = parameters;
		}
		SetActor(actor);
		StartCompatible();
		ShowCompatible();
	}

	public void CreateByActor(AActor actor, object? parameters = null)
	{
		if (parameters != null)
		{
			OpenParam = parameters;
		}
		SetActor(actor);
		StartCompatible();
	}

	protected T? GetComponentIfValid<T>(int name) where T : UActorComponent
	{
		if (!BaseComponentMap.TryGetValue(name, out Tuple<Type, UActorComponent> value))
		{
			return default;
		}
		UActorComponent item = value.Item2;
		T val = (T)(object)((item is T) ? item : null);
		if (val != null && ((UnrealObject)(object)val).IsValid())
		{
			return val;
		}
		return default;
	}
}
