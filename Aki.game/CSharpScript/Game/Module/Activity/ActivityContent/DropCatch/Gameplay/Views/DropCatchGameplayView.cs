using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CInitPools_003Eb__23_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DropCatchGameplayFloatEffView> _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private DropCatchGameplayFloatEffView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			DropCatchGameplayFloatEffView result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cview_003E5__2 = new DropCatchGameplayFloatEffView();
					UniTask val = _003Cview_003E5__2.CreateByResourceIdAsync(EDropCatchResourceId.RoleBuff.ToEnumString(), dropCatchGameplayView.GetItem(22));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInitPools_003Eb__23_0_003Ed>(ref val2, ref this);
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
				result = _003Cview_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003C_003CInitPools_003Eb__23_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DropCatchGameplayDropItemFxView> _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private DropCatchGameplayDropItemFxView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			DropCatchGameplayDropItemFxView result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cview_003E5__2 = new DropCatchGameplayDropItemFxView();
					UniTask val = _003Cview_003E5__2.CreateByResourceIdAsync(EDropCatchResourceId.DropItemFx.ToEnumString(), dropCatchGameplayView.GetItem(22));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInitPools_003Eb__23_1_003Ed>(ref val2, ref this);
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
				result = _003Cview_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CCreateDropItemFxView_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		public EDropCatchDropItemNiagaraType type;

		public Vector2D pos;

		private Awaiter<DropCatchGameplayDropItemFxView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<DropCatchGameplayDropItemFxView> val;
				if (num != 0)
				{
					val = dropCatchGameplayView.DropItemFxPool.GetAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DropCatchGameplayDropItemFxView>, _003CCreateDropItemFxView_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DropCatchGameplayDropItemFxView result = val.GetResult();
				if (result == null)
				{
					Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "DropItemFxPool Get is null", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					IDropCatchGameplayDropItemFxViewParams openParam = new IDropCatchGameplayDropItemFxViewParams
					{
						Type = type,
						Pos = pos
					};
					result.OpenParam = openParam;
					result.Show();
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
	private struct _003CCreateFloatEffView_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		public string icon;

		public float? score;

		private Vector2D _003CfloatEffPos_003E5__2;

		private Awaiter<DropCatchGameplayFloatEffView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<DropCatchGameplayFloatEffView> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				_003CfloatEffPos_003E5__2 = dropCatchGameplayView.Proxy.GetGameplayLogic()?.GetGameplayRoleMgr().GetRole()?.GetFloatEffPos();
				if (_003CfloatEffPos_003E5__2 != null)
				{
					val = dropCatchGameplayView.FloatEffPool.GetAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DropCatchGameplayFloatEffView>, _003CCreateFloatEffView_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "floatEffPos is null", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00cf:
				DropCatchGameplayFloatEffView result = val.GetResult();
				if (result == null)
				{
					Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "FloatEffPool Get is null", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					IDropCatchGameplayFloatEffViewParams dropCatchGameplayFloatEffViewParams = new IDropCatchGameplayFloatEffViewParams
					{
						Pos = _003CfloatEffPos_003E5__2,
						Icon = icon,
						Score = score
					};
					DropCatchGameplayLogic? gameplayLogic = dropCatchGameplayView.Proxy.GetGameplayLogic();
					dropCatchGameplayFloatEffViewParams.IsOrangeScore = gameplayLogic != null && gameplayLogic.GetGameplayRoleMgr().GetRole()?.GetSkillState() == EDropCatchRoleSkillState.InSkill;
					IDropCatchGameplayFloatEffViewParams openParam = dropCatchGameplayFloatEffViewParams;
					result.OpenParam = openParam;
					result.Show();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfloatEffPos_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfloatEffPos_003E5__2 = null;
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
	private struct _003CInitJoyStick_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dropCatchGameplayView.JoystickView = new DropCatchGameplayJoystickView();
					UniTask val = dropCatchGameplayView.JoystickView.CreateThenShowByActorAsync(((UActorComponent)dropCatchGameplayView.GetItem(12)).GetOwner(), dropCatchGameplayView.Proxy);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitJoyStick_003Ed__30>(ref val2, ref this);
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
	private struct _003CInitMsgItem_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals8.MsgGameplayView = new DropCatchGameplayLeftMsgView();
					CS_0024_003C_003E8__locals8.MsgGameplayView.ActiveCallback = (bool isActive) =>
					{
						CS_0024_003C_003E8__locals8.SetRobotHappy(isActive ? 1 : 0);
					};
					CS_0024_003C_003E8__locals8.MsgDropItemView = new DropCatchGameplayLeftMsgView();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals8.MsgGameplayView.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(14)).GetOwner()),
						CS_0024_003C_003E8__locals8.MsgDropItemView.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(19)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMsgItem_003Ed__31>(ref val2, ref this);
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
	private struct _003CInitRoleView_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				}
				UniTask val2;
				if (CS_0024_003C_003E8__locals8.RoleView == null)
				{
					CS_0024_003C_003E8__locals8.RoleView = new DropCatchGameplayRoleView();
					CS_0024_003C_003E8__locals8.RoleView.PosChangeCallback = (double posX) =>
					{
						CS_0024_003C_003E8__locals8.SetRobotLeft((posX <= (double)CS_0024_003C_003E8__locals8.ROBOT_POS_X) ? 1 : 0);
					};
					val2 = CS_0024_003C_003E8__locals8.RoleView.CreateByResourceIdAsync(EDropCatchResourceId.Role.ToEnumString(), CS_0024_003C_003E8__locals8.GetRoleUiParent());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleView_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				goto end_IL_000e;
				IL_0111:
				val.GetResult();
				goto end_IL_000e;
				IL_00b1:
				val.GetResult();
				val2 = CS_0024_003C_003E8__locals8.RoleView.CreateFxView();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleView_003Ed__34>(ref val, ref this);
					return;
				}
				goto IL_0111;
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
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
						goto IL_00f7;
					}
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						dropCatchGameplayView.InitJoyStick(),
						dropCatchGameplayView.InitRoleView(),
						dropCatchGameplayView.InitMsgItem()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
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
				val2 = dropCatchGameplayView.ResetView(isRestart: false);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_00f7;
				IL_00f7:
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
	private struct _003CPlayCountDown_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		public Action onComplete;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DropCatchGameplayView dropCatchGameplayView2 = _003C_003E4__this;
					Action onComplete = this.onComplete;
					dropCatchGameplayView.CountDownView = new DropCatchGameplayCountDownView();
					dropCatchGameplayView.CountDownView.CloseCallback = () =>
					{
						UUIItem? item = dropCatchGameplayView2.GetItem(21);
						if (item != null)
						{
							item.SetUIActive(true);
						}
						dropCatchGameplayView2.PlaySequence("TimeShow");
						onComplete?.Invoke();
					};
					UniTask val = dropCatchGameplayView.CountDownView.CreateThenShowByResourceIdAsync(EDropCatchResourceId.CountDown.ToEnumString(), dropCatchGameplayView.GetItem(0));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCountDown_003Ed__50>(ref val2, ref this);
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
	private struct _003CPlayStartSequence_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dropCatchGameplayView.PlaySequenceAsync(dropCatchGameplayView.UiViewSequence.StartSequenceName);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__60>(ref val2, ref this);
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
	private struct _003CRefreshBgRoleView_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				}
				Nullable gameplayConfig = dropCatchGameplayView.Proxy.GetGameplayConfig();
				int num2;
				if (!gameplayConfig.HasValue)
				{
					num2 = 0;
				}
				else
				{
					DropCatchGameplay valueOrDefault = gameplayConfig.GetValueOrDefault();
					num2 = valueOrDefault.BgRoleId;
				}
				int num3 = num2;
				if (num3 > 0)
				{
					IDropCatchGameplayRoleViewParams dropCatchGameplayRoleViewParams = new IDropCatchGameplayRoleViewParams
					{
						RoleId = num3
					};
					if (dropCatchGameplayView.BgRoleView == null)
					{
						dropCatchGameplayView.BgRoleView = new DropCatchGameplayRoleView();
						UniTask val2 = dropCatchGameplayView.BgRoleView.CreateThenShowByActorAsync(((UActorComponent)dropCatchGameplayView.GetItem(24)).GetOwner(), dropCatchGameplayRoleViewParams);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBgRoleView_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_0101;
					}
					dropCatchGameplayView.BgRoleView.OpenParam = dropCatchGameplayRoleViewParams;
					dropCatchGameplayView.BgRoleView.Show();
					goto IL_0123;
				}
				if (dropCatchGameplayView.BgRoleView != null)
				{
					dropCatchGameplayView.BgRoleView.Hide();
				}
				else
				{
					UUIItem? item = dropCatchGameplayView.GetItem(24);
					if (item != null)
					{
						item.SetUIActive(false);
					}
				}
				goto end_IL_000e;
				IL_0101:
				val.GetResult();
				goto IL_0123;
				IL_0123:
				dropCatchGameplayView.BgRoleView.PlayAnimation(EDropCatchRoleAnimState.IdleRight);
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
	private struct _003CRefreshRoleView_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		private IRoleInstance _003Crole_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0135;
				}
				if (dropCatchGameplayView.RoleView == null)
				{
					Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "RoleView is null", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					dropCatchGameplayView.RoleView.Hide();
					_003Crole_003E5__2 = dropCatchGameplayView.Proxy?.GetGameplayLogic()?.GetRole();
					if (_003Crole_003E5__2 != null)
					{
						IDropCatchGameplayRoleViewParams openParam = new IDropCatchGameplayRoleViewParams
						{
							RoleId = _003Crole_003E5__2.GetRoleId()
						};
						dropCatchGameplayView.RoleView.OpenParam = openParam;
						dropCatchGameplayView.RoleView.UpdateRolePos(_003Crole_003E5__2.GetRolePos());
						UniTask val2 = dropCatchGameplayView.RoleView.RefreshSpine();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleView_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0135;
					}
					Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "GetRole is null", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0135:
				val.GetResult();
				dropCatchGameplayView.RoleView.PlayAnimation(_003Crole_003E5__2.GetAnimState());
				dropCatchGameplayView.RoleView.Show();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crole_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crole_003E5__2 = null;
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
	private struct _003CResetView_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayView _003C_003E4__this;

		public bool isRestart;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayView dropCatchGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dropCatchGameplayView.InitScoreLayout();
					dropCatchGameplayView.UpdateScore();
					dropCatchGameplayView.UpdateRemainTime();
					dropCatchGameplayView.UpdateRoleSkillState();
					dropCatchGameplayView.UpdateRoleEnergy();
					dropCatchGameplayView.HideMsgView();
					dropCatchGameplayView.RecyclePools();
					dropCatchGameplayView.RefreshCrazyMode(isCrazyMode: false);
					UUIText? text = dropCatchGameplayView.GetText(16);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(dropCatchGameplayView.Proxy.GetEnableDebug());
					}
					dropCatchGameplayView.CountDownView?.Destroy();
					dropCatchGameplayView.CountDownView = null;
					dropCatchGameplayView.RefreshHistoryScore();
					dropCatchGameplayView.RefreshSkillVisible();
					dropCatchGameplayView.RefreshDetailButtonVisible();
					UUIItem? item = dropCatchGameplayView.GetItem(21);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					if (isRestart)
					{
						dropCatchGameplayView.UiViewSequence?.StopPrevSequence(needEvent: false);
					}
					dropCatchGameplayView.JoystickView?.Reset();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dropCatchGameplayView.RefreshRoleView(),
						dropCatchGameplayView.RefreshBgRoleView()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetView_003Ed__27>(ref val2, ref this);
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

	private readonly int ROBOT_POS_X = 140;

	private DropCatchGameplayProxy Proxy;

	private DropCatchGameplayJoystickView? JoystickView;

	private DropCatchGameplayLeftMsgView? MsgGameplayView;

	private DropCatchGameplayLeftMsgView? MsgDropItemView;

	private DropCatchGameplayRoleView? RoleView;

	private GenericLayout<DropCatchGameplayScoreItem, IScoreLevelItemData>? ScoreLevelLayout;

	private readonly List<IScoreLevelItemData> ScoreDataList = new List<IScoreLevelItemData>();

	private readonly List<UUIItem> DropItemLayers = new List<UUIItem>();

	private DropCatchGameplayPanelViewPool<DropCatchGameplayFloatEffView>? FloatEffPool;

	private DropCatchGameplayPanelViewPool<DropCatchGameplayDropItemFxView>? DropItemFxPool;

	private DropCatchGameplayCountDownView? CountDownView;

	private UUIItem? DropItemLayerTemplate;

	private int IsRobotLeft = 1;

	private int IsRobotHappy;

	private EDropCatchRobotAnimState? LastRobotAnimState;

	private readonly EDropCatchRobotAnimState[][] RobotAnimStateTable = new EDropCatchRobotAnimState[2][]
	{
		new EDropCatchRobotAnimState[2]
		{
			EDropCatchRobotAnimState.IdleRight,
			EDropCatchRobotAnimState.IdleLeft
		},
		new EDropCatchRobotAnimState[2]
		{
			EDropCatchRobotAnimState.HappyRight,
			EDropCatchRobotAnimState.HappyLeft
		}
	};

	private DropCatchGameplayRoleView? BgRoleView;

	protected override void OnRegisterComponent()
	{
		Proxy = OpenParam as DropCatchGameplayProxy;
		Proxy.RegisterView(this);
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIArtText)),
			(7, typeof(UUIVerticalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUISprite)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIArtText)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(USpineSkeletonAnimationComponent)),
			(24, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnSkillButtonClick)),
			(4, new Action(OnPauseButtonClick)),
			(5, new Action(OnDetailButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitDropItemLayer();
		InitPools();
	}

	[AsyncStateMachine(typeof(_003CRefreshBgRoleView_003Ed__22))]
	private UniTask RefreshBgRoleView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBgRoleView_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBgRoleView_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitPools()
	{
		if (FloatEffPool == null)
		{
			FloatEffPool = new DropCatchGameplayPanelViewPool<DropCatchGameplayFloatEffView>();
			FloatEffPool.Init([AsyncStateMachine(typeof(_003C_003CInitPools_003Eb__23_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CInitPools_003Eb__23_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DropCatchGameplayFloatEffView>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CInitPools_003Eb__23_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		if (DropItemFxPool == null)
		{
			DropItemFxPool = new DropCatchGameplayPanelViewPool<DropCatchGameplayDropItemFxView>();
			DropItemFxPool.Init([AsyncStateMachine(typeof(_003C_003CInitPools_003Eb__23_1_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CInitPools_003Eb__23_1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DropCatchGameplayDropItemFxView>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CInitPools_003Eb__23_1_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
	}

	private void DestroyPools()
	{
		FloatEffPool?.DestroyAll();
		DropItemFxPool?.DestroyAll();
	}

	protected override void OnBeforeDestroy()
	{
		DestroyPools();
		AudioSystem.Instance.SetState("game_sys_fever", "none", true);
		Proxy.OnGameplayViewDestroyed();
	}

	private void RecyclePools()
	{
		FloatEffPool?.RecycleAll();
		DropItemFxPool?.RecycleAll();
	}

	[AsyncStateMachine(typeof(_003CResetView_003Ed__27))]
	public UniTask ResetView(bool isRestart)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResetView_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isRestart = isRestart;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetView_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFloatEffView_003Ed__28))]
	public UniTask CreateFloatEffView(string? icon = null, float? score = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFloatEffView_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.icon = icon;
		obj.score = score;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFloatEffView_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDropItemFxView_003Ed__29))]
	public UniTask CreateDropItemFxView(EDropCatchDropItemNiagaraType type, Vector2D pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDropItemFxView_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj.pos = pos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDropItemFxView_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitJoyStick_003Ed__30))]
	private UniTask InitJoyStick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitJoyStick_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitJoyStick_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMsgItem_003Ed__31))]
	private UniTask InitMsgItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMsgItem_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMsgItem_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowMsgView(IDropCatchGameplayLeftMsgParams @params)
	{
		switch (@params.Type)
		{
		case EDropCatchGameplayLeftMsgType.Gameplay:
			MsgGameplayView.OpenParam = @params;
			MsgGameplayView?.Show();
			break;
		case EDropCatchGameplayLeftMsgType.DropItem:
			MsgDropItemView.OpenParam = @params;
			MsgDropItemView?.Show();
			break;
		}
	}

	public void HideMsgView()
	{
		MsgGameplayView?.Hide();
		MsgDropItemView?.Hide();
	}

	[AsyncStateMachine(typeof(_003CInitRoleView_003Ed__34))]
	private UniTask InitRoleView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleView_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleView_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleView_003Ed__35))]
	private UniTask RefreshRoleView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleView_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleView_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitScoreLayout()
	{
		List<float> list = Proxy.GetGameplayViewModel()?.GetScoreLevels();
		if (list == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "获取关卡配置失败", new ReadOnlySpan<(string, object)>(("Id", (object)Proxy.GetCurGameplayId())));
			return;
		}
		if (ScoreLevelLayout == null)
		{
			ScoreLevelLayout = new GenericLayout<DropCatchGameplayScoreItem, IScoreLevelItemData>((UUILayoutBase)(object)GetVerticalLayout(7), () => new DropCatchGameplayScoreItem());
		}
		ScoreDataList.Clear();
		foreach (float item in list)
		{
			ScoreDataList.Add(new IScoreLevelItemData
			{
				Score = item,
				IsFinish = false
			});
		}
	}

	private void InitDropItemLayer()
	{
		UUIItem? item = GetItem(1);
		DropItemLayerTemplate = ((item != null) ? item.GetAttachUIChild(0) : null);
		if (DropItemLayerTemplate != null)
		{
			UUIItem? dropItemLayerTemplate = DropItemLayerTemplate;
			if (dropItemLayerTemplate != null)
			{
				dropItemLayerTemplate.SetUIActive(false);
			}
		}
	}

	public UUIItem? GetDropItemLayer(int index)
	{
		if (DropItemLayerTemplate == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "DropItemLayerTemplate is null", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		int count = DropItemLayers.Count;
		if (count <= index)
		{
			for (int i = count; i <= index; i++)
			{
				UUIItem val = LguiUtil.Instance.CopyItem(DropItemLayerTemplate, (USceneComponent?)(object)GetItem(1));
				val.SetUIActive(true);
				DropItemLayers.Add(val);
			}
			for (int j = 0; j < DropItemLayers.Count; j++)
			{
				DropItemLayers[j].SetHierarchyIndex(DropItemLayers.Count - j);
			}
		}
		return DropItemLayers[index];
	}

	public UUIItem GetRoleUiParent()
	{
		return GetItem(2);
	}

	private void OnSkillButtonClick()
	{
		PlaySequence("Use");
		AudioSystem.Instance.PostEvent("play_ui_goldcatch_efx_energy_use");
		Proxy.UseRoleSkill();
	}

	private void OnPauseButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.DropCatchGameplayPauseView, Proxy);
	}

	private void OnDetailButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.DropCatchDropItemDetailView, Proxy);
	}

	public void UpdateRoleEnergy()
	{
		IRoleInstance roleInstance = Proxy.GetGameplayLogic()?.GetRole();
		if (roleInstance == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "获取角色失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float energy = roleInstance.GetEnergy();
		float maxEnergy = roleInstance.GetMaxEnergy();
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			sprite.SetFillAmount(energy / maxEnergy);
		}
	}

	public void UpdateRoleSkillState()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Proxy.GetGameplayConfig();
		if (gameplayConfig.HasValue)
		{
			DropCatchGameplay valueOrDefault = gameplayConfig.GetValueOrDefault();
			if (valueOrDefault.IsSpecial)
			{
				return;
			}
		}
		IRoleInstance roleInstance = Proxy.GetGameplayLogic()?.GetRole();
		if (roleInstance == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "获取角色失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EDropCatchRoleSkillState skillState = roleInstance.GetSkillState();
		if (skillState == EDropCatchRoleSkillState.Enable)
		{
			PlaySequence("FullEnergy");
			AudioSystem.Instance.PostEvent("play_ui_goldcatch_efx_energy_full");
		}
		else
		{
			PlaySequence("Disable");
		}
		if (skillState == EDropCatchRoleSkillState.Enable)
		{
			UUIButtonComponent? button = GetButton(3);
			if (button != null && !((UUISelectableComponent)button).IsSelfInteractive)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DropCatchSkillActive");
			}
		}
		UUIButtonComponent? button2 = GetButton(3);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(skillState == EDropCatchRoleSkillState.Enable);
		}
		if (skillState == EDropCatchRoleSkillState.InSkill)
		{
			RoleView?.GetFxView()?.PlaySpeedUp();
			AudioSystem.Instance.SetState("game_sys_fever", "fever", true);
		}
		else
		{
			RoleView?.GetFxView()?.HideSpeedUp();
			AudioSystem.Instance.SetState("game_sys_fever", "none", true);
		}
	}

	public void UpdateScore()
	{
		float curScore = Proxy.GetCurScore();
		UUIArtText? artText = GetArtText(6);
		if (artText != null)
		{
			artText.SetText(curScore.ToString());
		}
		foreach (IScoreLevelItemData scoreData in ScoreDataList)
		{
			scoreData.IsFinish = curScore >= scoreData.Score;
		}
		ScoreLevelLayout?.RefreshByData(ScoreDataList);
	}

	public void UpdateRemainTime()
	{
		float num = Proxy.GetGameplayLogic()?.GetRemainingTime() ?? 0f;
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat6((double)num * TimeUtil.Instance.Millisecond);
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText(remainTimeDataFormat, true);
		}
	}

	public void RefreshCrazyMode(bool isCrazyMode)
	{
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(isCrazyMode);
		}
		PlaySequence("CrazyMode");
	}

	public DropCatchGameplayRoleView? GetRoleView()
	{
		return RoleView;
	}

	public DropCatchGameplayJoystickView? GetJoystickView()
	{
		return JoystickView;
	}

	[AsyncStateMachine(typeof(_003CPlayCountDown_003Ed__50))]
	public UniTask PlayCountDown(Action onComplete)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCountDown_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.onComplete = onComplete;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCountDown_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		DrawDebug();
	}

	public void Pause()
	{
		CountDownView?.Pause();
	}

	public void Resume()
	{
		CountDownView?.Resume();
	}

	private void RefreshHistoryScore()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Proxy.GetGameplayConfig();
		if (!gameplayConfig.HasValue)
		{
			return;
		}
		DropCatchGameplay value = gameplayConfig.Value;
		int num;
		if (value.IsSpecial)
		{
			value = gameplayConfig.Value;
			num = (value.IsNeedSettle ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			DropCatchModel instance = DropCatchModel.Instance;
			value = gameplayConfig.Value;
			float gameplayScoreRecord = instance.GetGameplayScoreRecord(value.Id);
			UUIArtText? artText = GetArtText(18);
			if (artText != null)
			{
				artText.SetText(gameplayScoreRecord.ToString());
			}
		}
	}

	private void RefreshSkillVisible()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Proxy.GetGameplayConfig();
		if (gameplayConfig.HasValue)
		{
			UUIItem? item = GetItem(20);
			DropCatchGameplay value;
			if (item != null)
			{
				value = gameplayConfig.Value;
				item.SetUIActive(!value.IsSpecial);
			}
			UUIButtonComponent? button = GetButton(3);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				value = gameplayConfig.Value;
				val.SetUIActive(!value.IsSpecial);
			}
		}
	}

	private void RefreshDetailButtonVisible()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Proxy.GetGameplayConfig();
		if (gameplayConfig.HasValue)
		{
			UUIButtonComponent? button = GetButton(5);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				DropCatchGameplay value = gameplayConfig.Value;
				val.SetUIActive(!value.IsSpecial);
			}
		}
	}

	private void SetRobotLeft(int isLeft)
	{
		if (IsRobotLeft != isLeft)
		{
			IsRobotLeft = isLeft;
			PlayRobotAnimation();
		}
	}

	private void SetRobotHappy(int isHappy)
	{
		if (IsRobotHappy != isHappy)
		{
			IsRobotHappy = isHappy;
			PlayRobotAnimation();
		}
	}

	public void PlayRobotAnimation()
	{
		EDropCatchRobotAnimState eDropCatchRobotAnimState = RobotAnimStateTable[IsRobotHappy][IsRobotLeft];
		if (LastRobotAnimState != eDropCatchRobotAnimState)
		{
			LastRobotAnimState = eDropCatchRobotAnimState;
			USpineSkeletonAnimationComponent? spine = GetSpine(23);
			if (spine != null)
			{
				spine.SetAnimation(0, eDropCatchRobotAnimState.ToEnumString(), true);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__60))]
	public UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DrawDebug()
	{
		if (!Proxy.GetEnableDebug())
		{
			return;
		}
		IRoleInstance roleInstance = Proxy.GetGameplayLogic()?.GetRole();
		string value = ((roleInstance.GetSkillState() == EDropCatchRoleSkillState.InSkill) ? $"\n技能能量消耗:{roleInstance.GetSkillReduceEnergy()}\n技能能量消耗提升间隔:{roleInstance.GetSkillReduceEnergyRateInterval()}\n技能能量消耗提升倍率:{roleInstance.GetSkillReduceEnergyRate()}" : "");
		string text = "";
		Dictionary<int, IDropPoolRuntime> dictionary = Proxy.GetGameplayLogic()?.GetGameplayDropItemMgr()?.GetDropPools();
		float? num = Proxy.GetGameplayLogic()?.GetGameplayTimeMgr()?.GetTime();
		if (dictionary != null && num.HasValue)
		{
			foreach (IDropPoolRuntime value2 in dictionary.Values)
			{
				if ((double?)num >= value2.TimeRange[0] && (value2.TimeRange.Count == 1 || (double?)num <= value2.TimeRange[1]))
				{
					text += $"\nID:{value2.PoolId}";
				}
			}
		}
		string text2 = $"角色信息:Id:{roleInstance.GetRoleId()}\n角色Size:X:{roleInstance.GetRoleSize().X},Y:{roleInstance.GetRoleSize().Y}\n碗Size:X:{roleInstance.GetBowlSize().X},Y:{roleInstance.GetBowlSize().Y}\n速度:{roleInstance.GetSpeedAttr().GetFinalValue()},能量:{roleInstance.GetEnergy()}/{roleInstance.GetMaxEnergy()}\n角色能量获取倍率:{roleInstance.GetEnergyGetRate()}\n角色能量自动回复:{roleInstance.GetEnergySelfRecover()}/秒\n角色护盾时间:{(double)roleInstance.GetShieldTime() * TimeUtil.Instance.Millisecond}秒\n角色技能状态:{roleInstance.GetSkillState()}{value}\n生效的掉落物池:{text}\n关卡信息:Id:{Proxy.GetCurGameplayId()}\n区域:MinX:{Proxy.GetGameplayLogic()?.GetGameplayArea().MinX},MinY:{Proxy.GetGameplayLogic()?.GetGameplayArea().MinY}\nMaxX:{Proxy.GetGameplayLogic()?.GetGameplayArea().MaxX},MaxY:{Proxy.GetGameplayLogic()?.GetGameplayArea().MaxY}\n全局分数获取倍率:{Proxy.GetGameplayLogic().GetAddScoreRate()}\n全局能量获取倍率:{Proxy.GetGameplayLogic().GetEnergyGetRate()}";
		GetText(16).SetText(text2, true);
	}
}
