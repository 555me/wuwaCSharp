using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.AlertArea;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.PhoneMessage.View;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.RecallQuest.Views;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TopPanel : BattleChildViewPanel
{
	private enum EChildType
	{
		MiniMapItem = 0,
		HomeButtonItem = 1,
		ExitButtonItem = 2,
		GachaButtonItem = 3,
		OnlineButtonItem = 4,
		ShopButtonItem = 5,
		InventoryButtonItem = 6,
		PassCheckButtonItem = 7,
		RoleButtonItem = 8,
		HelpButtonItem = 9,
		ActivityItem = 10,
		QuestButton = 11,
		DungeonGuideButton = 12,
		RogueInfoButton = 13,
		SilentInfoItem = 15,
		TowerGuideButton = 16,
		FightTeamButton = 17,
		VoiceToggle = 18,
		SettingButton = 19,
		TowerDefenseItem = 20,
		MowingRiskItem = 21,
		DungeonTutorialButton = 22,
		WavePlateTipItem = 23,
		AlertAreaInfoItem = 24,
		FishingView = 25,
		ShipTowerBuffItem = 27,
		BabelTowerStarItem = 28,
		IosSettingItem = 29,
		PanelLeftTop = 30,
		DirectTrainProButtonItem = 31,
		MapBarItem = 32,
		MoraleBuffItem = 33,
		MoraleSumButtonItem = 34,
		HonamiStoryLeaveItem = 35,
		PlayerLevelItem = 36,
		PhoneMsgButtonItem = 38,
		EntitySequenceButtonRoot = 39,
		RecallTopPanel = 40,
		MAX = 41
	}

	private enum EDesktopChildType
	{
		KeyBoardPane = 41,
		GamepadPanel,
		WavePlateTipGamepadItem
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public TopPanel _003C_003E4__this;

		public UniTaskCompletionSource createPromise;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGamepadPanel_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (Info.Instance.IsInGamepad())
				{
					UniTask val2 = topPanel.EnsureGamepadPanelCreatedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGamepadPanel_003Ed__65>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				UUIItem? item = topPanel.GetItem(42);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_0087:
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
	private struct _003CCreateGamepadPanelInner_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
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
						goto IL_00e0;
					}
					SkillButtonUiModel.Instance.GamepadData?.RefreshButtonData();
					val2 = topPanel.NewGamepadTopPanel();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGamepadPanelInner_003Ed__66>(ref val, ref this);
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
				val2 = topPanel.NewWavePlateTipGamepad();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGamepadPanelInner_003Ed__66>(ref val, ref this);
					return;
				}
				goto IL_00e0;
				IL_00e0:
				val.GetResult();
				topPanel.IsGamepadPanelCreated = true;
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
	private struct _003CEnsureGamepadPanelCreatedAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_005b;
				}
				_003C_003Ec__DisplayClass67_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass67_0();
				CS_0024_003C_003E8__locals4._003C_003E4__this = _003C_003E4__this;
				if (!topPanel.IsGamepadPanelCreated)
				{
					if (topPanel.GamepadPanelCreatePromise == null)
					{
						CS_0024_003C_003E8__locals4.createPromise = new UniTaskCompletionSource();
						topPanel.GamepadPanelCreatePromise = CS_0024_003C_003E8__locals4.createPromise;
						UniTaskExtensions.Forget(Pump());
					}
					goto IL_005b;
				}
				goto end_IL_000e;
				IL_005b:
				try
				{
					Awaiter val;
					if (num != 0)
					{
						UniTask task = topPanel.GamepadPanelCreatePromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureGamepadPanelCreatedAsync_003Ed__67>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						topPanel.GamepadPanelCreatePromise = null;
					}
				}
				end_IL_000e:
				[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass67_0._003C_003CEnsureGamepadPanelCreatedAsync_003Eg__Pump_007C0_003Ed))]
				UniTask Pump()
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass67_0._003C_003CEnsureGamepadPanelCreatedAsync_003Eg__Pump_007C0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass67_0._003C_003CEnsureGamepadPanelCreatedAsync_003Eg__Pump_007C0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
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
	private struct _003CGetEntitySequenceButtonRootAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UUIItem> _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			UUIItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				if (Info.Instance.IsInGamepad())
				{
					if (topPanel.GetItem(42) != null)
					{
						UniTask val2 = topPanel.EnsureGamepadPanelCreatedAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetEntitySequenceButtonRootAsync_003Ed__68>(ref val, ref this);
							return;
						}
						goto IL_0086;
					}
					result = null;
				}
				else
				{
					result = topPanel.GetItem(39);
				}
				goto end_IL_000e;
				IL_0086:
				val.GetResult();
				result = topPanel.GamepadTopPanel?.GetPanelItem("EntitySequenceButtonRoot");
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
	private struct _003CInitializeAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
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
						goto IL_02f2;
					}
					topPanel.ButtonList = new List<BattleEntranceButton>();
					val2 = UniTask.WhenAll(new UniTask[37]
					{
						topPanel.NewHomeButton(),
						topPanel.NewGachaButton(),
						topPanel.NewExitButton(),
						topPanel.NewOnlineButton(),
						topPanel.NewMiniMapView(),
						topPanel.NewInventoryButton(),
						topPanel.NewMoraleSumButton(),
						topPanel.NewShopButton(),
						topPanel.NewPassCheckButton(),
						topPanel.NewResonanceButton(),
						topPanel.NewHelpButton(),
						topPanel.NewActivityButton(),
						topPanel.NewQuestButton(),
						topPanel.NewDungeonGuideButton(),
						topPanel.NewRogueInfoButton(),
						topPanel.NewSettingButton(),
						topPanel.NewIosSettingButton(),
						topPanel.NewFightTeamButton(),
						topPanel.NewDirectTrainProButton(),
						topPanel.NewSilentAreaInfo(),
						topPanel.NewTowerGuideButton(),
						topPanel.NewShipTowerBuffInfo(),
						topPanel.NewMoraleBuffInfo(),
						topPanel.NewBabelTowerBattleTopPanel(),
						topPanel.NewResDownLoadItemTopPanel(),
						topPanel.NewMowingRiskInfo(),
						topPanel.NewWavePlateTip(),
						topPanel.NewAlertAreaInfo(),
						topPanel.NewRewardList(),
						topPanel.NewFishingView(),
						topPanel.NewMoraleExpView(),
						topPanel.NewFlagChallengeItems(),
						topPanel.CreateGamepadPanel(),
						topPanel.NewHonamiStoryItems(),
						topPanel.NewPhoneMagButton(),
						topPanel.NewBossPilingTopPanel(),
						topPanel.NewRecallQuestItems()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__48>(ref val, ref this);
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
				topPanel.RefreshAllButtonVisible();
				topPanel.UiHookCenter = new BattleTopPanelHookCenter();
				val2 = topPanel.UiHookCenter.OnInitAsync(topPanel);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__48>(ref val, ref this);
					return;
				}
				goto IL_02f2;
				IL_02f2:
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
	private struct _003CNewActivityButton_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(10);
					val = topPanel.NewBattleEntranceButton(item, ERedDotName.ActivityEntrance, EFunctionType.Activity).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewActivityButton_003Ed__101>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				topPanel.ActivityButton = result;
				topPanel.ActivityButton.SetGetOtherHideCallCall(topPanel.GetActivityOtherHide);
				topPanel.ActivityButton.BindOnClicked(topPanel.OnClickedActivityButton);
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
	private struct _003CNewAlertAreaInfo_003Ed__154 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<AlertAreaInfoView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<AlertAreaInfoView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(24);
					val = topPanel.NewDynamicChildViewByResourceId<AlertAreaInfoView>(item, "UiItem_TipWarn").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AlertAreaInfoView>, _003CNewAlertAreaInfo_003Ed__154>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AlertAreaInfoView result = val.GetResult();
				topPanel.AlertAreaInfoView = result;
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
	private struct _003CNewBabelTowerBattleTopPanel_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BabelTowerBattleTopPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BabelTowerBattleTopPanel> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(28);
					val = topPanel.NewDynamicChildViewByResourceId<BabelTowerBattleTopPanel>(item, "UiItem_BabelTowerBattleTopPanel").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BabelTowerBattleTopPanel>, _003CNewBabelTowerBattleTopPanel_003Ed__123>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BabelTowerBattleTopPanel result = val.GetResult();
				topPanel.BabelTowerBattleTopPanel = result;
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
	private struct _003CNewBattleEntranceButton_003Ed__128 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleEntranceButton> _003C_003Et__builder;

		public ERedDotName? redDotName;

		public EFunctionType? functionType;

		public EBattleUiChild childType;

		public bool hideInGamepad;

		public bool hideByRoleConfig;

		public TopPanel _003C_003E4__this;

		public UUIItem uiItem;

		private Awaiter<BattleEntranceButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			BattleEntranceButton result2;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = redDotName,
						FunctionType = functionType,
						ChildType = childType,
						HideInGamepad = hideInGamepad,
						HideByRoleConfig = hideByRoleConfig
					};
					val = topPanel.NewStaticChildViewAsync<BattleEntranceButton>(((UActorComponent)uiItem).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewBattleEntranceButton_003Ed__128>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				topPanel.ButtonList.Add(result);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CNewBossPilingTopPanel_003Ed__173 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (topPanel.CheckIsBossPiling())
				{
					topPanel.BossPilingTopItem = new BossPilingTopItem();
					topPanel.BossPilingTopItem.ParentLogic = topPanel;
					UniTask val2 = topPanel.BossPilingTopItem.CreateByResourceIdAsync("UiItem_BossPilingGameTop", topPanel.RootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBossPilingTopPanel_003Ed__173>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				goto end_IL_000e;
				IL_009a:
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
	private struct _003CNewCommonTopButton_003Ed__129 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CommonTopButtonPanel> _003C_003Et__builder;

		public ERedDotName? redDotName;

		public EFunctionType? functionType;

		public EBattleUiChild childType;

		public bool hideInGamepad;

		public bool hideByRoleConfig;

		public string iconPath;

		public TopPanel _003C_003E4__this;

		public UUIItem parent;

		private Awaiter<CommonTopButtonPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			CommonTopButtonPanel result2;
			try
			{
				Awaiter<CommonTopButtonPanel> val;
				if (num != 0)
				{
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = redDotName,
						FunctionType = functionType,
						ChildType = childType,
						HideInGamepad = hideInGamepad,
						HideByRoleConfig = hideByRoleConfig,
						IconPath = iconPath
					};
					val = topPanel.NewDynamicChildViewByResourceId<CommonTopButtonPanel>(parent, "BtnEnter", bFromPool: false, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<CommonTopButtonPanel>, _003CNewCommonTopButton_003Ed__129>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CommonTopButtonPanel result = val.GetResult();
				topPanel.ButtonList.Add(result);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CNewDirectTrainProButton_003Ed__145 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(31);
					val = topPanel.NewBattleEntranceButton(item, ERedDotName.ActivityDirectTrainProEntry, EFunctionType.DirectTrainPro).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewDirectTrainProButton_003Ed__145>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				result.BindOnClicked(topPanel.OnClickedDirectTrainProButton);
				result.SetGetOtherHideCallCall(topPanel.DirectTrainProButtonHide);
				topPanel.DirectTrainProButton = result;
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
	private struct _003CNewDungeonGuideButton_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleDungeonGuideButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleDungeonGuideButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(12);
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = null,
						FunctionType = null,
						HideInGamepad = false,
						HideByRoleConfig = true,
						ChildType = EBattleUiChild.TopButton
					};
					val = topPanel.NewStaticChildViewAsync<BattleDungeonGuideButton>(((UActorComponent)item).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleDungeonGuideButton>, _003CNewDungeonGuideButton_003Ed__132>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleDungeonGuideButton result = val.GetResult();
				topPanel.DungeonGuideButton = result;
				topPanel.ButtonList.Add(topPanel.DungeonGuideButton);
				topPanel.DungeonGuideButton.BindOnClicked(OnClickedDungeonGuideButton);
				topPanel.DungeonGuideButton.SetOtherHide(isHide: true);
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
	private struct _003CNewEntranceRoleButton_003Ed__127 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleEntranceRoleButton> _003C_003Et__builder;

		public ERedDotName? redDotName;

		public EFunctionType? functionType;

		public EBattleUiChild childType;

		public bool hideInGamepad;

		public bool hideByRoleConfig;

		public TopPanel _003C_003E4__this;

		public UUIItem uiItem;

		private Awaiter<BattleEntranceRoleButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			BattleEntranceRoleButton result2;
			try
			{
				Awaiter<BattleEntranceRoleButton> val;
				if (num != 0)
				{
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = redDotName,
						FunctionType = functionType,
						ChildType = childType,
						HideInGamepad = hideInGamepad,
						HideByRoleConfig = hideByRoleConfig
					};
					val = topPanel.NewStaticChildViewAsync<BattleEntranceRoleButton>(((UActorComponent)uiItem).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceRoleButton>, _003CNewEntranceRoleButton_003Ed__127>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceRoleButton result = val.GetResult();
				topPanel.ButtonList.Add(result);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CNewExitButton_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(2);
					val = topPanel.NewBattleEntranceButton(item, null, null, hideInGamepad: true, hideByRoleConfig: false, EBattleUiChild.ExitButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewExitButton_003Ed__100>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				topPanel.ExitButton = result;
				topPanel.ExitButton.BindOnClicked(topPanel.OnClickedExitButton);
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
	private struct _003CNewFightTeamButton_003Ed__142 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleFormationButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleFormationButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(17);
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = null,
						FunctionType = EFunctionType.FormatTeam,
						ChildType = EBattleUiChild.TopButton,
						HideInGamepad = true,
						HideByRoleConfig = true
					};
					val = topPanel.NewStaticChildViewAsync<BattleFormationButton>(((UActorComponent)item).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleFormationButton>, _003CNewFightTeamButton_003Ed__142>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleFormationButton result = val.GetResult();
				topPanel.FightTeamButton = result;
				topPanel.ButtonList.Add(topPanel.FightTeamButton);
				topPanel.FightTeamButton.BindOnClicked(topPanel.OnClickedFightTeamButton);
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
	private struct _003CNewFishingView_003Ed__157 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleFishingView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleFishingView> val;
				if (num != 0)
				{
					val = topPanel.NewDynamicChildViewByResourceId<BattleFishingView>(topPanel.GetItem(25), "UiItem_FishingEnter").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleFishingView>, _003CNewFishingView_003Ed__157>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleFishingView result = val.GetResult();
				topPanel.FishingView = result;
				topPanel.OnDriveFishingShipStateChanged(FishingController.Instance.IsInFishingShip());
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
	private struct _003CNewFlagChallengeItems_003Ed__165 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private UUIItem _003CparentItem_003E5__2;

		private Awaiter<CommonTopButtonPanel> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<FlagChallengeExpView> _003C_003Eu__3;

		private Awaiter<MoraleBuffBattleView?> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<CommonTopButtonPanel> val4;
				Awaiter val3;
				Awaiter<FlagChallengeExpView> val2;
				Awaiter<MoraleBuffBattleView> val;
				UniTask val5;
				FlagChallengeExpView result2;
				UUIItem item;
				CommonTopButtonPanel result;
				switch (num)
				{
				default:
					if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
					{
						_003CparentItem_003E5__2 = topPanel.GetItem(30);
						val4 = topPanel.NewCommonTopButton(_003CparentItem_003E5__2, FlagChallengeConfig.Instance.GetMainViewLevelButtonIcon(), null, null, hideInGamepad: true).GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<CommonTopButtonPanel>, _003CNewFlagChallengeItems_003Ed__165>(ref val4, ref this);
							return;
						}
						goto IL_00c9;
					}
					goto end_IL_000e;
				case 0:
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				case 1:
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				case 2:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0242;
				case 3:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02b8;
				case 4:
					{
						val = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0199:
					result = val4.GetResult();
					topPanel.FlagChallengeBuffButton = result;
					topPanel.FlagChallengeBuffButton.BindOnClicked(topPanel.OnClickedFlagChallengeBuffButton);
					topPanel.FlagChallengeBuffButton.SetGetOtherHideCallCall(topPanel.FlagChallengeButtonHide);
					topPanel.FlagChallengeBuffButton.SetOtherHide(topPanel.FlagChallengeButtonHide());
					val5 = topPanel.NewFlagChallengePauseButton();
					val3 = val5.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewFlagChallengeItems_003Ed__165>(ref val3, ref this);
						return;
					}
					goto IL_0242;
					IL_02b8:
					result2 = val2.GetResult();
					topPanel.FlagChallengeExpView = result2;
					item = topPanel.GetItem(33);
					val = topPanel.NewDynamicChildViewAsync<MoraleBuffBattleView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__4 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MoraleBuffBattleView>, _003CNewFlagChallengeItems_003Ed__165>(ref val, ref this);
						return;
					}
					break;
					IL_00c9:
					result = val4.GetResult();
					topPanel.FlagChallengeLevelButton = result;
					topPanel.FlagChallengeLevelButton.BindOnClicked(topPanel.OnClickedFlagChallengeLevelButton);
					topPanel.FlagChallengeLevelButton.SetGetOtherHideCallCall(topPanel.FlagChallengeButtonHide);
					topPanel.FlagChallengeLevelButton.SetOtherHide(topPanel.FlagChallengeButtonHide());
					val4 = topPanel.NewCommonTopButton(_003CparentItem_003E5__2, FlagChallengeConfig.Instance.GetMainViewBuffButtonIcon(), ERedDotName.RedDotFlagChallengeBattleBuffNewlyUnlocked, null, hideInGamepad: true).GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<CommonTopButtonPanel>, _003CNewFlagChallengeItems_003Ed__165>(ref val4, ref this);
						return;
					}
					goto IL_0199;
					IL_0242:
					val3.GetResult();
					val2 = topPanel.NewDynamicChildViewByResourceId<FlagChallengeExpView>(topPanel.GetItem(32), "UiItem_FlagChallenge", bFromPool: false, topPanel.FlagChallengeExpView).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FlagChallengeExpView>, _003CNewFlagChallengeItems_003Ed__165>(ref val2, ref this);
						return;
					}
					goto IL_02b8;
				}
				MoraleBuffBattleView result3 = val.GetResult();
				topPanel.MoraleBuffView = result3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CparentItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CparentItem_003E5__2 = null;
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
	private struct _003CNewFlagChallengePauseButton_003Ed__166 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<CommonTopButtonPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<CommonTopButtonPanel> val;
				if (num != 0)
				{
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						ChildType = EBattleUiChild.TopButton,
						RedDotName = null,
						FunctionType = null,
						HideInGamepad = false,
						HideByRoleConfig = true,
						IconPath = FlagChallengeConfig.Instance.GetMainViewPauseButtonIcon()
					};
					val = topPanel.NewDynamicChildViewByResourceId<CommonTopButtonPanel>(topPanel.RootItem, "UiItem_MoraleFightBtn", bFromPool: false, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<CommonTopButtonPanel>, _003CNewFlagChallengePauseButton_003Ed__166>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CommonTopButtonPanel result = val.GetResult();
				topPanel.ButtonList.Add(result);
				topPanel.FlagChallengePauseButton = result;
				topPanel.FlagChallengePauseButton.BindOnClicked(topPanel.OnClickedFlagChallengePauseButton);
				topPanel.FlagChallengePauseButton.SetGetOtherHideCallCall(topPanel.FlagChallengeButtonHide);
				topPanel.FlagChallengePauseButton.SetOtherHide(topPanel.FlagChallengeButtonHide());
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
	private struct _003CNewGachaButton_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(3);
					val = topPanel.NewBattleEntranceButton(item, ERedDotName.BattleViewGachaButton, EFunctionType.Gacha).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewGachaButton_003Ed__98>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult().BindOnClicked(topPanel.OnClickedGachaButton);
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
	private struct _003CNewGamepadTopPanel_003Ed__156 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<GamepadTopPanel?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<GamepadTopPanel> val;
				if (num != 0)
				{
					val = topPanel.NewStaticChildViewAsync<GamepadTopPanel>(((UActorComponent)topPanel.GetItem(42)).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<GamepadTopPanel>, _003CNewGamepadTopPanel_003Ed__156>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				GamepadTopPanel result = val.GetResult();
				topPanel.GamepadTopPanel = result;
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
	private struct _003CNewHelpButton_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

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
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(9);
					val = topPanel.NewBattleEntranceButton(item, ERedDotName.AdventureBattleButton, EFunctionType.AdventureGuide).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewHelpButton_003Ed__117>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult().BindOnClicked(topPanel.OnClickedHelpButton);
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
	private struct _003CNewHomeButton_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					ERedDotName? redDotName = (RecallQuestModel.Instance.IsInRecallInstance() ? ((ERedDotName?)null) : new ERedDotName?(ERedDotName.BattleViewMenu));
					UUIItem item = topPanel.GetItem(1);
					val = topPanel.NewBattleEntranceButton(item, redDotName, null, hideInGamepad: false, hideByRoleConfig: true, EBattleUiChild.HomeButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewHomeButton_003Ed__96>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				topPanel.HomeButton = result;
				topPanel.HomeButton.BindOnClicked(topPanel.OnClickedHomeButton);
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
	private struct _003CNewHonamiStoryItems_003Ed__162 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private UUIItem _003Cparent_003E5__2;

		private Awaiter<CommonTopButtonPanel> _003C_003Eu__1;

		private Awaiter<BattleHonamiStoryLeaveButton> _003C_003Eu__2;

		private Awaiter<BattleHonamiStoryMapLevelView> _003C_003Eu__3;

		private Awaiter<BattleHonamiStoryPlayerStateView> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<CommonTopButtonPanel> val4;
				Awaiter<BattleHonamiStoryLeaveButton> val3;
				Awaiter<BattleHonamiStoryMapLevelView> val2;
				Awaiter<BattleHonamiStoryPlayerStateView> val;
				BattleHonamiStoryMapLevelView result;
				BattleHonamiStoryLeaveButton result2;
				CommonTopButtonPanel result3;
				switch (num)
				{
				default:
					if (HonamiStoryUtil.CheckInHonamiStoryDungeon())
					{
						_003Cparent_003E5__2 = topPanel.GetItem(30);
						val4 = topPanel.NewCommonTopButton(_003Cparent_003E5__2, "/Game/Aki/UI/UIResources/UiFight/Atlas/SP_FightIconBag.SP_FightIconBag", null, EFunctionType.HonamiStoryBackpack).GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<CommonTopButtonPanel>, _003CNewHonamiStoryItems_003Ed__162>(ref val4, ref this);
							return;
						}
						goto IL_00b8;
					}
					goto end_IL_000e;
				case 0:
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fc;
				case 3:
					{
						val = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01fc:
					result = val2.GetResult();
					topPanel.HonamiStoryMapLevelView = result;
					if (!HonamiStoryUtil.CheckInHonamiStoryMainDungeon())
					{
						val = topPanel.NewDynamicChildViewByResourceId<BattleHonamiStoryPlayerStateView>(_003Cparent_003E5__2, "UiItem_HonamiStoryMainStateTip").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__4 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleHonamiStoryPlayerStateView>, _003CNewHonamiStoryItems_003Ed__162>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0170:
					result2 = val3.GetResult();
					topPanel.HonamiStoryLeaveButton = result2;
					topPanel.ButtonList.Add(topPanel.HonamiStoryLeaveButton);
					val2 = topPanel.NewDynamicChildViewByResourceId<BattleHonamiStoryMapLevelView>(topPanel.GetItem(32), "UiItem_HonamiStoryMapLevel").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleHonamiStoryMapLevelView>, _003CNewHonamiStoryItems_003Ed__162>(ref val2, ref this);
						return;
					}
					goto IL_01fc;
					IL_00b8:
					result3 = val4.GetResult();
					topPanel.HonamiStoryBagButton = result3;
					topPanel.HonamiStoryBagButton.BindOnClicked(topPanel.OnClickHonamiStoryBag);
					topPanel.HonamiStoryBagButton.SetGetOtherHideCallCall(topPanel.HonamiStoryBagHide);
					topPanel.HonamiStoryBagButton.SetOtherHide(topPanel.HonamiStoryBagHide());
					val3 = topPanel.NewDynamicChildViewByResourceId<BattleHonamiStoryLeaveButton>(topPanel.GetItem(35), "UiItem_HonamiStoryBtnLeave").GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleHonamiStoryLeaveButton>, _003CNewHonamiStoryItems_003Ed__162>(ref val3, ref this);
						return;
					}
					goto IL_0170;
				}
				BattleHonamiStoryPlayerStateView result4 = val.GetResult();
				topPanel.HonamiStoryPlayerStateView = result4;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparent_003E5__2 = null;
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
	private struct _003CNewInventoryButton_003Ed__106 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					ERedDotName? redDotName = (RecallQuestModel.Instance.IsInRecallInstance() ? ((ERedDotName?)null) : new ERedDotName?(ERedDotName.FunctionInventory));
					UUIItem item = topPanel.GetItem(6);
					val = topPanel.NewBattleEntranceButton(item, redDotName, null, hideInGamepad: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewInventoryButton_003Ed__106>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				result.BindOnClicked(topPanel.OnClickedInventoryButton);
				topPanel.InventoryButton = result;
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
	private struct _003CNewIosSettingButton_003Ed__140 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				if (BaseConfigController.Instance.GetIosAuditFirstDownloadTip())
				{
					UUIItem item = topPanel.GetItem(29);
					val = topPanel.NewBattleEntranceButton(item).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewIosSettingButton_003Ed__140>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				UUIItem? item2 = topPanel.GetItem(29);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_0096:
				val.GetResult().BindOnClicked(topPanel.OnClickSettingButton);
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
	private struct _003CNewMiniMapView_003Ed__119 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<MiniMapView?> _003C_003Eu__1;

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
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<MiniMapView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(0);
					val = topPanel.NewStaticChildViewAsync<MiniMapView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MiniMapView>, _003CNewMiniMapView_003Ed__119>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MiniMapView result = val.GetResult();
				topPanel.MiniMapView = result;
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
	private struct _003CNewMoraleBuffInfo_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<MoraleBuffBattleView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<MoraleBuffBattleView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(33);
					val = topPanel.NewDynamicChildViewAsync<MoraleBuffBattleView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MoraleBuffBattleView>, _003CNewMoraleBuffInfo_003Ed__122>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MoraleBuffBattleView result = val.GetResult();
				topPanel.MoraleBuffView = result;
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
	private struct _003CNewMoraleExpView_003Ed__158 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<MoraleExpView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<MoraleExpView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(32);
					val = topPanel.NewDynamicChildViewByResourceId<MoraleExpView>(item, "UiItem_Morale").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MoraleExpView>, _003CNewMoraleExpView_003Ed__158>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MoraleExpView result = val.GetResult();
				topPanel.MoraleExpView = result;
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
	private struct _003CNewMoraleSumButton_003Ed__149 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(34);
					val = topPanel.NewBattleEntranceButton(item, ERedDotName.Morale).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewMoraleSumButton_003Ed__149>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				result.BindOnClicked(topPanel.OnClickedMoraleSumButton);
				result.SetGetOtherHideCallCall(topPanel.MoraleSumButtonHide);
				result.SetOtherHide(topPanel.MoraleSumButtonHide());
				topPanel.MoraleBuffSumButton = result;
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
	private struct _003CNewMowingRiskInfo_003Ed__125 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<MowingRiskInBattleView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<MowingRiskInBattleView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(21);
					val = topPanel.NewDynamicChildViewAsync<MowingRiskInBattleView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MowingRiskInBattleView>, _003CNewMowingRiskInfo_003Ed__125>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MowingRiskInBattleView result = val.GetResult();
				topPanel.MowingRiskView = result;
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
	private struct _003CNewOnlineButton_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleOnlineButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleOnlineButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(4);
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = null,
						FunctionType = EFunctionType.Online,
						ChildType = EBattleUiChild.TopButton,
						HideInGamepad = false,
						HideByRoleConfig = true
					};
					val = topPanel.NewStaticChildViewAsync<BattleOnlineButton>(((UActorComponent)item).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleOnlineButton>, _003CNewOnlineButton_003Ed__104>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleOnlineButton result = val.GetResult();
				topPanel.OnlineButton = result;
				topPanel.ButtonList.Add(topPanel.OnlineButton);
				topPanel.OnlineButton.BindOnClicked(OnClickedOnlineButton);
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
	private struct _003CNewPassCheckButton_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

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
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(7);
					val = topPanel.NewBattleEntranceButton(item, ERedDotName.BattlePass, EFunctionType.BattlePass).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewPassCheckButton_003Ed__112>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult().BindOnClicked(topPanel.OnClickedPassCheckButton);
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
	private struct _003CNewPhoneMagButton_003Ed__108 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattlePhoneMessageButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattlePhoneMessageButton> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
				{
					UUIItem item = topPanel.GetItem(38);
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = ERedDotName.FunctionPhoneMsg,
						FunctionType = EFunctionType.PhoneMsg,
						ChildType = EBattleUiChild.TopButton,
						HideInGamepad = true,
						HideByRoleConfig = true
					};
					val = topPanel.NewStaticChildViewAsync<BattlePhoneMessageButton>(((UActorComponent)item).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattlePhoneMessageButton>, _003CNewPhoneMagButton_003Ed__108>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				}
				topPanel.GetItem(38).SetUIActive(false);
				goto end_IL_000e;
				IL_00d6:
				BattlePhoneMessageButton result = val.GetResult();
				topPanel.PhoneMsgButton = result;
				topPanel.ButtonList.Add(topPanel.PhoneMsgButton);
				topPanel.PhoneMsgButton.BindOnClicked(OnClickedPhoneMsgButton);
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
	private struct _003CNewQuestButton_003Ed__130 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleQuestButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleQuestButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(11);
					ERedDotName? redDotName = (HonamiStoryUtil.CheckInHonamiStoryAreaDungeon() ? ((ERedDotName?)null) : new ERedDotName?(ERedDotName.BattleViewQuestButton));
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = redDotName,
						FunctionType = EFunctionType.Quest,
						ChildType = EBattleUiChild.TopButton,
						HideInGamepad = false,
						HideByRoleConfig = true
					};
					val = topPanel.NewStaticChildViewAsync<BattleQuestButton>(((UActorComponent)item).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleQuestButton>, _003CNewQuestButton_003Ed__130>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleQuestButton result = val.GetResult();
				topPanel.QuestButton = result;
				topPanel.ButtonList.Add(topPanel.QuestButton);
				topPanel.QuestButton.BindOnClicked(topPanel.OnClickedQuestButton);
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
	private struct _003CNewRecallQuestItems_003Ed__172 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				if (RecallQuestModel.Instance.IsInRecallInstance() && topPanel.RecallTopPanel == null)
				{
					UUIItem item = topPanel.GetItem(40);
					topPanel.RecallTopPanel = new RecallTopPanel();
					UniTask val2 = topPanel.RecallTopPanel.NewByRootActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewRecallQuestItems_003Ed__172>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				goto end_IL_000e;
				IL_009f:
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
	private struct _003CNewResDownLoadItemTopPanel_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<ResDownLoadTopPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<ResDownLoadTopPanel> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(30);
					val = topPanel.NewDynamicChildViewByResourceId<ResDownLoadTopPanel>(item, "BtnDownload").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ResDownLoadTopPanel>, _003CNewResDownLoadItemTopPanel_003Ed__124>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ResDownLoadTopPanel result = val.GetResult();
				topPanel.ResDownLoadItemTopPanel = result;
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
	private struct _003CNewResonanceButton_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceRoleButton> _003C_003Eu__1;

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
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceRoleButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(8);
					val = topPanel.NewEntranceRoleButton(item, ERedDotName.FunctionRole, EFunctionType.Role, hideInGamepad: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceRoleButton>, _003CNewResonanceButton_003Ed__115>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult().BindOnClicked(topPanel.OnClickedRoleButton);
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
	private struct _003CNewRewardList_003Ed__155 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<RewardListView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<RewardListView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(24);
					val = topPanel.NewDynamicChildViewByResourceId<RewardListView>(item, "UiItem_RewardList").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RewardListView>, _003CNewRewardList_003Ed__155>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RewardListView result = val.GetResult();
				topPanel.RewardListView = result;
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
	private struct _003CNewRogueInfoButton_003Ed__135 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(13);
					val = topPanel.NewBattleEntranceButton(item).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewRogueInfoButton_003Ed__135>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				topPanel.RogueInfoButton = result;
				topPanel.RogueInfoButton.BindOnClicked(topPanel.OnClickedRogueInfoButton);
				topPanel.RogueInfoButton.SetGetOtherHideCallCall(topPanel.RogueInfoButtonVisible);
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
	private struct _003CNewSettingButton_003Ed__138 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(19);
					val = topPanel.NewBattleEntranceButton(item).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewSettingButton_003Ed__138>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleEntranceButton result = val.GetResult();
				topPanel.SettingButton = result;
				topPanel.SettingButton.BindOnClicked(topPanel.OnClickSettingButton);
				topPanel.SettingButton.SetGetOtherHideCallCall(topPanel.SettingButtonVisible);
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
	private struct _003CNewShipTowerBuffInfo_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<ShipTowerBuffBattleView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<ShipTowerBuffBattleView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(27);
					val = topPanel.NewDynamicChildViewAsync<ShipTowerBuffBattleView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ShipTowerBuffBattleView>, _003CNewShipTowerBuffInfo_003Ed__121>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ShipTowerBuffBattleView result = val.GetResult();
				topPanel.ShipTowerBuffView = result;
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
	private struct _003CNewShopButton_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				}
				if (BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
				{
					Log.Instance.Info((ELogModule)192, (ELogAuthor)5, "初始化IOS 商店按钮", default(ReadOnlySpan<(string, object)>));
					UUIItem item = topPanel.GetItem(5);
					val = topPanel.NewBattleEntranceButton(item, ERedDotName.FunctionPayShop, EFunctionType.Shop, hideInGamepad: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewShopButton_003Ed__110>(ref val, ref this);
						return;
					}
					goto IL_00b6;
				}
				topPanel.GetItem(5).SetUIActive(false);
				goto end_IL_000e;
				IL_00b6:
				val.GetResult().BindOnClicked(topPanel.OnClickedShopButton);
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
	private struct _003CNewSilentAreaInfo_003Ed__120 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<SilentAreaView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<SilentAreaView> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(15);
					val = topPanel.NewDynamicChildViewAsync<SilentAreaView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SilentAreaView>, _003CNewSilentAreaInfo_003Ed__120>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SilentAreaView result = val.GetResult();
				topPanel.SilentAreaView = result;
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
	private struct _003CNewTowerGuideButton_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<BattleTowerButton?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleTowerButton> val;
				if (num != 0)
				{
					UUIItem item = topPanel.GetItem(16);
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = null,
						FunctionType = null,
						ChildType = EBattleUiChild.TopButton,
						HideInGamepad = false,
						HideByRoleConfig = true
					};
					val = topPanel.NewStaticChildViewAsync<BattleTowerButton>(((UActorComponent)item).GetOwner(), param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleTowerButton>, _003CNewTowerGuideButton_003Ed__126>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleTowerButton result = val.GetResult();
				topPanel.TowerGuideButton = result;
				topPanel.TowerGuideButton.BindOnClicked(OnClickedTowerGuideButton);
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
	private struct _003CNewWavePlateTip_003Ed__152 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<TopPanelWavePlateTip?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<TopPanelWavePlateTip> val;
				if (num != 0)
				{
					val = topPanel.NewStaticChildViewAsync<TopPanelWavePlateTip>(((UActorComponent)topPanel.GetItem(23)).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TopPanelWavePlateTip>, _003CNewWavePlateTip_003Ed__152>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TopPanelWavePlateTip result = val.GetResult();
				topPanel.WavePlateTip = result;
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
	private struct _003CNewWavePlateTipGamepad_003Ed__153 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		private Awaiter<TopPanelWavePlateTip?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter<TopPanelWavePlateTip> val;
				if (num != 0)
				{
					val = topPanel.NewStaticChildViewAsync<TopPanelWavePlateTip>(((UActorComponent)topPanel.GetItem(43)).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TopPanelWavePlateTip>, _003CNewWavePlateTipGamepad_003Ed__153>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TopPanelWavePlateTip result = val.GetResult();
				topPanel.WavePlateTipGamePad = result;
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
	private static readonly Stat BattleViewTickStatsObject = Stat.Create("[BattleView]TopPanelTick", "", "");

	[StaticVariableRuleIgnore]
	private static readonly EBattleUiChild[] BattleUiChildren = new EBattleUiChild[4]
	{
		EBattleUiChild.MiniMap,
		EBattleUiChild.TopButton,
		EBattleUiChild.HomeButton,
		EBattleUiChild.ExitButton
	};

	private MiniMapView? MiniMapView;

	private List<BattleEntranceButton>? ButtonList;

	private BattleEntranceButton? ExitButton;

	private BattleEntranceButton? HomeButton;

	private BattleEntranceButton? ActivityButton;

	private BattleEntranceButton? DirectTrainProButton;

	private BattleEntranceButton? MoraleBuffSumButton;

	private BattleOnlineButton? OnlineButton;

	private BattlePhoneMessageButton? PhoneMsgButton;

	private BattleQuestButton? QuestButton;

	private BattleDungeonGuideButton? DungeonGuideButton;

	private BattleEntranceButton? RogueInfoButton;

	private BattleFormationButton? FightTeamButton;

	private SilentAreaView? SilentAreaView;

	private ShipTowerBuffBattleView? ShipTowerBuffView;

	private MoraleBuffBattleView? MoraleBuffView;

	private MowingRiskInBattleView? MowingRiskView;

	private BabelTowerBattleTopPanel? BabelTowerBattleTopPanel;

	private ResDownLoadTopPanel? ResDownLoadItemTopPanel;

	private BattleTowerButton? TowerGuideButton;

	private BattleEntranceButton? SettingButton;

	private TopPanelWavePlateTip? WavePlateTip;

	private TopPanelWavePlateTip? WavePlateTipGamePad;

	private AlertAreaInfoView? AlertAreaInfoView;

	private RewardListView? RewardListView;

	private GamepadTopPanel? GamepadTopPanel;

	private CommonTopButtonPanel? HonamiStoryBagButton;

	private BattleHonamiStoryLeaveButton? HonamiStoryLeaveButton;

	private BattleHonamiStoryMapLevelView? HonamiStoryMapLevelView;

	private BattleHonamiStoryPlayerStateView? HonamiStoryPlayerStateView;

	private BattleFishingView? FishingView;

	private MoraleExpView? MoraleExpView;

	private FlagChallengeExpView? FlagChallengeExpView;

	private CommonTopButtonPanel? FlagChallengeLevelButton;

	private CommonTopButtonPanel? FlagChallengeBuffButton;

	private CommonTopButtonPanel? FlagChallengePauseButton;

	private BossPilingTopItem? BossPilingTopItem;

	private RecallTopPanel? RecallTopPanel;

	private BattleEntranceButton? InventoryButton;

	private BattleTopPanelHookCenter? UiHookCenter;

	private bool IsGamepad;

	private bool IsGamepadPanelCreated;

	private UniTaskCompletionSource? GamepadPanelCreatePromise;

	protected override void OnRegisterComponent()
	{
		int num = 38;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((41, typeof(UUIItem)));
			ComponentRegisterInfos.Add((42, typeof(UUIItem)));
			ComponentRegisterInfos.Add((43, typeof(UUIItem)));
		}
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (18, new Action<EToggleState>(OnClickIosVoiceToggle));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__48))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnSeamlessTravelFinish()
	{
		MiniMapView.RefreshMiniMap();
		RefreshAllButtonVisible();
		RewardListView?.CollapseToDefault();
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Default, BattleUiChildren, bVisible: true);
		MiniMapView.ShowBattleVisibleChildView();
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.ShowBattleVisibleChildView();
		}
		SilentAreaView.ShowBattleVisibleChildView();
		TowerGuideButton.ShowBattleVisibleChildView();
		ShipTowerBuffView.ShowBattleVisibleChildView();
		MoraleBuffView.ShowBattleVisibleChildView();
		MowingRiskView.ShowBattleVisibleChildView();
		BabelTowerBattleTopPanel.ShowBattleVisibleChildView();
		ResDownLoadItemTopPanel.ShowBattleVisibleChildView();
		AlertAreaInfoView.ShowBattleVisibleChildView();
		RewardListView?.ShowBattleVisibleChildView();
		WavePlateTip.ShowBattleVisibleChildView();
		FishingView.ShowBattleVisibleChildView();
		MoraleExpView.ShowBattleVisibleChildView();
		FlagChallengeExpView?.ShowBattleVisibleChildView();
		HonamiStoryMapLevelView?.ShowBattleVisibleChildView();
		HonamiStoryPlayerStateView?.ShowBattleVisibleChildView();
		BossPilingTopItem?.ShowBattleVisibleChildView();
		RecallTopPanel?.ShowBattleVisibleChildView();
		if (IsGamepad && !OnlineButton.GetActive())
		{
			OnlineButton.RefreshButtonState();
		}
		UiHookCenter?.OnShow(this);
	}

	protected override void OnHideBattleChildViewPanel()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Default, BattleUiChildren, bVisible: false);
		MiniMapView.HideBattleVisibleChildView();
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.HideBattleVisibleChildView();
		}
		SilentAreaView.HideBattleVisibleChildView();
		ShipTowerBuffView.HideBattleVisibleChildView();
		MoraleBuffView.HideBattleVisibleChildView();
		MowingRiskView.HideBattleVisibleChildView();
		BabelTowerBattleTopPanel.HideBattleVisibleChildView();
		ResDownLoadItemTopPanel.HideBattleVisibleChildView();
		WavePlateTip.HideBattleVisibleChildView();
		AlertAreaInfoView.HideBattleVisibleChildView();
		RewardListView?.HideBattleVisibleChildView();
		FishingView.HideBattleVisibleChildView();
		MoraleExpView.HideBattleVisibleChildView();
		FlagChallengeExpView?.HideBattleVisibleChildView();
		HonamiStoryMapLevelView?.HideBattleVisibleChildView();
		HonamiStoryPlayerStateView?.HideBattleVisibleChildView();
		BossPilingTopItem?.HideBattleVisibleChildView();
		RecallTopPanel?.HideBattleVisibleChildView();
		UiHookCenter?.OnHide(this);
	}

	private void RefreshAllButtonVisible()
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		IsGamepad = Info.Instance.IsInGamepad();
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.SetGamepadHide(IsGamepad);
		}
		RefreshExitButtonVisibleState();
		RefreshActivityVisibleState();
		RefreshDirectTrainProState();
		RefreshTowerGuideVisibleState();
		RefreshShipTowerBuffVisibleState();
		RefreshMoraleBuffVisibleState();
		RefreshBabelTowerTopPanelState();
		RefreshShipTowerTopPanelState();
		RefreshRoleTowerTopPanelState();
		RefreshResDownLoadTopPanelState();
		RefreshMowingRiskVisibleState();
		RefreshBattleLinkVisibleState();
		DungeonChange();
		RefreshSilentAreaViewVisibleState();
		RefreshAreaAlertUiVisibleState();
		RefreshMoraleUiVisibleState();
		RefreshFlagChallengeUiVisibleState();
		RefreshActivityDungeonState();
		UiHookCenter?.OnRefresh(this);
		Log.Instance.Info((ELogModule)192, (ELogAuthor)28, "IOS 审核音乐Toggle", new ReadOnlySpan<(string, object)>(("BaseConfigController.GetIosAuditFirstDownloadTip()", (object)BaseConfigController.Instance.GetIosAuditFirstDownloadTip())));
		if ((int)Info.Instance.PlatformType == 1 && BaseConfigController.Instance.GetIosAuditFirstDownloadTip())
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(18);
			if (extendToggle != null)
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
			}
			UUIExtendToggle? extendToggle2 = GetExtendToggle(18);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
			Log.Instance.Info((ELogModule)192, (ELogAuthor)28, "初始化IOS 背景播放按钮", default(ReadOnlySpan<(string, object)>));
		}
		if (IsGamepad)
		{
			GetItem(41).SetUIActive(false);
			RefreshGamepad();
		}
		else if (!Info.Instance.IsInTouch())
		{
			GetItem(41).SetUIActive(true);
		}
	}

	public override void Reset()
	{
		UiHookCenter?.OnReset(this);
		MiniMapView.Reset();
		MiniMapView = null;
		ButtonList = null;
		base.Reset();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		MiniMapView.RefreshShow();
		AlertAreaInfoView?.Tick(delta);
		MoraleExpView?.Tick(delta);
		FlagChallengeExpView?.Tick(delta);
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add(EEventName.OnActivityUpdate, (Action)OnActivityUpdate);
		EventSystem.Instance.Add(EEventName.DungeonGuideChange, (Action)DungeonChange);
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add(EEventName.GmOnlyShowMiniMap, (Delegate)new Action<bool>(OnGmOnlyShowMiniMap));
		EventSystem.Instance.Add<BehaviorTreeViewShowData, ETreeTextExpressReason, bool>(EEventName.GeneralLogicTreeStartShowTrackText, OnBehaviorTreeStartShow);
		EventSystem.Instance.Add<long, ETreeTextExpressReason, bool>(EEventName.GeneralLogicTreeEndShowTrackText, OnBehaviorTreeEndShow);
		EventSystem.Instance.Add(EEventName.OnShowTowerGuideButton, (Action)OnShowTowerGuideButton);
		EventSystem.Instance.Add(EEventName.MowingRiskInBattleViewSetActive, (Delegate)new Action<bool>(MowingRiskInBattleView));
		EventSystem.Instance.Add<int, bool>(EEventName.OnUpdateAreaAlertUiVisible, RefreshAreaAlertUiVisibleState);
		EventSystem.Instance.Add(EEventName.DriveFishingShipStateChanged, (Delegate)new Action<bool>(OnDriveFishingShipStateChanged));
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackDownLoadState, (Action)ResDownLoadStateRefresh);
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)ResDownLoadStateRefresh);
		EventSystem.Instance.Add(EEventName.OnMoraleActiveChanged, (Delegate)new Action<bool>(OnMoraleActiveChanged));
		EventSystem.Instance.Add(EEventName.CharOnBuffAddShowMoraleBuffTips, (Delegate)new Action<int, GameplayCue, bool, int>(OnCharOnBuffAddShowMoraleBuffTips));
		EventSystem.Instance.Add(EEventName.OnActivityDirectTrainProSetActive, (Delegate)new Action<bool>(OnActivityDirectTrainProSetActive));
		UiHookCenter?.OnAddEventListener(this);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnActivityUpdate, (Action)OnActivityUpdate);
		EventSystem.Instance.Remove(EEventName.DungeonGuideChange, (Action)DungeonChange);
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.GmOnlyShowMiniMap, (Delegate)new Action<bool>(OnGmOnlyShowMiniMap));
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeStartShowTrackText, (Delegate)new Action<BehaviorTreeViewShowData, ETreeTextExpressReason, bool>(OnBehaviorTreeStartShow));
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeEndShowTrackText, (Delegate)new Action<long, ETreeTextExpressReason, bool>(OnBehaviorTreeEndShow));
		EventSystem.Instance.Remove(EEventName.OnShowTowerGuideButton, (Action)OnShowTowerGuideButton);
		EventSystem.Instance.Remove(EEventName.MowingRiskInBattleViewSetActive, (Delegate)new Action<bool>(MowingRiskInBattleView));
		EventSystem.Instance.Remove(EEventName.OnUpdateAreaAlertUiVisible, (Delegate)new _003C_003Ef__AnonymousDelegate4<int, bool>(RefreshAreaAlertUiVisibleState));
		EventSystem.Instance.Remove(EEventName.DriveFishingShipStateChanged, (Delegate)new Action<bool>(OnDriveFishingShipStateChanged));
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackDownLoadState, (Action)ResDownLoadStateRefresh);
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)ResDownLoadStateRefresh);
		EventSystem.Instance.Remove(EEventName.OnMoraleActiveChanged, (Delegate)new Action<bool>(OnMoraleActiveChanged));
		EventSystem.Instance.Remove(EEventName.CharOnBuffAddShowMoraleBuffTips, (Delegate)new Action<int, GameplayCue, bool, int>(OnCharOnBuffAddShowMoraleBuffTips));
		EventSystem.Instance.Remove(EEventName.OnActivityDirectTrainProSetActive, (Delegate)new Action<bool>(OnActivityDirectTrainProSetActive));
		UiHookCenter?.OnRemoveEventListener(this);
	}

	private void OnBehaviorTreeStartShow(BehaviorTreeViewShowData showBridge, ETreeTextExpressReason eTreeTextExpressReason, bool arg3)
	{
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(showBridge.Id);
		if (behaviorTree != null && behaviorTree.GetSilentAreaShowInfo() != null)
		{
			SilentAreaView.StartShow(showBridge.Id, behaviorTree);
			RewardListView?.SetSilentAreaHide(hide: true);
		}
	}

	private void OnBehaviorTreeEndShow(long treeIncId, ETreeTextExpressReason _1, bool _2)
	{
		SilentAreaView? silentAreaView = SilentAreaView;
		if (silentAreaView != null && silentAreaView.Id == treeIncId)
		{
			SilentAreaView.EndShow();
			RewardListView?.SetSilentAreaHide(hide: false);
		}
	}

	private void RefreshSilentAreaViewVisibleState()
	{
		BaseBehaviorTree treeHandle = BattleUiModel.Instance.TreeHandle;
		long? treeIncIdHandle = BattleUiModel.Instance.TreeIncIdHandle;
		if (treeHandle == null || !treeIncIdHandle.HasValue)
		{
			SilentAreaView.EndShow();
			RewardListView?.SetSilentAreaHide(hide: false);
		}
		else
		{
			SilentAreaView.StartShow(treeIncIdHandle.Value, treeHandle);
			RewardListView?.SetSilentAreaHide(hide: true);
		}
	}

	private void OnShowTowerGuideButton()
	{
		TowerGuideButton?.SetOtherHide(isHide: false);
		SilentAreaView.EndShow();
		RewardListView?.SetSilentAreaHide(hide: false);
	}

	private void MowingRiskInBattleView(bool active)
	{
		MowingRiskView?.CustomSetActive(active);
		if (active)
		{
			IMowingRiskInBattleRootData data = MowingRiskModel.Instance.BuildInBattleRootData();
			MowingRiskView?.RefreshByCustomData(data);
		}
	}

	private void OnGmOnlyShowMiniMap(bool bVisible)
	{
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.SetGmHide(!bVisible);
		}
		ExitButton.SetGmHide(!bVisible);
		ActivityButton.SetGmHide(!bVisible);
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		IsGamepad = Info.Instance.IsInGamepad();
		if (MiniMapView != null)
		{
			MiniMapView.RefreshOnPlatformChanged();
		}
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.SetGamepadHide(IsGamepad);
		}
		OnlineButton.RefreshButtonState();
		if (IsGamepad)
		{
			GetItem(41).SetUIActive(false);
			RefreshGamepad();
		}
		else if (!Info.Instance.IsInTouch())
		{
			GetItem(41).SetUIActive(true);
		}
	}

	private void RefreshGamepad()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(EnsureGamepadPanelCreatedAsync(), (Action)(() =>
		{
			if (!IsDestroyOrDestroying)
			{
				GamepadTopPanel?.ShowBattleVisibleChildView();
				WavePlateTipGamePad?.ShowBattleVisibleChildView();
			}
		})));
	}

	[AsyncStateMachine(typeof(_003CCreateGamepadPanel_003Ed__65))]
	private UniTask CreateGamepadPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGamepadPanel_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGamepadPanel_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateGamepadPanelInner_003Ed__66))]
	private UniTask CreateGamepadPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGamepadPanelInner_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGamepadPanelInner_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureGamepadPanelCreatedAsync_003Ed__67))]
	private UniTask EnsureGamepadPanelCreatedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureGamepadPanelCreatedAsync_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureGamepadPanelCreatedAsync_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetEntitySequenceButtonRootAsync_003Ed__68))]
	public UniTask<UUIItem?> GetEntitySequenceButtonRootAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetEntitySequenceButtonRootAsync_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UUIItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetEntitySequenceButtonRootAsync_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnActivityUpdate()
	{
		RefreshActivityVisibleState();
		RefreshActivityDungeonState();
	}

	private bool CheckIsInRogue()
	{
		if (!RoguelikeModel.Instance.CheckInRoguelike() && !WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			return MapRogueController.Instance.CheckInMapRogueInstance();
		}
		return true;
	}

	private bool CheckIsBossPiling()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int num;
		if (!instanceDungeon.HasValue)
		{
			num = -1;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.InstSubType;
		}
		return num == 55;
	}

	private void DungeonChange()
	{
		bool haveGuide = InstanceDungeonGuideModel.Instance.GetHaveGuide();
		if (haveGuide)
		{
			QuestButton.SetOtherHide(isHide: true);
			DungeonGuideButton.SetOtherHide(isHide: false);
		}
		else
		{
			QuestButton.SetOtherHide(isHide: false);
			DungeonGuideButton.SetOtherHide(isHide: true);
		}
		bool flag = CheckIsInRogue();
		if (flag)
		{
			QuestButton.SetOtherHide(isHide: true);
			DungeonGuideButton.SetOtherHide(isHide: true);
		}
		if (BattleLinkModel.Instance.CheckInDreamLink())
		{
			QuestButton.SetOtherHide(isHide: true);
		}
		if (ShipTowerModel.Instance.CheckInBattleShipTower())
		{
			QuestButton.SetOtherHide(isHide: true);
		}
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			QuestButton.SetOtherHide(isHide: true);
		}
		if (CheckIsBossPiling())
		{
			QuestButton.SetOtherHide(isHide: true);
			DungeonGuideButton.SetOtherHide(isHide: true);
		}
		BattleUiModel.Instance.EnvironmentKeyData.SetEnvironmentKeyVisible(EEnvironmentKey.DungeonGuide, haveGuide && !flag);
	}

	private void OnChangeRole(int i, int i1)
	{
		OnlineButton.RefreshButtonState();
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.SetFunctionOpen(functionType, isOpen);
		}
	}

	private void RefreshExitButtonVisibleState()
	{
		if (!GameModeController.Instance.IsInInstance())
		{
			ExitButton.SetOtherHide(isHide: true);
		}
		else
		{
			ExitButton.SetOtherHide(isHide: false);
		}
	}

	private void RefreshActivityVisibleState()
	{
		if (CheckIsInRogue())
		{
			ActivityButton.SetOtherHide(isHide: true);
		}
		else if (BattleLinkModel.Instance.CheckInDreamLink())
		{
			ActivityButton.SetOtherHide(isHide: true);
		}
		else
		{
			ActivityButton.SetOtherHide(GetActivityOtherHide());
		}
	}

	private void RefreshDirectTrainProState()
	{
		DirectTrainProButton?.SetOtherHide(!ActivityDirectTrainHelper.IsProOpen || !ActivityDirectTrainHelper.IsInValidInstance);
	}

	private void RefreshTowerGuideVisibleState()
	{
		TowerGuideButton.SetOtherHide(!TowerModel.Instance.CheckInTower());
	}

	private void RefreshShipTowerBuffVisibleState()
	{
		bool flag = ShipTowerModel.Instance.CheckInBattleShipTower();
		bool flag2 = ShipTowerModel.Instance.CheckIsScoreBattle();
		if (flag && !flag2)
		{
			ShipTowerBuffView?.StartShow();
		}
		else
		{
			ShipTowerBuffView?.EndShow();
		}
	}

	private void RefreshMoraleBuffVisibleState()
	{
		if (MoraleModel.Instance.GetBattleIsShowBuff())
		{
			MoraleBuffView?.StartShow();
		}
		else
		{
			MoraleBuffView?.EndShow();
		}
	}

	private void RefreshBabelTowerTopPanelState()
	{
		if (BabelTowerModel.Instance.CheckInBattleBabelTower())
		{
			BabelTowerBattleTopPanel?.StartShow();
		}
		else
		{
			BabelTowerBattleTopPanel?.EndShow();
		}
	}

	private void RefreshShipTowerTopPanelState()
	{
		bool flag = ShipTowerModel.Instance.CheckInBattleShipTower();
		bool flag2 = ShipTowerModel.Instance.CheckIsScoreBattle();
		bool shipTowerVisible = !flag || !flag2;
		MiniMapView.SetShipTowerVisible(shipTowerVisible);
	}

	private void RefreshRoleTowerTopPanelState()
	{
		bool flag = RoleTowerModel.Instance.IsInRoleTowerDungeon();
		MiniMapView.SetRoleTowerVisible(!flag);
		UUIItem? item = GetItem(36);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		GamepadTopPanel?.RefreshRoleTowerVisible();
		if (flag)
		{
			ButtonList.ForEach((BattleEntranceButton button) =>
			{
				button.SetOtherHide(isHide: true);
			});
		}
	}

	private void RefreshResDownLoadTopPanelState()
	{
		if (SubPackageDownLoadModel.Instance.NeedShowBattleViewButton())
		{
			ResDownLoadItemTopPanel?.StartShow();
		}
		else
		{
			ResDownLoadItemTopPanel?.EndShow();
		}
	}

	private void RefreshMowingRiskVisibleState()
	{
		bool active = ActivityMowingRiskController.Instance.CheckInInstanceDungeon();
		MowingRiskInBattleView(active);
	}

	private void RefreshBattleLinkVisibleState()
	{
		bool flag = BattleLinkModel.Instance.CheckInDreamLink();
		if (flag)
		{
			ButtonList.ForEach((BattleEntranceButton button) =>
			{
				button.SetOtherHide(isHide: true);
			});
			ExitButton.SetOtherHide(isHide: false);
		}
		MiniMapView.SetBattleLinkVisible(!flag);
	}

	private void RefreshActivityDungeonState()
	{
		bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		bool isInFlagChallengeDungeon = FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon;
		if (flag)
		{
			RefreshHonamiStoryButtonVisibleState();
		}
		else if (isInFlagChallengeDungeon)
		{
			RefreshFlagChallengeButtonVisibleState();
		}
		else if (CheckIsBossPiling())
		{
			RefreshBossPilingTopState();
		}
		else if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			RefreshRecallQuestButtonVisibleState();
		}
		else
		{
			RefreshRogueInfoButtonVisibleState();
		}
		UiHookCenter?.OnRefresh(this);
	}

	private void RefreshHonamiStoryButtonVisibleState()
	{
		ButtonList.ForEach((BattleEntranceButton button) =>
		{
			button.SetOtherHide(isHide: true);
		});
		HonamiStoryBagButton?.SetOtherHide(isHide: false);
		SettingButton.SetOtherHide(isHide: false);
		QuestButton.SetOtherHide(isHide: false);
		if (HonamiStoryUtil.CheckInHonamiStoryMainDungeon())
		{
			ExitButton.SetOtherHide(isHide: false);
			return;
		}
		HonamiStoryLeaveButton?.SetOtherHide(isHide: false);
		ResDownLoadItemTopPanel?.EndShow();
		ResDownLoadItemTopPanel?.SetOtherHide(isHide: true);
	}

	private void RefreshFlagChallengeButtonVisibleState()
	{
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.SetOtherHide(isHide: true);
		}
		QuestButton.SetOtherHide(isHide: true);
		FlagChallengeLevelButton?.SetOtherHide(isHide: false);
		FlagChallengeBuffButton?.SetOtherHide(isHide: false);
		FlagChallengePauseButton?.SetOtherHide(isHide: false);
	}

	private void RefreshRogueInfoButtonVisibleState()
	{
		bool flag = CheckIsInRogue();
		bool flag2 = flag || BabelTowerModel.Instance.CheckInBattleBabelTower();
		if (flag2)
		{
			ButtonList.ForEach((BattleEntranceButton button) =>
			{
				button.SetOtherHide(isHide: true);
			});
			ExitButton.SetOtherHide(isHide: false);
		}
		MiniMapView.SetRoguelikeVisible(!flag2);
		RogueInfoButton.SetOtherHide(!flag);
		SettingButton.SetOtherHide(!flag);
	}

	private void RefreshRecallQuestButtonVisibleState()
	{
		ButtonList.ForEach((BattleEntranceButton button) =>
		{
			button.SetOtherHide(isHide: true);
		});
		ExitButton?.SetOtherHide(isHide: false);
		HomeButton?.SetOtherHide(isHide: false);
		FightTeamButton?.SetOtherHide(isHide: false);
		QuestButton?.SetOtherHide(isHide: false);
		InventoryButton?.SetOtherHide(isHide: false);
		RecallTopPanel?.SetVisible(0, bVisible: true);
		RecallTopPanel?.ShowBattleVisibleChildView(checkVisible: true);
	}

	private void RefreshAreaAlertUiVisibleState(int _1 = 0, bool _2 = false)
	{
		int? alertUiVisibleAreaId = AlertAreaModel.Instance.GetAlertUiVisibleAreaId();
		if (!alertUiVisibleAreaId.HasValue)
		{
			AlertAreaInfoView?.EndShow();
		}
		else
		{
			AlertAreaInfoView?.StartShow(alertUiVisibleAreaId.Value);
		}
	}

	private void RefreshMoraleUiVisibleState()
	{
		if (MoraleBattleModel.Instance.IsMoraleActive())
		{
			MoraleExpView?.StartShow();
		}
		else
		{
			MoraleExpView?.EndShow();
		}
	}

	private void OnMoraleActiveChanged(bool active)
	{
		RefreshMoraleUiVisibleState();
		RefreshMoraleBuffVisibleState();
		MoraleBuffSumButton?.SetOtherHide(!active);
		BattleUiModel.Instance.EnvironmentKeyData?.SetEnvironmentKeyVisible(EEnvironmentKey.MoraleAreaSum, active);
	}

	private void OnCharOnBuffAddShowMoraleBuffTips(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		if (cue.Parameters(0) == "1")
		{
			int num = int.Parse(cue.Parameters(1));
			if (MoraleModel.Instance.GamePlayFinishTeamBuffId == num)
			{
				RefreshMoraleBuffVisibleState();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CNewHomeButton_003Ed__96))]
	private UniTask NewHomeButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewHomeButton_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewHomeButton_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedHomeButton()
	{
		if (!RecallQuestModel.Instance.IsInRecallInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.FunctionView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.RecallFunctionView);
		}
	}

	[AsyncStateMachine(typeof(_003CNewGachaButton_003Ed__98))]
	private UniTask NewGachaButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewGachaButton_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewGachaButton_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedGachaButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Gacha);
	}

	[AsyncStateMachine(typeof(_003CNewExitButton_003Ed__100))]
	private UniTask NewExitButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewExitButton_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewExitButton_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewActivityButton_003Ed__101))]
	private UniTask NewActivityButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewActivityButton_003Ed__101 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewActivityButton_003Ed__101>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool GetActivityOtherHide()
	{
		if (RoleTowerModel.Instance.IsInRoleTowerDungeon())
		{
			return true;
		}
		return !ActivityModel.Instance.GetIfShowActivity();
	}

	private void OnClickedExitButton()
	{
		InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton();
	}

	[AsyncStateMachine(typeof(_003CNewOnlineButton_003Ed__104))]
	private UniTask NewOnlineButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewOnlineButton_003Ed__104 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewOnlineButton_003Ed__104>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void OnClickedOnlineButton()
	{
		bool isMulti = GameModeModel.Instance.IsMulti;
		bool flag = OnlineModel.Instance.IsOnlineDisabled();
		if (!isMulti & flag)
		{
			OnlineController.Instance.ShowTipsWhenOnlineDisabled();
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.OnlineWorldHallView);
		}
	}

	[AsyncStateMachine(typeof(_003CNewInventoryButton_003Ed__106))]
	private UniTask NewInventoryButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewInventoryButton_003Ed__106 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewInventoryButton_003Ed__106>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedInventoryButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Bag);
	}

	[AsyncStateMachine(typeof(_003CNewPhoneMagButton_003Ed__108))]
	private UniTask NewPhoneMagButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewPhoneMagButton_003Ed__108 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewPhoneMagButton_003Ed__108>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void OnClickedPhoneMsgButton()
	{
		PhoneMsgController.Instance.OpenAndJumpShowTipShortMessage(EPhoneMsgOpenWay.HUD, EPhoneMsgViewType.Big);
	}

	[AsyncStateMachine(typeof(_003CNewShopButton_003Ed__110))]
	private UniTask NewShopButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewShopButton_003Ed__110 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewShopButton_003Ed__110>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedShopButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Shop);
	}

	[AsyncStateMachine(typeof(_003CNewPassCheckButton_003Ed__112))]
	private UniTask NewPassCheckButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewPassCheckButton_003Ed__112 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewPassCheckButton_003Ed__112>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedPassCheckButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.BattlePass);
	}

	private void OnClickedActivityButton()
	{
		ActivityController.Instance.OpenActivityById(0, EActivityViewOpenType.BattleView);
	}

	[AsyncStateMachine(typeof(_003CNewResonanceButton_003Ed__115))]
	private UniTask NewResonanceButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewResonanceButton_003Ed__115 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewResonanceButton_003Ed__115>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedRoleButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Role);
	}

	[AsyncStateMachine(typeof(_003CNewHelpButton_003Ed__117))]
	private UniTask NewHelpButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewHelpButton_003Ed__117 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewHelpButton_003Ed__117>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedHelpButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.AdventureGuide);
	}

	[AsyncStateMachine(typeof(_003CNewMiniMapView_003Ed__119))]
	private UniTask NewMiniMapView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMiniMapView_003Ed__119 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMiniMapView_003Ed__119>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSilentAreaInfo_003Ed__120))]
	private UniTask NewSilentAreaInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSilentAreaInfo_003Ed__120 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSilentAreaInfo_003Ed__120>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewShipTowerBuffInfo_003Ed__121))]
	private UniTask NewShipTowerBuffInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewShipTowerBuffInfo_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewShipTowerBuffInfo_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewMoraleBuffInfo_003Ed__122))]
	private UniTask NewMoraleBuffInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMoraleBuffInfo_003Ed__122 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMoraleBuffInfo_003Ed__122>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBabelTowerBattleTopPanel_003Ed__123))]
	private UniTask NewBabelTowerBattleTopPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBabelTowerBattleTopPanel_003Ed__123 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBabelTowerBattleTopPanel_003Ed__123>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewResDownLoadItemTopPanel_003Ed__124))]
	private UniTask NewResDownLoadItemTopPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewResDownLoadItemTopPanel_003Ed__124 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewResDownLoadItemTopPanel_003Ed__124>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewMowingRiskInfo_003Ed__125))]
	private UniTask NewMowingRiskInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMowingRiskInfo_003Ed__125 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMowingRiskInfo_003Ed__125>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewTowerGuideButton_003Ed__126))]
	private UniTask NewTowerGuideButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewTowerGuideButton_003Ed__126 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewTowerGuideButton_003Ed__126>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewEntranceRoleButton_003Ed__127))]
	private UniTask<BattleEntranceRoleButton> NewEntranceRoleButton(UUIItem uiItem, ERedDotName? redDotName = null, EFunctionType? functionType = null, bool hideInGamepad = false, bool hideByRoleConfig = true, EBattleUiChild childType = EBattleUiChild.TopButton)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CNewEntranceRoleButton_003Ed__127 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleEntranceRoleButton>.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.redDotName = redDotName;
		obj.functionType = functionType;
		obj.hideInGamepad = hideInGamepad;
		obj.hideByRoleConfig = hideByRoleConfig;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewEntranceRoleButton_003Ed__127>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBattleEntranceButton_003Ed__128))]
	private UniTask<BattleEntranceButton> NewBattleEntranceButton(UUIItem uiItem, ERedDotName? redDotName = null, EFunctionType? functionType = null, bool hideInGamepad = false, bool hideByRoleConfig = true, EBattleUiChild childType = EBattleUiChild.TopButton)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleEntranceButton_003Ed__128 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleEntranceButton>.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.redDotName = redDotName;
		obj.functionType = functionType;
		obj.hideInGamepad = hideInGamepad;
		obj.hideByRoleConfig = hideByRoleConfig;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBattleEntranceButton_003Ed__128>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewCommonTopButton_003Ed__129))]
	private UniTask<CommonTopButtonPanel> NewCommonTopButton(UUIItem parent, string? iconPath = null, ERedDotName? redDotName = null, EFunctionType? functionType = null, bool hideInGamepad = false, bool hideByRoleConfig = true, EBattleUiChild childType = EBattleUiChild.TopButton)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CNewCommonTopButton_003Ed__129 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<CommonTopButtonPanel>.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj.iconPath = iconPath;
		obj.redDotName = redDotName;
		obj.functionType = functionType;
		obj.hideInGamepad = hideInGamepad;
		obj.hideByRoleConfig = hideByRoleConfig;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewCommonTopButton_003Ed__129>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewQuestButton_003Ed__130))]
	private UniTask NewQuestButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewQuestButton_003Ed__130 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewQuestButton_003Ed__130>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedQuestButton()
	{
		if (HonamiStoryUtil.CheckInHonamiStoryAreaDungeon())
		{
			UiManager.Instance.OpenView(EUiViewName.HonamiStoryQuestView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView);
		}
	}

	[AsyncStateMachine(typeof(_003CNewDungeonGuideButton_003Ed__132))]
	private UniTask NewDungeonGuideButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDungeonGuideButton_003Ed__132 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDungeonGuideButton_003Ed__132>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void OnClickedDungeonGuideButton()
	{
		InstanceDungeonGuideController.StartReplayGuide();
	}

	private static void OnClickedTowerGuideButton()
	{
		TowerController.Instance.OpenTowerGuide();
	}

	[AsyncStateMachine(typeof(_003CNewRogueInfoButton_003Ed__135))]
	private UniTask NewRogueInfoButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRogueInfoButton_003Ed__135 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRogueInfoButton_003Ed__135>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedRogueInfoButton()
	{
		if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			UiManager.Instance.OpenView(EUiViewName.WeeklyRogueInfo);
		}
		else if (MapRogueController.Instance.CheckInMapRogueInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.RogueBattleSummary);
		}
		else
		{
			RoguelikeController.Instance.OpenRogueInfoView();
		}
	}

	private bool RogueInfoButtonVisible()
	{
		if (!RoguelikeModel.Instance.CheckInRoguelike())
		{
			return WeeklyRogueModel.Instance.CheckIsInWeeklyRogue();
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CNewSettingButton_003Ed__138))]
	private UniTask NewSettingButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSettingButton_003Ed__138 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSettingButton_003Ed__138>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickSettingButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Menu);
	}

	[AsyncStateMachine(typeof(_003CNewIosSettingButton_003Ed__140))]
	private UniTask NewIosSettingButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewIosSettingButton_003Ed__140 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewIosSettingButton_003Ed__140>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool SettingButtonVisible()
	{
		if (RoguelikeModel.Instance.CheckInRoguelike())
		{
			return !WeeklyRogueModel.Instance.CheckIsInWeeklyRogue();
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CNewFightTeamButton_003Ed__142))]
	private UniTask NewFightTeamButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFightTeamButton_003Ed__142 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFightTeamButton_003Ed__142>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedFightTeamButton()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.FormatTeam);
	}

	private void OnClickIosVoiceToggle(EToggleState _)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		EToggleState toggleState = GetExtendToggle(18).ToggleState;
		Log.Instance.Info((ELogModule)192, (ELogAuthor)28, "当前背景播放音乐按钮 ToggleState", new ReadOnlySpan<(string, object)>(("currentToggleState", (object)toggleState)));
		if ((int)toggleState == 0)
		{
			Log.Instance.Info((ELogModule)192, (ELogAuthor)28, "停止背景音乐", default(ReadOnlySpan<(string, object)>));
			UKuroBgPlayerStatic.Stop();
		}
		else if ((int)toggleState == 1)
		{
			Log.Instance.Info((ELogModule)192, (ELogAuthor)28, "背景播放音乐", default(ReadOnlySpan<(string, object)>));
			UKuroBgPlayerStatic.Play();
		}
	}

	[AsyncStateMachine(typeof(_003CNewDirectTrainProButton_003Ed__145))]
	private UniTask NewDirectTrainProButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDirectTrainProButton_003Ed__145 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDirectTrainProButton_003Ed__145>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedDirectTrainProButton()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ActivityDirectTrainHelper.TryOpenPro(isByTask: false));
	}

	private bool DirectTrainProButtonHide()
	{
		if (ActivityDirectTrainHelper.IsProOpen)
		{
			return !ActivityDirectTrainHelper.IsInValidInstance;
		}
		return true;
	}

	private void OnActivityDirectTrainProSetActive(bool active)
	{
		DirectTrainProButton?.SetOtherHide(!active);
	}

	[AsyncStateMachine(typeof(_003CNewMoraleSumButton_003Ed__149))]
	private UniTask NewMoraleSumButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMoraleSumButton_003Ed__149 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMoraleSumButton_003Ed__149>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedMoraleSumButton()
	{
		if (MoraleModel.Instance.IsInitData)
		{
			UiManager.Instance.OpenView(EUiViewName.MoraleAreaSumView);
		}
	}

	private bool MoraleSumButtonHide()
	{
		return !MoraleBattleModel.Instance.IsMoraleActive();
	}

	[AsyncStateMachine(typeof(_003CNewWavePlateTip_003Ed__152))]
	private UniTask NewWavePlateTip()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewWavePlateTip_003Ed__152 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewWavePlateTip_003Ed__152>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewWavePlateTipGamepad_003Ed__153))]
	private UniTask NewWavePlateTipGamepad()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewWavePlateTipGamepad_003Ed__153 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewWavePlateTipGamepad_003Ed__153>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewAlertAreaInfo_003Ed__154))]
	private UniTask NewAlertAreaInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAlertAreaInfo_003Ed__154 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAlertAreaInfo_003Ed__154>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewRewardList_003Ed__155))]
	private UniTask NewRewardList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRewardList_003Ed__155 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRewardList_003Ed__155>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewGamepadTopPanel_003Ed__156))]
	private UniTask NewGamepadTopPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewGamepadTopPanel_003Ed__156 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewGamepadTopPanel_003Ed__156>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewFishingView_003Ed__157))]
	private UniTask NewFishingView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFishingView_003Ed__157 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFishingView_003Ed__157>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewMoraleExpView_003Ed__158))]
	private UniTask NewMoraleExpView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMoraleExpView_003Ed__158 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMoraleExpView_003Ed__158>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnDriveFishingShipStateChanged(bool isDriving)
	{
		FishingView?.SetDriveFishingShipVisible(isDriving);
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.Formation, !isDriving);
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.GamepadFormation, !isDriving);
	}

	private void ResDownLoadStateRefresh()
	{
		RefreshResDownLoadTopPanelState();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "MoraleExp":
		{
			UUIItem val2 = MoraleExpView?.GetGuideUiItem("0");
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		case "HonamiStoryPlayerLevel":
		{
			UUIItem val5 = HonamiStoryPlayerStateView?.GetGuideUiItem("0");
			if (val5 == null)
			{
				return null;
			}
			return new UUIItem[2] { val5, val5 };
		}
		case "HonamiStoryMapLevel":
		{
			UUIItem val7 = HonamiStoryMapLevelView?.GetGuideUiItem("0");
			UUIItem rootItem = HonamiStoryMapLevelView.GetRootItem();
			if (val7 == null)
			{
				return null;
			}
			return new UUIItem[2] { rootItem, val7 };
		}
		case "HonamiStoryLeaveBtn":
		{
			UUIItem val4 = HonamiStoryLeaveButton?.GetGuideUiItem("0");
			if (val4 == null)
			{
				return null;
			}
			return new UUIItem[2] { val4, val4 };
		}
		case "FlagChallengeBuff":
		{
			UUIItem val6 = FlagChallengeBuffButton?.GetRootItem();
			if (val6 == null)
			{
				return null;
			}
			return new UUIItem[2] { val6, val6 };
		}
		case "FlagChallengePause":
		{
			UUIItem val8 = FlagChallengeLevelButton?.GetRootItem();
			if (val8 == null)
			{
				return null;
			}
			return new UUIItem[2] { val8, val8 };
		}
		case "FlagChallengeMapBar":
		{
			UUIItem val = FlagChallengeExpView?.GetLevelBgTextureItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		case "ResDownLoadBtn":
		{
			UUIItem val3 = ResDownLoadItemTopPanel?.GetRootItem();
			if (val3 == null)
			{
				return null;
			}
			return new UUIItem[2] { val3, val3 };
		}
		default:
			return FishingView?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
	}

	[AsyncStateMachine(typeof(_003CNewHonamiStoryItems_003Ed__162))]
	private UniTask NewHonamiStoryItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewHonamiStoryItems_003Ed__162 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewHonamiStoryItems_003Ed__162>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickHonamiStoryBag()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.HonamiStoryBackpack);
	}

	private bool HonamiStoryBagHide()
	{
		return !HonamiStoryUtil.CheckInHonamiStoryDungeon();
	}

	[AsyncStateMachine(typeof(_003CNewFlagChallengeItems_003Ed__165))]
	private UniTask NewFlagChallengeItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFlagChallengeItems_003Ed__165 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFlagChallengeItems_003Ed__165>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewFlagChallengePauseButton_003Ed__166))]
	private UniTask NewFlagChallengePauseButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFlagChallengePauseButton_003Ed__166 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFlagChallengePauseButton_003Ed__166>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedFlagChallengeLevelButton()
	{
		int activityId = FlagChallengeBattleModel.Instance.ActivityId;
		int levelId = FlagChallengeBattleModel.Instance.LevelId;
		int areaId = FlagChallengeBattleModel.Instance.AreaId;
		FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(activityId);
		int levelRecommendStrongholdId = FlagChallengeModel.Instance.GetLevelRecommendStrongholdId(activityId, levelId, new int[1] { areaId });
		FlagChallengeStrongholdData strongholdData = flagChallengeData.GetStrongholdData(levelRecommendStrongholdId);
		FlagChallengeController.Instance.OpenFlagChallengeAreaDetailView(activityId, levelId, strongholdData.StrongholdConfig.AreaId, levelRecommendStrongholdId);
	}

	private void OnClickedFlagChallengeBuffButton()
	{
		FlagChallengeController.Instance.OpenFlagChallengeBuffView(FlagChallengeBattleModel.Instance.ActivityId);
	}

	private void OnClickedFlagChallengePauseButton()
	{
		FlagChallengeBattleController.Instance.OpenPauseView();
	}

	private bool FlagChallengeButtonHide()
	{
		return !FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon;
	}

	private void RefreshFlagChallengeUiVisibleState()
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			FlagChallengeExpView?.StartShow();
		}
		else
		{
			FlagChallengeExpView?.EndShow();
		}
	}

	[AsyncStateMachine(typeof(_003CNewRecallQuestItems_003Ed__172))]
	private UniTask NewRecallQuestItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRecallQuestItems_003Ed__172 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRecallQuestItems_003Ed__172>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBossPilingTopPanel_003Ed__173))]
	private UniTask NewBossPilingTopPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBossPilingTopPanel_003Ed__173 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBossPilingTopPanel_003Ed__173>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBossPilingTopState()
	{
		if (BossPilingTopItem == null)
		{
			return;
		}
		bool flag = CheckIsBossPiling();
		MiniMapView.SetRoguelikeVisible(!flag);
		if (flag)
		{
			ButtonList.ForEach((BattleEntranceButton button) =>
			{
				button.SetOtherHide(isHide: true);
			});
			ExitButton.SetOtherHide(isHide: false);
			BossPilingTopItem?.StartShow();
		}
		else
		{
			BossPilingTopItem?.EndShow();
		}
	}

	public UUIItem? GetPanelItem(string item)
	{
		if (!(item == "PhoneMsgButton"))
		{
			if (item == "EntitySequenceButtonRoot")
			{
				if (Info.Instance.IsInGamepad())
				{
					return GamepadTopPanel?.GetPanelItem(item);
				}
				return GetItem(39);
			}
			return null;
		}
		if (Info.Instance.IsInGamepad())
		{
			return GamepadTopPanel?.GetPanelItem(item);
		}
		return GetItem(38);
	}

	public IPhoneMessageButtonImplement? GetPhoneMsgButton()
	{
		if (Info.Instance.IsInGamepad())
		{
			return GamepadTopPanel.GetPhoneMsgButton();
		}
		return PhoneMsgButton;
	}
}
