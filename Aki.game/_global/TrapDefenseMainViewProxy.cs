using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.GameMainView.TrapDefense.ChildPanel;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseMainViewProxy : GameMainViewProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBuildTipsPanel_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseBuildTipsPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseBuildTipsPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseBuildTipsPanel>("DynActivityTowerOperate", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseBuildTipsPanel), bShow: true, bTick: true, EBattleUiChild.TrapDefenseBuildTipsPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseBuildTipsPanel>, _003CCreateBuildTipsPanel_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseBuildTipsPanel result = val.GetResult();
				trapDefenseMainViewProxy.BuildTipsPanel = result;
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
	private struct _003CCreateCampsiteHpPanel_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseCampsiteHpPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseCampsiteHpPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseCampsiteHpPanel>("UiItem_TowerDefenseTips", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseCampsiteHpPanel), bShow: true, bTick: false, EBattleUiChild.TrapDefenseCampsiteHpPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseCampsiteHpPanel>, _003CCreateCampsiteHpPanel_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseCampsiteHpPanel result = val.GetResult();
				trapDefenseMainViewProxy.CampsiteHpPanel = result;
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
	private struct _003CCreateComboPanel_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseComboPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseComboPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseComboPanel>("UiItem_TowerDefenseCombo", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseComboPanel), bShow: false, bTick: true, EBattleUiChild.TrapDefenseComboPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseComboPanel>, _003CCreateComboPanel_003Ed__31>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseComboPanel result = val.GetResult();
				trapDefenseMainViewProxy.ComboPanel = result;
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
	private struct _003CCreateDesktopSkillPanel_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				if (!Info.Instance.IsInTouch() && trapDefenseMainViewProxy.DesktopSkillPanel == null)
				{
					UniTask val2 = trapDefenseMainViewProxy.CreateDesktopSkillPanelInner();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDesktopSkillPanel_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_0080:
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
	private struct _003CCreateDesktopSkillPanelInner_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseDesktopSkillPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseDesktopSkillPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseDesktopSkillPanel>("DynTowerDefenseSkill", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseDesktopSkillPanel), bShow: true, bTick: true, EBattleUiChild.DesktopSkillButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseDesktopSkillPanel>, _003CCreateDesktopSkillPanelInner_003Ed__35>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseDesktopSkillPanel result = val.GetResult();
				trapDefenseMainViewProxy.DesktopSkillPanel = result;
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
	private struct _003CCreateFunctionalPanel_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseFunctionalPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseFunctionalPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseFunctionalPanel>("DynTowerTop", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseFunctionalPanel), bShow: true, bTick: false, EBattleUiChild.TrapDefenseFunctionalPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseFunctionalPanel>, _003CCreateFunctionalPanel_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseFunctionalPanel result = val.GetResult();
				trapDefenseMainViewProxy.FunctionalPanel = result;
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
	private struct _003CCreateMachineSelectPanel_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseMachineSelectPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseMachineSelectPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseMachineSelectPanel>("DynActivityTower", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseMachineSelectPanel), bShow: true, bTick: true, EBattleUiChild.TrapDefenseMachineSelectPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseMachineSelectPanel>, _003CCreateMachineSelectPanel_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseMachineSelectPanel result = val.GetResult();
				trapDefenseMainViewProxy.MachineSelectPanel = result;
				trapDefenseMainViewProxy.MachineSelectPanel.SetInterface(trapDefenseMainViewProxy.InterfaceLogic);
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
	private struct _003CCreateMachineTipsPanel_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseMachineTipsPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseMachineTipsPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseMachineTipsPanel>("UiItem_InsideIllustrationsPopup", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseMachineTipsPanel), bShow: false, bTick: false, EBattleUiChild.TrapDefenseMachineTipsPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseMachineTipsPanel>, _003CCreateMachineTipsPanel_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseMachineTipsPanel result = val.GetResult();
				trapDefenseMainViewProxy.MachineTipsPanel = result;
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
	private struct _003CCreateMiniMap_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseMiniMapPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseMiniMapPanel> val;
				if (num != 0)
				{
					TrapDefenseModel.Instance?.MapData.InitMapData();
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseMiniMapPanel>("DynActivityTowerMap", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseMiniMapPanel), bShow: true, bTick: true, EBattleUiChild.MiniMap).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseMiniMapPanel>, _003CCreateMiniMap_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseMiniMapPanel result = val.GetResult();
				trapDefenseMainViewProxy.MiniMap = result;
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
	private struct _003CCreateMissionPanel_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseMissionPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseMissionPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseMissionPanel>("DynActivityTowerMission", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseMissionPanel), bShow: true, bTick: true, EBattleUiChild.Mission).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseMissionPanel>, _003CCreateMissionPanel_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseMissionPanel result = val.GetResult();
				trapDefenseMainViewProxy.MissionPanel = result;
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
	private struct _003CCreateMobileSkillPanel_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				if (Info.Instance.IsInTouch() && trapDefenseMainViewProxy.MobileSkillPanel == null)
				{
					UniTask val2 = trapDefenseMainViewProxy.CreateMobileSkillPanelInner();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMobileSkillPanel_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_0080:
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
	private struct _003CCreateMobileSkillPanelInner_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefenseMobileSkillPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseMobileSkillPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefenseMobileSkillPanel>("DynTowerDefenseSkill", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefenseMobileSkillPanel), bShow: true, bTick: true, EBattleUiChild.MobileSkillButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseMobileSkillPanel>, _003CCreateMobileSkillPanelInner_003Ed__34>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefenseMobileSkillPanel result = val.GetResult();
				trapDefenseMainViewProxy.MobileSkillPanel = result;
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
	private struct _003CCreatePreparationPanel_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter<TrapDefensePreparationPanel> _003C_003Eu__1;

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
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefensePreparationPanel> val;
				if (num != 0)
				{
					val = trapDefenseMainViewProxy.CreateChildPanel<TrapDefensePreparationPanel>("DynActivityTowerEntrance", trapDefenseMainViewProxy.View.GetContentPanel(), typeof(TrapDefensePreparationPanel), bShow: false, bTick: false, EBattleUiChild.TrapDefensePreparationPanel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefensePreparationPanel>, _003CCreatePreparationPanel_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrapDefensePreparationPanel result = val.GetResult();
				trapDefenseMainViewProxy.PreparationPanel = result;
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMainViewProxy trapDefenseMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[11]
					{
						trapDefenseMainViewProxy.CreateMiniMap(),
						trapDefenseMainViewProxy.CreateMissionPanel(),
						trapDefenseMainViewProxy.CreateMachineSelectPanel(),
						trapDefenseMainViewProxy.CreatePreparationPanel(),
						trapDefenseMainViewProxy.CreateFunctionalPanel(),
						trapDefenseMainViewProxy.CreateCampsiteHpPanel(),
						trapDefenseMainViewProxy.CreateBuildTipsPanel(),
						trapDefenseMainViewProxy.CreateComboPanel(),
						trapDefenseMainViewProxy.CreateMobileSkillPanel(),
						trapDefenseMainViewProxy.CreateDesktopSkillPanel(),
						trapDefenseMainViewProxy.CreateMachineTipsPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	private readonly TrapDefenseInterfaceLogic InterfaceLogic;

	public TrapDefenseMiniMapPanel MiniMap;

	public TrapDefenseMissionPanel MissionPanel;

	public TrapDefenseMachineSelectPanel MachineSelectPanel;

	public TrapDefensePreparationPanel PreparationPanel;

	public TrapDefenseFunctionalPanel FunctionalPanel;

	public TrapDefenseCampsiteHpPanel CampsiteHpPanel;

	public TrapDefenseBuildTipsPanel BuildTipsPanel;

	public TrapDefenseComboPanel ComboPanel;

	public TrapDefenseMobileSkillPanel? MobileSkillPanel;

	public TrapDefenseDesktopSkillPanel? DesktopSkillPanel;

	public TrapDefenseMachineTipsPanel MachineTipsPanel;

	private float WarningDistance;

	protected override EBattleUiCommonChildVisibleReason? BattleUiCommonChildVisibleReason => EBattleUiCommonChildVisibleReason.TrapDefense;

	public TrapDefenseMainViewProxy()
	{
		InterfaceLogic = new TrapDefenseInterfaceLogic(this);
		TouchUiEditGroup = ECommonTouchUiEditGroup.TrapDefenseMain;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		WarningDistance = TrapDefenseConfig.Instance.GetTrapDefenseWarningDistance();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TowerDefenseEventStepUpdate, (Delegate)new Action<ETowerDefenseEventProcessStatus>(OnStepUpdate));
		EventSystem.Instance.Add(EEventName.TowerDefenseEventNotifyType, (Delegate)new Action<ETrapDefenseBuildTipsType>(OnNotifyType));
		EventSystem.Instance.Add<int?>(EEventName.TowerDefenseRecycleRaycastNotify, OnOrganChange);
		EventSystem.Instance.Add(EEventName.TrapDefenseComboNumChange, (Delegate)new Action<int>(OnComboNumChange));
		EventSystem.Instance.Add(EEventName.TrapDefenseActivityDataUpdate, (Action)OnTrapDefenseActivityDataUpdate);
		EventSystem.Instance.Add<int, float>(EEventName.TrapFollowerSkillCd, OnTrapFollowerSkillCd);
		EventSystem.Instance.Add(EEventName.PlotViewChange, (Delegate)new Action<EUiViewName, bool>(OnPlotViewChange));
		EventSystem.Instance.Add(EEventName.TrapDefenseOnSlotUpdate, (Action)OnSlotInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TowerDefenseEventStepUpdate, (Delegate)new Action<ETowerDefenseEventProcessStatus>(OnStepUpdate));
		EventSystem.Instance.Remove(EEventName.TowerDefenseEventNotifyType, (Delegate)new Action<ETrapDefenseBuildTipsType>(OnNotifyType));
		EventSystem.Instance.Remove(EEventName.TowerDefenseRecycleRaycastNotify, (Delegate)new Action<int?>(OnOrganChange));
		EventSystem.Instance.Remove(EEventName.TrapDefenseComboNumChange, (Delegate)new Action<int>(OnComboNumChange));
		EventSystem.Instance.Remove(EEventName.TrapDefenseActivityDataUpdate, (Action)OnTrapDefenseActivityDataUpdate);
		EventSystem.Instance.Remove(EEventName.TrapFollowerSkillCd, (Delegate)new Action<int, float>(OnTrapFollowerSkillCd));
		EventSystem.Instance.Remove(EEventName.PlotViewChange, (Delegate)new Action<EUiViewName, bool>(OnPlotViewChange));
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnSlotUpdate, (Action)OnSlotInfoUpdate);
	}

	protected override void OnBeforeShow(bool isFirstShow)
	{
		if (isFirstShow)
		{
			ETowerDefenseEventProcessStatus processStatus = TowerDefenseEventController.Instance.ProcessStatus;
			OnStepUpdate(processStatus);
			DesktopSkillPanel?.RefreshButtonByIsInBuild(isInBuild: false);
			ETrapDefenseBuildTipsType buildTipsType = TowerDefenseEventController.Instance.BuildTipsType;
			MobileSkillPanel?.RefreshButtonByTipsType(buildTipsType);
		}
	}

	protected override void OnTick(float delta)
	{
		FKSC_MiniMapContext[] entityPositions = KuroSimpleCombatController.Instance.GetEntityPositions();
		UpdateHpPanelWarning(entityPositions);
	}

	private void UpdateHpPanelWarning(FKSC_MiniMapContext[]? positions)
	{
		bool warningItemActive = false;
		if (positions != null && positions.Length != 0)
		{
			for (int i = 0; i < positions.Length; i++)
			{
				if (positions[i].Distance <= WarningDistance)
				{
					warningItemActive = true;
					break;
				}
			}
		}
		CampsiteHpPanel.SetWarningItemActive(warningItemActive);
	}

	protected override void OnRouletteViewVisibleChangedInner(bool visible)
	{
		if (Info.Instance.IsInTouch())
		{
			if (!visible)
			{
				BuildTipsPanel.ShowBattleChildViewPanel();
				MissionPanel.ShowBattleChildViewPanel();
			}
			else
			{
				BuildTipsPanel.HideBattleChildViewPanel();
				MissionPanel.HideBattleChildViewPanel();
			}
			MachineTipsPanel.RefreshMachineStateByRoulette(visible);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateMiniMap_003Ed__24))]
	private UniTask CreateMiniMap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMiniMap_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMiniMap_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMissionPanel_003Ed__25))]
	private UniTask CreateMissionPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMissionPanel_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMissionPanel_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMachineSelectPanel_003Ed__26))]
	private UniTask CreateMachineSelectPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMachineSelectPanel_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMachineSelectPanel_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePreparationPanel_003Ed__27))]
	private UniTask CreatePreparationPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePreparationPanel_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePreparationPanel_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFunctionalPanel_003Ed__28))]
	private UniTask CreateFunctionalPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFunctionalPanel_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFunctionalPanel_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCampsiteHpPanel_003Ed__29))]
	private UniTask CreateCampsiteHpPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCampsiteHpPanel_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCampsiteHpPanel_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBuildTipsPanel_003Ed__30))]
	private UniTask CreateBuildTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuildTipsPanel_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuildTipsPanel_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateComboPanel_003Ed__31))]
	private UniTask CreateComboPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateComboPanel_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateComboPanel_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMobileSkillPanel_003Ed__32))]
	private UniTask CreateMobileSkillPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMobileSkillPanel_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMobileSkillPanel_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDesktopSkillPanel_003Ed__33))]
	private UniTask CreateDesktopSkillPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDesktopSkillPanel_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDesktopSkillPanel_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMobileSkillPanelInner_003Ed__34))]
	private UniTask CreateMobileSkillPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMobileSkillPanelInner_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMobileSkillPanelInner_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDesktopSkillPanelInner_003Ed__35))]
	private UniTask CreateDesktopSkillPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDesktopSkillPanelInner_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDesktopSkillPanelInner_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMachineTipsPanel_003Ed__36))]
	private UniTask CreateMachineTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMachineTipsPanel_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMachineTipsPanel_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowShopOpenTips()
	{
		if (TrapDefenseModel.Instance.BattleData.IsShopOpen)
		{
			TrapDefenseController.Instance.OpenTrapDefenseShopOpenTips(() =>
			{
				PreparationPanel.ShowBattleChildViewPanel();
			});
		}
		else
		{
			PreparationPanel.ShowBattleChildViewPanel();
		}
	}

	private void ShowMonsterEnhancedTips()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentBatchData = TrapDefenseModel.Instance.GetCurrentBatchData();
		if (currentBatchData.HasValue)
		{
			TrapDefenseWave value = currentBatchData.Value;
			if (!StringUtils.IsBlank(value.ReadStageEnhanceTips))
			{
				TrapDefenseFunctionalPanel functionalPanel = FunctionalPanel;
				value = currentBatchData.Value;
				functionalPanel.SetTips(value.ReadStageEnhanceTips);
			}
		}
		TrapDefenseLevelData? trapDefenseLevelData = TrapDefenseModel.Instance?.GetCurInstToLevelData();
		int batch = TrapDefenseModel.Instance.BattleData.GetBatch();
		if (trapDefenseLevelData != null && trapDefenseLevelData.IsBossWave(batch))
		{
			TrapDefenseController.Instance.OpenTrapDefenseBossComingTips();
		}
	}

	private void HideMonsterEnhancedTips()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentBatchData = TrapDefenseModel.Instance.GetCurrentBatchData();
		if (currentBatchData.HasValue)
		{
			TrapDefenseWave value = currentBatchData.Value;
			if (!StringUtils.IsBlank(value.ReadStageEnhanceTips))
			{
				FunctionalPanel.HideTips();
			}
		}
	}

	private void OnStepUpdate(ETowerDefenseEventProcessStatus status)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		switch (status)
		{
		case ETowerDefenseEventProcessStatus.Ready:
			ShowShopOpenTips();
			ShowMonsterEnhancedTips();
			break;
		case ETowerDefenseEventProcessStatus.Fighting:
			PreparationPanel.HideBattleChildViewPanel();
			HideMonsterEnhancedTips();
			TrapDefenseController.Instance.StartChallengeRoundTips();
			break;
		}
		if (status != ETowerDefenseEventProcessStatus.Fighting)
		{
			ComboPanel.HideComboPanel();
		}
		MiniMap.OnTowerDefenseStepUpdate(status);
		MachineSelectPanel.OnTowerDefenseStepUpdate(status);
	}

	private void OnNotifyType(ETrapDefenseBuildTipsType type)
	{
		BuildTipsPanel.SetTipsType(type);
		MobileSkillPanel?.RefreshButtonByTipsType(type);
	}

	private void OnOrganChange(int? recyclePrice)
	{
		if (recyclePrice.HasValue)
		{
			BuildTipsPanel.SetRecyclePrice(recyclePrice.Value);
			MobileSkillPanel?.SetRecyclePrice(recyclePrice.Value);
		}
	}

	private void OnComboNumChange(int num)
	{
		ComboPanel.RefreshComboNum(num);
	}

	private void OnTrapDefenseActivityDataUpdate()
	{
		FunctionalPanel.UpdateBdSumState();
	}

	private void OnTrapFollowerSkillCd(int proxyId, float _)
	{
		MachineSelectPanel?.RefreshMachineCdState(proxyId);
		MobileSkillPanel?.RefreshMachineCdState();
	}

	private void OnPlotViewChange(EUiViewName viewName, bool isShow)
	{
		if (viewName == EUiViewName.PlotViewHUD)
		{
			MachineSelectPanel.SetMachineSelectCollapse(isShow);
		}
	}

	private void OnSlotInfoUpdate()
	{
		MachineSelectPanel.RefreshSlotState();
	}

	public void RefreshSelectPanel()
	{
		MachineSelectPanel.RefreshMachineState();
	}
}
