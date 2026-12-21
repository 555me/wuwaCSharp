using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.QuickHack;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CenterPanel : BattleChildViewPanel
{
	private enum EChildType
	{
		TrackItem,
		AlterCursorItem,
		PanelMask,
		JoystickItem,
		BreakWeaknessItem
	}

	private enum EJoystickType
	{
		NormalJoyStick,
		UpDownButton,
		None,
		StaticJoystick
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CenterPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						centerPanel.NewTrackedMarksView(),
						centerPanel.NewScanTrackedMarksView(),
						centerPanel.NewAlterMarksView(),
						centerPanel.NewAutoPilotTrackedMarksView(),
						centerPanel.NewQuickHackMarksView(),
						centerPanel.NewJoysticks()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__36>(ref val2, ref this);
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
				if (Info.Instance.IsInTouch())
				{
					centerPanel.GetItem(4).SetUIActive(false);
				}
				centerPanel.GetItem(2).SetUIActive(false);
				centerPanel.UpdateHookPointMarker();
				centerPanel.RefreshMotorcycleControl();
				centerPanel.MechaHudExist = HudUnitManager.Instance.Get(typeof(MechaHudHandle)) != null;
				centerPanel.RefreshMechaMusicPlayer();
				centerPanel.RefreshMechaSkillButtonMobilePanel();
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
	private struct _003CNewAlterMarksView_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CenterPanel _003C_003E4__this;

		private Awaiter<AlterMarksView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter<AlterMarksView> val;
				if (num != 0)
				{
					UUIItem item = centerPanel.GetItem(1);
					val = centerPanel.NewStaticChildViewAsync<AlterMarksView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AlterMarksView>, _003CNewAlterMarksView_003Ed__63>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AlterMarksView result = val.GetResult();
				centerPanel.AlterMarksView = result;
				bool childVisible = centerPanel.ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
				centerPanel.AlterMarksView?.OnBattleHudVisibleChanged(childVisible);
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
	private struct _003CNewAutoPilotTrackedMarksView_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CenterPanel _003C_003E4__this;

		private Awaiter<AutoPilotTrackedMarksView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter<AutoPilotTrackedMarksView> val;
				if (num != 0)
				{
					UUIItem item = centerPanel.GetItem(0);
					val = centerPanel.NewStaticChildViewAsync<AutoPilotTrackedMarksView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AutoPilotTrackedMarksView>, _003CNewAutoPilotTrackedMarksView_003Ed__64>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AutoPilotTrackedMarksView result = val.GetResult();
				centerPanel.AutoPilotTrackedMarksView = result;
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
	private struct _003CNewJoysticks_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CenterPanel _003C_003E4__this;

		private Awaiter<Joystick?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter<Joystick> val;
				if (num != 0)
				{
					if ((int)centerPanel.GetOperationType() != 1)
					{
						goto IL_0095;
					}
					UUIItem item = centerPanel.GetItem(3);
					val = centerPanel.NewStaticChildViewAsync<Joystick>(((UActorComponent)item).GetOwner(), centerPanel.RootItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Joystick>, _003CNewJoysticks_003Ed__66>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Joystick result = val.GetResult();
				centerPanel.Joystick = result;
				goto IL_0095;
				IL_0095:
				centerPanel.RefreshJoystick();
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
	private struct _003CNewMechaSkillButtonMobilePanel_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkillButtonMobilePanel panel;

		public CenterPanel _003C_003E4__this;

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
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = panel.CreateByResourceIdAsync("UiItem_MechaMobileKey", centerPanel.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewMechaSkillButtonMobilePanel_003Ed__75>(ref val2, ref this);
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
				if (centerPanel.MechaSkillButtonMobilePanel == panel)
				{
					panel.SetVisible(0, bVisible: true);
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
	private struct _003CNewQuickHackMarksView_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CenterPanel _003C_003E4__this;

		private Awaiter<QuickHackMarksView?> _003C_003Eu__1;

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
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter<QuickHackMarksView> val;
				if (num != 0)
				{
					val = centerPanel.NewStaticChildViewAsync<QuickHackMarksView>(((UActorComponent)centerPanel.RootItem).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<QuickHackMarksView>, _003CNewQuickHackMarksView_003Ed__65>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				QuickHackMarksView result = val.GetResult();
				centerPanel.QuickHackMarksView = result;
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
	private struct _003CNewScanTrackedMarksView_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CenterPanel _003C_003E4__this;

		private Awaiter<ScanTrackedMarksView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter<ScanTrackedMarksView> val;
				if (num != 0)
				{
					UUIItem item = centerPanel.GetItem(0);
					val = centerPanel.NewStaticChildViewAsync<ScanTrackedMarksView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ScanTrackedMarksView>, _003CNewScanTrackedMarksView_003Ed__62>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ScanTrackedMarksView result = val.GetResult();
				centerPanel.ScanTrackedMarksView = result;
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
	private struct _003CNewTrackedMarksView_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CenterPanel _003C_003E4__this;

		private Awaiter<TrackedMarksView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CenterPanel centerPanel = _003C_003E4__this;
			try
			{
				Awaiter<TrackedMarksView> val;
				if (num != 0)
				{
					UUIItem item = centerPanel.GetItem(0);
					val = centerPanel.NewStaticChildViewAsync<TrackedMarksView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrackedMarksView>, _003CNewTrackedMarksView_003Ed__61>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrackedMarksView result = val.GetResult();
				centerPanel.TrackedMarksView = result;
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

	[StaticVariableRuleIgnore]
	private static int ForbidMoveTagId = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止移动"];

	private const int MECHA_MUSIC_PLAYER_SUB_REASON = 1;

	private const int MECHA_MOBILE_SKILL_BUTTON_SUB_REASON = 2;

	private TrackedMarksView? TrackedMarksView;

	private ScanTrackedMarksView? ScanTrackedMarksView;

	private AlterMarksView? AlterMarksView;

	private AutoPilotTrackedMarksView? AutoPilotTrackedMarksView;

	private QuickHackMarksView? QuickHackMarksView;

	private Joystick? Joystick;

	private GrapplingHookPoint? HookPointMakerPanel;

	private ExecutionPanelBase? ExecutionPanel;

	private BreakWeaknessPanel? BreakWeaknessPanel;

	private MotorcycleControlPanelBase? MotorcycleControlPanel;

	private MotorcycleControlTopPanel? MotorcycleControlTopPanel;

	private MotorcycleControlHudPanel? MotorcycleControlHudPanel;

	private MechaMusicPlayerPanel? MechaMusicPlayerPanel;

	private MechaSkillButtonMobilePanel? MechaSkillButtonMobilePanel;

	private bool MechaHudExist;

	private BattleSkillSlideControlItem? SlideControlComponent;

	private IBattleUiCenterPanelOtherMovePanel? OtherMovePanel;

	private EntityHandle? CurrentEntity;

	private readonly List<Entity> EntityList = new List<Entity>();

	private int JoystickType;

	private bool ForceHideHookPointMaker;

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject1 = Stat.Create("[BattleView]CenterPanelTick1", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject2 = Stat.Create("[BattleView]CenterPanelTick2", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject5 = Stat.Create("[BattleView]CenterPanelTick5", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject6 = Stat.Create("[BattleView]CenterPanelTick6", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject7 = Stat.Create("[BattleView]CenterPanelTick7", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject8 = Stat.Create("[BattleView]CenterPanelTick8", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject9 = Stat.Create("[BattleView]CenterPanelTick9", "", "");

	protected override void OnStart()
	{
		UseRenderableOnStart();
	}

	protected override void OnRegisterComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		EOperationType operationType = GetOperationType();
		if ((int)operationType == 2)
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}
		else if ((int)operationType == 1)
		{
			int num2 = 5;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			num++;
			span[num] = (3, typeof(UUIItem));
			num++;
			span[num] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	public override void InitializeTemp()
	{
		OnBattleHudVisibleChanged();
		CurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__36))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		Joystick?.ShowBattleVisibleChildView();
		RefreshJoystickEnable();
		TrackedMarksView?.OnShowBattleChildViewPanel();
		AutoPilotTrackedMarksView?.OnShowBattleChildViewPanel();
		MotorcycleControlTopPanel?.OnShowBattleChildViewPanel();
		QuickHackMarksView?.OnShowBattleChildViewPanel();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		Joystick?.HideBattleVisibleChildView();
		TrackedMarksView?.OnHideBattleChildViewPanel();
		AutoPilotTrackedMarksView?.OnHideBattleChildViewPanel();
		MotorcycleControlTopPanel?.OnHideBattleChildViewPanel();
	}

	public void SetEventVisible(bool value)
	{
	}

	public override void Reset()
	{
		TrackedMarksView = null;
		AutoPilotTrackedMarksView = null;
		AlterMarksView = null;
		if (JoystickType != 0)
		{
			Joystick?.SetVisible(EBattleUiVisibleReason.RoleConfig, bVisible: true);
		}
		Joystick = null;
		HookPointMakerPanel?.Destroy();
		HookPointMakerPanel = null;
		ExecutionPanel?.Destroy();
		ExecutionPanel = null;
		BreakWeaknessPanel?.Destroy();
		BreakWeaknessPanel = null;
		if (MotorcycleControlPanel != null)
		{
			MotorcycleControlPanel.Destroy();
			MotorcycleControlPanel = null;
		}
		if (MotorcycleControlTopPanel != null)
		{
			MotorcycleControlTopPanel.Destroy();
			MotorcycleControlTopPanel = null;
		}
		if (MotorcycleControlHudPanel != null)
		{
			MotorcycleControlHudPanel.Destroy();
			MotorcycleControlHudPanel = null;
		}
		MechaHudExist = false;
		if (MechaMusicPlayerPanel != null)
		{
			MechaMusicPlayerPanel.Destroy();
			MechaMusicPlayerPanel = null;
		}
		ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, EBattleUiChild.MechaMusicPlayer, bVisible: false, dispatchEvent: false, 1);
		if (MechaSkillButtonMobilePanel != null)
		{
			MechaSkillButtonMobilePanel.Destroy();
			MechaSkillButtonMobilePanel = null;
		}
		ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, EBattleUiChild.MechaMobileSkillButton, bVisible: false, dispatchEvent: false, 2);
		ChildViewData?.SetChildVisible(EBattleUiVisibleReason.DriveMecha, EBattleUiChild.SkillButton, bVisible: true, dispatchEvent: false);
		if (SlideControlComponent != null)
		{
			SlideControlComponent.Destroy();
			SlideControlComponent = null;
			BattleUiModel.Instance.SlideControlData.ForceStop();
		}
		EntityList.Clear();
		base.Reset();
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRoleCompleted);
		EventSystem.Instance.Add(EEventName.ExploreComponentTargetChanged, (Action)OnExploreComponentTargetChanged);
		EventSystem.Instance.Add(EEventName.OnRouletteViewVisibleChanged, (Delegate)new Action<bool>(OnRouletteViewVisibleChanged));
		EventSystem.Instance.Add<bool, int, ECustomOptionType?>(EEventName.OnEnterOrExitExecutionRange, OnEnterOrExitExecutionRange);
		EventSystem.Instance.Add(EEventName.GmOnlyShowJoyStick, (Delegate)new Action<bool>(OnGmOnlyShowJoyStick));
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
		EventSystem.Instance.Add(EEventName.EnableGrapplingHookMark, (Delegate)new Action<bool>(OnEnableGrapplingHookMark));
		EventSystem.Instance.Add(EEventName.OnSetBattleUiChildCacheState, (Delegate)new Action<EBattleUiChildCacheType, bool>(OnSetBattleUiChildCacheState));
		EventSystem.Instance.Add<bool>(EEventName.BattleUiSlideControlVisibleChanged, OnSlideControlVisibleChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnMotorcycleRoundJoystickChanged, OnMotorcycleRoundJoystickChanged);
		EventSystem.Instance.Add(EEventName.OnAutoPilotTrackMarkVisibleChanged, (Delegate)new Action<bool>(OnAutoPilotTrackMarkVisibleChanged));
		EventSystem.Instance.Add<EOperationType, EOperationType>(EEventName.ShowTypeChange, OnShowTypeChange);
		EventSystem.Instance.Add(EEventName.MechaHudHandleCreated, (Action)OnMechaHudHandleCreated);
		EventSystem.Instance.Add(EEventName.MechaHudHandleDestroyed, (Action)OnMechaHudHandleDestroyed);
		ChildViewData.AddCallback(EBattleUiChild.BattleHud, OnBattleHudVisibleChanged);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRoleCompleted));
		EventSystem.Instance.Remove(EEventName.ExploreComponentTargetChanged, (Action)OnExploreComponentTargetChanged);
		EventSystem.Instance.Remove(EEventName.OnRouletteViewVisibleChanged, (Delegate)new Action<bool>(OnRouletteViewVisibleChanged));
		EventSystem.Instance.Remove(EEventName.OnEnterOrExitExecutionRange, (Delegate)new Action<bool, int, ECustomOptionType?>(OnEnterOrExitExecutionRange));
		EventSystem.Instance.Remove(EEventName.GmOnlyShowJoyStick, (Delegate)new Action<bool>(OnGmOnlyShowJoyStick));
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(OnMotorcycleStateChanged));
		EventSystem.Instance.Remove(EEventName.EnableGrapplingHookMark, (Delegate)new Action<bool>(OnEnableGrapplingHookMark));
		EventSystem.Instance.Remove(EEventName.OnSetBattleUiChildCacheState, (Delegate)new Action<EBattleUiChildCacheType, bool>(OnSetBattleUiChildCacheState));
		EventSystem.Instance.Remove(EEventName.BattleUiSlideControlVisibleChanged, (Delegate)new Action<bool>(OnSlideControlVisibleChanged));
		EventSystem.Instance.Remove(EEventName.OnMotorcycleRoundJoystickChanged, (Delegate)new Action<bool>(OnMotorcycleRoundJoystickChanged));
		EventSystem.Instance.Remove(EEventName.OnAutoPilotTrackMarkVisibleChanged, (Delegate)new Action<bool>(OnAutoPilotTrackMarkVisibleChanged));
		EventSystem.Instance.Remove(EEventName.ShowTypeChange, (Delegate)new Action<EOperationType, EOperationType>(OnShowTypeChange));
		EventSystem.Instance.Remove(EEventName.MechaHudHandleCreated, (Action)OnMechaHudHandleCreated);
		EventSystem.Instance.Remove(EEventName.MechaHudHandleDestroyed, (Action)OnMechaHudHandleDestroyed);
		ChildViewData.RemoveCallback(EBattleUiChild.BattleHud, OnBattleHudVisibleChanged);
	}

	private void OnMechaHudHandleCreated()
	{
		MechaHudExist = true;
		RefreshMechaMusicPlayer();
		RefreshMechaSkillButtonMobilePanel();
	}

	private void OnMechaHudHandleDestroyed()
	{
		MechaHudExist = false;
		RefreshMechaMusicPlayer();
		RefreshMechaSkillButtonMobilePanel();
	}

	private void OnShowTypeChange(EOperationType last, EOperationType now)
	{
		RefreshMechaSkillButtonMobilePanel();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		Joystick?.Tick(delta);
		OtherMovePanel?.Tick(delta);
		MotorcycleControlPanel?.Tick(delta);
		MotorcycleControlTopPanel?.Tick(delta);
		MotorcycleControlHudPanel?.Tick(delta);
		MechaMusicPlayerPanel?.Tick(delta);
		MechaSkillButtonMobilePanel?.Tick(delta);
		SlideControlComponent?.Tick(delta);
		AlterMarksView.Update(delta);
		UpdateHookPointPosition();
		BreakWeaknessPanel?.Tick(delta);
		ExecutionPanel?.Tick(delta);
	}

	public override void OnAfterTickBattleChildViewPanel(float delta)
	{
		TrackedMarksView?.Update(delta);
		ScanTrackedMarksView.Update();
		GrapplingHookPointAfterTick();
		AutoPilotTrackedMarksView?.Update(delta);
		QuickHackMarksView?.Update();
	}

	private void OnExploreComponentTargetChanged()
	{
		UpdateHookPointMarker();
	}

	private void OnBattleHudVisibleChanged()
	{
		bool childVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		GetItem(0).SetUIActive(childVisible);
		AlterMarksView?.OnBattleHudVisibleChanged(childVisible);
	}

	private void OnEnableGrapplingHookMark(bool isEnable)
	{
		ForceHideHookPointMaker = !isEnable;
	}

	private void OnRouletteViewVisibleChanged(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		item.SetUIActive(bVisible);
		item.SetRaycastTarget(bVisible);
		Log.Instance.Info((ELogModule)195, (ELogAuthor)38, "轮盘界面显隐，设置CenterPanel遮罩", new ReadOnlySpan<(string, object)>(("bVisible", (object)bVisible)));
	}

	private void OnEnterOrExitExecutionRange(bool isEnter, int entityId, ECustomOptionType? optionType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (isEnter)
		{
			if (optionType == ECustomOptionType.Execution)
			{
				Nullable executionConfByEntityId = GetExecutionConfByEntityId(entityId);
				if (!executionConfByEntityId.HasValue)
				{
					return;
				}
				ExecutionConf value = executionConfByEntityId.Value;
				int uIType = value.UIType;
				if (ExecutionPanel != null)
				{
					if (ExecutionPanel.ExecutionUiType == uIType)
					{
						ExecutionPanel.ShowByEntity(entityId, optionType);
						return;
					}
					ExecutionPanel.Destroy();
					ExecutionPanel = null;
				}
				if (uIType == 2)
				{
					ExecutionPanel = new LawlessZoneExecutionPanel();
				}
				else
				{
					ExecutionPanel = new ExecutionPanel();
				}
				ExecutionPanel.ExecutionUiType = uIType;
				ExecutionPanel.Init(RootItem);
				ExecutionPanel.ShowByEntity(entityId, optionType);
			}
			else if (optionType == ECustomOptionType.BreakWeakness)
			{
				if (BreakWeaknessPanel == null)
				{
					CreateBreakWeaknessPanelIfNeeded();
				}
				BreakWeaknessPanel.ShowByEntity(entityId, optionType);
			}
		}
		else
		{
			_ = ExecutionPanel;
			ExecutionPanel?.HideByEntity(entityId);
			BreakWeaknessPanel?.HideByEntity(entityId);
		}
	}

	private Nullable GetExecutionConfByEntityId(int entityId)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle == null || !handle.Valid)
		{
			return null;
		}
		return ((Entity)handle.Entity).GetComponent<ExecutionComponent>()?.GetExecutionConf();
	}

	private void OnGmOnlyShowJoyStick(bool isVisible)
	{
		GetItem(0).SetUIActive(isVisible);
		GetItem(1).SetUIActive(isVisible);
		GetItem(2).SetUIActive(isVisible);
	}

	private void CreateHookPointMaker(Vector targetLocation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (HookPointMakerPanel != null)
		{
			HookPointMakerPanel.UpdateHookPointLocation(targetLocation.ToUeVector(false));
			return;
		}
		UUIItem battleViewUnit = UiLayer.Instance.GetBattleViewUnit(1);
		HookPointMakerPanel = new GrapplingHookPoint(targetLocation, battleViewUnit);
	}

	private void RemoveHookPointMaker()
	{
		if (HookPointMakerPanel != null)
		{
			HookPointMakerPanel.Destroy();
			HookPointMakerPanel = null;
		}
	}

	private void UpdateHookPointPosition()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (HookPointMakerPanel == null)
		{
			return;
		}
		BaseExploreComponent activeExploreComponent = CharacterExploreModel.Instance.GetActiveExploreComponent();
		if (activeExploreComponent != null && ((EntityComponent)activeExploreComponent).Valid)
		{
			GrapplingHookPointComponent focusTarget = activeExploreComponent.FocusTarget;
			if (activeExploreComponent.FocusTargetLegal && focusTarget != null && focusTarget.IsMovable())
			{
				HookPointMakerPanel.UpdateHookPointLocation(focusTarget.HookLocation.ToUeVector(false));
			}
		}
	}

	private void UpdateHookPointMarker()
	{
		BaseExploreComponent activeExploreComponent = CharacterExploreModel.Instance.GetActiveExploreComponent();
		if (activeExploreComponent == null || !((EntityComponent)activeExploreComponent).Valid)
		{
			RemoveHookPointMaker();
			return;
		}
		GrapplingHookPointComponent focusTarget = activeExploreComponent.FocusTarget;
		bool focusTargetLegal = activeExploreComponent.FocusTargetLegal;
		if (focusTarget == null || ForceHideHookPointMaker)
		{
			RemoveHookPointMaker();
			return;
		}
		CreateHookPointMaker(focusTarget.HookLocation);
		if (focusTargetLegal)
		{
			HookPointMakerPanel?.EnableMarker();
		}
		else
		{
			HookPointMakerPanel?.DisableMarker();
		}
	}

	public UUIItem? GetExecutionItem()
	{
		return ExecutionPanel?.GetExecutionItem();
	}

	private void GrapplingHookPointAfterTick()
	{
		if (HookPointMakerPanel != null)
		{
			BaseExploreComponent activeExploreComponent = CharacterExploreModel.Instance.GetActiveExploreComponent();
			if (activeExploreComponent == null || !((EntityComponent)activeExploreComponent).Valid || activeExploreComponent.FocusTarget == null)
			{
				RemoveHookPointMaker();
			}
			else if (activeExploreComponent.FocusTargetLegal)
			{
				HookPointMakerPanel.EnableMarker();
				HookPointMakerPanel.AfterTick();
			}
			else
			{
				HookPointMakerPanel.DisableMarker();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CNewTrackedMarksView_003Ed__61))]
	private UniTask NewTrackedMarksView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewTrackedMarksView_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewTrackedMarksView_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewScanTrackedMarksView_003Ed__62))]
	private UniTask NewScanTrackedMarksView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewScanTrackedMarksView_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewScanTrackedMarksView_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewAlterMarksView_003Ed__63))]
	private UniTask NewAlterMarksView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAlterMarksView_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAlterMarksView_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewAutoPilotTrackedMarksView_003Ed__64))]
	private UniTask NewAutoPilotTrackedMarksView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAutoPilotTrackedMarksView_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAutoPilotTrackedMarksView_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewQuickHackMarksView_003Ed__65))]
	private UniTask NewQuickHackMarksView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewQuickHackMarksView_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewQuickHackMarksView_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewJoysticks_003Ed__66))]
	private UniTask NewJoysticks()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewJoysticks_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewJoysticks_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshJoystick()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		EntityHandle? currentEntity = CurrentEntity;
		if (currentEntity == null || !currentEntity.Valid)
		{
			return;
		}
		if (Joystick != null)
		{
			ClearAllTagSignificantChangedCallback();
			ListenForTagSignificantChanged(CurrentEntity, ForbidMoveTagId, (int _, bool tagExists) =>
			{
				Joystick.SetForbidMove(tagExists);
			});
			Joystick.SetForbidMove(ContainsTag(CurrentEntity, ForbidMoveTagId));
		}
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		int num = 0;
		if (curRoleData != null && curRoleData.RoleBattleViewInfo.HasValue)
		{
			RoleBattleViewInfo value = curRoleData.RoleBattleViewInfo.Value;
			num = value.JoystickType;
		}
		if (JoystickType == num)
		{
			return;
		}
		JoystickType = num;
		Joystick?.SetVisible(EBattleUiVisibleReason.RoleConfig, num == 0);
		RefreshJoystickEnable();
		if (OtherMovePanel != null)
		{
			OtherMovePanel.Destroy();
			OtherMovePanel = null;
		}
		if (num == 1)
		{
			MoveSkillPanel moveSkillPanel = new MoveSkillPanel();
			moveSkillPanel.CreateDynamic(GetRootItem());
			OtherMovePanel = moveSkillPanel;
		}
		if (num != 3)
		{
			return;
		}
		if ((int)GetOperationType() == 1)
		{
			NewDynamicChildViewByResourceIdWithCallback(RootItem, "PnlLevelJoystick", bFromPool: true, (JoystickStatic joystick) =>
			{
				OtherMovePanel = joystick;
				joystick.SetVisible(EBattleUiVisibleReason.RoleConfig, bVisible: true);
				joystick.SetEnable(bEnable: true);
				joystick.ShowBattleVisibleChildView();
			}, RootItem);
		}
		else
		{
			MoveCursorPanel moveCursorPanel = new MoveCursorPanel();
			moveCursorPanel.CreateDynamic(GetRootItem());
			OtherMovePanel = moveCursorPanel;
		}
	}

	private void RefreshJoystickEnable()
	{
		BattleUiMotorcycleData motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData.IsDriving && !motorcycleData.GetIsRoundJoystick())
		{
			Joystick?.SetEnable(bEnable: false);
		}
		else
		{
			Joystick?.SetEnable(JoystickType == 0);
		}
	}

	private void OnChangeRoleCompleted(int i, int i1)
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		CurrentEntity = curRoleData.EntityHandle;
		RefreshJoystick();
		BreakWeaknessPanel?.ChangeRole();
		RefreshMechaMusicPlayer();
		RefreshMechaSkillButtonMobilePanel();
	}

	private bool IsMechaExecutionActive()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GetOperationType() == 1)
		{
			BattleUiRoleData? curRoleData = BattleUiModel.Instance.GetCurRoleData();
			if (curRoleData == null)
			{
				return false;
			}
			return curRoleData.CreatureDataComponent?.IsMecha() == true;
		}
		return false;
	}

	private void RefreshBreakWeaknessVisible()
	{
		if (!Info.Instance.IsInTouch())
		{
			return;
		}
		if (IsMechaExecutionActive())
		{
			BreakWeaknessPanel?.SetFormVisible(value: false);
			return;
		}
		int breakWeaknessTargetEntityId = GetBreakWeaknessTargetEntityId();
		if (breakWeaknessTargetEntityId == 0)
		{
			BreakWeaknessPanel?.SetFormVisible(value: true);
			return;
		}
		CreateBreakWeaknessPanelIfNeeded();
		BreakWeaknessPanel.SetFormVisible(value: true);
		BreakWeaknessPanel.ShowByEntity(breakWeaknessTargetEntityId, ECustomOptionType.BreakWeakness);
	}

	private int GetBreakWeaknessTargetEntityId()
	{
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		return ((worldEntity == null) ? ((int?)null) : ((Entity)worldEntity).GetComponent<RoleBreakWeaknessComponent>()?.GetBreakWeaknessTargetEntityId()).GetValueOrDefault();
	}

	private void CreateBreakWeaknessPanelIfNeeded()
	{
		if (BreakWeaknessPanel == null)
		{
			BreakWeaknessPanel = new BreakWeaknessPanel();
			if (Info.Instance.IsInTouch())
			{
				BreakWeaknessPanel.Init(RootItem, GetItem(4));
			}
			else
			{
				BreakWeaknessPanel.Init(UiLayer.Instance.GetBattleViewUnit(1), null);
			}
			BreakWeaknessPanel.SetFormVisible(!IsMechaExecutionActive());
		}
	}

	private void RefreshMechaSkillButtonMobilePanel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)GetOperationType() == 1;
		int num;
		if (flag)
		{
			BattleUiRoleData? curRoleData = BattleUiModel.Instance.GetCurRoleData();
			num = ((curRoleData != null && curRoleData.CreatureDataComponent?.IsMecha() == true) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, EBattleUiChild.MechaMobileSkillButton, flag2, dispatchEvent: true, 2);
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.DriveMecha, EBattleUiChild.SkillButton, !flag2);
		if ((MechaHudExist & flag) && Info.Instance.IsInTouch())
		{
			if (MechaSkillButtonMobilePanel == null)
			{
				MechaSkillButtonMobilePanel = new MechaSkillButtonMobilePanel();
				UniTaskExtensions.Forget(NewMechaSkillButtonMobilePanel(MechaSkillButtonMobilePanel));
			}
		}
		else if (MechaSkillButtonMobilePanel != null)
		{
			MechaSkillButtonMobilePanel.Destroy();
			MechaSkillButtonMobilePanel = null;
		}
		RefreshBreakWeaknessVisible();
	}

	[AsyncStateMachine(typeof(_003CNewMechaSkillButtonMobilePanel_003Ed__75))]
	private UniTask NewMechaSkillButtonMobilePanel(MechaSkillButtonMobilePanel panel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMechaSkillButtonMobilePanel_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.panel = panel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMechaSkillButtonMobilePanel_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMechaMusicPlayer()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		BattleUiRoleData? curRoleData = BattleUiModel.Instance.GetCurRoleData();
		bool bVisible = curRoleData != null && curRoleData.CreatureDataComponent?.IsMecha() == true;
		if (!MechaHudExist && MechaMusicPlayerPanel != null)
		{
			MechaMusicPlayerPanel.Destroy();
			MechaMusicPlayerPanel = null;
		}
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, EBattleUiChild.MechaMusicPlayer, bVisible, dispatchEvent: true, 1);
		if (MechaHudExist && MechaMusicPlayerPanel == null)
		{
			MechaMusicPlayerPanel = new MechaMusicPlayerPanel();
			UniTaskExtensions.Forget(MechaMusicPlayerPanel.Init(GetRootItem(), "UiItem_MechHUDMusicPlayer"));
		}
	}

	private void OnMotorcycleStateChanged(bool b)
	{
		RefreshMotorcycleControl();
		RefreshJoystickEnable();
	}

	private void RefreshMotorcycleControl()
	{
		RefreshMotorcycleControlWithCache();
	}

	private void RefreshMotorcycleControlWithCache()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		bool isDriving = BattleUiModel.Instance.MotorcycleData.IsDriving;
		bool isNeedCacheUi = BattleUiModel.Instance.MotorcycleData.IsNeedCacheUi;
		bool flag = false;
		if (isNeedCacheUi)
		{
			if (MotorcycleControlPanel == null)
			{
				if (Info.Instance.IsInTouch())
				{
					MotorcycleControlPanel = new MotorcycleControlMobilePanel();
					UniTaskExtensions.Forget(MotorcycleControlPanel.Init(GetRootItem(), "UiItem_MotorcycleControl"));
				}
				else
				{
					MotorcycleControlPanel = new MotorcycleControlPanel();
					UniTaskExtensions.Forget(MotorcycleControlPanel.Init(GetRootItem(), "UiItem_MotorcycleControl"));
				}
				flag = true;
			}
			if (MotorcycleControlTopPanel == null)
			{
				MotorcycleControlTopPanel = new MotorcycleControlTopPanel();
				UniTaskExtensions.Forget(MotorcycleControlTopPanel.Init(GetRootItem(), "UiItem_MotorcycleControlTop"));
			}
			if (MotorcycleControlHudPanel == null)
			{
				MotorcycleControlHudPanel = new MotorcycleControlHudPanel();
				UUIItem battleViewUnit = UiLayer.Instance.GetBattleViewUnit(1);
				UniTaskExtensions.Forget(MotorcycleControlHudPanel.Init(battleViewUnit, "UiItem_MotoParkourHUD_T"));
			}
			if (flag)
			{
				return;
			}
		}
		else if (isDriving)
		{
			if (MotorcycleControlPanel == null)
			{
				if (Info.Instance.IsInTouch())
				{
					MotorcycleControlPanel = new MotorcycleControlMobilePanel();
					UniTaskExtensions.Forget(MotorcycleControlPanel.Init(GetRootItem(), "UiItem_MotorcycleControl"));
				}
				else
				{
					MotorcycleControlPanel = new MotorcycleControlPanel();
					UniTaskExtensions.Forget(MotorcycleControlPanel.Init(GetRootItem(), "UiItem_MotorcycleControl"));
				}
			}
			if (MotorcycleControlTopPanel == null)
			{
				MotorcycleControlTopPanel = new MotorcycleControlTopPanel();
				UniTaskExtensions.Forget(MotorcycleControlTopPanel.Init(GetRootItem(), "UiItem_MotorcycleControlTop"));
			}
			if (MotorcycleControlHudPanel == null)
			{
				MotorcycleControlHudPanel = new MotorcycleControlHudPanel();
				UUIItem battleViewUnit2 = UiLayer.Instance.GetBattleViewUnit(1);
				UniTaskExtensions.Forget(MotorcycleControlHudPanel.Init(battleViewUnit2, "UiItem_MotoParkourHUD_T"));
			}
			return;
		}
		if (isDriving)
		{
			if (MotorcycleControlPanel != null && !MotorcycleControlPanel.IsCreateOrCreating)
			{
				MotorcycleControlPanel.ShowBattleVisibleChildView();
			}
			if (MotorcycleControlTopPanel != null && !MotorcycleControlTopPanel.IsCreateOrCreating)
			{
				MotorcycleControlTopPanel.ShowBattleVisibleChildView();
			}
			if (MotorcycleControlHudPanel != null && !MotorcycleControlHudPanel.IsCreateOrCreating)
			{
				MotorcycleControlHudPanel.ShowBattleVisibleChildView();
			}
			return;
		}
		if (MotorcycleControlPanel != null)
		{
			if (!isNeedCacheUi)
			{
				MotorcycleControlPanel.Destroy();
				MotorcycleControlPanel = null;
			}
			else
			{
				MotorcycleControlPanel.HideBattleVisibleChildView();
			}
		}
		if (MotorcycleControlTopPanel != null)
		{
			if (!isNeedCacheUi)
			{
				MotorcycleControlTopPanel.Destroy();
				MotorcycleControlTopPanel = null;
			}
			else
			{
				MotorcycleControlTopPanel.HideBattleVisibleChildView();
			}
		}
		if (MotorcycleControlHudPanel != null)
		{
			if (!isNeedCacheUi)
			{
				MotorcycleControlHudPanel.Destroy();
				MotorcycleControlHudPanel = null;
			}
			else
			{
				MotorcycleControlHudPanel.HideBattleVisibleChildView();
			}
		}
	}

	private void OnSetBattleUiChildCacheState(EBattleUiChildCacheType cacheType, bool needCache)
	{
		if (cacheType == EBattleUiChildCacheType.Motorcycle)
		{
			RefreshMotorcycleControl();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "MotorMobile")
		{
			return GetGuideItemFromPanel(MotorcycleControlPanel, configParams) ?? GetGuideItemFromPanel(MotorcycleControlTopPanel, configParams) ?? GetGuideItemFromPanel(AutoPilotController.Instance.AutoPilotViewInstance, configParams);
		}
		return null;
	}

	private UUIItem[]? GetGuideItemFromPanel(UiPanelBase? panel, string[] configParams)
	{
		if (panel == null)
		{
			return null;
		}
		string text = ((configParams.Length > 1) ? configParams[1] : null);
		string text2 = ((configParams.Length > 2) ? configParams[2] : null);
		UUIItem val = ((!string.IsNullOrEmpty(text)) ? panel.GetGuideUiItem(text) : null);
		UUIItem val2 = ((!string.IsNullOrEmpty(text2)) ? panel.GetGuideUiItem(text2) : null);
		if (val != null && val2 != null)
		{
			return new UUIItem[2] { val, val2 };
		}
		if (val != null)
		{
			return new UUIItem[2] { val, val };
		}
		return null;
	}

	private void OnSlideControlVisibleChanged(bool visible)
	{
		RefreshSlideControlItem();
	}

	private void RefreshSlideControlItem()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (BattleUiModel.Instance.SlideControlData.GetVisible())
		{
			if (SlideControlComponent == null)
			{
				SlideControlComponent = new BattleSkillSlideControlItem();
				UniTaskExtensions.AsTask(SlideControlComponent.CreateByResourceIdAsync("UiItem_AimisiFlyControl", RootItem));
			}
			SlideControlComponent.SetComponentActive(visibility: true);
		}
		else if (SlideControlComponent != null)
		{
			SlideControlComponent.SetComponentActive(visibility: false);
		}
	}

	private void OnMotorcycleRoundJoystickChanged(bool b)
	{
		RefreshJoystickEnable();
	}

	private void OnAutoPilotTrackMarkVisibleChanged(bool visible)
	{
		GetItem(0).SetUIActive(visible);
	}
}
