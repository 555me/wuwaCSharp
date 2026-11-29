using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueMainViewProxy : GameMainViewProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBonusWaveTipsPanel_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private SurvivorsRogueTipsPanelBase _003CbonusWaveTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CbonusWaveTips_003E5__2 = new SurvivorsRogueTipsPanelBase();
					UniTask val = _003CbonusWaveTips_003E5__2.CreateByResourceIdAsync("DynTreasureChestTips", survivorsRogueMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBonusWaveTipsPanel_003Ed__33>(ref val2, ref this);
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
				survivorsRogueMainViewProxy.BonusWaveTips = _003CbonusWaveTips_003E5__2;
				survivorsRogueMainViewProxy.PanelResIdMap["DynTreasureChestTips"] = _003CbonusWaveTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbonusWaveTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbonusWaveTips_003E5__2 = null;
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
	private struct _003CCreateBossTrackedMarkerPanel_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int entityId;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private SurvivorsRogueBossTrackedMarker _003CtrackedMarkerPanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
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
						goto IL_0123;
					}
					_003CtrackedMarkerPanel_003E5__2 = new SurvivorsRogueBossTrackedMarker(entityId);
					survivorsRogueMainViewProxy.BossTrackedMarkerMap[entityId] = _003CtrackedMarkerPanel_003E5__2;
					UniTask val2 = _003CtrackedMarkerPanel_003E5__2.CreateByPoolResourceIdAsync("DynBossPos", UiLayer.Instance.GetBattleViewUnit(1));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBossTrackedMarkerPanel_003Ed__44>(ref val3, ref this);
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
				if (survivorsRogueMainViewProxy.BossTrackedMarkerMap.ContainsKey(entityId))
				{
					val = _003CtrackedMarkerPanel_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateBossTrackedMarkerPanel_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_0123;
				}
				_003CtrackedMarkerPanel_003E5__2.Destroy();
				goto end_IL_000e;
				IL_0123:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtrackedMarkerPanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtrackedMarkerPanel_003E5__2 = null;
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
	private struct _003CCreateCountDownTipsPanel_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private SurvivorsRogueCountDownTipsPanel _003CcountDownTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CcountDownTips_003E5__2 = new SurvivorsRogueCountDownTipsPanel();
					UniTask val = _003CcountDownTips_003E5__2.CreateByResourceIdAsync("UiView_CountDownChallenge", survivorsRogueMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCountDownTipsPanel_003Ed__32>(ref val2, ref this);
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
				survivorsRogueMainViewProxy.CountDownTips = _003CcountDownTips_003E5__2;
				survivorsRogueMainViewProxy.PanelResIdMap["UiView_CountDownChallenge"] = _003CcountDownTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcountDownTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcountDownTips_003E5__2 = null;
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
	private struct _003CCreateDesktopSkillPanel_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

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
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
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
				if (!Info.Instance.IsInTouch() && survivorsRogueMainViewProxy.DesktopSkillPanel == null)
				{
					UniTask val2 = survivorsRogueMainViewProxy.CreateDesktopSkillPanelInner();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDesktopSkillPanel_003Ed__41>(ref val, ref this);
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
	private struct _003CCreateDesktopSkillPanelInner_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private Awaiter<SurvivorsRogueSkillPanel> _003C_003Eu__1;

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
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<SurvivorsRogueSkillPanel> val;
				if (num != 0)
				{
					val = survivorsRogueMainViewProxy.CreateChildPanel<SurvivorsRogueSkillPanel>("PC_DynSurvivorSkill", UiLayer.Instance.GetBattleViewUnit(1), typeof(SurvivorsRogueSkillPanel), bShow: true, bTick: true, EBattleUiChild.DesktopSkillButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsRogueSkillPanel>, _003CCreateDesktopSkillPanelInner_003Ed__43>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsRogueSkillPanel result = val.GetResult();
				survivorsRogueMainViewProxy.DesktopSkillPanel = result;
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
	private struct _003CCreateEndlessWaveTipsPanel_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private SurvivorsRogueTipsPanelBase _003CendlessWaveTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CendlessWaveTips_003E5__2 = new SurvivorsRogueTipsPanelBase();
					UniTask val = _003CendlessWaveTips_003E5__2.CreateByResourceIdAsync("DynInfinitelyOpenTips", survivorsRogueMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEndlessWaveTipsPanel_003Ed__34>(ref val2, ref this);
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
				survivorsRogueMainViewProxy.EndlessWaveTips = _003CendlessWaveTips_003E5__2;
				survivorsRogueMainViewProxy.PanelResIdMap["DynInfinitelyOpenTips"] = _003CendlessWaveTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CendlessWaveTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CendlessWaveTips_003E5__2 = null;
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
	private struct _003CCreateFightInfoPanel_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private Awaiter<SurvivorsRogueFightInfoPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<SurvivorsRogueFightInfoPanel> val;
				if (num != 0)
				{
					val = survivorsRogueMainViewProxy.CreateSurvivorsRogueChildPanel<SurvivorsRogueFightInfoPanel>("DynSurvivorInfo", survivorsRogueMainViewProxy.View.GetContentPanel()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsRogueFightInfoPanel>, _003CCreateFightInfoPanel_003Ed__39>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsRogueFightInfoPanel result = val.GetResult();
				survivorsRogueMainViewProxy.FightInfoPanel = result;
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
	private struct _003CCreateMobileSkillPanel_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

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
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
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
				if (Info.Instance.IsInTouch() && survivorsRogueMainViewProxy.MobileSkillPanel == null)
				{
					UniTask val2 = survivorsRogueMainViewProxy.CreateMobileSkillPanelInner();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMobileSkillPanel_003Ed__40>(ref val, ref this);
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
	private struct _003CCreateMobileSkillPanelInner_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private Awaiter<SurvivorsRogueSkillPanel> _003C_003Eu__1;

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
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<SurvivorsRogueSkillPanel> val;
				if (num != 0)
				{
					val = survivorsRogueMainViewProxy.CreateChildPanel<SurvivorsRogueSkillPanel>("DynSurvivorSkill", survivorsRogueMainViewProxy.View.GetContentPanel(), typeof(SurvivorsRogueSkillPanel), bShow: true, bTick: true, EBattleUiChild.MobileSkillButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsRogueSkillPanel>, _003CCreateMobileSkillPanelInner_003Ed__42>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsRogueSkillPanel result = val.GetResult();
				survivorsRogueMainViewProxy.MobileSkillPanel = result;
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
	private struct _003CCreatePlayerTrackedMarkerPanel_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private Awaiter<SurvivorsRoguePlayerTrackerMarker> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<SurvivorsRoguePlayerTrackerMarker> val;
				if (num != 0)
				{
					val = survivorsRogueMainViewProxy.CreateSurvivorsRogueChildPanel<SurvivorsRoguePlayerTrackerMarker>("DynRolePos", UiLayer.Instance.GetBattleViewUnit(1), bShow: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsRoguePlayerTrackerMarker>, _003CCreatePlayerTrackedMarkerPanel_003Ed__37>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsRoguePlayerTrackerMarker result = val.GetResult();
				survivorsRogueMainViewProxy.PlayerTrackedMarker = result;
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
	private struct _003CCreatePopUpWaveTipsPanel_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private SurvivorsRoguePopUpWaveTipsPanel _003CpopUpWaveTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CpopUpWaveTips_003E5__2 = new SurvivorsRoguePopUpWaveTipsPanel();
					UniTask val = _003CpopUpWaveTips_003E5__2.CreateByResourceIdAsync("DynSurvivorAround1", survivorsRogueMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePopUpWaveTipsPanel_003Ed__35>(ref val2, ref this);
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
				survivorsRogueMainViewProxy.PopUpWaveTips = _003CpopUpWaveTips_003E5__2;
				survivorsRogueMainViewProxy.PanelResIdMap["DynSurvivorAround1"] = _003CpopUpWaveTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpopUpWaveTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpopUpWaveTips_003E5__2 = null;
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
	private struct _003CCreateResidentWaveTipsPanel_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private SurvivorsRogueResidentWaveTipsPanel _003CnormalWaveTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CnormalWaveTips_003E5__2 = new SurvivorsRogueResidentWaveTipsPanel();
					UniTask val = _003CnormalWaveTips_003E5__2.CreateByResourceIdAsync("DynSurvivorAround", survivorsRogueMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateResidentWaveTipsPanel_003Ed__31>(ref val2, ref this);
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
				survivorsRogueMainViewProxy.ResidentWaveTips = _003CnormalWaveTips_003E5__2;
				survivorsRogueMainViewProxy.PanelResIdMap["DynSurvivorAround"] = _003CnormalWaveTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnormalWaveTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnormalWaveTips_003E5__2 = null;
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
	private struct _003CCreateRoleStatePanel_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private Awaiter<SurvivorsRogueRoleStatePanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<SurvivorsRogueRoleStatePanel> val;
				if (num != 0)
				{
					val = survivorsRogueMainViewProxy.CreateSurvivorsRogueChildPanel<SurvivorsRogueRoleStatePanel>("UiItem_SurvivorFightInfo", survivorsRogueMainViewProxy.View.GetContentPanel(), bShow: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsRogueRoleStatePanel>, _003CCreateRoleStatePanel_003Ed__38>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsRogueRoleStatePanel result = val.GetResult();
				survivorsRogueMainViewProxy.RoleStatePanel = result;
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
	private struct _003CCreateSurvivorsRogueChildPanel_003Ed__24<T> : IAsyncStateMachine where T : notnull, UiPanelBase, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public bool bShow;

		public string resourceId;

		public UUIItem parentItem;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private T _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						_003Cpanel_003E5__2 = new T();
						UniTask val;
						if (bShow)
						{
							val = _003Cpanel_003E5__2.CreateThenShowByResourceIdAsync(resourceId, parentItem);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSurvivorsRogueChildPanel_003Ed__24<T>>(ref val2, ref this);
								return;
							}
							goto IL_009a;
						}
						val = _003Cpanel_003E5__2.CreateByResourceIdAsync(resourceId, parentItem);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSurvivorsRogueChildPanel_003Ed__24<T>>(ref val2, ref this);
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
					goto IL_0119;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_009a;
				IL_009a:
				val2.GetResult();
				goto IL_0119;
				IL_0119:
				survivorsRogueMainViewProxy.SurvivorsRogueChildPanelMap[typeof(T)] = _003Cpanel_003E5__2;
				survivorsRogueMainViewProxy.PanelResIdMap[resourceId] = _003Cpanel_003E5__2;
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
	private struct _003CCreateWaveCompleteTipsPanel_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private SurvivorsRogueWaveCompleteTipsPanel _003CwaveCompleteTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CwaveCompleteTips_003E5__2 = new SurvivorsRogueWaveCompleteTipsPanel();
					UniTask val = _003CwaveCompleteTips_003E5__2.CreateByResourceIdAsync("UiView_Challenge_Success_Prefab", survivorsRogueMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWaveCompleteTipsPanel_003Ed__36>(ref val2, ref this);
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
				survivorsRogueMainViewProxy.WaveCompleteTips = _003CwaveCompleteTips_003E5__2;
				survivorsRogueMainViewProxy.PanelResIdMap["UiView_Challenge_Success_Prefab"] = _003CwaveCompleteTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CwaveCompleteTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CwaveCompleteTips_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainViewProxy survivorsRogueMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRogueMainViewProxy.AddScreenEffectFightRoot();
					UniTask val = UniTask.WhenAll(new UniTask[11]
					{
						survivorsRogueMainViewProxy.CreateRoleStatePanel(),
						survivorsRogueMainViewProxy.CreateFightInfoPanel(),
						survivorsRogueMainViewProxy.CreatePopUpWaveTipsPanel(),
						survivorsRogueMainViewProxy.CreateResidentWaveTipsPanel(),
						survivorsRogueMainViewProxy.CreateBonusWaveTipsPanel(),
						survivorsRogueMainViewProxy.CreateWaveCompleteTipsPanel(),
						survivorsRogueMainViewProxy.CreateMobileSkillPanel(),
						survivorsRogueMainViewProxy.CreateDesktopSkillPanel(),
						survivorsRogueMainViewProxy.CreateCountDownTipsPanel(),
						survivorsRogueMainViewProxy.CreateEndlessWaveTipsPanel(),
						survivorsRogueMainViewProxy.CreatePlayerTrackedMarkerPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	protected Dictionary<Type, UiPanelBase> SurvivorsRogueChildPanelMap = new Dictionary<Type, UiPanelBase>();

	public SurvivorsRogueRoleStatePanel RoleStatePanel;

	public SurvivorsRogueFightInfoPanel FightInfoPanel;

	public SurvivorsRogueTipsPanelBase BonusWaveTips;

	public SurvivorsRoguePopUpWaveTipsPanel PopUpWaveTips;

	public SurvivorsRogueSkillPanel? MobileSkillPanel;

	public SurvivorsRogueSkillPanel? DesktopSkillPanel;

	public SurvivorsRogueResidentWaveTipsPanel ResidentWaveTips;

	public SurvivorsRogueTipsPanelBase EndlessWaveTips;

	public SurvivorsRogueCountDownTipsPanel CountDownTips;

	public SurvivorsRogueTipsPanelBase WaveCompleteTips;

	private readonly Dictionary<int, SurvivorsRogueBossTrackedMarker> BossTrackedMarkerMap = new Dictionary<int, SurvivorsRogueBossTrackedMarker>();

	private SurvivorsRoguePlayerTrackerMarker PlayerTrackedMarker;

	private AUIContainerActor? ScreenEffectFightRoot;

	private int CurTipsState;

	protected override EBattleUiCommonChildVisibleReason? BattleUiCommonChildVisibleReason => EBattleUiCommonChildVisibleReason.SurvivorsRogue;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveScreenEffectFightRoot();
		CleanAllBossTrackedMarker();
	}

	protected override void OnAfterShow()
	{
		foreach (UiPanelBase value in SurvivorsRogueChildPanelMap.Values)
		{
			value.Show();
		}
		foreach (SurvivorsRogueBossTrackedMarker value2 in BossTrackedMarkerMap.Values)
		{
			value2.Show();
		}
		if (CurTipsState != (int)SurvivorsRogueModel.Instance.WaveTipsState)
		{
			UpdateWaveTipsByState((int)SurvivorsRogueModel.Instance.WaveTipsState);
		}
	}

	protected override void OnAfterHide()
	{
		foreach (UiPanelBase value in SurvivorsRogueChildPanelMap.Values)
		{
			value.Hide();
		}
		foreach (SurvivorsRogueBossTrackedMarker value2 in BossTrackedMarkerMap.Values)
		{
			value2.Hide();
		}
	}

	protected override void OnTick(float delta)
	{
		float num = delta * Time.Instance.TimeDilation;
		base.OnTick(num);
		if (CurTipsState == 2)
		{
			CountDownTips.OnTick(num);
		}
		else if (CurTipsState == 1)
		{
			PopUpWaveTips.OnTick(num);
		}
		FightInfoPanel.OnTick(num);
		PlayerTrackedMarker.OnTick(num);
		RoleStatePanel.OnTick(num);
		foreach (KeyValuePair<int, SurvivorsRogueBossTrackedMarker> item in BossTrackedMarkerMap)
		{
			item.Value.OnTick(num);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SurvivorsRogueSwitchWaveTipsState, (Delegate)new Action<int>(SwitchWaveTipsState));
		EventSystem.Instance.Add(EEventName.SurvivorsRogueShowBonusWaveTips, (Action)ShowBonusWaveTips);
		EventSystem.Instance.Add(EEventName.SurvivorsRogueShowEndlessWaveTips, (Action)ShowEndlessWaveTips);
		EventSystem.Instance.Add(EEventName.SurvivorsRogueBossTrackedMarkerUpdate, (Delegate)new Action<int, bool>(OnBossTrackedMarkerUpdate));
		EventSystem.Instance.Add(EEventName.SurvivorsRoguePlayerEntityCreated, (Action)OnPlayerEntityCreated);
		BehaviorTreeUpdateDelegateProxy behaviorDelegate = SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate;
		behaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), OnSurvivorsCurrencyUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)5), OnSurvivorsComboUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)4), OnSurvivorsChestUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)6), OnSurvivorsPositiveUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SurvivorsRogueSwitchWaveTipsState, (Delegate)new Action<int>(SwitchWaveTipsState));
		EventSystem.Instance.Remove(EEventName.SurvivorsRogueShowBonusWaveTips, (Action)ShowBonusWaveTips);
		EventSystem.Instance.Remove(EEventName.SurvivorsRogueShowEndlessWaveTips, (Action)ShowEndlessWaveTips);
		EventSystem.Instance.Remove(EEventName.SurvivorsRogueBossTrackedMarkerUpdate, (Delegate)new Action<int, bool>(OnBossTrackedMarkerUpdate));
		EventSystem.Instance.Remove(EEventName.SurvivorsRoguePlayerEntityCreated, (Action)OnPlayerEntityCreated);
		BehaviorTreeUpdateDelegateProxy behaviorDelegate = SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate;
		behaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), OnSurvivorsCurrencyUpdate);
		behaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)5), OnSurvivorsComboUpdate);
		behaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)4), OnSurvivorsChestUpdate);
		behaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)6), OnSurvivorsPositiveUpdate);
	}

	[AsyncStateMachine(typeof(_003CCreateSurvivorsRogueChildPanel_003Ed__24<>))]
	protected unsafe UniTask<T> CreateSurvivorsRogueChildPanel<T>(string resourceId, UUIItem parentItem, bool bShow = true) where T : UiPanelBase, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSurvivorsRogueChildPanel_003Ed__24<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CCreateSurvivorsRogueChildPanel_003Ed__24<T>>*)(&obj._003C_003Et__builder))->Start<_003CCreateSurvivorsRogueChildPanel_003Ed__24<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSurvivorsCurrencyUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int currencyNum = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		FightInfoPanel.RefreshCurrencyNum(currencyNum);
	}

	private void OnSurvivorsComboUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int comboNum = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		FightInfoPanel.RefreshComboNum(comboNum);
	}

	private void OnSurvivorsChestUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int chestNum = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		FightInfoPanel.RefreshChestNum(chestNum);
	}

	private void OnSurvivorsPositiveUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int value = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		FightInfoPanel.RefreshPositiveArea(value);
	}

	private void AddScreenEffectFightRoot()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		if (instance != null && ((UnrealObject)instance).IsValid())
		{
			AUIContainerActor ScreenEffectFightRoot = null;
			instance.GetScreenEffectFightRoot(ref ScreenEffectFightRoot);
			this.ScreenEffectFightRoot = ScreenEffectFightRoot;
			AUIContainerActor? screenEffectFightRoot = this.ScreenEffectFightRoot;
			if (screenEffectFightRoot != null)
			{
				((AActor)screenEffectFightRoot).K2_AttachRootComponentTo((USceneComponent)(object)View.GetContentPanel(), default(FName), (EAttachLocation)0, true);
			}
			ScreenEffectModel.Instance.SetFightRootInited(isInit: true);
		}
	}

	private void RemoveScreenEffectFightRoot()
	{
		AUIContainerActor? screenEffectFightRoot = ScreenEffectFightRoot;
		if (screenEffectFightRoot != null && ((UnrealObject)screenEffectFightRoot).IsValid())
		{
			((AActor)ScreenEffectFightRoot).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		ScreenEffectFightRoot = null;
		ScreenEffectModel.Instance?.SetFightRootInited(isInit: false);
	}

	[AsyncStateMachine(typeof(_003CCreateResidentWaveTipsPanel_003Ed__31))]
	private UniTask CreateResidentWaveTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateResidentWaveTipsPanel_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateResidentWaveTipsPanel_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCountDownTipsPanel_003Ed__32))]
	private UniTask CreateCountDownTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCountDownTipsPanel_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCountDownTipsPanel_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBonusWaveTipsPanel_003Ed__33))]
	private UniTask CreateBonusWaveTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBonusWaveTipsPanel_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBonusWaveTipsPanel_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEndlessWaveTipsPanel_003Ed__34))]
	private UniTask CreateEndlessWaveTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEndlessWaveTipsPanel_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEndlessWaveTipsPanel_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePopUpWaveTipsPanel_003Ed__35))]
	private UniTask CreatePopUpWaveTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePopUpWaveTipsPanel_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePopUpWaveTipsPanel_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateWaveCompleteTipsPanel_003Ed__36))]
	private UniTask CreateWaveCompleteTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWaveCompleteTipsPanel_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWaveCompleteTipsPanel_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePlayerTrackedMarkerPanel_003Ed__37))]
	private UniTask CreatePlayerTrackedMarkerPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePlayerTrackedMarkerPanel_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePlayerTrackedMarkerPanel_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRoleStatePanel_003Ed__38))]
	private UniTask CreateRoleStatePanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoleStatePanel_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoleStatePanel_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFightInfoPanel_003Ed__39))]
	private UniTask CreateFightInfoPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFightInfoPanel_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFightInfoPanel_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMobileSkillPanel_003Ed__40))]
	private UniTask CreateMobileSkillPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMobileSkillPanel_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMobileSkillPanel_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDesktopSkillPanel_003Ed__41))]
	private UniTask CreateDesktopSkillPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDesktopSkillPanel_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDesktopSkillPanel_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMobileSkillPanelInner_003Ed__42))]
	private UniTask CreateMobileSkillPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMobileSkillPanelInner_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMobileSkillPanelInner_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDesktopSkillPanelInner_003Ed__43))]
	private UniTask CreateDesktopSkillPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDesktopSkillPanelInner_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDesktopSkillPanelInner_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBossTrackedMarkerPanel_003Ed__44))]
	private UniTask CreateBossTrackedMarkerPanel(int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBossTrackedMarkerPanel_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entityId = entityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBossTrackedMarkerPanel_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SwitchWaveTipsState(int state)
	{
		UpdateWaveTipsByState(state);
	}

	private void ShowBonusWaveTips()
	{
		BonusWaveTips.ShowTips();
	}

	private void ShowEndlessWaveTips()
	{
		EndlessWaveTips.ShowTips();
	}

	private void OnBossTrackedMarkerUpdate(int entityId, bool isAdd)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRogueBossTrackedMarker value;
		if (isAdd)
		{
			UniTaskExtensions.Forget(CreateBossTrackedMarkerPanel(entityId));
		}
		else if (BossTrackedMarkerMap.TryGetValue(entityId, out value))
		{
			BossTrackedMarkerMap.Remove(entityId);
			value.DelayRecycle();
		}
	}

	private void OnPlayerEntityCreated()
	{
		PlayerTrackedMarker.ShowTips();
	}

	public void UpdateWaveTipsByState(int state)
	{
		CurTipsState = state;
		switch (state)
		{
		case 0:
			PopUpWaveTips.Hide();
			ResidentWaveTips.HideTips();
			CountDownTips.HideTips();
			WaveCompleteTips.HideTips();
			BonusWaveTips.HideTips();
			EndlessWaveTips.HideTips();
			break;
		case 1:
			if (ConfigSurvivorsWaveByLevel.GetConfigList(SurvivorsRogueModel.Instance.CurLevelId, true) != null)
			{
				PopUpWaveTips.ShowWaveTips();
				FightInfoPanel.SetChestActive(SurvivorsRogueModel.Instance.IsBonusWave);
				ResidentWaveTips.HideTips();
				CountDownTips.HideTips();
				WaveCompleteTips.HideTips();
				BonusWaveTips.HideTips();
				EndlessWaveTips.HideTips();
			}
			break;
		case 2:
			CountDownTips.InitCountDown(SurvivorsRogueConfig.Instance.GetWaveDuration(SurvivorsRogueModel.Instance.CurLevelId, SurvivorsRogueModel.Instance.CurWaveNum), SurvivorsRogueModel.Instance.IsEndlessWave);
			PopUpWaveTips.Hide();
			ResidentWaveTips.ShowTips();
			CountDownTips.ShowTips();
			WaveCompleteTips.HideTips();
			BonusWaveTips.HideTips();
			EndlessWaveTips.HideTips();
			break;
		case 3:
			CleanAllBossTrackedMarker();
			PopUpWaveTips.Hide();
			ResidentWaveTips.HideTips();
			CountDownTips.HideTips();
			WaveCompleteTips.ShowTips();
			BonusWaveTips.HideTips();
			EndlessWaveTips.HideTips();
			FightInfoPanel.ResetFightInfo();
			break;
		}
	}

	private void CleanAllBossTrackedMarker()
	{
		if (BossTrackedMarkerMap.Count == 0)
		{
			return;
		}
		Log.Instance.Warn((ELogModule)293, (ELogAuthor)80, "结束战斗阶段时有BOSS追踪图标残留, 强制清除", default(ReadOnlySpan<(string, object)>));
		foreach (SurvivorsRogueBossTrackedMarker value in BossTrackedMarkerMap.Values)
		{
			value.Recycle();
		}
		BossTrackedMarkerMap.Clear();
	}
}
