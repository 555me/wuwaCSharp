using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GameMainView.CommonChildPanel;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class GameMainViewProxy
{
	private sealed class ForceShowCursor : IExtraShowCursor
	{
		public bool IsShowCursor()
		{
			return true;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameMainViewProxy gameMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						gameMainViewProxy.StartAsyncInner(),
						gameMainViewProxy.OnBeforeStartAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003CCreateChildPanel_003Ed__35<T> : IAsyncStateMachine where T : notnull, BattleChildViewPanel
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public EBattleUiChild childType;

		public bool bShow;

		public string resourceId;

		public UUIItem parentItem;

		public GameMainViewProxy _003C_003E4__this;

		public Type panelClass;

		public bool bTick;

		private T _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameMainViewProxy gameMainViewProxy = _003C_003E4__this;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						_003Cpanel_003E5__2 = Activator.CreateInstance<T>();
						_003Cpanel_003E5__2.OpenParam = childType;
						UniTask val;
						if (bShow)
						{
							val = _003Cpanel_003E5__2.CreateThenShowByResourceIdAsync(resourceId, parentItem);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateChildPanel_003Ed__35<T>>(ref val2, ref this);
								return;
							}
							goto IL_00b8;
						}
						val = _003Cpanel_003E5__2.CreateByResourceIdAsync(resourceId, parentItem);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateChildPanel_003Ed__35<T>>(ref val2, ref this);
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
					goto IL_0137;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00b8;
				IL_00b8:
				val2.GetResult();
				goto IL_0137;
				IL_0137:
				gameMainViewProxy.ChildPanelMap[panelClass] = _003Cpanel_003E5__2;
				if (bTick)
				{
					gameMainViewProxy.TickPanelList.Add(_003Cpanel_003E5__2);
				}
				gameMainViewProxy.PanelResIdMap[resourceId] = _003Cpanel_003E5__2;
				result = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CCreateJoystickPanel_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameMainViewProxy gameMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (Info.Instance.IsInTouch() && gameMainViewProxy.JoystickPanel == null && gameMainViewProxy.ShouldCreateJoystickPanel())
				{
					UniTask val2 = gameMainViewProxy.CreateJoystickPanelInner();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateJoystickPanel_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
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
	private struct _003CCreateJoystickPanelInner_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameMainViewProxy _003C_003E4__this;

		private Awaiter<JoystickPanel> _003C_003Eu__1;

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
			GameMainViewProxy gameMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<JoystickPanel> val;
				if (num != 0)
				{
					val = gameMainViewProxy.CreateChildPanel<JoystickPanel>("PnlJoystick", gameMainViewProxy.View.GetContentPanel(), typeof(JoystickPanel), bShow: true, bTick: true, EBattleUiChild.JoystickPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<JoystickPanel>, _003CCreateJoystickPanelInner_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				JoystickPanel result = val.GetResult();
				gameMainViewProxy.JoystickPanel = result;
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
	private struct _003CCreatePositionPanel_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameMainViewProxy _003C_003E4__this;

		private Awaiter<PositionPanel> _003C_003Eu__1;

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
			GameMainViewProxy gameMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<PositionPanel> val;
				if (num != 0)
				{
					val = gameMainViewProxy.CreateChildPanel<PositionPanel>("PnlPosition", gameMainViewProxy.View.GetContentPanel(), typeof(PositionPanel), bShow: true, bTick: true, EBattleUiChild.Ignore).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PositionPanel>, _003CCreatePositionPanel_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PositionPanel result = val.GetResult();
				gameMainViewProxy.PositionPanel = result;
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
	private struct _003COnPlayingHideSequenceAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingHideSequenceAsync_003Ed__53>(ref val, ref this);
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
	private struct _003CPlayHideSequenceAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameMainViewProxy gameMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = gameMainViewProxy.OnPlayingHideSequenceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHideSequenceAsync_003Ed__25>(ref val2, ref this);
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
	private struct _003CStartAsyncInner_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameMainViewProxy gameMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						gameMainViewProxy.CreateJoystickPanel(),
						gameMainViewProxy.CreatePositionPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAsyncInner_003Ed__26>(ref val2, ref this);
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

	protected CommonGameMainView? View;

	protected Dictionary<Type, BattleChildViewPanel> ChildPanelMap = new Dictionary<Type, BattleChildViewPanel>();

	protected List<BattleChildViewPanel> TickPanelList = new List<BattleChildViewPanel>();

	protected JoystickPanel? JoystickPanel;

	protected int JoystickPanelOriginalIndex;

	protected PositionPanel? PositionPanel;

	protected bool IsFirstShow;

	protected readonly Dictionary<string, UiPanelBase> PanelResIdMap = new Dictionary<string, UiPanelBase>();

	protected ECommonTouchUiEditGroup? TouchUiEditGroup;

	private bool ForceShowCursorRegistered;

	protected abstract EBattleUiCommonChildVisibleReason? BattleUiCommonChildVisibleReason { get; }

	protected virtual bool NeedForceShowCursor => false;

	private string ForceShowCursorTag => "GameMainViewProxyForceShowCursor_" + GetType().Name;

	public void RegisterView(CommonGameMainView view)
	{
		View = view;
	}

	[AsyncStateMachine(typeof(_003CBeforeStartAsync_003Ed__12))]
	public UniTask BeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Start()
	{
		SetJoystickPanelHierarchyIndex();
		OnStart();
		AddEventListenerByStart();
	}

	public void BeforeShow()
	{
		foreach (BattleChildViewPanel value in ChildPanelMap.Values)
		{
			if (value.CheckBattleChildViewPanelShowCondition())
			{
				value.ShowBattleChildViewPanel();
			}
		}
		OnBeforeShow(!IsFirstShow);
		IsFirstShow = true;
	}

	public void AfterShow()
	{
		ApplyTouchUiEditData();
		OnAfterShow();
		RegisterForceShowCursorIfNeeded();
		TryAddBattleUiCommonChildVisibleReason();
		EventSystem.Instance.Emit(EEventName.ActiveBattleView);
		EventSystem.Instance.Emit(EEventName.RedDotStart);
	}

	public void BeforeHide()
	{
		OnBeforeHide();
		UnregisterForceShowCursorIfNeeded();
		HideViewOperation();
		EventSystem.Instance.Emit(EEventName.DisActiveBattleView);
	}

	public void AfterHide()
	{
		foreach (BattleChildViewPanel value in ChildPanelMap.Values)
		{
			value.HideBattleChildViewPanel();
		}
		OnAfterHide();
		TryRemoveBattleUiCommonChildVisibleReason();
	}

	private void AddEventListenerByStart()
	{
		EventSystem.Instance.Add(EEventName.OnRouletteViewVisibleChanged, (Delegate)new Action<bool>(OnRouletteViewVisibleChanged));
		OnAddEventListenerByStart();
	}

	private void RemoveEventListenerForStart()
	{
		EventSystem.Instance.Remove(EEventName.OnRouletteViewVisibleChanged, (Delegate)new Action<bool>(OnRouletteViewVisibleChanged));
		OnRemoveEventListenerForStart();
	}

	public void AddEventListener()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		OnAddEventListener();
	}

	public void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		OnRemoveEventListener();
	}

	public void BeforeDestroy()
	{
		RemoveEventListenerForStart();
		UnregisterForceShowCursorIfNeeded();
		ResetAllChildViewPanels();
		PanelResIdMap.Clear();
		OnBeforeDestroy();
	}

	public void Tick(float delta)
	{
		foreach (BattleChildViewPanel tickPanel in TickPanelList)
		{
			if (tickPanel.GetVisible())
			{
				tickPanel.OnTickBattleChildViewPanel(delta);
			}
		}
		OnTick(delta);
	}

	public void AfterTick(float delta)
	{
		foreach (BattleChildViewPanel tickPanel in TickPanelList)
		{
			if (tickPanel.GetVisible())
			{
				tickPanel.OnAfterTickBattleChildViewPanel(delta);
			}
		}
		OnAfterTick(delta);
	}

	[AsyncStateMachine(typeof(_003CPlayHideSequenceAsync_003Ed__25))]
	public UniTask PlayHideSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHideSequenceAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHideSequenceAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartAsyncInner_003Ed__26))]
	private UniTask StartAsyncInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAsyncInner_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAsyncInner_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetJoystickPanelHierarchyIndex()
	{
		if (JoystickPanel != null)
		{
			JoystickPanel.GetOriginalItem().SetAsFirstHierarchy();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateJoystickPanel_003Ed__28))]
	private UniTask CreateJoystickPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateJoystickPanel_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateJoystickPanel_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateJoystickPanelInner_003Ed__29))]
	private UniTask CreateJoystickPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateJoystickPanelInner_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateJoystickPanelInner_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePositionPanel_003Ed__30))]
	private UniTask CreatePositionPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePositionPanel_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePositionPanel_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateJoystickPanel());
		OnInputControllerChange();
	}

	private void OnRouletteViewVisibleChanged(bool visible)
	{
		if (Info.Instance.IsInTouch() && JoystickPanel != null)
		{
			if (visible)
			{
				JoystickPanelOriginalIndex = JoystickPanel.GetOriginalItem().GetHierarchyIndex();
				JoystickPanel.GetOriginalItem().SetUIParent(View.GetRootItem(), false);
			}
			else
			{
				JoystickPanel.GetOriginalItem().SetUIParent(View.GetContentPanel(), false);
				JoystickPanel.GetOriginalItem().SetHierarchyIndex(JoystickPanelOriginalIndex);
				JoystickPanelOriginalIndex = 0;
			}
			Log.Instance.Info((ELogModule)282, (ELogAuthor)10, "轮盘界面显隐，调整摇杆面板层级", new ReadOnlySpan<(string, object)>(("visible", (object)visible)));
		}
		View.SetMaskItemActive(visible);
		OnRouletteViewVisibleChangedInner(visible);
	}

	private void ResetAllChildViewPanels()
	{
		foreach (BattleChildViewPanel value in ChildPanelMap.Values)
		{
			value?.Reset();
		}
		ChildPanelMap.Clear();
		TickPanelList.Clear();
	}

	private void ApplyTouchUiEditData()
	{
		if (!TouchUiEditGroup.HasValue || !Info.Instance.IsInTouch())
		{
			return;
		}
		foreach (KeyValuePair<string, UiPanelBase> item in PanelResIdMap)
		{
			TouchUiEditApplyHelper.ApplyCommonTouchUiEditData(TouchUiEditGroup.Value, item.Value, item.Key);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateChildPanel_003Ed__35<>))]
	protected unsafe UniTask<T> CreateChildPanel<T>(string resourceId, UUIItem parentItem, Type panelClass, bool bShow = true, bool bTick = false, EBattleUiChild childType = EBattleUiChild.Common) where T : BattleChildViewPanel
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateChildPanel_003Ed__35<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.panelClass = panelClass;
		obj.bShow = bShow;
		obj.bTick = bTick;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CCreateChildPanel_003Ed__35<T>>*)(&obj._003C_003Et__builder))->Start<_003CCreateChildPanel_003Ed__35<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UniTask OnBeforeStartAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnBeforeShow(bool isFirstShow)
	{
	}

	protected virtual void OnAfterShow()
	{
	}

	protected virtual void OnBeforeHide()
	{
	}

	protected virtual void OnAfterHide()
	{
	}

	protected virtual void OnAddEventListenerByStart()
	{
	}

	protected virtual void OnRemoveEventListenerForStart()
	{
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual void OnBeforeDestroy()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnAfterTick(float delta)
	{
	}

	protected virtual void OnInputControllerChange()
	{
	}

	protected virtual void OnRouletteViewVisibleChangedInner(bool visible)
	{
	}

	protected virtual void HideViewOperation()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomExploreView))
		{
			UiManager.Instance.CloseView(EUiViewName.PhantomExploreView);
		}
	}

	protected virtual bool ShouldCreateJoystickPanel()
	{
		return true;
	}

	[AsyncStateMachine(typeof(_003COnPlayingHideSequenceAsync_003Ed__53))]
	protected virtual UniTask OnPlayingHideSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingHideSequenceAsync_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingHideSequenceAsync_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool NeedUiCameraBehavior()
	{
		return false;
	}

	public virtual void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
	}

	public virtual void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
	}

	private void TryAddBattleUiCommonChildVisibleReason()
	{
		if (BattleUiCommonChildVisibleReason.HasValue)
		{
			BattleUiModel.Instance.ChildViewData.AddBattleUiCommonChildVisibleReason(BattleUiCommonChildVisibleReason.Value);
		}
	}

	private void TryRemoveBattleUiCommonChildVisibleReason()
	{
		if (BattleUiCommonChildVisibleReason.HasValue)
		{
			BattleUiModel.Instance.ChildViewData.RemoveBattleUiCommonChildVisibleReason(BattleUiCommonChildVisibleReason.Value);
		}
	}

	private void RegisterForceShowCursorIfNeeded()
	{
		if (NeedForceShowCursor && !ForceShowCursorRegistered)
		{
			ForceShowCursorRegistered = true;
			InputExtraShowCursorCenter.Instance.RegisterExtraRefreshData(ForceShowCursorTag, new ForceShowCursor());
		}
	}

	private void UnregisterForceShowCursorIfNeeded()
	{
		if (ForceShowCursorRegistered)
		{
			ForceShowCursorRegistered = false;
			InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData(ForceShowCursorTag);
			EventSystem.Instance.Emit(EEventName.RefreshCursor);
		}
	}

	public virtual UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2)
		{
			return null;
		}
		string key = configParams[0];
		string text = configParams[1];
		PanelResIdMap.TryGetValue(key, out UiPanelBase value);
		if (text == "-1")
		{
			return value?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		UUIItem val = value?.GetGuideUiItem(text);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
