using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

public class DiceGameBattleMainView : UiTickViewBase, IExtraShowCursor, IUiViewCameraBehavior
{
	private enum EComponents
	{
		CaptionRoot,
		PlayerScoreRoot,
		OpponentScoreRoot,
		OpponentInfoRoot,
		PlayerInfoRoot,
		WeatherToggle,
		WeatherIconLayout,
		WeatherIconTemplate,
		RulesToggle,
		RollButtonRoot,
		ContinueButtonRoot,
		BankButtonRoot,
		EmoteToggle,
		SelectionInstructionRoot,
		DicePresentationRoot,
		WeatherSummaryRoot,
		WeatherSummarySprite,
		WeatherLabelText,
		AttackHitEffect,
		TrialMissionEffect,
		BountyDiceEffect,
		CaptionActionButton,
		ActionNoticeEffect,
		PointSourceEffect,
		ScoreEffect,
		RaycastButton,
		SelfSideDiceRoot,
		PnlLeftTopGuide,
		OpponentDiceTipsButton
	}

	private enum EDicePointerGesturePhase
	{
		Idle,
		PendingIntent,
		LongPressing,
		Swiping,
		SwipeCommitted
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass204_0
	{
		public Func<bool> isPlaybackValid;

		public UUIItem particleItem;

		public UUINiagara niagaraComponent;

		public DiceGameBattleMainView _003C_003E4__this;

		public int operationId;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass216_0
	{
		public DiceGameBattleMainView _003C_003E4__this;

		public int lifetime;

		public CancellationToken cancellationToken;

		public DiceGamePlayerViewComponent attackerView;

		internal bool _003CPlayAttackScoreFlightAsync_003Eb__0()
		{
			if (_003C_003E4__this.Valid(lifetime) && !cancellationToken.IsCancellationRequested)
			{
				return attackerView.IsViewValid();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass218_0
	{
		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken cancellationToken;

		public DiceGameEntityViewComponent sourceView;

		public DiceGamePlayerViewComponent targetView;

		public int lifetimeVersion;

		internal bool _003CPlayDamageFlightAsync_003Eb__0()
		{
			if (_003C_003E4__this.Valid(lifetimeVersion) && !cancellationToken.IsCancellationRequested && sourceView.IsViewValid())
			{
				return targetView.IsViewValid();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass219_0
	{
		public CancellationToken cancellationToken;

		internal bool _003CPlayRulesChangeNoticeAsync_003Eb__0()
		{
			return !cancellationToken.IsCancellationRequested;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindWeatherViewsAsync_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public DiceGameBattleMainView _003C_003E4__this;

		public DiceGameMatchModel model;

		private int _003Clifetime_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected Obj, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					token.ThrowIfCancellationRequested();
					_003Clifetime_003E5__2 = diceGameBattleMainView.Lifetime;
					UniTaskCompletionSource completion = new UniTaskCompletionSource();
					diceGameBattleMainView.BindWeatherViews(model, () =>
					{
						completion.TrySetResult();
					});
					UniTask val = UniTaskExtensions.AttachExternalCancellation(completion.Task, token);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindWeatherViewsAsync_003Ed__92>(ref val2, ref this);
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
				token.ThrowIfCancellationRequested();
				if (_003Clifetime_003E5__2 != diceGameBattleMainView.Lifetime || diceGameBattleMainView.Generation != model.MatchVersion)
				{
					throw new OperationCanceledException("Weather view binding expired.");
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
	private struct _003CClearReleasedDicePressAsync_003Ed__144 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int version;

		public DiceGameBattleMainView _003C_003E4__this;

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
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(1, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearReleasedDicePressAsync_003Ed__144>(ref val2, ref this);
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
				if (version == diceGameBattleMainView.DicePressVersion)
				{
					bool hasValue = diceGameBattleMainView.PressedTouchId.HasValue;
					diceGameBattleMainView.CancelDicePress();
					if (hasValue)
					{
						diceGameBattleMainView.SetDiceHovered(-1L);
					}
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
	private struct _003CCloseAndResetScorePanelAsync_003Ed__217 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameScorePanel scorePanel;

		public CancellationToken cancellationToken;

		public float playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = scorePanel.PlayCloseAsync(cancellationToken, playRate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseAndResetScorePanelAsync_003Ed__217>(ref val2, ref this);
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
				scorePanel.ResetToZeroImmediate();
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
	private struct _003CCompleteTrialTaskAsync_003Ed__210 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken cancellationToken;

		public float? playRate;

		public int starIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015a;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025f;
				}
				DiceGameBattleMainView diceGameBattleMainView2 = _003C_003E4__this;
				CancellationToken cancellationToken = this.cancellationToken;
				float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				DiceGameTrialMissionPanel trialMission = diceGameBattleMainView.TrialMission;
				if (trialMission.HasDisplayedTask)
				{
					UUIItem missionStar = trialMission.GetMissionStar();
					UniTask val2;
					if (missionStar == null || !((UnrealObject)missionStar).IsValid() || starIndex < 0 || starIndex >= 4 || diceGameBattleMainView.InfoSelf == null)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][TrialTask] flight anchor unavailable StarIndex={starIndex}", default(ReadOnlySpan<(string, object)>));
						val2 = trialMission.CompleteTaskAsync(cancellationToken, value);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteTrialTaskAsync_003Ed__210>(ref val, ref this);
							return;
						}
						goto IL_015a;
					}
					UUIItem counterStarItem = diceGameBattleMainView.InfoSelf.GetCounterStarItem(starIndex);
					FVector2D canvasPosition = diceGameBattleMainView.GetCanvasPosition(missionStar);
					FVector2D canvasPosition2 = diceGameBattleMainView.GetCanvasPosition(counterStarItem);
					UUIItem item = diceGameBattleMainView.GetItem(19);
					int lifetime = diceGameBattleMainView.Lifetime;
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						trialMission.CompleteTaskAsync(cancellationToken, value),
						diceGameBattleMainView.PlayParticleFlightAsync(item, canvasPosition, canvasPosition2, diceGameBattleMainView.RulesNoticeCurve, diceGameBattleMainView.RulesNoticeCurve, () => diceGameBattleMainView2.Valid(lifetime) && !cancellationToken.IsCancellationRequested, cancellationToken, value, "play_ui_dice_game_score_tail").AsUniTask()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteTrialTaskAsync_003Ed__210>(ref val, ref this);
						return;
					}
					goto IL_025f;
				}
				goto end_IL_000e;
				IL_015a:
				val.GetResult();
				goto end_IL_000e;
				IL_025f:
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
	private struct _003CFinishTrialMarkAsync_003Ed__211 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBattleMainView _003C_003E4__this;

		public bool allStarsActive;

		public CancellationToken cancellationToken;

		public DiceGameBadgeDataComponent badge;

		private float _003Crate_003E5__2;

		private DiceGameTrialMissionPanel _003Cmission_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				}
				_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				_003Cmission_003E5__3 = diceGameBattleMainView.TrialMission;
				UniTask val2;
				if (_003Cmission_003E5__3.IsAwaitingMark)
				{
					val2 = _003Cmission_003E5__3.FinishCompletedTaskAsync(allStarsActive, cancellationToken, _003Crate_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTrialMarkAsync_003Ed__211>(ref val, ref this);
						return;
					}
					goto IL_00d9;
				}
				goto end_IL_000e;
				IL_00d9:
				val.GetResult();
				DiceGameBadgeTrialTaskInfo badgeTask = badge.GetBadgeTask();
				if (!allStarsActive && badgeTask != null && _003Cmission_003E5__3.CanShowTask(badgeTask))
				{
					val2 = _003Cmission_003E5__3.ShowTaskAsync(badgeTask, cancellationToken, _003Crate_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTrialMarkAsync_003Ed__211>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				goto end_IL_000e;
				IL_017a:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmission_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmission_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		private int _003Clifetime_003E5__2;

		private Awaiter _003C_003Eu__1;

		private int _003Cindex_003E5__3;

		private void MoveNext()
		{
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0506: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0425: Expected Obj, but got Unknown
			//IL_0420: Unknown result type (might be due to invalid IL or missing references)
			//IL_0425: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0443: Unknown result type (might be due to invalid IL or missing references)
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04de: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView CS_0024_003C_003E8__locals81 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int num2;
				UUIHorizontalLayout? horizontalLayout;
				Func<DiceGameWeatherItem> gridProxyCreateFunction;
				AActor owner;
				List<UniTask> list2;
				switch (num)
				{
				default:
				{
					_003Clifetime_003E5__2 = CS_0024_003C_003E8__locals81.Lifetime;
					CS_0024_003C_003E8__locals81.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals81.PlaybackSpeedButton = new DiceGameSpeedItem();
					CS_0024_003C_003E8__locals81.RollButton = new DiceGameBattleButton
					{
						ReleaseToClick = true,
						GamepadShortClickOnly = true
					};
					CS_0024_003C_003E8__locals81.ContinueButton = new DiceGameBattleButton();
					CS_0024_003C_003E8__locals81.StopButton = new DiceGameBattleButton();
					CS_0024_003C_003E8__locals81.ScoreSelf = new DiceGameScorePanel();
					CS_0024_003C_003E8__locals81.ScoreNpc = new DiceGameScorePanel(anchorBottom: false);
					CS_0024_003C_003E8__locals81.InfoSelf = new DiceGameBattleInfoPanel();
					CS_0024_003C_003E8__locals81.InfoNpc = new DiceGameBattleInfoPanel();
					UUIItem? item = CS_0024_003C_003E8__locals81.GetItem(9);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = CS_0024_003C_003E8__locals81.GetItem(10);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					UUIItem? item3 = CS_0024_003C_003E8__locals81.GetItem(11);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					List<UniTask> list = new List<UniTask>
					{
						CS_0024_003C_003E8__locals81.PlaybackSpeedButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetButton(21)).GetOwner()),
						CS_0024_003C_003E8__locals81.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals81.RollButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(9)).GetOwner()),
						CS_0024_003C_003E8__locals81.ContinueButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(10)).GetOwner()),
						CS_0024_003C_003E8__locals81.StopButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(11)).GetOwner()),
						CS_0024_003C_003E8__locals81.ScoreSelf.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals81.ScoreNpc.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals81.InfoSelf.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals81.InfoNpc.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(3)).GetOwner())
					};
					UUIItem item4 = CS_0024_003C_003E8__locals81.GetItem(26);
					if (item4 != null && ((UnrealObject)item4).IsValid())
					{
						CS_0024_003C_003E8__locals81.SelfSideDicePanel = new DiceGameSideDicePanel();
						list.Add(CS_0024_003C_003E8__locals81.SelfSideDicePanel.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner()));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_0294;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0294;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03e6;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_047a;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0515;
					}
					IL_0515:
					val.GetResult();
					num2 = _003Cindex_003E5__3 + 1;
					_003Cindex_003E5__3 = num2;
					goto IL_052e;
					IL_052e:
					if (_003Cindex_003E5__3 < 8)
					{
						DiceGameAttackTipPanel diceGameAttackTipPanel = new DiceGameAttackTipPanel();
						CS_0024_003C_003E8__locals81.AttackTips.Add(diceGameAttackTipPanel);
						val2 = diceGameAttackTipPanel.CreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DiceAttackTip"), CS_0024_003C_003E8__locals81.GetItem(14));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_0515;
					}
					if (_003Clifetime_003E5__2 == CS_0024_003C_003E8__locals81.Lifetime)
					{
						CS_0024_003C_003E8__locals81.HideDieLabels();
						CS_0024_003C_003E8__locals81.ClearSideDicePanels();
						if (CS_0024_003C_003E8__locals81.SelfSideDicePanel != null)
						{
							CS_0024_003C_003E8__locals81.SelfSideDicePanel.DiceClicked = CS_0024_003C_003E8__locals81.OnGamepadSideDiceClicked;
						}
						CS_0024_003C_003E8__locals81.PlaybackSpeedButton.Clicked = DiceGameMatchController.Instance.OnPlaybackSpeedClicked;
						CS_0024_003C_003E8__locals81.Caption.SetCloseCallBack(DiceGameMatchController.Instance.OnQuitClicked);
						CS_0024_003C_003E8__locals81.Caption.SetHelpCallBack(CS_0024_003C_003E8__locals81.OnHelpClicked);
						CS_0024_003C_003E8__locals81.Caption.SetHomeBtnShowState(state: false);
						CS_0024_003C_003E8__locals81.EffectSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals81.RootItem);
						CS_0024_003C_003E8__locals81.FormalAnimationPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals81.RootItem);
						CS_0024_003C_003E8__locals81.LoadFlightCurves();
						CS_0024_003C_003E8__locals81.PreloadMatchAudioEvents();
						CS_0024_003C_003E8__locals81.RollButton.SetLocalTextNew("PrefabTextItem_1991196864_Text");
						CS_0024_003C_003E8__locals81.ContinueButton.SetLocalTextNew("PrefabTextItem_56787115_Text");
						CS_0024_003C_003E8__locals81.StopButton.SetLocalTextNew("PrefabTextItem_354237621_Text");
						CS_0024_003C_003E8__locals81.RollButton.Clicked = DiceGameMatchController.Instance.OnRollClicked;
						CS_0024_003C_003E8__locals81.RollButton.HoldChanged = DiceGameMatchController.Instance.SetShakeHeld;
						CS_0024_003C_003E8__locals81.ContinueButton.Clicked = () =>
						{
							DiceGameMatchController.Instance.OnDecideClicked(continueRoll: true);
						};
						CS_0024_003C_003E8__locals81.StopButton.Clicked = () =>
						{
							DiceGameMatchController.Instance.OnDecideClicked(continueRoll: false);
						};
						UUIItem? item5 = CS_0024_003C_003E8__locals81.GetItem(7);
						if (item5 != null)
						{
							item5.SetUIActive(false);
						}
						UUIItem? item6 = CS_0024_003C_003E8__locals81.GetItem(13);
						if (item6 != null)
						{
							item6.SetUIActive(false);
						}
						UUIItem? item7 = CS_0024_003C_003E8__locals81.GetItem(15);
						if (item7 != null)
						{
							item7.SetUIActive(false);
						}
						UUISprite? sprite = CS_0024_003C_003E8__locals81.GetSprite(16);
						if (sprite != null)
						{
							((UUIItem)sprite).SetUIActive(false);
						}
						UUIItem? instructionPanel = CS_0024_003C_003E8__locals81.GetInstructionPanel();
						if (instructionPanel != null)
						{
							instructionPanel.SetUIActive(false);
						}
					}
					break;
					IL_03e6:
					val.GetResult();
					CS_0024_003C_003E8__locals81.TrialMission = new DiceGameTrialMissionPanel();
					val2 = CS_0024_003C_003E8__locals81.TrialMission.CreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DiceMission"), (UUIItem)((USceneComponent)CS_0024_003C_003E8__locals81.GetItem(19)).GetAttachParent());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_047a;
					IL_047a:
					val.GetResult();
					_003Cindex_003E5__3 = 0;
					goto IL_052e;
					IL_0294:
					val.GetResult();
					if (_003Clifetime_003E5__2 != CS_0024_003C_003E8__locals81.Lifetime)
					{
						break;
					}
					CS_0024_003C_003E8__locals81.RollButton.SetVisible(visible: false);
					CS_0024_003C_003E8__locals81.ContinueButton.SetVisible(visible: false);
					CS_0024_003C_003E8__locals81.StopButton.SetVisible(visible: false);
					horizontalLayout = CS_0024_003C_003E8__locals81.GetHorizontalLayout(6);
					gridProxyCreateFunction = () => new DiceGameWeatherItem(CS_0024_003C_003E8__locals81);
					owner = ((UActorComponent)CS_0024_003C_003E8__locals81.GetItem(7)).GetOwner();
					CS_0024_003C_003E8__locals81.WeatherItems = new GenericLayout<DiceGameWeatherItem, DiceGameWeatherDataComponent>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: false, isGridShowWhenCreate: false);
					list2 = new List<UniTask>();
					for (int num3 = 0; num3 < 8; num3++)
					{
						DiceGameDieLabel diceGameDieLabel = new DiceGameDieLabel
						{
							GamepadPressStarted = CS_0024_003C_003E8__locals81.OnGamepadTableDicePressed,
							GamepadPressReleased = CS_0024_003C_003E8__locals81.OnGamepadTableDiceReleased,
							GamepadPressCancelled = CS_0024_003C_003E8__locals81.OnGamepadTableDiceCancelled
						};
						CS_0024_003C_003E8__locals81.DieLabels.Add(diceGameDieLabel);
						list2.Add(diceGameDieLabel.CreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("TogDice"), CS_0024_003C_003E8__locals81.GetItem(14)));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_03e6;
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
	private struct _003CPlayAttackScoreFlightAsync_003Ed__216 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken cancellationToken;

		public DiceGamePlayerViewComponent attackerView;

		public bool self;

		public FVector2D startCanvasPosition;

		private _003C_003Ec__DisplayClass216_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass216_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.cancellationToken = cancellationToken;
					_003C_003E8__1.attackerView = attackerView;
					_003C_003E8__1.cancellationToken.ThrowIfCancellationRequested();
					_003C_003E8__1.lifetime = diceGameBattleMainView.Lifetime;
					DiceGameScorePanel scorePanel = diceGameBattleMainView.GetScorePanel(self);
					FVector2D animPerformPosition = _003C_003E8__1.attackerView.GetAnimPerformPosition();
					float playbackSpeed = DiceGameMatchModel.Instance.PlaybackSpeed;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						UniTask<bool>.op_Implicit(diceGameBattleMainView.PlayParticleFlightAsync(diceGameBattleMainView.GetItem(24), startCanvasPosition, animPerformPosition, diceGameBattleMainView.ScoreFlightCurveX, diceGameBattleMainView.ScoreFlightCurveY, () => _003C_003E8__1._003C_003E4__this.Valid(_003C_003E8__1.lifetime) && !_003C_003E8__1.cancellationToken.IsCancellationRequested && _003C_003E8__1.attackerView.IsViewValid(), _003C_003E8__1.cancellationToken, playbackSpeed, "play_ui_dice_game_score_tail")),
						CloseAndResetScorePanelAsync(scorePanel, _003C_003E8__1.cancellationToken, playbackSpeed)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAttackScoreFlightAsync_003Ed__216>(ref val2, ref this);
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
				_003C_003E8__1.cancellationToken.ThrowIfCancellationRequested();
				if (!diceGameBattleMainView.Valid(_003C_003E8__1.lifetime))
				{
					throw new OperationCanceledException();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayBankAnimAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public bool self;

		public int score;

		public CancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameBattleMainView.PlayScoreChangeAnimAsync(self, score, 300, token);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBankAnimAsync_003Ed__7>(ref val2, ref this);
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
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] UI playback failed Method=PlayBankAnimAsync MatchVersion={diceGameBattleMainView.Generation} Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayBankBonusAsync_003Ed__213 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameBattleMainView _003C_003E4__this;

		public int bankBonusPercent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						cancellationToken.ThrowIfCancellationRequested();
						if (diceGameBattleMainView.StopButton == null)
						{
							throw new InvalidOperationException("Stop button is unavailable.");
						}
						UniTask val = diceGameBattleMainView.StopButton.SetBonusAsync(bankBonusPercent, cancellationToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBankBonusAsync_003Ed__213>(ref val2, ref this);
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
				catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] UI playback failed Method=PlayBankBonusAsync MatchVersion={diceGameBattleMainView.Generation} Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayContinueAnimAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public bool self;

		public int score;

		public int durationMs;

		public CancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameBattleMainView.PlayScoreChangeAnimAsync(self, score, durationMs, token);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayContinueAnimAsync_003Ed__8>(ref val2, ref this);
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
					diceGameBattleMainView.SetScoreCollapsed(self, collapsed: true);
				}
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] UI playback failed Method=PlayContinueAnimAsync MatchVersion={diceGameBattleMainView.Generation} Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayDamageFlightAsync_003Ed__218 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken cancellationToken;

		public DiceGameEntityViewComponent sourceView;

		public DiceGamePlayerViewComponent targetView;

		private _003C_003Ec__DisplayClass218_0 _003C_003E8__1;

		private UUIItem _003ChitEffect_003E5__2;

		private UUIItem _003ChitContainer_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected Obj, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass218_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.cancellationToken = cancellationToken;
					_003C_003E8__1.sourceView = sourceView;
					_003C_003E8__1.targetView = targetView;
				}
				try
				{
					FVector2D animPerformPosition = default;
					FVector2D animPerformPosition2 = default;
					if (num != 0)
					{
						_003C_003E8__1.cancellationToken.ThrowIfCancellationRequested();
						_003C_003E8__1.lifetimeVersion = diceGameBattleMainView.Lifetime;
						_003ChitEffect_003E5__2 = diceGameBattleMainView.GetItem(18);
						_003ChitContainer_003E5__3 = (UUIItem)((USceneComponent)_003ChitEffect_003E5__2).GetAttachParent();
						animPerformPosition = _003C_003E8__1.sourceView.GetAnimPerformPosition();
						animPerformPosition2 = _003C_003E8__1.targetView.GetAnimPerformPosition();
						Log.Instance.Info((ELogModule)202, (ELogAuthor)59, $"[DiceGame][AttackFlight] Step=Start MatchId={DiceGameMatchModel.Instance.MatchId} From={animPerformPosition} To={animPerformPosition2} DurationMs={400}", default(ReadOnlySpan<(string, object)>));
						_003ChitContainer_003E5__3.SetUIActive(true);
					}
					try
					{
						Awaiter<bool> val;
						if (num != 0)
						{
							val = diceGameBattleMainView.PlayParticleFlightAsync(_003ChitEffect_003E5__2, animPerformPosition, animPerformPosition2, diceGameBattleMainView.FlightCurveX, diceGameBattleMainView.FlightCurveY, () => _003C_003E8__1._003C_003E4__this.Valid(_003C_003E8__1.lifetimeVersion) && !_003C_003E8__1.cancellationToken.IsCancellationRequested && _003C_003E8__1.sourceView.IsViewValid() && _003C_003E8__1.targetView.IsViewValid(), _003C_003E8__1.cancellationToken, null, "play_ui_dice_game_hit_tail").GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayDamageFlightAsync_003Ed__218>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						if (!val.GetResult())
						{
							throw new InvalidOperationException("Damage flight did not complete.");
						}
					}
					finally
					{
						if (num < 0 && ((UnrealObject)_003ChitContainer_003E5__3).IsValid() && !diceGameBattleMainView.ActiveParticleFlights.ContainsKey(_003ChitEffect_003E5__2))
						{
							_003ChitContainer_003E5__3.SetUIActive(false);
						}
					}
					Log.Instance.Info((ELogModule)202, (ELogAuthor)59, $"[DiceGame][AttackFlight] Step=Hidden MatchId={DiceGameMatchModel.Instance.MatchId} ParticleActive={_003ChitEffect_003E5__2.IsUIActiveSelf()} PanelActive={_003ChitContainer_003E5__3.IsUIActiveSelf()}", default(ReadOnlySpan<(string, object)>));
					_003ChitEffect_003E5__2 = null;
					_003ChitContainer_003E5__3 = null;
				}
				catch (OperationCanceledException) when (_003C_003E8__1.cancellationToken.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] UI playback failed Method=PlayDamageFlightAsync MatchVersion={diceGameBattleMainView.Generation} Error={value}", default(ReadOnlySpan<(string, object)>));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayParticleFlightAsync_003Ed__204 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Func<bool> isPlaybackValid;

		public UUIItem particleItem;

		public DiceGameBattleMainView _003C_003E4__this;

		public float? playRate;

		public UCurveFloat curveX;

		public UCurveFloat curveY;

		public FVector2D startCanvasPosition;

		public string flightAudioEvent;

		public FVector2D endCanvasPosition;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass204_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0477: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_02bb;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass204_0();
				_003C_003E8__1.isPlaybackValid = isPlaybackValid;
				_003C_003E8__1.particleItem = particleItem;
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				float tickTimeDilation = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				if (!_003C_003E8__1.isPlaybackValid())
				{
					throw new OperationCanceledException();
				}
				UUIItem val = _003C_003E8__1.particleItem;
				if (val == null || !((UnrealObject)val).IsValid())
				{
					goto IL_00dc;
				}
				UCurveFloat val2 = curveX;
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					goto IL_00dc;
				}
				UCurveFloat val3 = curveY;
				if (val3 == null || !((UnrealObject)val3).IsValid())
				{
					goto IL_00dc;
				}
				_003C_003Ec__DisplayClass204_0 obj = _003C_003E8__1;
				AActor owner = ((UActorComponent)_003C_003E8__1.particleItem).GetOwner();
				UActorComponent obj2 = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUINiagara.StaticClass())) : null);
				obj.niagaraComponent = (UUINiagara)(object)((obj2 is UUINiagara) ? obj2 : null);
				UUINiagara val4 = _003C_003E8__1.niagaraComponent;
				if (val4 != null && ((UnrealObject)val4).IsValid())
				{
					FVector2D item = _003C_003E8__1.particleItem.GetAnchorOffset();
					if (diceGameBattleMainView.ActiveParticleFlights.TryGetValue(_003C_003E8__1.particleItem, out (int, FVector2D, UUINiagara) value))
					{
						item = value.Item2;
					}
					_003C_003E8__1.operationId = ++diceGameBattleMainView.FlightOperationId;
					diceGameBattleMainView.ActiveParticleFlights[_003C_003E8__1.particleItem] = (_003C_003E8__1.operationId, item, _003C_003E8__1.niagaraComponent);
					goto IL_02bb;
				}
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] particle flight degraded: Niagara unavailable Node={_003C_003E8__1.particleItem.GetDisplayName()} MatchVersion={DiceGameMatchController.Instance.GetMatchVersion()}.", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_02bb:
				try
				{
					Awaiter val6;
					if (num != 0)
					{
						USceneComponent attachParent = ((USceneComponent)_003C_003E8__1.particleItem).GetAttachParent();
						USceneComponent obj3 = ((attachParent is UUIItem) ? attachParent : null);
						if (obj3 != null)
						{
							((UUIItem)obj3).SetUIActive(true);
						}
						_003C_003E8__1.particleItem.SetUIActive(true);
						_003C_003E8__1.particleItem.SetAnchorOffset(DiceGameUtil.ConvertCanvasPositionToAnchorOffset(_003C_003E8__1.particleItem, UiLayer.Instance.UiRootItem, startCanvasPosition));
						_003C_003E8__1.niagaraComponent.SetNiagaraUIActive(true, true);
						ULGUINiagaraComponent niagaraComponent = _003C_003E8__1.niagaraComponent.GetNiagaraComponent();
						if (niagaraComponent != null)
						{
							((UNiagaraComponent)niagaraComponent).SetTickTimeDilation(tickTimeDilation);
						}
						if (!string.IsNullOrEmpty(flightAudioEvent))
						{
							AudioSystem.Instance.PostEvent(flightAudioEvent);
						}
						UniTask val5 = DiceGameUtil.PlayFlightAnimAsync(_003C_003E8__1.particleItem, UiLayer.Instance.UiRootItem, startCanvasPosition, endCanvasPosition, curveX, curveY, 400, _003C_003E8__1._003CPlayParticleFlightAsync_003Eg__IsFlightCurrent_007C0, cancellationToken);
						val6 = val5.GetAwaiter();
						if (!val6.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val6;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayParticleFlightAsync_003Ed__204>(ref val6, ref this);
							return;
						}
					}
					else
					{
						val6 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val6.GetResult();
					result = true;
				}
				finally
				{
					if (num < 0 && diceGameBattleMainView.ActiveParticleFlights.TryGetValue(_003C_003E8__1.particleItem, out (int, FVector2D, UUINiagara) value2) && value2.Item1 == _003C_003E8__1.operationId)
					{
						diceGameBattleMainView.ActiveParticleFlights.Remove(_003C_003E8__1.particleItem);
						diceGameBattleMainView.ResetParticleFlight(_003C_003E8__1.particleItem, value2.Item2, value2.Item3);
					}
				}
				goto end_IL_000e;
				IL_00dc:
				Log instance = Log.Instance;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 2);
				defaultInterpolatedStringHandler.AppendLiteral("[DiceGame] particle flight degraded: node or curves unavailable Node=");
				UUIItem val7 = _003C_003E8__1.particleItem;
				defaultInterpolatedStringHandler.AppendFormatted((val7 != null) ? val7.GetDisplayName() : null);
				defaultInterpolatedStringHandler.AppendLiteral(" MatchVersion=");
				defaultInterpolatedStringHandler.AppendFormatted(DiceGameMatchController.Instance.GetMatchVersion());
				defaultInterpolatedStringHandler.AppendLiteral(".");
				instance.Error((ELogModule)202, (ELogAuthor)59, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
				result = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayRoundEffectsAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public IReadOnlyList<DiceGameMatchEffect> effects;

		private int _003Clifetime_003E5__2;

		private float _003Crate_003E5__3;

		private IEnumerator<DiceGameMatchEffect> _003C_003E7__wrap3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Clifetime_003E5__2 = diceGameBattleMainView.Lifetime;
					_003Crate_003E5__3 = DiceGameMatchModel.Instance.PlaybackSpeed;
					_003C_003E7__wrap3 = effects.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_017b;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0119;
					IL_0119:
					val.GetResult();
					goto IL_017b;
					IL_017b:
					while (_003C_003E7__wrap3.MoveNext())
					{
						DiceGameMatchEffect current = _003C_003E7__wrap3.Current;
						if (diceGameBattleMainView.Valid(_003Clifetime_003E5__2))
						{
							string effectSequence = DiceGamePresentationConfig.GetEffectSequence(current.ConfId);
							if (!DiceGamePresentationConfig.IsValidAssetPath(effectSequence))
							{
								continue;
							}
							UUIItem? rootItem = diceGameBattleMainView.RootItem;
							if (rootItem != null && rootItem.LevelSequences.Contains(effectSequence) && diceGameBattleMainView.EffectSequencePlayer != null)
							{
								UniTask val2 = diceGameBattleMainView.EffectSequencePlayer.PlaySequenceAsync(effectSequence, new CustomPromise<bool>(), blockClick: false, playReverse: false, _003Crate_003E5__3);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRoundEffectsAsync_003Ed__2>(ref val, ref this);
									return;
								}
								goto IL_0119;
							}
							Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] effect sequence is missing EffectId={current.ConfId} Sequence={effectSequence}", default(ReadOnlySpan<(string, object)>));
							continue;
						}
						goto end_IL_000e;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap3 != null)
					{
						_003C_003E7__wrap3.Dispose();
					}
				}
				_003C_003E7__wrap3 = null;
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
	private struct _003CPlayRulesChangeNoticeAsync_003Ed__219 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public float? playRate;

		public DiceGameBattleMainView _003C_003E4__this;

		public DiceGameEntityViewComponent sourceView;

		private float _003Crate_003E5__2;

		private UUIItem _003CnoticeContainer_003E5__3;

		private bool _003CflightCompleted_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			bool result2;
			try
			{
				_003C_003Ec__DisplayClass219_0 obj = default;
				UUIItem item = default;
				FVector2D animPerformPosition = default;
				FVector2D canvasPosition = default;
				if ((uint)num > 1u)
				{
					obj = new _003C_003Ec__DisplayClass219_0();
					obj.cancellationToken = cancellationToken;
					_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					item = diceGameBattleMainView.GetItem(22);
					_003CnoticeContainer_003E5__3 = (UUIItem)((USceneComponent)item).GetAttachParent();
					UUIItem uiItem = ((ULGUIBehaviour)diceGameBattleMainView.GetExtendToggle(8)).RootUIComp.Get();
					animPerformPosition = sourceView.GetAnimPerformPosition();
					canvasPosition = diceGameBattleMainView.GetCanvasPosition(uiItem);
					_003CnoticeContainer_003E5__3.SetUIActive(true);
				}
				try
				{
					Awaiter val;
					Awaiter<bool> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01c3;
						}
						val2 = diceGameBattleMainView.PlayParticleFlightAsync(item, animPerformPosition, canvasPosition, diceGameBattleMainView.RulesNoticeCurve, diceGameBattleMainView.RulesNoticeCurve, obj._003CPlayRulesChangeNoticeAsync_003Eb__0, obj.cancellationToken, _003Crate_003E5__2).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayRulesChangeNoticeAsync_003Ed__219>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val2.GetResult();
					_003CflightCompleted_003E5__4 = result;
					UniTask val3 = diceGameBattleMainView.FormalAnimationPlayer.PlaySequenceAsync("Notice", new CustomPromise<bool>(), blockClick: false, playReverse: false, _003Crate_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRulesChangeNoticeAsync_003Ed__219>(ref val, ref this);
						return;
					}
					goto IL_01c3;
					IL_01c3:
					val.GetResult();
					result2 = _003CflightCompleted_003E5__4;
				}
				finally
				{
					if (num < 0)
					{
						_003CnoticeContainer_003E5__3.SetUIActive(false);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnoticeContainer_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnoticeContainer_003E5__3 = null;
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
	private struct _003CPlayScoreChangeAnimAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public bool self;

		public int score;

		public int durationMs;

		public CancellationToken token;

		private int _003Clifetime_003E5__2;

		private DiceGameScorePanel _003Cpanel_003E5__3;

		private DiceGameMatchModel _003Cmodel_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018a;
					}
					_003Clifetime_003E5__2 = diceGameBattleMainView.Lifetime;
					_003Cpanel_003E5__3 = diceGameBattleMainView.GetScorePanel(self);
					if (_003Cpanel_003E5__3 == null)
					{
						throw new InvalidOperationException("Score panel is unavailable.");
					}
					_003Cmodel_003E5__4 = DiceGameMatchController.Instance.GetCurrentMatch();
					if (_003Cmodel_003E5__4 == null || _003Cmodel_003E5__4.DisplayScore == score)
					{
						_003Cpanel_003E5__3.SetVisible(visible: true);
						UniTask val2 = UniTaskExtensions.AttachExternalCancellation(_003Cpanel_003E5__3.AnimateTotalAsync(score, durationMs), token);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayScoreChangeAnimAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_018a;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreSync] animation requires full score update MatchId={_003Cmodel_003E5__4.MatchId} Requested={score} DisplayScore={_003Cmodel_003E5__4.DisplayScore}", default(ReadOnlySpan<(string, object)>));
					goto end_IL_0011;
					IL_018a:
					val.GetResult();
					if (_003Cmodel_003E5__4 != null)
					{
						_003Cpanel_003E5__3.RefreshDisplay(score, _003Cmodel_003E5__4.ScoreDisplayEntries, self);
						DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
						bool flag = _003Cmodel_003E5__4.Fsm.DicePhase == DiceGameDicePhase.Selecting && (boardPresentation == null || !boardPresentation.FlowEnabled || boardPresentation.IsSelectionReady());
						_003Cpanel_003E5__3.SetVisible(flag || score > 0);
					}
					if (!diceGameBattleMainView.Valid(_003Clifetime_003E5__2))
					{
						throw new OperationCanceledException();
					}
					_003Cpanel_003E5__3 = null;
					_003Cmodel_003E5__4 = null;
					end_IL_0011:;
				}
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] UI playback failed Method=PlayScoreChangeAnimAsync MatchVersion={diceGameBattleMainView.Generation} Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayScoreClearAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public DiceGameBattleMainView _003C_003E4__this;

		public bool self;

		private int _003Clifetime_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					token.ThrowIfCancellationRequested();
					_003Clifetime_003E5__2 = diceGameBattleMainView.Lifetime;
					DiceGameScorePanel? scorePanel = diceGameBattleMainView.GetScorePanel(self);
					scorePanel.SetVisible(visible: true);
					scorePanel.SetCollapsed(collapsed: false);
					UniTask val = scorePanel.ClearEntriesAndAnimateZeroAsync(token);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayScoreClearAsync_003Ed__5>(ref val2, ref this);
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
				if (!diceGameBattleMainView.Valid(_003Clifetime_003E5__2))
				{
					throw new OperationCanceledException();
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
	private struct _003CPlayWeatherAnimAsync_003Ed__202 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public string sequenceName;

		public float playRate;

		private int _003Clifetime_003E5__2;

		private LevelSequencePlayer _003CanimationPlayer_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Clifetime_003E5__2 = diceGameBattleMainView.Lifetime;
					_003CanimationPlayer_003E5__3 = diceGameBattleMainView.FormalAnimationPlayer;
					if (sequenceName == "WeatherActivate")
					{
						_003CanimationPlayer_003E5__3.StopSequenceByKey("WeatherPreActivate");
						_003CanimationPlayer_003E5__3.StopSequenceByKey("WeatherPreDisactivate");
					}
					UniTask val = _003CanimationPlayer_003E5__3.PlaySequenceAsync(sequenceName, new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayWeatherAnimAsync_003Ed__202>(ref val2, ref this);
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
				if (sequenceName == "WeatherActivate")
				{
					if (!diceGameBattleMainView.Valid(_003Clifetime_003E5__2) || _003CanimationPlayer_003E5__3 != diceGameBattleMainView.FormalAnimationPlayer)
					{
						throw new OperationCanceledException();
					}
					_003CanimationPlayer_003E5__3.PlayLevelSequenceByName("WeatherDisctivate", blockClick: false, playRate);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CanimationPlayer_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CanimationPlayer_003E5__3 = null;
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
	private struct _003CRefreshTrialTaskAsync_003Ed__209 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public DiceGameBadgeTrialTaskInfo trialTaskInfo;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Invalid comparison between Unknown and I4
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017e;
				}
				DiceGameTrialMissionPanel trialMission = diceGameBattleMainView.TrialMission;
				UniTask val2;
				if (trialMission.ShouldComplete(trialTaskInfo))
				{
					if (trialMission.DisplayedTaskId == trialTaskInfo.TaskId)
					{
						trialMission.RefreshProgress(trialTaskInfo);
					}
					DiceGameBadgeDataComponent coreBadge = DiceGameMatchModel.Instance.SelfPlayer.CoreBadge;
					DiceGameBadgeMarkInfo? markInfo = coreBadge.MarkInfo;
					int starIndex = ((markInfo != null && (int)markInfo.Type == 1) ? coreBadge.MarkInfo.Count : 0);
					val2 = diceGameBattleMainView.CompleteTrialTaskAsync(starIndex, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTrialTaskAsync_003Ed__209>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				if (trialMission.CanShowTask(trialTaskInfo))
				{
					val2 = trialMission.ShowTaskAsync(trialTaskInfo, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTrialTaskAsync_003Ed__209>(ref val, ref this);
						return;
					}
					goto IL_017e;
				}
				if (trialMission.HasDisplayedTask && trialMission.DisplayedTaskId == trialTaskInfo.TaskId)
				{
					trialMission.RefreshProgress(trialTaskInfo);
				}
				goto end_IL_000e;
				IL_017e:
				val.GetResult();
				goto end_IL_000e;
				IL_00f6:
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
	private struct _003CWaitForDiceLongPressAsync_003Ed__162 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public DiceGameBattleMainView _003C_003E4__this;

		public int lifetime;

		public int version;

		public long id;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(500, true, (PlayerLoopTiming)0, default(CancellationToken), false), token);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForDiceLongPressAsync_003Ed__162>(ref val2, ref this);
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
					token.ThrowIfCancellationRequested();
					bool flag = diceGameBattleMainView.Valid(lifetime);
					if (((version == diceGameBattleMainView.DicePressVersion) & flag) && diceGameBattleMainView.DiceGesturePhase == EDicePointerGesturePhase.PendingIntent)
					{
						if (diceGameBattleMainView.CanReceiveDicePointer())
						{
							diceGameBattleMainView.ConsumeDiceLongPress(id);
						}
						else
						{
							diceGameBattleMainView.CancelDicePress();
						}
					}
				}
				catch (OperationCanceledException)
				{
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
	private struct _003CWaitLastDieZoomInFinishedAsync_003Ed__242 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken ct;

		public float speedRate;

		private UiCameraHandleData _003Chandle_003E5__2;

		private UiCameraModel _003Cmodel_003E5__3;

		private int _003CstartTick_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b3;
				}
				_003Chandle_003E5__2 = diceGameBattleMainView.LastDieCameraHandle;
				if (_003Chandle_003E5__2 != null)
				{
					_003Cmodel_003E5__3 = UiCameraModel.Instance;
					_003CstartTick_003E5__4 = Environment.TickCount;
					goto IL_00e8;
				}
				goto end_IL_000e;
				IL_01b3:
				val.GetResult();
				goto end_IL_000e;
				IL_00e8:
				UniTask val2;
				if (_003Cmodel_003E5__3.FindHandleDataByHandleId(_003Chandle_003E5__2.GetHandleId()) == _003Chandle_003E5__2 && _003Cmodel_003E5__3.IsPlayingAnimation())
				{
					ct.ThrowIfCancellationRequested();
					if (Environment.TickCount - _003CstartTick_003E5__4 < 1500)
					{
						val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitLastDieZoomInFinishedAsync_003Ed__242>(ref val, ref this);
							return;
						}
						goto IL_00e1;
					}
				}
				int num2 = (int)MathF.Round(LastDieTimeline.ZoomInExtraDelaySeconds * 1000f / MathF.Max(0.01f, speedRate));
				if (num2 > 0)
				{
					val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(num2, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitLastDieZoomInFinishedAsync_003Ed__242>(ref val, ref this);
						return;
					}
					goto IL_01b3;
				}
				goto end_IL_000e;
				IL_00e1:
				val.GetResult();
				goto IL_00e8;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Chandle_003E5__2 = null;
				_003Cmodel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Chandle_003E5__2 = null;
			_003Cmodel_003E5__3 = null;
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
	private struct _003CWaitLastDieZoomOutFinishedAsync_003Ed__247 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken ct;

		public float speedRate;

		private UiCameraHandleData _003CbaseHandle_003E5__2;

		private UiCameraModel _003Cmodel_003E5__3;

		private int _003CstartTick_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b8;
				}
				_003CbaseHandle_003E5__2 = diceGameBattleMainView.BaseCameraHandle;
				if (_003CbaseHandle_003E5__2 != null)
				{
					_003Cmodel_003E5__3 = UiCameraModel.Instance;
					_003CstartTick_003E5__4 = Environment.TickCount;
					goto IL_00e8;
				}
				goto end_IL_000e;
				IL_00e1:
				val.GetResult();
				goto IL_00e8;
				IL_00e8:
				UniTask val2;
				if (diceGameBattleMainView.Visible && !diceGameBattleMainView.IsDestroyOrDestroying && _003Cmodel_003E5__3.CurrentHandle == _003CbaseHandle_003E5__2 && _003Cmodel_003E5__3.IsPlayingAnimation())
				{
					ct.ThrowIfCancellationRequested();
					if (Environment.TickCount - _003CstartTick_003E5__4 < 1200)
					{
						val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitLastDieZoomOutFinishedAsync_003Ed__247>(ref val, ref this);
							return;
						}
						goto IL_00e1;
					}
				}
				int num2 = (int)MathF.Round(LastDieTimeline.ZoomOutExtraDelaySeconds * 1000f / MathF.Max(0.01f, speedRate));
				if (num2 > 0)
				{
					val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(num2, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitLastDieZoomOutFinishedAsync_003Ed__247>(ref val, ref this);
						return;
					}
					goto IL_01b8;
				}
				goto end_IL_000e;
				IL_01b8:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbaseHandle_003E5__2 = null;
				_003Cmodel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbaseHandle_003E5__2 = null;
			_003Cmodel_003E5__3 = null;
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

	private PopupCaptionItem? Caption;

	private DiceGameSpeedItem? PlaybackSpeedButton;

	private DiceGameBattleButton? RollButton;

	private DiceGameBattleButton? ContinueButton;

	private DiceGameBattleButton? StopButton;

	private DiceGameScorePanel? ScoreSelf;

	private DiceGameScorePanel? ScoreNpc;

	private DiceGameBattleInfoPanel? InfoSelf;

	private DiceGameBattleInfoPanel? InfoNpc;

	private DiceGameSideDicePanel? SelfSideDicePanel;

	private readonly List<DiceGameDieLabel> DieLabels = new List<DiceGameDieLabel>();

	private bool AutoFocusedTableDiceThisSelecting;

	private int LastGamepadFocusedDiceIncId;

	private bool PendingRestoreGamepadDiceFocusOnShow;

	private readonly List<DiceGameAttackTipPanel> AttackTips = new List<DiceGameAttackTipPanel>();

	private DiceGameTrialMissionPanel? TrialMission;

	private GenericLayout<DiceGameWeatherItem, DiceGameWeatherDataComponent>? WeatherItems;

	private int Lifetime;

	private int Generation;

	private bool Visible;

	private bool Playing;

	private bool ExtraCursorRegistered;

	private bool AudioEventsPreloaded;

	private long LastDiceHoverAudioTickMs;

	private LevelSequencePlayer? EffectSequencePlayer;

	private LevelSequencePlayer? FormalAnimationPlayer;

	private UUIButtonComponent? DiceRaycastButton;

	private ULGUIEventSystem? DiceInputEventSystem;

	private FLGUIDelegateHandleWrapper? DiceHitEventHandle;

	private FLGUIHitDynamicDelegate? DiceHitDelegate;

	private CancellationTokenSource? DiceLongPressCancellation;

	private EDicePointerGesturePhase DiceGesturePhase;

	private long PressedDiceId = -1L;

	private int? PressedTouchId;

	private int? ActivePointerId;

	private bool LguiDragActive;

	private FVector2D PressStartScreenPosition;

	private FVector2D LastSwipeSampleScreenPosition;

	private readonly HashSet<int> SwipedDiceIncIds = new HashSet<int>();

	private readonly List<int> PendingSwipeDiceIncIds = new List<int>();

	private long HoveredDiceId = -1L;

	private int DicePressVersion;

	private float LastDicePointerX;

	private float LastDicePointerY;

	private readonly Dictionary<UUIItem, (int OperationId, FVector2D OriginalAnchorOffset, UUINiagara NiagaraComponent)> ActiveParticleFlights = new Dictionary<UUIItem, (int, FVector2D, UUINiagara)>();

	private int FlightOperationId;

	private UCurveFloat? FlightCurveX;

	private UCurveFloat? FlightCurveY;

	private UCurveFloat? ScoreFlightCurveX;

	private UCurveFloat? ScoreFlightCurveY;

	private const string ScoreFlightCurveXPath = "/Game/Aki/UI/UIResources/UiActivity/Curve/Acitvity40/Dice/Curve_ScoreX.Curve_ScoreX";

	private const string ScoreFlightCurveYPath = "/Game/Aki/UI/UIResources/UiActivity/Curve/Acitvity40/Dice/Curve_ScoreY.Curve_ScoreY";

	private UCurveFloat? RulesNoticeCurve;

	private const string DefaultBattleCameraRowName = "DIceGameBatleCamera";

	private const string LastDieCameraRowName = "DIceGameBatleCamera_Closeup";

	private const int LastDieZoomInTimeoutMs = 1500;

	private const int LastDieZoomOutTimeoutMs = 1200;

	private const double FollowVerticalScale = 0.7;

	private const float FollowLagSpeed = 16f;

	private UiCameraHandleData? BaseCameraHandle;

	private UiCameraHandleData? LastDieCameraHandle;

	private int SingleDieRollAudioHandle;

	private bool FollowingLastDie;

	private long FollowingDieIncId = -1L;

	private FVectorDouble FollowArmOffset;

	private FVectorDouble FollowApexCameraLocation;

	private double FollowApexDieZ;

	private FVectorDouble FollowCurrentCameraLocation;

	internal int DiceShortClickCount { get; private set; }

	internal int DiceLongPressCount { get; private set; }

	internal int DiceSwipeSelectCount { get; private set; }

	private static (int Id, FVector2D Position)? DispatchingTouch => LguiEventSystemManager.Instance.LguiEventSystemActor?.DispatchingTouch;

	internal static DiceGameLastDieTimeline LastDieTimeline => DiceGameLastDieTimeline.Default;

	internal void BeginActionPresentation()
	{
		if (Visible)
		{
			UUIItem? instructionPanel = GetInstructionPanel();
			if (instructionPanel != null)
			{
				instructionPanel.SetUIActive(false);
			}
			Playing = true;
			LastGamepadFocusedDiceIncId = 0;
			PendingRestoreGamepadDiceFocusOnShow = false;
			ClearSideDicePanels();
			RefreshInteractionState();
		}
	}

	internal void PrepareRoundPresentation()
	{
		BeginActionPresentation();
		HideDieLabels();
		ScoreSelf?.SetVisible(visible: false);
		ScoreNpc?.SetVisible(visible: false);
	}

	[AsyncStateMachine(typeof(_003CPlayRoundEffectsAsync_003Ed__2))]
	internal UniTask PlayRoundEffectsAsync(IReadOnlyList<DiceGameMatchEffect> effects)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRoundEffectsAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effects = effects;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRoundEffectsAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void SetScoreCollapsed(bool self, bool collapsed)
	{
		GetScorePanel(self)?.SetCollapsed(collapsed);
	}

	internal void ExpandScoreForArrangedDice(bool self, bool forceShowZero = false)
	{
		if (forceShowZero && Visible)
		{
			DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
			if (currentMatch != null && currentMatch.IsSelfTurn == self)
			{
				DiceGameScorePanel? scorePanel = GetScorePanel(self);
				scorePanel?.SetVisible(visible: true);
				scorePanel?.RefreshDisplay(currentMatch.DisplayScore, currentMatch.ScoreDisplayEntries, self);
				SetScoreCollapsed(self, collapsed: false);
				return;
			}
		}
		SetScoreCollapsed(self, collapsed: false);
		RefreshScores();
	}

	[AsyncStateMachine(typeof(_003CPlayScoreClearAsync_003Ed__5))]
	internal UniTask PlayScoreClearAsync(bool self, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScoreClearAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScoreClearAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayScoreChangeAnimAsync_003Ed__6))]
	internal UniTask PlayScoreChangeAnimAsync(bool self, int score, int durationMs, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScoreChangeAnimAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.score = score;
		obj.durationMs = durationMs;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScoreChangeAnimAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayBankAnimAsync_003Ed__7))]
	internal UniTask PlayBankAnimAsync(bool self, int score, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBankAnimAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.score = score;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBankAnimAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayContinueAnimAsync_003Ed__8))]
	internal UniTask PlayContinueAnimAsync(bool self, int score, int durationMs, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayContinueAnimAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.score = score;
		obj.durationMs = durationMs;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayContinueAnimAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void SetFarkleScoreStyle(bool self, bool lost)
	{
		if (Visible)
		{
			GetScorePanel(self)?.SetLostStyle(lost);
		}
	}

	internal UniTask PlayHotDiceButtonPulseAsync(CancellationToken token)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int lifetime = Lifetime;
		return DiceGameUtil.PlayPulseAnimAsync(RollButton?.GetRootItem(), 1.08f, 280, () => Valid(lifetime) && !token.IsCancellationRequested, token);
	}

	public DiceGameBattleMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 29;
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
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(OnClickWeatherToggle));
		num++;
		span2[num] = (8, new Action<EToggleState>(OnRules));
		num++;
		span2[num] = (12, new Action<EToggleState>(OnEmotes));
		num++;
		span2[num] = (25, new Action(OnDiceRaycastClicked));
		num++;
		span2[num] = (28, new Action(OnOpponentDiceTipsClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__40))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshSession();
		ContinueButton?.ResetHotDiceHint();
		Visible = true;
		DiceGameMatchController.Instance.BattleMainView = this;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			UUIItem parentAsUIItem = item.GetParentAsUIItem();
			if (parentAsUIItem != null)
			{
				parentAsUIItem.SetUIActive(true);
			}
		}
		RefreshInteractionState();
		RefreshPopupToggleStates();
		RefreshState();
		RefreshPlaybackSpeed();
	}

	internal void RefreshPlaybackSpeed()
	{
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		PlaybackSpeedButton.Refresh(instance.PlaybackSpeed, instance.HasMatch && !instance.QuitRequested && !instance.Exiting);
	}

	internal void RefreshSession()
	{
		if (Generation != DiceGameMatchController.Instance.GetMatchVersion())
		{
			Lifetime++;
			Generation = DiceGameMatchController.Instance.GetMatchVersion();
			LastDiceHoverAudioTickMs = 0L;
			DiceGameMatchController.Instance.BoardPresentation?.ClearSwipeHoveredDice(clearCommitted: true);
			CancelDicePress();
			SetDiceHovered(-1L);
			ResetLastDieCamera(immediate: true);
			ContinueButton?.ResetHotDiceHint();
			TrialMission?.Clear();
			ResetFormalEffects();
			Playing = false;
			AutoFocusedTableDiceThisSelecting = false;
			LastGamepadFocusedDiceIncId = 0;
			PendingRestoreGamepadDiceFocusOnShow = false;
			HideDieLabels();
			ClearSideDicePanels();
			ClearWeatherBindings();
			UUIItem? instructionPanel = GetInstructionPanel();
			if (instructionPanel != null)
			{
				instructionPanel.SetUIActive(false);
			}
			DiceGameMatchController.Instance.BattleMainView = this;
		}
	}

	protected override void OnAfterShow()
	{
		RegisterMainViewCursor();
		EnsureFightInputProhibited();
		EnsureDefaultBattleCameraReady();
		RefreshInteractionState();
		RefreshState();
		StartDiceInput();
		TryRestoreGamepadDiceFocusAfterShow();
	}

	protected override void OnBeforeHide()
	{
		Invalidate();
	}

	protected override void OnAfterHideImplementImplement()
	{
		base.OnAfterHideImplementImplement();
		Invalidate();
	}

	protected override void OnBeforeDestroy()
	{
		Invalidate();
		ReleaseMatchAudioEvents();
		WeatherItems?.ClearChildren();
		WeatherItems = null;
		foreach (DiceGameAttackTipPanel attackTip in AttackTips)
		{
			attackTip.Unbind();
		}
		AttackTips.Clear();
		DieLabels.Clear();
		SelfSideDicePanel = null;
		EffectSequencePlayer?.Clear();
		FormalAnimationPlayer?.Clear();
		FormalAnimationPlayer = null;
		FlightCurveX = null;
		FlightCurveY = null;
		ScoreFlightCurveX = null;
		ScoreFlightCurveY = null;
		RulesNoticeCurve = null;
		EffectSequencePlayer = null;
	}

	private void Invalidate()
	{
		UnregisterMainViewCursor();
		ResetLastDieCamera(immediate: true);
		DiceGameMatchController.Instance.BoardPresentation?.ClearSwipeHoveredDice(clearCommitted: true);
		StopDiceInput();
		if (Visible)
		{
			Visible = false;
			LastDiceHoverAudioTickMs = 0L;
			RollButton?.SetVisible(visible: false);
			ContinueButton?.SetVisible(visible: false);
			StopButton?.SetVisible(visible: false);
			ScoreSelf?.SetVisible(visible: false);
			ScoreNpc?.SetVisible(visible: false);
			ContinueButton?.ResetHotDiceHint();
			UnbindEntityViews();
			HideDieLabels();
			ClearSideDicePanels();
			AutoFocusedTableDiceThisSelecting = false;
			PendingRestoreGamepadDiceFocusOnShow = LastGamepadFocusedDiceIncId > 0;
			Lifetime++;
			ResetFormalEffects();
			EffectSequencePlayer?.StopCurrentSequence();
			UiAudioSystem.Instance.StopViewBgm(this);
			DiceGameMatchController.Instance.SetShakeHeld(held: false);
			if (DiceGameMatchController.Instance.BattleMainView == this)
			{
				DiceGameMatchController.Instance.ClearBufferedDiceSelection();
				DiceGameMatchController.Instance.BattleMainView = null;
			}
			DiceGameMatchController.Instance.BoardPresentation?.SetInputEnabled(enabled: false);
		}
	}

	public bool IsShowCursor()
	{
		if (Visible)
		{
			return !IsDestroyOrDestroying;
		}
		return false;
	}

	private void RegisterMainViewCursor()
	{
		if (!ExtraCursorRegistered)
		{
			ExtraCursorRegistered = true;
			InputExtraShowCursorCenter.Instance.RegisterExtraRefreshData(MaskTag, this);
		}
	}

	private void UnregisterMainViewCursor()
	{
		if (ExtraCursorRegistered)
		{
			ExtraCursorRegistered = false;
			InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData(MaskTag);
			EventSystem.Instance.Emit(EEventName.RefreshCursor);
		}
	}

	private void EnsureFightInputProhibited()
	{
		if (!IsDestroyOrDestroying)
		{
			InputDistributeModel instance = InputDistributeModel.Instance;
			if (!instance.HasNotAllowFightInputViewIsOpen(ViewInfo.Name))
			{
				instance.AddNotAllowFightInputViewName(ViewInfo.Name);
				EventSystem.Instance.Emit(EEventName.OnAddNotAllowFightInputViewName);
			}
		}
	}

	private bool Valid(int lifetime)
	{
		if (Visible && lifetime == Lifetime)
		{
			return Generation == DiceGameMatchController.Instance.GetMatchVersion();
		}
		return false;
	}

	private void OnHelpClicked()
	{
		TutorialController.Instance.OpenExclusiveTutorial(EExclusiveTutorialType.DiceGame);
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnPopupViewOpened);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnPopupViewClosed);
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnPopupViewOpened));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnPopupViewClosed));
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChanged));
		base.OnRemoveEventListener();
	}

	private void OnClickWeatherToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 1)
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameWeatherView);
		}
		else
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.DiceGameWeatherView))
			{
				return;
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<int?>(UiManager.Instance.OpenViewAsync(EUiViewName.DiceGameWeatherView, DiceGameMatchModel.Instance.WeatherId), (Action<int?>)((int? id) =>
			{
				if (!id.HasValue && Visible)
				{
					SetPopupToggle(EComponents.WeatherToggle, open: false);
				}
			})));
		}
	}

	private void OnPopupViewOpened(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.DiceGameWeatherView)
		{
			SetPopupToggle(EComponents.WeatherToggle, open: true);
		}
		else if (viewName == EUiViewName.DiceGameRulesView)
		{
			SetPopupToggle(EComponents.RulesToggle, open: true);
			RefreshSideDiceAndEnsureFocusWhenRulesOpened();
		}
		else if (viewName == EUiViewName.DiceGameEmoteView)
		{
			SetPopupToggle(EComponents.EmoteToggle, open: true);
		}
	}

	private void OnPopupViewClosed(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.DiceGameWeatherView)
		{
			bool open = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameWeatherView);
			SetPopupToggle(EComponents.WeatherToggle, open);
		}
		else if (viewName == EUiViewName.DiceGameRulesView)
		{
			bool flag = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameRulesView);
			SetPopupToggle(EComponents.RulesToggle, flag);
			if (!flag)
			{
				DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
				if (currentMatch != null)
				{
					RefreshSideDicePanels(currentMatch);
					EnsureGamepadDiceFocusIfMissing();
				}
			}
		}
		else if (viewName == EUiViewName.DiceGameEmoteView)
		{
			bool open2 = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameEmoteView);
			SetPopupToggle(EComponents.EmoteToggle, open2);
		}
		else
		{
			if ((!(viewName == EUiViewName.TutorialPopView) && !(viewName == EUiViewName.TutorialView)) || !Visible || !Info.Instance.IsInGamepad())
			{
				return;
			}
			DiceGameMatchModel currentMatch2 = DiceGameMatchController.Instance.GetCurrentMatch();
			if (currentMatch2 != null)
			{
				RefreshSideDicePanels(currentMatch2);
			}
			UiNavigationViewManager.Instance.MarkCalculateCurrentPanelDirty();
			if (!UiNavigationGlobalData.IsBlockNavigation)
			{
				UUIItem val = FindPreferredVisibleDieLabel()?.GetNavigationFocusUiItem();
				if (val == null || !((UnrealObject)val).IsValid())
				{
					val = SelfSideDicePanel?.GetFirstActiveSlotRootItem();
				}
				if (val != null && ((UnrealObject)val).IsValid())
				{
					UiNavigationViewManager.Instance.SetNavigationFocusForView(val, checkDirty: true);
				}
			}
		}
	}

	private void SetPopupToggle(EComponents toggleComponent, bool open)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = ((!open) ? ((EToggleState)0) : ((EToggleState)1));
		UUIExtendToggle? extendToggle = GetExtendToggle((int)toggleComponent);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	private void OnRules(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 1)
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameRulesView);
			return;
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.DiceGameRulesView))
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<int?>(UiManager.Instance.OpenViewAsync(EUiViewName.DiceGameRulesView), (Action<int?>)((int? id) =>
			{
				if (!id.HasValue && Visible)
				{
					SetPopupToggle(EComponents.RulesToggle, open: false);
					DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
					if (currentMatch != null)
					{
						RefreshSideDicePanels(currentMatch);
						EnsureGamepadDiceFocusIfMissing();
					}
				}
			})));
		}
		RefreshSideDiceAndEnsureFocusWhenRulesOpened();
	}

	private void OnEmotes(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 1)
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameEmoteView);
		}
		else
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.DiceGameEmoteView))
			{
				return;
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<int?>(UiManager.Instance.OpenViewAsync(EUiViewName.DiceGameEmoteView), (Action<int?>)((int? id) =>
			{
				if (!id.HasValue && Visible)
				{
					SetPopupToggle(EComponents.EmoteToggle, open: false);
				}
			})));
		}
	}

	private void OnOpponentDiceTipsClicked()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		DiceGamePlayerDataComponent diceGamePlayerDataComponent = currentMatch?.NpcPlayer;
		if (!Visible || currentMatch == null || diceGamePlayerDataComponent == null || currentMatch.QuitRequested || currentMatch.Exiting)
		{
			return;
		}
		IReadOnlyList<DiceGameDiceDataComponent> dice = diceGamePlayerDataComponent.Dice;
		if (dice.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(dice.Count);
		DiceGameLoadout val = new DiceGameLoadout
		{
			CoreBadgeId = (diceGamePlayerDataComponent.CoreBadge?.ConfId ?? 0)
		};
		foreach (DiceGameBadgeDataComponent badge in diceGamePlayerDataComponent.Badges)
		{
			if (badge.ConfId > 0)
			{
				val.BadgeIds.Add(badge.ConfId);
			}
		}
		foreach (DiceGameDiceDataComponent item in dice)
		{
			if (item.ConfId > 0)
			{
				list.Add(item.ConfId);
				val.DiceConfIds.Add(item.ConfId);
			}
		}
		if (list.Count != 0)
		{
			DiceGameTipsView.OpenItems(list, EDiceGameTipsSource.Battle, 0, new DiceGameLoadoutSnapshot(val));
		}
	}

	public void ToggleDiceSelection(int incId)
	{
		DiceGameMatchController.Instance.ToggleDiceSelection(incId);
	}

	public bool SelectDiceByIncId(int incId)
	{
		return DiceGameMatchController.Instance.ToggleDiceSelection(incId);
	}

	public void ConfirmSelectionPreview()
	{
		DiceGameMatchController.Instance.ConfirmSelectionPreview();
	}

	public void RefreshState()
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (Visible && currentMatch != null && !Playing && !currentMatch.Fsm.IsBusy())
		{
			RefreshFlowState();
			RefreshScores();
			BindPlayerView(currentMatch.SelfPlayer, InfoSelf);
			BindPlayerView(currentMatch.NpcPlayer, InfoNpc);
			InfoSelf?.Refresh();
			InfoNpc?.Refresh();
			RestoreTrialTask(currentMatch.SelfPlayer?.CoreBadge?.GetBadgeTask());
			BindWeatherViews(currentMatch);
		}
	}

	internal void RefreshFlowState()
	{
		if (!Visible)
		{
			return;
		}
		RefreshInteractionState();
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch != null)
		{
			RefreshPopupToggleStates();
			RefreshInstruction(currentMatch);
			if (!Playing && !currentMatch.Fsm.IsBusy())
			{
				RefreshDieLabels(currentMatch);
				RefreshSideDicePanels(currentMatch);
				EnsureGamepadDiceFocusIfMissing();
			}
			else
			{
				ClearSideDicePanels();
			}
		}
	}

	private void RefreshPopupToggleStates()
	{
		bool open = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameWeatherView);
		SetPopupToggle(EComponents.WeatherToggle, open);
		bool open2 = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameRulesView);
		SetPopupToggle(EComponents.RulesToggle, open2);
		bool open3 = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameEmoteView);
		SetPopupToggle(EComponents.EmoteToggle, open3);
	}

	internal void RefreshScores()
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (Visible && currentMatch != null)
		{
			DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
			bool flag = (currentMatch.Fsm.DicePhase == DiceGameDicePhase.Selecting && (boardPresentation == null || !boardPresentation.FlowEnabled || boardPresentation.IsSelectionReady())) || currentMatch.RoundBank > 0;
			bool visible = currentMatch.IsSelfTurn & flag;
			bool visible2 = !currentMatch.IsSelfTurn & flag;
			ScoreSelf?.SetVisible(visible);
			ScoreNpc?.SetVisible(visible2);
			IReadOnlyList<DiceGameBattleScoreEntryData> scoreDisplayEntries = currentMatch.ScoreDisplayEntries;
			int total = 0;
			int total2 = 0;
			IReadOnlyList<DiceGameBattleScoreEntryData> entries = null;
			IReadOnlyList<DiceGameBattleScoreEntryData> entries2 = null;
			if (currentMatch.IsSelfTurn)
			{
				total = currentMatch.DisplayScore;
				entries = scoreDisplayEntries;
			}
			else
			{
				total2 = currentMatch.DisplayScore;
				entries2 = scoreDisplayEntries;
			}
			ScoreSelf?.RefreshDisplay(total, entries, self: true);
			ScoreNpc?.RefreshDisplay(total2, entries2, self: false);
		}
	}

	internal void RefreshSelectionPreview()
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (Visible && currentMatch != null)
		{
			RefreshScores();
			RefreshDieLabels(currentMatch);
			InfoSelf?.RefreshDamagePreview();
			InfoNpc?.RefreshDamagePreview();
			RefreshInteractionState();
		}
	}

	internal void RefreshScorePreview()
	{
		if (Visible && DiceGameMatchController.Instance.GetCurrentMatch() != null)
		{
			RefreshScores();
			RefreshInteractionState();
		}
	}

	internal void RefreshDamagePreview()
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (!Visible || currentMatch == null)
		{
			return;
		}
		InfoSelf?.RefreshDamagePreview();
		InfoNpc?.RefreshDamagePreview();
		IReadOnlyList<int> readOnlyList = currentMatch.SelectionState.Snapshot();
		foreach (DiceGameAttackTipPanel attackTip in AttackTips)
		{
			DiceGameDiceDataComponent diceData = attackTip.GetDiceData();
			if (diceData != null)
			{
				bool selected = currentMatch.IsSelfTurn && currentMatch.PreviewConfirmed && NoLinq.Contains<int>((IEnumerable<int>)readOnlyList, diceData.IncId);
				attackTip.Refresh(selected);
			}
		}
	}

	internal void RefreshDicePresentation(IReadOnlyList<int>? grabbedDice = null)
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (Visible && currentMatch != null)
		{
			RefreshDieLabels(currentMatch, grabbedDice);
			RefreshSideDicePanels(currentMatch);
		}
	}

	internal void RefreshRoundPresentation()
	{
		LastGamepadFocusedDiceIncId = 0;
		PendingRestoreGamepadDiceFocusOnShow = false;
		RefreshScores();
		HideDieLabels();
		RefreshFlowState();
	}

	internal void RefreshPlayerData(int incId)
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch != null)
		{
			DiceGamePlayerDataComponent player = currentMatch.GetPlayer(incId);
			if (player != null)
			{
				GetInfoPanel(!player.IsNpc())?.Refresh();
			}
		}
	}

	internal void RefreshWeatherCounters()
	{
		if (!Visible || WeatherItems == null)
		{
			return;
		}
		foreach (DiceGameWeatherItem layoutItem in WeatherItems.GetLayoutItemList())
		{
			layoutItem.RefreshCounter();
		}
	}

	internal void PrepareInitialEntityViews(DiceGameMatchModel model)
	{
		BindPlayerView(model.SelfPlayer, InfoSelf);
		BindPlayerView(model.NpcPlayer, InfoNpc);
		InfoSelf?.Refresh();
		InfoNpc?.Refresh();
		RollButton?.SetVisible(visible: false);
		ContinueButton?.SetVisible(visible: false);
		StopButton?.SetVisible(visible: false);
		ScoreSelf?.SetVisible(visible: false);
		ScoreNpc?.SetVisible(visible: false);
		UUIItem? instructionPanel = GetInstructionPanel();
		if (instructionPanel != null)
		{
			instructionPanel.SetUIActive(false);
		}
		TrialMission?.SetUiActive(visibility: false);
		HideDieLabels();
		RefreshInteractionState();
	}

	private void BindPlayerView(DiceGamePlayerDataComponent? playerData, DiceGameBattleInfoPanel? panel)
	{
		if (playerData != null && panel != null)
		{
			(playerData.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>())?.Bind(panel);
		}
	}

	private void UnbindEntityViews()
	{
		ClearWeatherBindings();
		InfoSelf?.UnbindEntityViews();
		InfoNpc?.UnbindEntityViews();
	}

	internal void HideDieLabels()
	{
		AutoFocusedTableDiceThisSelecting = false;
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			dieLabel.SetGamepadInteractive(interactive: false);
			dieLabel.Bind(0);
			dieLabel.SetUiActive(visibility: false);
		}
		foreach (DiceGameAttackTipPanel attackTip in AttackTips)
		{
			attackTip.Unbind();
		}
	}

	private void RefreshDieLabels(DiceGameMatchModel runtime, IReadOnlyList<int>? grabbedDice = null)
	{
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		bool flag = boardPresentation?.IsDiceMotionRunning() ?? false;
		bool flag2 = boardPresentation?.IsSelectionReady() ?? false;
		if ((!runtime.IsSelfTurn | flag) || !flag2)
		{
			HideDieLabels();
			return;
		}
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		foreach (DiceGameAttackTipPanel attackTip in AttackTips)
		{
			DiceGameDiceDataComponent diceData = attackTip.GetDiceData();
			if (diceData != null && (diceData.State != DiceGameDiceState.OnTable || runtime.GetDicePresentation(diceData.IncId) != diceData))
			{
				attackTip.Unbind();
			}
		}
		List<(int, int, DiceGameDiceSelectionStyle, FVector2D)> list = new List<(int, int, DiceGameDiceSelectionStyle, FVector2D)>();
		if (runtime.Fsm.DicePhase == DiceGameDicePhase.Selecting && uiRootItem != null && boardPresentation != null && boardPresentation.FlowEnabled)
		{
			IReadOnlyList<int> selected = grabbedDice ?? runtime.SelectionState.Snapshot();
			foreach (DiceGameDiceThrowResult diceThrowResult in runtime.GetDiceThrowResults())
			{
				DiceGameDiceDataComponent diceGameDiceDataComponent = runtime.GetEntity(diceThrowResult.DiceUnitIncId)?.GetComponent<DiceGameDiceDataComponent>();
				bool flag3 = grabbedDice != null && NoLinq.Contains<int>((IEnumerable<int>)grabbedDice, diceThrowResult.DiceUnitIncId);
				if (diceGameDiceDataComponent != null && !diceGameDiceDataComponent.OwnerPlayer.IsNpc() && (diceGameDiceDataComponent.State == DiceGameDiceState.OnTable || (flag3 && diceGameDiceDataComponent.State == DiceGameDiceState.Grabbed)) && runtime.TryGetDicePoint(diceThrowResult.DiceUnitIncId, out var point) && boardPresentation.GetDieScreenPosition(diceThrowResult.DiceUnitIncId, out var position))
				{
					DiceGameDiceSelectionStyle selectionStyle = DiceGameBoardPresentation.GetSelectionStyle(diceGameDiceDataComponent, selected, grabbedDice != null || runtime.PreviewConfirmed);
					list.Add((diceThrowResult.DiceUnitIncId, point, selectionStyle, position));
				}
			}
		}
		foreach (DiceGameDieLabel label in DieLabels)
		{
			if (!NoLinq.Any<(int, int, DiceGameDiceSelectionStyle, FVector2D)>((IEnumerable<(int, int, DiceGameDiceSelectionStyle, FVector2D)>)list, (Func<(int, int, DiceGameDiceSelectionStyle, FVector2D), bool>)(((int IncId, int Point, DiceGameDiceSelectionStyle Style, FVector2D Position) die) => die.IncId == label.IncId)))
			{
				label.SetGamepadInteractive(interactive: false);
				label.Bind(0);
				label.SetUiActive(visibility: false);
			}
		}
		foreach (var item2 in list)
		{
			DiceGameDieLabel dieLabel = GetDieLabel(item2.Item1);
			if (dieLabel == null)
			{
				break;
			}
			UUIItem? rootItem = dieLabel.GetRootItem();
			bool flag4 = rootItem != null && rootItem.IsUIActiveSelf();
			dieLabel.Bind(item2.Item1);
			dieLabel.SetScreenPosition(item2.Item4, uiRootItem);
			int item = item2.Item2;
			dieLabel.Refresh(item, item2.Item3);
			if (!flag4)
			{
				dieLabel.ResetInteractionVisuals();
			}
			bool swipeCandidateHighlighted = NoLinq.Contains<int>((IEnumerable<int>)PendingSwipeDiceIncIds, item2.Item1);
			dieLabel.SetSwipeCandidateHighlighted(swipeCandidateHighlighted);
			dieLabel.SetUiActive(visibility: true);
			dieLabel.SetGamepadInteractive(Info.Instance.IsInGamepad());
			bool selected2 = item2.Item3 != DiceGameDiceSelectionStyle.Normal;
			RefreshDiceAttackTip(runtime, item2.Item1, item2.Item4, uiRootItem, selected2);
		}
		foreach (DiceGameAttackTipPanel attackTip2 in AttackTips)
		{
			DiceGameDiceDataComponent diceData2 = attackTip2.GetDiceData();
			if (diceData2 != null && !NoLinq.Any<DiceGameDieLabel>((IEnumerable<DiceGameDieLabel>)DieLabels, (Func<DiceGameDieLabel, bool>)((DiceGameDieLabel diceGameDieLabel) => diceGameDieLabel.IncId == diceData2.IncId)))
			{
				attackTip2.SetUiActive(visibility: false);
			}
		}
		if (grabbedDice == null && list.Count > 0 && runtime.Fsm.DicePhase == DiceGameDicePhase.Selecting)
		{
			TryAutoFocusFirstTableDie();
		}
		else if (list.Count == 0)
		{
			AutoFocusedTableDiceThisSelecting = false;
		}
	}

	private DiceGameDieLabel? GetDieLabel(int incId)
	{
		DiceGameDieLabel diceGameDieLabel = null;
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			if (dieLabel.IncId == incId)
			{
				return dieLabel;
			}
			if (dieLabel.IncId == 0 && diceGameDieLabel == null)
			{
				diceGameDieLabel = dieLabel;
			}
		}
		return diceGameDieLabel;
	}

	private void RefreshDiceAttackTip(DiceGameMatchModel model, int diceIncId, FVector2D screenPosition, UUIItem canvasRoot, bool selected)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		DiceGameDiceDataComponent dicePresentation = model.GetDicePresentation(diceIncId);
		DiceGameDiceViewComponent diceGameDiceViewComponent = dicePresentation?.GetEntity()?.GetComponent<DiceGameDiceViewComponent>();
		if (diceGameDiceViewComponent == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][AttackTip] dice view missing MatchId={model.MatchId} DiceIncId={diceIncId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DiceGameAttackTipPanel diceGameAttackTipPanel = diceGameDiceViewComponent.GetAttackTip();
		if (diceGameAttackTipPanel == null)
		{
			foreach (DiceGameAttackTipPanel attackTip in AttackTips)
			{
				if (attackTip.GetDiceData() == null)
				{
					attackTip.Bind(diceGameDiceViewComponent, dicePresentation);
					diceGameAttackTipPanel = attackTip;
					break;
				}
			}
		}
		if (diceGameAttackTipPanel == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][AttackTip] no available dice tip MatchId={model.MatchId} DiceIncId={diceIncId}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			diceGameAttackTipPanel.SetScreenPosition(screenPosition, canvasRoot);
			diceGameDiceViewComponent.RefreshAttackTip(selected && model.IsSelfTurn && model.PreviewConfirmed);
		}
	}

	internal void RefreshInteractionState()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (!Visible)
		{
			return;
		}
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		PopupCaptionItem? caption = Caption;
		if (caption != null)
		{
			((UUISelectableComponent)caption.GetCloseBtn()).SetSelfInteractive(instance.CanOpenQuitConfirmation());
		}
		DiceGameMatchModel currentMatch = instance.GetCurrentMatch();
		if (currentMatch == null)
		{
			RollButton?.SetVisible(visible: false);
			ContinueButton?.SetVisible(visible: false);
			StopButton?.SetVisible(visible: false);
			return;
		}
		RefreshPlaybackSpeed();
		bool num = currentMatch.IsSelfTurn && DiceGameMatchController.Instance.LastSettleNotify == null;
		bool flag = DiceGameMatchController.Instance.CanOperateMatch() && !Playing;
		bool uIActive = NoLinq.Any<DiceGameEmoteConfig>((IEnumerable<DiceGameEmoteConfig>)DiceGamePresentationConfig.GetEmotes(), (Func<DiceGameEmoteConfig, bool>)((DiceGameEmoteConfig emote) => emote.Id > 0 && DiceGamePresentationConfig.IsValidAssetPath(emote.Icon)));
		UUIExtendToggle? extendToggle = GetExtendToggle(12);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		DiceGameDicePhase dicePhase = currentMatch.Fsm.DicePhase;
		bool flag2 = instance.CanRollDice() && !Playing;
		bool flag3 = num && dicePhase == DiceGameDicePhase.Selecting;
		bool flag4 = currentMatch.Fsm.IsSelectPreviewBusy();
		bool inputBlocked = !flag3 || !flag;
		RollButton?.SetVisible(flag2);
		ContinueButton?.SetVisible(flag3);
		StopButton?.SetVisible(flag3);
		RollButton?.SetEnabled(flag2);
		ContinueButton?.SetEnabled(flag3);
		ContinueButton?.SetInputBlocked(inputBlocked);
		bool flag5 = instance.ShouldShowHotDiceHint();
		ContinueButton?.SetHotDiceHint((flag3 && (!Playing | flag4)) & flag5);
		StopButton?.SetEnabled(flag3);
		StopButton?.SetInputBlocked(inputBlocked);
		RefreshBankBonus(currentMatch);
	}

	internal void FinishActionPresentation()
	{
		if (Visible)
		{
			Playing = false;
			RefreshDicePresentation();
		}
	}

	internal void AbortActionPresentation()
	{
		if (Visible)
		{
			Lifetime++;
			Playing = false;
			ResetFormalEffects();
			EffectSequencePlayer?.StopCurrentSequence();
			UUIItem? instructionPanel = GetInstructionPanel();
			if (instructionPanel != null)
			{
				instructionPanel.SetUIActive(false);
			}
			RefreshInteractionState();
		}
	}

	internal void TryTriggerAllDiceSelectedGuide(DiceGameMatchModel model, IReadOnlyList<int> selectedIncIds)
	{
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		if (!Visible || Generation != instance.GetMatchVersion() || model != instance.GetCurrentMatch() || !model.IsSelfTurn || model.Fsm.DicePhase != DiceGameDicePhase.Selecting || model.SelfPlayer == null)
		{
			return;
		}
		bool flag = false;
		foreach (DiceGameDiceDataComponent die in model.SelfPlayer.Dice)
		{
			if (die.State == DiceGameDiceState.OnTable)
			{
				flag = true;
				if (!NoLinq.Contains<int>((IEnumerable<int>)selectedIncIds, die.IncId))
				{
					return;
				}
			}
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DiceGameAllDiceGrabbed");
		}
	}

	private UUIItem? GetInstructionPanel()
	{
		return GetItem(13);
	}

	private UUIText? GetInstructionText()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UUIItem instructionPanel = GetInstructionPanel();
		if (instructionPanel == null)
		{
			return null;
		}
		TArray<UUIItem> attachUIChildren = instructionPanel.GetAttachUIChildren();
		for (int i = 0; i < attachUIChildren.Num(); i++)
		{
			UUIItem val = attachUIChildren.Get(i);
			object obj;
			if (val == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)val).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
			}
			UUIText val2 = (UUIText)((obj is UUIText) ? obj : null);
			if (val2 != null)
			{
				return val2;
			}
		}
		return null;
	}

	private void BindWeatherViews(DiceGameMatchModel model, Action? completed = null)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (WeatherItems == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] weather layout is unavailable.", default(ReadOnlySpan<(string, object)>));
			completed?.Invoke();
			return;
		}
		List<DiceGameWeatherDataComponent> list = new List<DiceGameWeatherDataComponent>();
		foreach (DiceGameEntityDataComponent value in model.EntitiesByIncId.Values)
		{
			if (value is DiceGameWeatherDataComponent item)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0 && model.WeatherId > 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] weather entity missing MatchId={model.MatchId} WeatherId={model.WeatherId}", default(ReadOnlySpan<(string, object)>));
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(list.Count > 0);
			}
		}
		WeatherItems.RefreshByData(list, completed);
	}

	[AsyncStateMachine(typeof(_003CBindWeatherViewsAsync_003Ed__92))]
	internal UniTask BindWeatherViewsAsync(DiceGameMatchModel model, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBindWeatherViewsAsync_003Ed__92 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.model = model;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindWeatherViewsAsync_003Ed__92>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal bool IsWeatherBindingCurrent(DiceGameWeatherDataComponent data)
	{
		if (!Visible || IsDestroyOrDestroying || Generation != DiceGameMatchController.Instance.GetMatchVersion())
		{
			return false;
		}
		if (DiceGameMatchModel.Instance.EntitiesByIncId.TryGetValue(data.IncId, out DiceGameEntityDataComponent value))
		{
			return value == data;
		}
		return false;
	}

	private void ClearWeatherBindings()
	{
		if (WeatherItems == null)
		{
			return;
		}
		foreach (DiceGameWeatherItem layoutItem in WeatherItems.GetLayoutItemList())
		{
			layoutItem.Clear();
		}
		WeatherItems.RefreshByData(Array.Empty<DiceGameWeatherDataComponent>());
	}

	private void RefreshInstruction(DiceGameMatchModel runtime)
	{
		if (Playing)
		{
			return;
		}
		bool flag = runtime.IsSelfTurn && runtime.Fsm.DicePhase == DiceGameDicePhase.Selecting && DiceGameMatchModel.Instance.PresentationReady && !DiceGameMatchModel.Instance.ActionGateClosed;
		UUIItem? instructionPanel = GetInstructionPanel();
		if (instructionPanel != null)
		{
			instructionPanel.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		UUIText instructionText = GetInstructionText();
		if (instructionText != null)
		{
			LguiUtil.Instance.SetLocalTextNew(instructionText, "PrefabTextItem_1889295673_Text");
			((UUIItem)instructionText).SetAlpha(1f);
			UUIItem? instructionPanel2 = GetInstructionPanel();
			if (instructionPanel2 != null)
			{
				instructionPanel2.SetUIActive(true);
			}
		}
	}

	internal void PlayEmoteAnim(bool self, int id)
	{
		((!self) ? InfoNpc : InfoSelf)?.PlayEmoteAnim(id);
	}

	internal UniTask PlayEmoteAnimAsync(bool self, int id, CancellationToken cancellationToken)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch == null)
		{
			throw new InvalidOperationException("DiceGame match is unavailable.");
		}
		int? num = ((!self) ? currentMatch.NpcIncId : currentMatch.SelfIncId);
		if (!num.HasValue)
		{
			throw new InvalidOperationException("DiceGame player animation entity ID is unavailable.");
		}
		return (currentMatch.GetEntity(num.Value)?.GetComponent<DiceGamePlayerViewComponent>() ?? throw new InvalidOperationException("DiceGame player animation view is unavailable.")).PlayEmoteAnimAsync(id, cancellationToken);
	}

	private DiceGameBattleInfoPanel? GetInfoPanel(bool self)
	{
		if (self)
		{
			return InfoSelf;
		}
		return InfoNpc;
	}

	private DiceGameScorePanel? GetScorePanel(bool self)
	{
		if (self)
		{
			return ScoreSelf;
		}
		return ScoreNpc;
	}

	internal bool IsDiceSwipeInProgress()
	{
		return DiceGesturePhase == EDicePointerGesturePhase.Swiping;
	}

	private void StartDiceInput()
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		if (!((UnrealScriptStructProxy)(object)DiceHitEventHandle != (UnrealScriptStructProxy)null))
		{
			DiceRaycastButton = GetButton(25);
			DiceInputEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
			if (DiceRaycastButton == null || DiceInputEventSystem == null || !((UnrealObject)DiceInputEventSystem).IsValid())
			{
				throw new InvalidOperationException("Dice raycast input components are unavailable.");
			}
			DiceRaycastButton.OnPointDownCallBack.Bind((Action)OnDiceRaycastPressed);
			DiceRaycastButton.OnPointUpCallBack.Bind((Action)OnDiceRaycastReleased);
			DiceRaycastButton.OnPointCancelCallBack.Bind((Action)OnDiceRaycastCancelled);
			DiceRaycastButton.OnPointEnterCallBack.Bind((Action)OnDiceRaycastEntered);
			DiceRaycastButton.OnPointExitCallBack.Bind((Action)OnDiceRaycastExited);
			DiceRaycastButton.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDiceRaycastBeginDrag);
			DiceRaycastButton.OnPointerDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDiceRaycastDrag);
			DiceRaycastButton.OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDiceRaycastEndDrag);
			((UUISelectableComponent)DiceRaycastButton).OnSelfInteractiveChanged.Bind((Action<bool>)OnDiceRaycastInteractiveChanged);
			DiceHitDelegate = new FLGUIHitDynamicDelegate();
			DiceHitDelegate.Bind((Action<bool, FHitResult, USceneComponent>)OnDiceRaycastHit);
			DiceHitEventHandle = DiceInputEventSystem.RegisterHitEvent(ref DiceHitDelegate);
			RefreshDiceRaycastInput();
		}
	}

	private void StopDiceInput()
	{
		CancelDicePress();
		SetDiceHovered(-1L);
		if (DiceInputEventSystem != null && ((UnrealObject)DiceInputEventSystem).IsValid() && (UnrealScriptStructProxy)(object)DiceHitEventHandle != (UnrealScriptStructProxy)null)
		{
			DiceInputEventSystem.UnregisterHitEvent(ref DiceHitEventHandle);
		}
		DiceHitEventHandle = null;
		FLGUIHitDynamicDelegate? diceHitDelegate = DiceHitDelegate;
		if (diceHitDelegate != null)
		{
			((FScriptDelegate)diceHitDelegate).Unbind();
		}
		DiceHitDelegate = null;
		DiceInputEventSystem = null;
		if (DiceRaycastButton != null && ((UnrealObject)DiceRaycastButton).IsValid())
		{
			((FScriptDelegate)DiceRaycastButton.OnPointDownCallBack).Unbind();
			((FScriptDelegate)DiceRaycastButton.OnPointUpCallBack).Unbind();
			((FScriptDelegate)DiceRaycastButton.OnPointCancelCallBack).Unbind();
			((FScriptDelegate)DiceRaycastButton.OnPointEnterCallBack).Unbind();
			((FScriptDelegate)DiceRaycastButton.OnPointExitCallBack).Unbind();
			((FScriptDelegate)DiceRaycastButton.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)DiceRaycastButton.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)DiceRaycastButton.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)((UUISelectableComponent)DiceRaycastButton).OnSelfInteractiveChanged).Unbind();
			((UUISelectableComponent)DiceRaycastButton).SetSelfInteractive(false);
		}
		DiceRaycastButton = null;
	}

	internal void RefreshDiceRaycastInput()
	{
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		bool flag = Visible && boardPresentation != null && boardPresentation.IsInputEnabled();
		UUIButtonComponent diceRaycastButton = DiceRaycastButton;
		if (diceRaycastButton != null && ((UnrealObject)diceRaycastButton).IsValid() && ((UUISelectableComponent)diceRaycastButton).GetSelfInteractive() != flag)
		{
			((UUISelectableComponent)diceRaycastButton).SetSelfInteractive(flag);
		}
		if (!flag)
		{
			CancelDicePress();
			SetDiceHovered(-1L);
			ClearSideDicePanels();
			return;
		}
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch != null)
		{
			RefreshSideDicePanels(currentMatch);
		}
	}

	private bool CanReceiveDicePointer()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent diceRaycastButton = DiceRaycastButton;
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		if (!Visible || diceRaycastButton == null || !((UnrealObject)diceRaycastButton).IsValid() || boardPresentation == null || !boardPresentation.IsInputEnabled())
		{
			return false;
		}
		bool selfInteractive = ((UUISelectableComponent)diceRaycastButton).GetSelfInteractive();
		bool flag = ((UUISelectableComponent)diceRaycastButton).IsInteractable();
		UUIItem val = ((ULGUIBehaviour)diceRaycastButton).RootUIComp.Get();
		if (selfInteractive & flag)
		{
			return val != null;
		}
		return false;
	}

	private bool TryResolveMouseDicePointer(out long id, out FVector2D screenPosition, bool allowDragging)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		id = -1L;
		screenPosition = default;
		bool flag = CanReceiveDicePointer();
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		if (!flag || pointerEventData == null || (int)pointerEventData.inputType != 0 || (int)pointerEventData.mouseButtonType != 0)
		{
			return false;
		}
		if (!allowDragging && pointerEventData.isDragging)
		{
			return false;
		}
		screenPosition = new FVector2D(pointerEventData.pointerPosition.X, pointerEventData.pointerPosition.Y);
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		if ((boardPresentation == null || !boardPresentation.TryHitDiceAtScreenPosition(screenPosition, out id)) && !allowDragging && HoveredDiceId >= 0 && MathF.Abs(screenPosition.X - LastDicePointerX) <= 1E-08f && MathF.Abs(screenPosition.Y - LastDicePointerY) <= 1E-08f)
		{
			id = HoveredDiceId;
		}
		LastDicePointerX = screenPosition.X;
		LastDicePointerY = screenPosition.Y;
		return true;
	}

	private long HitDiceAtScreenPosition(FVector2D screenPosition)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		if (!CanReceiveDicePointer() || boardPresentation == null)
		{
			return -1L;
		}
		if (!boardPresentation.TryHitDiceAtScreenPosition(screenPosition, out var id))
		{
			return -1L;
		}
		return id;
	}

	private bool TryGetActiveGesturePointerScreenPosition(ULGUIPointerEventData? pointer, out FVector2D screenPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		screenPosition = default;
		if (pointer == null || !ActivePointerId.HasValue || pointer.pointerID != ActivePointerId.Value)
		{
			return false;
		}
		if (!PressedTouchId.HasValue && (int)pointer.inputType != 0)
		{
			return false;
		}
		screenPosition = new FVector2D(pointer.pointerPosition.X, pointer.pointerPosition.Y);
		return true;
	}

	private void OnDiceRaycastPressed()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		(int, FVector2D)? dispatchingTouch = DispatchingTouch;
		if (dispatchingTouch.HasValue)
		{
			(int, FVector2D) valueOrDefault = dispatchingTouch.GetValueOrDefault();
			if (!ActivePointerId.HasValue)
			{
				SetDiceHovered(-1L);
				long num = HitDiceAtScreenPosition(valueOrDefault.Item2);
				bool flag = DiceGameMatchController.Instance.CanSwipeSelectDice();
				if (num >= 0 || flag)
				{
					BeginPointerDiceGesture(num, valueOrDefault.Item1, isTouch: true, valueOrDefault.Item2);
				}
			}
		}
		else
		{
			if (PressedTouchId.HasValue || Info.Instance.IsInGamepad())
			{
				return;
			}
			if (!TryResolveMouseDicePointer(out var id, out var screenPosition, allowDragging: false))
			{
				CancelDicePress();
				return;
			}
			bool flag2 = DiceGameMatchController.Instance.CanSwipeSelectDice();
			if (id < 0 && !flag2)
			{
				CancelDicePress();
			}
			else
			{
				BeginPointerDiceGesture(id, 0, isTouch: false, screenPosition);
			}
		}
	}

	private void BeginPointerDiceGesture(long hitId, int pointerId, bool isTouch, FVector2D screenPosition)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (hitId >= 0)
		{
			BeginDicePress(hitId);
		}
		else
		{
			CancelDicePress();
			DiceGesturePhase = EDicePointerGesturePhase.PendingIntent;
		}
		ActivePointerId = pointerId;
		if (isTouch)
		{
			PressedTouchId = pointerId;
		}
		PressStartScreenPosition = screenPosition;
		LastSwipeSampleScreenPosition = screenPosition;
	}

	private void OnDiceRaycastReleased()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsInGamepad();
		if (!(!DispatchingTouch.HasValue & flag) && PressedTouchId == DispatchingTouch?.Id)
		{
			StopDiceLongPressTimer();
			if (DiceGesturePhase == EDicePointerGesturePhase.Swiping && !LguiDragActive)
			{
				CommitSwipeSelection();
			}
			int dicePressVersion = DicePressVersion;
			UniTaskExtensions.Forget(ClearReleasedDicePressAsync(dicePressVersion));
		}
	}

	[AsyncStateMachine(typeof(_003CClearReleasedDicePressAsync_003Ed__144))]
	private UniTask ClearReleasedDicePressAsync(int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearReleasedDicePressAsync_003Ed__144 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearReleasedDicePressAsync_003Ed__144>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnDiceRaycastClicked()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (PressedTouchId != DispatchingTouch?.Id)
		{
			return;
		}
		EDicePointerGesturePhase diceGesturePhase = DiceGesturePhase;
		if ((uint)(diceGesturePhase - 2) <= 2u)
		{
			if (DiceGesturePhase == EDicePointerGesturePhase.Swiping)
			{
				CommitSwipeSelection();
			}
			bool hasValue = PressedTouchId.HasValue;
			CancelDicePress();
			if (hasValue)
			{
				SetDiceHovered(-1L);
			}
			return;
		}
		(int, FVector2D)? dispatchingTouch = DispatchingTouch;
		if (dispatchingTouch.HasValue)
		{
			long hitId = HitDiceAtScreenPosition(dispatchingTouch.GetValueOrDefault().Item2);
			CompleteDiceClick(hitId);
		}
		else if (!Info.Instance.IsInGamepad())
		{
			if (!TryResolveMouseDicePointer(out var id, out var _, allowDragging: true))
			{
				CancelDicePress();
			}
			else
			{
				CompleteDiceClick(id);
			}
		}
	}

	private void OnDiceRaycastCancelled()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsInGamepad();
		if (!DispatchingTouch.HasValue & flag)
		{
			CancelDicePress();
			return;
		}
		(int, FVector2D)? dispatchingTouch = DispatchingTouch;
		if (dispatchingTouch.HasValue)
		{
			(int, FVector2D) valueOrDefault = dispatchingTouch.GetValueOrDefault();
			if (PressedTouchId != valueOrDefault.Item1)
			{
				return;
			}
		}
		if (DiceGesturePhase == EDicePointerGesturePhase.Swiping)
		{
			StopDiceLongPressTimer();
			if (!LguiDragActive)
			{
				CommitSwipeSelection();
				bool hasValue = PressedTouchId.HasValue;
				CancelDicePress();
				if (hasValue)
				{
					SetDiceHovered(-1L);
				}
			}
			else
			{
				int dicePressVersion = DicePressVersion;
				UniTaskExtensions.Forget(ClearReleasedDicePressAsync(dicePressVersion));
			}
		}
		else
		{
			CancelDicePress();
		}
	}

	private bool OnDiceRaycastBeginDrag(ULGUIPointerEventData? pointer)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetActiveGesturePointerScreenPosition(pointer, out var screenPosition))
		{
			return true;
		}
		LguiDragActive = true;
		AdvancePointerDiceSwipe(screenPosition, dragStartedByLgui: true);
		return true;
	}

	private bool OnDiceRaycastDrag(ULGUIPointerEventData? pointer)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetActiveGesturePointerScreenPosition(pointer, out var screenPosition))
		{
			return true;
		}
		LguiDragActive = true;
		AdvancePointerDiceSwipe(screenPosition, dragStartedByLgui: true);
		return true;
	}

	private bool OnDiceRaycastEndDrag(ULGUIPointerEventData? pointer)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetActiveGesturePointerScreenPosition(pointer, out var screenPosition))
		{
			return true;
		}
		LguiDragActive = false;
		if (DiceGesturePhase == EDicePointerGesturePhase.Swiping)
		{
			SampleSwipeSegment(screenPosition);
			CommitSwipeSelection();
		}
		if (PressedTouchId.HasValue)
		{
			SetDiceHovered(-1L);
		}
		int dicePressVersion = DicePressVersion;
		UniTaskExtensions.Forget(ClearReleasedDicePressAsync(dicePressVersion));
		return true;
	}

	private void AdvancePointerDiceSwipe(FVector2D currentScreenPosition, bool dragStartedByLgui)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		if (DiceGesturePhase == EDicePointerGesturePhase.Idle)
		{
			return;
		}
		if (!CanReceiveDicePointer())
		{
			CancelDicePress();
			SetDiceHovered(-1L);
			return;
		}
		if (DiceGesturePhase == EDicePointerGesturePhase.LongPressing)
		{
			LastSwipeSampleScreenPosition = currentScreenPosition;
			return;
		}
		if (DiceGesturePhase == EDicePointerGesturePhase.Swiping)
		{
			SampleSwipeSegment(currentScreenPosition);
			return;
		}
		long num = HitDiceAtScreenPosition(currentScreenPosition);
		float num2 = currentScreenPosition.X - PressStartScreenPosition.X;
		float num3 = currentScreenPosition.Y - PressStartScreenPosition.Y;
		float num4 = num2 * num2 + num3 * num3;
		float num5 = 18f;
		bool flag = num4 >= num5 * num5;
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		if (!instance.CanSwipeSelectDice())
		{
			if (PressedTouchId.HasValue)
			{
				if (flag || ((PressedDiceId >= 0 && num != PressedDiceId) & dragStartedByLgui))
				{
					CancelDicePress();
				}
			}
			else if (PressedDiceId >= 0 && num != PressedDiceId)
			{
				CancelDicePress();
				SetDiceHovered(num);
			}
			return;
		}
		DiceGameDiceInteraction diceGameDiceInteraction = DiceGameDiceInteraction.None;
		if (num >= 0)
		{
			diceGameDiceInteraction = instance.GetDiceInteraction(num);
		}
		bool num6 = num >= 0 && num != PressedDiceId && diceGameDiceInteraction == DiceGameDiceInteraction.Select;
		bool flag2 = PressedDiceId >= 0 && num != PressedDiceId && (dragStartedByLgui | flag);
		bool flag3 = PressedDiceId < 0 && ((dragStartedByLgui | flag) || diceGameDiceInteraction == DiceGameDiceInteraction.Select);
		if (!(num6 | flag | flag2 | flag3))
		{
			if (!PressedTouchId.HasValue && PressedDiceId >= 0)
			{
				SetDiceHovered(PressedDiceId);
			}
			return;
		}
		StopDiceLongPressTimer();
		DiceGesturePhase = EDicePointerGesturePhase.Swiping;
		if (PressedDiceId >= 0 && PressedDiceId <= int.MaxValue)
		{
			TryApplySwipeSelection((int)PressedDiceId);
		}
		SampleSwipeSegment(currentScreenPosition);
	}

	private void SampleSwipeSegment(FVector2D currentScreenPosition)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		bool flag = instance.CanSwipeSelectDice();
		bool flag2 = CanReceiveDicePointer();
		if (!flag || !flag2)
		{
			CancelDicePress();
			SetDiceHovered(-1L);
			return;
		}
		float num = currentScreenPosition.X - LastSwipeSampleScreenPosition.X;
		float num2 = currentScreenPosition.Y - LastSwipeSampleScreenPosition.Y;
		float num3 = MathF.Sqrt(num * num + num2 * num2);
		int num4 = 1;
		if (num3 > 24f)
		{
			int val = (int)MathF.Ceiling(num3 / 24f);
			num4 = Math.Min(16, Math.Max(1, val));
		}
		long num5 = -1L;
		for (int i = 1; i <= num4; i++)
		{
			float num6 = (float)i / (float)num4;
			FVector2D screenPosition = new FVector2D(LastSwipeSampleScreenPosition.X + num * num6, LastSwipeSampleScreenPosition.Y + num2 * num6);
			long num7 = HitDiceAtScreenPosition(screenPosition);
			num5 = num7;
			if (num7 >= 0 && num7 <= int.MaxValue)
			{
				TryApplySwipeSelection((int)num7);
			}
		}
		LastSwipeSampleScreenPosition = currentScreenPosition;
		DiceGameDiceInteraction diceGameDiceInteraction = DiceGameDiceInteraction.None;
		if (num5 >= 0)
		{
			diceGameDiceInteraction = instance.GetDiceInteraction(num5);
		}
		if (diceGameDiceInteraction == DiceGameDiceInteraction.Select)
		{
			SetDiceHovered(num5);
		}
		else
		{
			SetDiceHovered(-1L);
		}
	}

	private void TryApplySwipeSelection(int incId)
	{
		if (!SwipedDiceIncIds.Contains(incId))
		{
			SwipedDiceIncIds.Add(incId);
			DiceGameMatchController instance = DiceGameMatchController.Instance;
			if (instance.CanAddDiceToSwipe(incId))
			{
				PendingSwipeDiceIncIds.Add(incId);
				SetDieLabelSwipeCandidateHighlight(incId, highlighted: true);
				instance.BoardPresentation?.AddSwipeHoveredDie(incId);
				TryPlayDiceHoverAudio();
			}
		}
	}

	private void CommitSwipeSelection()
	{
		if (DiceGesturePhase != EDicePointerGesturePhase.Swiping)
		{
			return;
		}
		DiceGesturePhase = EDicePointerGesturePhase.SwipeCommitted;
		ClearSwipeCandidateHighlights();
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		DiceGameBoardPresentation boardPresentation = instance.BoardPresentation;
		if (PendingSwipeDiceIncIds.Count == 0)
		{
			boardPresentation?.ClearSwipeHoveredDice(clearCommitted: false);
			return;
		}
		List<int> swipedDiceIncIds = new List<int>(PendingSwipeDiceIncIds);
		PendingSwipeDiceIncIds.Clear();
		boardPresentation?.BeginCommitSwipeHoveredDice();
		int num = instance.SubmitSwipeDiceSelection(swipedDiceIncIds);
		boardPresentation?.FinalizeCommitSwipeHoveredDice();
		if (num > 0)
		{
			DiceSwipeSelectCount += num;
			AudioSystem.Instance.PostEvent("play_ui_dice_button_click_dice");
		}
	}

	private void SetDieLabelSwipeCandidateHighlight(int incId, bool highlighted)
	{
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			if (dieLabel.IncId == incId)
			{
				dieLabel.SetSwipeCandidateHighlighted(highlighted);
				break;
			}
		}
	}

	private void ClearSwipeCandidateHighlights()
	{
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			if (dieLabel.IsSwipeCandidateHighlighted)
			{
				dieLabel.SetSwipeCandidateHighlighted(highlighted: false);
			}
		}
	}

	private void OnDiceRaycastEntered()
	{
		RefreshDiceRaycastInput();
	}

	private void OnDiceRaycastExited()
	{
		if (!DispatchingTouch.HasValue && Info.Instance.IsInGamepad())
		{
			return;
		}
		(int, FVector2D)? dispatchingTouch = DispatchingTouch;
		if (dispatchingTouch.HasValue)
		{
			(int, FVector2D) valueOrDefault = dispatchingTouch.GetValueOrDefault();
			if (PressedTouchId != valueOrDefault.Item1)
			{
				return;
			}
		}
		if (DiceGesturePhase == EDicePointerGesturePhase.Swiping && ActivePointerId.HasValue)
		{
			SetDiceHovered(-1L);
		}
		else if (DispatchingTouch.HasValue || !PressedTouchId.HasValue || DiceGesturePhase == EDicePointerGesturePhase.Idle)
		{
			CancelDicePress();
			SetDiceHovered(-1L);
		}
	}

	private void OnDiceRaycastInteractiveChanged(bool interactive)
	{
		if (!interactive)
		{
			CancelDicePress();
			SetDiceHovered(-1L);
		}
	}

	private void OnDiceRaycastHit(bool isHit, FHitResult hitResult, USceneComponent? hitComponent)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (DispatchingTouch.HasValue || PressedTouchId.HasValue || Info.Instance.IsInTouch() || Info.Instance.IsInGamepad())
		{
			return;
		}
		if (ActivePointerId == 0)
		{
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			if (pointerEventData != null && pointerEventData.isDragging)
			{
				return;
			}
			if (pointerEventData != null && pointerEventData.nowIsTriggerPressed)
			{
				FVector2D currentScreenPosition = new FVector2D(pointerEventData.pointerPosition.X, pointerEventData.pointerPosition.Y);
				AdvancePointerDiceSwipe(currentScreenPosition, dragStartedByLgui: false);
				return;
			}
		}
		UUIButtonComponent? diceRaycastButton = DiceRaycastButton;
		UUIItem val = ((diceRaycastButton != null) ? ((ULGUIBehaviour)diceRaycastButton).RootUIComp.Get() : null);
		long id;
		FVector2D screenPosition;
		if (!isHit || val == null)
		{
			CancelDicePress();
			SetDiceHovered(-1L);
		}
		else if (!TryResolveMouseDicePointer(out id, out screenPosition, allowDragging: false))
		{
			CancelDicePress();
			SetDiceHovered(-1L);
		}
		else
		{
			UpdateDiceHover(id);
		}
	}

	internal void UpdateDiceHover(long id)
	{
		if (DiceGesturePhase != EDicePointerGesturePhase.Swiping && PressedDiceId >= 0 && PressedDiceId != id)
		{
			CancelDicePress();
		}
		SetDiceHovered(id);
	}

	internal void BeginDicePress(long id)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		CancelDicePress();
		if (id >= 0)
		{
			DiceGesturePhase = EDicePointerGesturePhase.PendingIntent;
			PressedDiceId = id;
			if (!DiceGameMatchController.Instance.IsGrabbedDice(id))
			{
				int dicePressVersion = DicePressVersion;
				int lifetime = Lifetime;
				UniTaskExtensions.Forget(WaitForDiceLongPressAsync(id, dicePressVersion, lifetime, (DiceLongPressCancellation = new CancellationTokenSource()).Token));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForDiceLongPressAsync_003Ed__162))]
	private UniTask WaitForDiceLongPressAsync(long id, int version, int lifetime, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForDiceLongPressAsync_003Ed__162 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.version = version;
		obj.lifetime = lifetime;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForDiceLongPressAsync_003Ed__162>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ConsumeDiceLongPress(long id)
	{
		if (PressedDiceId == id && DiceGesturePhase == EDicePointerGesturePhase.PendingIntent)
		{
			DiceGameMatchController instance = DiceGameMatchController.Instance;
			if (!instance.IsGrabbedDice(id))
			{
				DiceGesturePhase = EDicePointerGesturePhase.LongPressing;
				DiceLongPressCount++;
				instance.OnDieDetailsRequested(id);
			}
		}
	}

	internal void CompleteDiceClick(long hitId)
	{
		EDicePointerGesturePhase diceGesturePhase = DiceGesturePhase;
		long pressedDiceId = PressedDiceId;
		CancelDicePress();
		if (diceGesturePhase == EDicePointerGesturePhase.PendingIntent && pressedDiceId >= 0 && pressedDiceId == hitId && hitId >= int.MinValue && hitId <= int.MaxValue)
		{
			DiceShortClickCount++;
			DiceGameMatchController.Instance.OnDiceShortClicked((int)hitId);
		}
	}

	private void SetDiceHovered(long id)
	{
		if (HoveredDiceId != id)
		{
			HoveredDiceId = id;
			DiceGameMatchController.Instance.BoardPresentation?.SetHoveredDice(id);
			if (ShouldPlayDiceHoverAudio(id))
			{
				TryPlayDiceHoverAudio();
			}
		}
	}

	private bool ShouldPlayDiceHoverAudio(long id)
	{
		if (id < 0 || id > int.MaxValue)
		{
			return false;
		}
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		switch (instance.GetDiceInteraction(id))
		{
		case DiceGameDiceInteraction.None:
			return false;
		case DiceGameDiceInteraction.Select:
		{
			int num = (int)id;
			bool flag = instance.IsDicePendingOrSelected(num);
			bool flag2 = NoLinq.Contains<int>((IEnumerable<int>)PendingSwipeDiceIncIds, num);
			if (flag | flag2)
			{
				return false;
			}
			break;
		}
		}
		return true;
	}

	private void TryPlayDiceHoverAudio()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - LastDiceHoverAudioTickMs >= 80)
		{
			LastDiceHoverAudioTickMs = tickCount;
			AudioSystem.Instance.PostEvent("play_ui_dice_button_cursor_dice");
		}
	}

	private void PreloadMatchAudioEvents()
	{
		if (AudioEventsPreloaded)
		{
			return;
		}
		AudioEventsPreloaded = true;
		foreach (string preloadAudioEvent in DiceGameMatchDefine.PreloadAudioEvents)
		{
			AudioSystem.Instance.PreloadAudioEvent(preloadAudioEvent);
		}
	}

	private void ReleaseMatchAudioEvents()
	{
		if (!AudioEventsPreloaded)
		{
			return;
		}
		AudioEventsPreloaded = false;
		foreach (string preloadAudioEvent in DiceGameMatchDefine.PreloadAudioEvents)
		{
			AudioSystem.Instance.ReleaseAudioEvent(preloadAudioEvent);
		}
	}

	private void StopDiceLongPressTimer()
	{
		CancellationTokenSource diceLongPressCancellation = DiceLongPressCancellation;
		DiceLongPressCancellation = null;
		if (diceLongPressCancellation != null)
		{
			diceLongPressCancellation.Cancel();
			diceLongPressCancellation.Dispose();
		}
	}

	internal void CancelDicePress()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		StopDiceLongPressTimer();
		ClearSwipeCandidateHighlights();
		DiceGameMatchController.Instance.BoardPresentation?.ClearSwipeHoveredDice(clearCommitted: false);
		DicePressVersion++;
		DiceGesturePhase = EDicePointerGesturePhase.Idle;
		PressedDiceId = -1L;
		PressedTouchId = null;
		ActivePointerId = null;
		LguiDragActive = false;
		PressStartScreenPosition = default;
		LastSwipeSampleScreenPosition = default;
		SwipedDiceIncIds.Clear();
		PendingSwipeDiceIncIds.Clear();
	}

	private void ClearSideDicePanels()
	{
		SelfSideDicePanel?.ClearBindings();
		if (Visible && Info.Instance.IsInGamepad())
		{
			UiNavigationViewManager.Instance.GetCurrentViewHandle()?.MarkRefreshHotKeyDirty();
		}
	}

	private void RefreshSideDiceAndEnsureFocusWhenRulesOpened()
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		bool flag = false;
		if (Visible && Info.Instance.IsInGamepad() && SelfSideDicePanel != null && currentMatch != null)
		{
			TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
			AActor owner = ((currentNavigationFocusListener != null && ((UnrealObject)currentNavigationFocusListener).IsValid()) ? ((UActorComponent)currentNavigationFocusListener).GetOwner() : null);
			if (SelfSideDicePanel.TryGetBoundIncIdByOwner(owner, out var incId))
			{
				DiceGameDiceDataComponent? dicePresentation = currentMatch.GetDicePresentation(incId);
				flag = dicePresentation != null && dicePresentation.State == DiceGameDiceState.Grabbed;
			}
		}
		if (currentMatch != null)
		{
			RefreshSideDicePanels(currentMatch);
		}
		else
		{
			ClearSideDicePanels();
		}
		if (flag)
		{
			if (LastGamepadFocusedDiceIncId > 0)
			{
				DiceGameDiceDataComponent diceGameDiceDataComponent = currentMatch?.GetDicePresentation(LastGamepadFocusedDiceIncId);
				if (diceGameDiceDataComponent != null && diceGameDiceDataComponent.State == DiceGameDiceState.Grabbed)
				{
					LastGamepadFocusedDiceIncId = 0;
				}
			}
			CancelDicePress();
			SetDiceHovered(-1L);
		}
		EnsureGamepadDiceFocusIfMissing(flag);
	}

	private void EnsureGamepadDiceFocusIfMissing(bool forceRelocate = false)
	{
		if (!Visible || !Info.Instance.IsInGamepad() || UiNavigationGlobalData.IsBlockNavigation)
		{
			return;
		}
		if (!forceRelocate)
		{
			TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
			if (currentNavigationFocusListener != null && ((UnrealObject)currentNavigationFocusListener).IsValid() && currentNavigationFocusListener.IsCanFocus())
			{
				return;
			}
		}
		if (HasActiveIndependentNavigationOverlay(out var currentHandleIsBattleMain) || (!forceRelocate && !currentHandleIsBattleMain))
		{
			return;
		}
		UUIItem val = FindPreferredVisibleDieLabel()?.GetNavigationFocusUiItem();
		if ((val == null || !((UnrealObject)val).IsValid()) && SelfSideDicePanel != null)
		{
			if (LastGamepadFocusedDiceIncId > 0)
			{
				val = SelfSideDicePanel.GetSlotRootItemByIncId(LastGamepadFocusedDiceIncId);
			}
			if (val == null)
			{
				val = SelfSideDicePanel.GetFirstActiveSlotRootItem();
			}
		}
		if (val != null && ((UnrealObject)val).IsValid())
		{
			if (currentHandleIsBattleMain)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true);
			}
			else
			{
				UiNavigationViewManager.Instance.SetNavigationFocusForView(val, checkDirty: true);
			}
		}
	}

	private bool HasActiveIndependentNavigationOverlay(out bool currentHandleIsBattleMain)
	{
		currentHandleIsBattleMain = false;
		if (RootActor == null || !((UnrealObject)RootActor).IsValid())
		{
			return true;
		}
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle == null)
		{
			return false;
		}
		AActor val = ((currentViewHandle.MainPanel != null && ((UnrealObject)currentViewHandle.MainPanel).IsValid()) ? ((UActorComponent)currentViewHandle.MainPanel).GetOwner() : null);
		currentHandleIsBattleMain = (object)val == RootActor;
		return !currentHandleIsBattleMain;
	}

	private void RefreshSideDicePanels(DiceGameMatchModel runtime)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		if (!Visible || !Info.Instance.IsInGamepad() || Playing)
		{
			ClearSideDicePanels();
			return;
		}
		bool flag = UiManager.Instance.IsViewOpen(EUiViewName.DiceGameRulesView);
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (boardPresentation == null || !boardPresentation.FlowEnabled || boardPresentation.IsDiceMotionRunning() || !boardPresentation.IsInputEnabled() || uiRootItem == null || !((UnrealObject)uiRootItem).IsValid() || runtime.Fsm.IsBusy())
		{
			ClearSideDicePanels();
			return;
		}
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		List<(int, FVector2D)> list = new List<(int, FVector2D)>(8);
		foreach (DiceGameDiceEntityRecord presentedDiceRecord in boardPresentation.GetPresentedDiceRecords())
		{
			if (presentedDiceRecord.IsPlayer1 && presentedDiceRecord.IncId >= int.MinValue && presentedDiceRecord.IncId <= int.MaxValue)
			{
				int num = (int)presentedDiceRecord.IncId;
				DiceGameDiceDataComponent dicePresentation = runtime.GetDicePresentation(num);
				if (dicePresentation != null && dicePresentation.State != DiceGameDiceState.OnTable && (!flag || dicePresentation.State != DiceGameDiceState.Grabbed) && instance.GetDiceInteraction(num) == DiceGameDiceInteraction.Inspect && boardPresentation.GetDieScreenPosition(num, out var position))
				{
					list.Add((num, position));
				}
			}
		}
		list.Sort(CompareDiceScreenOrder);
		SelfSideDicePanel?.RefreshBindings(list, uiRootItem);
		UiNavigationViewManager.Instance.GetCurrentViewHandle()?.MarkRefreshHotKeyDirty();
		static int CompareDiceScreenOrder((int IncId, FVector2D ScreenPosition) left, (int IncId, FVector2D ScreenPosition) right)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (MathF.Abs(left.ScreenPosition.Y - right.ScreenPosition.Y) > 24f)
			{
				return left.ScreenPosition.Y.CompareTo(right.ScreenPosition.Y);
			}
			return left.ScreenPosition.X.CompareTo(right.ScreenPosition.X);
		}
	}

	private void TryAutoFocusFirstTableDie()
	{
		if (!Visible || AutoFocusedTableDiceThisSelecting || !Info.Instance.IsInGamepad() || UiNavigationGlobalData.IsBlockNavigation)
		{
			return;
		}
		if (PendingRestoreGamepadDiceFocusOnShow && LastGamepadFocusedDiceIncId > 0 && SelfSideDicePanel != null)
		{
			UUIItem slotRootItemByIncId = SelfSideDicePanel.GetSlotRootItemByIncId(LastGamepadFocusedDiceIncId);
			if (slotRootItemByIncId != null)
			{
				if (UiNavigationNewController.Instance.SetNavigationFocusForView(slotRootItemByIncId, checkDirty: true))
				{
					AutoFocusedTableDiceThisSelecting = true;
					PendingRestoreGamepadDiceFocusOnShow = false;
				}
				return;
			}
		}
		UUIItem val = FindPreferredVisibleDieLabel()?.GetNavigationFocusUiItem();
		if (val != null && ((UnrealObject)val).IsValid() && UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true))
		{
			AutoFocusedTableDiceThisSelecting = true;
			PendingRestoreGamepadDiceFocusOnShow = false;
		}
	}

	private void TryRestoreGamepadDiceFocusAfterShow()
	{
		if (!PendingRestoreGamepadDiceFocusOnShow)
		{
			return;
		}
		PendingRestoreGamepadDiceFocusOnShow = false;
		if (!Visible || !Info.Instance.IsInGamepad() || LastGamepadFocusedDiceIncId <= 0)
		{
			return;
		}
		UUIItem val = null;
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			UUIItem navigationFocusUiItem = dieLabel.GetNavigationFocusUiItem();
			if (dieLabel.IncId == LastGamepadFocusedDiceIncId && navigationFocusUiItem != null && ((UnrealObject)navigationFocusUiItem).IsValid() && navigationFocusUiItem.IsUIActiveInHierarchy())
			{
				val = navigationFocusUiItem;
				break;
			}
		}
		if (val == null && SelfSideDicePanel != null)
		{
			val = SelfSideDicePanel.GetSlotRootItemByIncId(LastGamepadFocusedDiceIncId);
		}
		if (val != null && ((UnrealObject)val).IsValid())
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true);
		}
	}

	private DiceGameDieLabel? FindPreferredVisibleDieLabel()
	{
		if (LastGamepadFocusedDiceIncId > 0)
		{
			foreach (DiceGameDieLabel dieLabel in DieLabels)
			{
				UUIItem rootItem = dieLabel.GetRootItem();
				if (dieLabel.IncId == LastGamepadFocusedDiceIncId && rootItem != null && ((UnrealObject)rootItem).IsValid() && rootItem.IsUIActiveInHierarchy())
				{
					return dieLabel;
				}
			}
		}
		return FindLeftmostVisibleDieLabel();
	}

	private DiceGameDieLabel? FindLeftmostVisibleDieLabel()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		DiceGameDieLabel diceGameDieLabel = null;
		float num = float.MaxValue;
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			UUIItem rootItem = dieLabel.GetRootItem();
			if (dieLabel.IncId > 0 && rootItem != null && ((UnrealObject)rootItem).IsValid() && rootItem.IsUIActiveInHierarchy())
			{
				float x = rootItem.GetAnchorOffset().X;
				if (diceGameDieLabel == null || x < num)
				{
					diceGameDieLabel = dieLabel;
					num = x;
				}
			}
		}
		return diceGameDieLabel;
	}

	private void OnGamepadSideDiceClicked(int incId)
	{
		if (Visible && Info.Instance.IsInGamepad() && incId > 0)
		{
			CancelDicePress();
			DiceGameMatchController.Instance.OnDiceShortClicked(incId);
		}
	}

	private void OnGamepadTableDicePressed(int incId)
	{
		if (!Visible || !Info.Instance.IsInGamepad() || incId <= 0 || !CanReceiveDicePointer())
		{
			CancelDicePress();
		}
		else
		{
			BeginDicePress(incId);
		}
	}

	private void OnGamepadTableDiceReleased(int incId)
	{
		if (!Visible || !Info.Instance.IsInGamepad() || incId <= 0)
		{
			CancelDicePress();
		}
		else
		{
			CompleteDiceClick(incId);
		}
	}

	private void OnGamepadTableDiceCancelled(int incId)
	{
		if (PressedDiceId == incId)
		{
			CancelDicePress();
		}
	}

	private void OnNavigationFocusChanged()
	{
		if (!Visible || !Info.Instance.IsInGamepad())
		{
			return;
		}
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		AActor focusOwner = ((currentNavigationFocusListener != null && ((UnrealObject)currentNavigationFocusListener).IsValid()) ? ((UActorComponent)currentNavigationFocusListener).GetOwner() : null);
		if (TryResolveFocusedDiceIncId(focusOwner, out var incId))
		{
			LastGamepadFocusedDiceIncId = incId;
			PendingRestoreGamepadDiceFocusOnShow = false;
			UpdateDiceHover(incId);
			return;
		}
		CancelDicePress();
		SetDiceHovered(-1L);
		if (currentNavigationFocusListener == null)
		{
			EnsureGamepadDiceFocusIfMissing();
		}
		else
		{
			if (!IsFocusListenerOwnedByBattleMain(currentNavigationFocusListener) || !(currentNavigationFocusListener.GroupName == "Group1"))
			{
				return;
			}
			DiceGameMatchModel? currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
			if (currentMatch != null && currentMatch.Fsm.DicePhase == DiceGameDicePhase.Selecting && !UiNavigationGlobalData.IsBlockNavigation)
			{
				UUIItem val = FindPreferredVisibleDieLabel()?.GetNavigationFocusUiItem();
				if (val != null && ((UnrealObject)val).IsValid())
				{
					UiNavigationViewManager.Instance.SetNavigationFocusForView(val, checkDirty: true);
				}
			}
		}
	}

	private bool IsFocusListenerOwnedByBattleMain(TsUiNavigationBehaviorListener? focusListener)
	{
		if (focusListener == null || !((UnrealObject)focusListener).IsValid() || RootActor == null || !((UnrealObject)RootActor).IsValid())
		{
			return false;
		}
		UiNavigationViewHandle uiNavigationViewHandle = focusListener.PanelConfig?.ViewHandle;
		if (uiNavigationViewHandle == null || uiNavigationViewHandle != UiNavigationViewManager.Instance.GetCurrentViewHandle())
		{
			return false;
		}
		return (object)((uiNavigationViewHandle.MainPanel != null && ((UnrealObject)uiNavigationViewHandle.MainPanel).IsValid()) ? ((UActorComponent)uiNavigationViewHandle.MainPanel).GetOwner() : null) == RootActor;
	}

	private bool TryResolveFocusedDiceIncId(AActor? focusOwner, out int incId)
	{
		incId = 0;
		if (focusOwner == null || !((UnrealObject)focusOwner).IsValid())
		{
			return false;
		}
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			if (dieLabel.IncId > 0 && dieLabel.MatchesNavigationOwner(focusOwner))
			{
				incId = dieLabel.IncId;
				return true;
			}
		}
		if (SelfSideDicePanel != null)
		{
			return SelfSideDicePanel.TryGetBoundIncIdByOwner(focusOwner, out incId);
		}
		return false;
	}

	private void OnInputControllerChanged(EInputControllerType last, EInputControllerType now)
	{
		if (!Visible)
		{
			return;
		}
		CancelDicePress();
		bool flag = Info.Instance.IsInGamepad();
		foreach (DiceGameDieLabel dieLabel in DieLabels)
		{
			dieLabel.SetGamepadInteractive(flag && dieLabel.IncId > 0);
		}
		if (flag)
		{
			DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
			if (currentMatch != null)
			{
				RefreshSideDicePanels(currentMatch);
				if (currentMatch.Fsm.DicePhase == DiceGameDicePhase.Selecting)
				{
					AutoFocusedTableDiceThisSelecting = false;
					TryAutoFocusFirstTableDie();
				}
			}
			EnsureGamepadDiceFocusIfMissing();
			OnNavigationFocusChanged();
		}
		else
		{
			ClearSideDicePanels();
			SetDiceHovered(-1L);
		}
	}

	protected override void OnTick(float delta)
	{
		if (Visible)
		{
			TickLastDieSpringArmFollow(delta);
		}
	}

	protected override void OnAfterTick(float delta)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (!Visible)
		{
			return;
		}
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch == null)
		{
			return;
		}
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		if (uiRootItem == null || !((UnrealObject)uiRootItem).IsValid() || boardPresentation == null || !boardPresentation.FlowEnabled)
		{
			return;
		}
		boardPresentation.TickSwipeHoverPresentation();
		if (currentMatch.Fsm.DicePhase == DiceGameDicePhase.Selecting)
		{
			foreach (DiceGameDieLabel dieLabel in DieLabels)
			{
				if (dieLabel.IncId > 0 && boardPresentation.GetDieScreenPosition(dieLabel.IncId, out var position))
				{
					dieLabel.SetScreenPosition(position, uiRootItem);
				}
			}
		}
		if (Info.Instance.IsInGamepad() && !boardPresentation.IsDiceMotionRunning())
		{
			SelfSideDicePanel?.UpdatePositions(boardPresentation, uiRootItem);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (!Visible || Generation != DiceGameMatchController.Instance.GetMatchVersion() || configParams == null || configParams.Length == 0)
		{
			return null;
		}
		UUIItem val;
		if (configParams[0] == "DieLabel")
		{
			if (configParams.Length != 2 || !int.TryParse(configParams[1], out var result) || result < 1 || result > DieLabels.Count)
			{
				return null;
			}
			List<DiceGameDieLabel> list = new List<DiceGameDieLabel>();
			foreach (DiceGameDieLabel dieLabel in DieLabels)
			{
				if (dieLabel.IncId > 0 && dieLabel.GetRootItem().IsUIActiveInHierarchy())
				{
					list.Add(dieLabel);
				}
			}
			list.Sort((DiceGameDieLabel left, DiceGameDieLabel right) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				return left.GetRootItem().GetAnchorOffset().X.CompareTo(right.GetRootItem().GetAnchorOffset().X);
			});
			if (result > list.Count)
			{
				return null;
			}
			DiceGameDieLabel diceGameDieLabel = list[result - 1];
			val = diceGameDieLabel.GetGuidePanel();
			if (Info.Instance.IsInGamepad())
			{
				UUIItem guideButtonUiItem = diceGameDieLabel.GetGuideButtonUiItem();
				if (guideButtonUiItem == null || !guideButtonUiItem.IsUIActiveInHierarchy() || val == null || !val.IsUIActiveInHierarchy())
				{
					return null;
				}
				return new UUIItem[2] { guideButtonUiItem, val };
			}
		}
		else
		{
			if (!(configParams[0] == "ScoreEntry"))
			{
				if (configParams[0] == "BadgeItem")
				{
					if (configParams.Length != 2 || !int.TryParse(configParams[1], out var result2))
					{
						return null;
					}
					return InfoSelf?.GetGuideBadgeUiItems(result2);
				}
				if (configParams[0] == "PnlLeftTopGuide")
				{
					if (configParams.Length != 1)
					{
						return null;
					}
					val = RefreshLeftTopGuidePanel();
					if (val == null)
					{
						return null;
					}
					return new UUIItem[2] { val, val };
				}
				return null;
			}
			if (configParams.Length != 1)
			{
				return null;
			}
			val = ScoreSelf?.GetGuideScoreEntryListUiItem();
		}
		if (val == null || !val.IsUIActiveInHierarchy())
		{
			return null;
		}
		return new UUIItem[2]
		{
			((ULGUIBehaviour)DiceRaycastButton).GetRootComponent(),
			val
		};
	}

	private UUIItem? RefreshLeftTopGuidePanel()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(27);
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (item == null || !((UnrealObject)item).IsValid() || !item.IsUIActiveInHierarchy() || !(((USceneComponent)item).GetAttachParent() is UUIItem) || currentMatch == null || boardPresentation == null || !boardPresentation.FlowEnabled || uiRootItem == null || !((UnrealObject)uiRootItem).IsValid() || uiRootItem.GetCanvasScaler() == null)
		{
			return null;
		}
		FVector2D val = new FVector2D(float.PositiveInfinity, float.PositiveInfinity);
		FVector2D val2 = new FVector2D(float.NegativeInfinity, float.NegativeInfinity);
		foreach (DiceGameDiceEntityRecord presentedDiceRecord in boardPresentation.GetPresentedDiceRecords())
		{
			if (presentedDiceRecord.IsPlayer1 && presentedDiceRecord.IncId >= int.MinValue && presentedDiceRecord.IncId <= int.MaxValue)
			{
				DiceGameDiceDataComponent? dicePresentation = currentMatch.GetDicePresentation((int)presentedDiceRecord.IncId);
				if (dicePresentation != null && dicePresentation.State == DiceGameDiceState.Grabbed && boardPresentation.GetDieScreenPosition(presentedDiceRecord.IncId, out var position))
				{
					FVector2D val3 = DiceGameUtil.ConvertScreenToCanvasPosition(position, uiRootItem);
					val.X = MathF.Min(val.X, val3.X);
					val.Y = MathF.Min(val.Y, val3.Y);
					val2.X = MathF.Max(val2.X, val3.X);
					val2.Y = MathF.Max(val2.Y, val3.Y);
				}
			}
		}
		if (!float.IsFinite(val.X) || !float.IsFinite(val.Y) || !float.IsFinite(val2.X) || !float.IsFinite(val2.Y))
		{
			return null;
		}
		val.X -= 50f;
		val.Y -= 50f;
		val2.X += 50f;
		val2.Y += 50f;
		item.SetPivot(new FVector2D(0.5f, 0.5f));
		FVector2D val4 = DiceGameUtil.ConvertCanvasPositionToAnchorOffset(item, uiRootItem, val);
		FVector2D val5 = DiceGameUtil.ConvertCanvasPositionToAnchorOffset(item, uiRootItem, val2);
		item.SetWidth(MathF.Abs(val5.X - val4.X));
		item.SetHeight(MathF.Abs(val5.Y - val4.Y));
		item.SetAnchorOffset(new FVector2D((val4.X + val5.X) * 0.5f, (val4.Y + val5.Y) * 0.5f));
		return item;
	}

	[AsyncStateMachine(typeof(_003CPlayWeatherAnimAsync_003Ed__202))]
	internal UniTask PlayWeatherAnimAsync(string sequenceName, float playRate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayWeatherAnimAsync_003Ed__202 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayWeatherAnimAsync_003Ed__202>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void SetWeatherPreActivation(bool active)
	{
		LevelSequencePlayer formalAnimationPlayer = FormalAnimationPlayer;
		if (formalAnimationPlayer != null)
		{
			formalAnimationPlayer.StopSequenceByKey(active ? "WeatherPreDisactivate" : "WeatherPreActivate");
			formalAnimationPlayer.PlayLevelSequenceByName(active ? "WeatherPreActivate" : "WeatherPreDisactivate", blockClick: false, DiceGameMatchModel.Instance.PlaybackSpeed, !Visible);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayParticleFlightAsync_003Ed__204))]
	private UniTask<bool> PlayParticleFlightAsync(UUIItem? particleItem, FVector2D startCanvasPosition, FVector2D endCanvasPosition, UCurveFloat? curveX, UCurveFloat? curveY, Func<bool> isPlaybackValid, CancellationToken cancellationToken, float? playRate = null, string? flightAudioEvent = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayParticleFlightAsync_003Ed__204 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.particleItem = particleItem;
		obj.startCanvasPosition = startCanvasPosition;
		obj.endCanvasPosition = endCanvasPosition;
		obj.curveX = curveX;
		obj.curveY = curveY;
		obj.isPlaybackValid = isPlaybackValid;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj.flightAudioEvent = flightAudioEvent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayParticleFlightAsync_003Ed__204>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetParticleFlight(UUIItem particleItem, FVector2D originalAnchorOffset, UUINiagara niagaraComponent)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (((UnrealObject)niagaraComponent).IsValid())
		{
			niagaraComponent.SetNiagaraUIActive(false, false);
			ULGUINiagaraComponent niagaraComponent2 = niagaraComponent.GetNiagaraComponent();
			if (niagaraComponent2 != null)
			{
				((UNiagaraComponent)niagaraComponent2).SetTickTimeDilation(1f);
			}
		}
		if (((UnrealObject)particleItem).IsValid())
		{
			particleItem.SetUIActive(false);
			particleItem.SetAnchorOffset(originalAnchorOffset);
		}
	}

	private void StopParticleFlights()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<UUIItem, (int, FVector2D, UUINiagara)> activeParticleFlight in ActiveParticleFlights)
		{
			ResetParticleFlight(activeParticleFlight.Key, activeParticleFlight.Value.Item2, activeParticleFlight.Value.Item3);
		}
		ActiveParticleFlights.Clear();
	}

	private void ResetFormalEffects()
	{
		DiceGameMatchController.Instance.ClearDamagePreActivation();
		try
		{
			InfoSelf?.ResetFormalEffects();
		}
		catch (Exception value)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] self player presentation cleanup failed Error={value}", default(ReadOnlySpan<(string, object)>));
		}
		try
		{
			InfoNpc?.ResetFormalEffects();
		}
		catch (Exception value2)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] npc player presentation cleanup failed Error={value2}", default(ReadOnlySpan<(string, object)>));
		}
		StopParticleFlights();
		StopButton?.ClearBonus();
		EComponents[] array = new EComponents[3]
		{
			EComponents.BountyDiceEffect,
			EComponents.AttackHitEffect,
			EComponents.ActionNoticeEffect
		};
		foreach (EComponents name in array)
		{
			UUIItem item = GetItem((int)name);
			if (item != null && ((UnrealObject)item).IsValid())
			{
				USceneComponent attachParent = ((USceneComponent)item).GetAttachParent();
				UUIItem val = (UUIItem)(object)((attachParent is UUIItem) ? attachParent : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					val.SetUIActive(false);
				}
			}
		}
	}

	internal void RestoreTrialTask(DiceGameBadgeTrialTaskInfo? trialTaskInfo)
	{
		if (trialTaskInfo == null || trialTaskInfo.TaskId == 0)
		{
			TrialMission?.Clear();
		}
		else
		{
			TrialMission.Restore(trialTaskInfo);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTrialTaskAsync_003Ed__209))]
	internal UniTask RefreshTrialTaskAsync(DiceGameBadgeTrialTaskInfo trialTaskInfo, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTrialTaskAsync_003Ed__209 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.trialTaskInfo = trialTaskInfo;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTrialTaskAsync_003Ed__209>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCompleteTrialTaskAsync_003Ed__210))]
	internal UniTask CompleteTrialTaskAsync(int starIndex, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteTrialTaskAsync_003Ed__210 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.starIndex = starIndex;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteTrialTaskAsync_003Ed__210>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFinishTrialMarkAsync_003Ed__211))]
	internal UniTask FinishTrialMarkAsync(DiceGameBadgeDataComponent badge, bool allStarsActive, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishTrialMarkAsync_003Ed__211 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.badge = badge;
		obj.allStarsActive = allStarsActive;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishTrialMarkAsync_003Ed__211>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LoadFlightCurves()
	{
		FlightCurveX = ResourceSystem.Instance.Load<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("DiceGameCurve_FlightX"), "js_undefined");
		FlightCurveY = ResourceSystem.Instance.Load<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("DiceGameCurve_FlightY"), "js_undefined");
		ScoreFlightCurveX = ResourceSystem.Instance.Load<UCurveFloat>("/Game/Aki/UI/UIResources/UiActivity/Curve/Acitvity40/Dice/Curve_ScoreX.Curve_ScoreX", "js_undefined");
		ScoreFlightCurveY = ResourceSystem.Instance.Load<UCurveFloat>("/Game/Aki/UI/UIResources/UiActivity/Curve/Acitvity40/Dice/Curve_ScoreY.Curve_ScoreY", "js_undefined");
		RulesNoticeCurve = ResourceSystem.Instance.Load<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("DiceGameCurve_RulesNotice"), "js_undefined");
	}

	[AsyncStateMachine(typeof(_003CPlayBankBonusAsync_003Ed__213))]
	internal UniTask PlayBankBonusAsync(int bankBonusPercent, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBankBonusAsync_003Ed__213 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bankBonusPercent = bankBonusPercent;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBankBonusAsync_003Ed__213>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBankBonus(DiceGameMatchModel matchModel)
	{
		if (StopButton != null)
		{
			StopButton.SetBonus(matchModel.BankBonusPercent);
		}
	}

	internal FVector2D GetScoreNumberCanvasPosition(bool self)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		DiceGameScorePanel scorePanel = GetScorePanel(self);
		return GetCanvasPosition(scorePanel.GetScoreNumberItem());
	}

	[AsyncStateMachine(typeof(_003CPlayAttackScoreFlightAsync_003Ed__216))]
	internal UniTask PlayAttackScoreFlightAsync(bool self, FVector2D startCanvasPosition, DiceGamePlayerViewComponent attackerView, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAttackScoreFlightAsync_003Ed__216 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.startCanvasPosition = startCanvasPosition;
		obj.attackerView = attackerView;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAttackScoreFlightAsync_003Ed__216>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseAndResetScorePanelAsync_003Ed__217))]
	private static UniTask CloseAndResetScorePanelAsync(DiceGameScorePanel scorePanel, CancellationToken cancellationToken, float playRate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAndResetScorePanelAsync_003Ed__217 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.scorePanel = scorePanel;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAndResetScorePanelAsync_003Ed__217>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDamageFlightAsync_003Ed__218))]
	internal UniTask PlayDamageFlightAsync(DiceGameEntityViewComponent sourceView, DiceGamePlayerViewComponent targetView, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDamageFlightAsync_003Ed__218 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sourceView = sourceView;
		obj.targetView = targetView;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDamageFlightAsync_003Ed__218>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRulesChangeNoticeAsync_003Ed__219))]
	internal UniTask<bool> PlayRulesChangeNoticeAsync(DiceGameEntityViewComponent sourceView, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRulesChangeNoticeAsync_003Ed__219 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.sourceView = sourceView;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRulesChangeNoticeAsync_003Ed__219>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FVector2D GetCanvasPosition(UUIItem uiItem)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return DiceGameUtil.ConvertItemToCanvasPosition(uiItem, UiLayer.Instance.UiRootItem);
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (operationType == EUiCameraHandleOperationType.Delete)
		{
			return;
		}
		UiCameraModel instance = UiCameraModel.Instance;
		if (BaseCameraHandle == null || instance.FindHandleDataByHandleId(BaseCameraHandle.GetHandleId()) != BaseCameraHandle)
		{
			UiCameraHandleData uiCameraHandleData = UiCameraUtil.CreateHandleData("DIceGameBatleCamera", "DIceGameBatleCamera");
			if (uiCameraHandleData != null)
			{
				uiCameraHandleData.SetViewId(viewId);
				bool blend = operationType == EUiCameraHandleOperationType.Blend;
				BaseCameraHandle = instance.PushCameraHandle(uiCameraHandleData, blend, playSequence: false);
			}
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		ResetLastDieCamera(immediate: true);
		BaseCameraHandle = null;
		UiCameraModel.Instance.PopCameraHandleByCloseView(closeViewId, operationType);
	}

	internal bool EnsureDefaultBattleCameraReady()
	{
		UiCameraModel instance = UiCameraModel.Instance;
		int viewId = GetViewId();
		if (BaseCameraHandle == null || instance.FindHandleDataByHandleId(BaseCameraHandle.GetHandleId()) != BaseCameraHandle)
		{
			UiCameraHandleData uiCameraHandleData = UiCameraUtil.CreateHandleData("DIceGameBatleCamera", "DIceGameBatleCamera");
			if (uiCameraHandleData == null)
			{
				return false;
			}
			uiCameraHandleData.SetViewId(viewId);
			BaseCameraHandle = instance.PushCameraHandle(uiCameraHandleData, blend: false, playSequence: false);
		}
		UiCamera? camera = instance.Camera;
		if (camera == null || !camera.IsEntered)
		{
			instance.ReactivateCameraHandle();
		}
		BP_CineCamera_C? bP_CineCamera_C = instance.Camera?.GetCameraActor();
		if (bP_CineCamera_C == null)
		{
			return false;
		}
		return ((UnrealObject)bP_CineCamera_C).IsValid();
	}

	internal bool TryBeginLastDieZoomIn()
	{
		if (!Visible || IsDestroyOrDestroying)
		{
			return false;
		}
		StopLastDieFollow();
		UiCameraModel instance = UiCameraModel.Instance;
		if (LastDieCameraHandle != null && instance.FindHandleDataByHandleId(LastDieCameraHandle.GetHandleId()) == LastDieCameraHandle)
		{
			return true;
		}
		EnsureDefaultBattleCameraReady();
		UiCameraHandleData uiCameraHandleData = UiCameraUtil.CreateHandleData("DIceGameBatleCamera_Closeup", "DIceGameBatleCamera_Closeup");
		if (uiCameraHandleData == null)
		{
			return false;
		}
		uiCameraHandleData.SetViewId(GetViewId());
		LastDieCameraHandle = instance.PushCameraHandle(uiCameraHandleData, blend: true, playSequence: false, LastDieTimeline.ZoomInBlendName);
		if (LastDieCameraHandle != null)
		{
			StopSingleDieRollAudio();
			SingleDieRollAudioHandle = AudioSystem.Instance.PostEvent("play_ui_dice_game_move_single");
		}
		return LastDieCameraHandle != null;
	}

	[AsyncStateMachine(typeof(_003CWaitLastDieZoomInFinishedAsync_003Ed__242))]
	internal UniTask WaitLastDieZoomInFinishedAsync(CancellationToken ct, float speedRate = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitLastDieZoomInFinishedAsync_003Ed__242 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj.speedRate = speedRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitLastDieZoomInFinishedAsync_003Ed__242>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void BeginLastDieSpringArmFollow(long dieIncId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (!Visible || IsDestroyOrDestroying || dieIncId <= 0)
		{
			return;
		}
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		UiCameraModel instance = UiCameraModel.Instance;
		UiCamera camera = instance.Camera;
		if (boardPresentation != null && camera != null && LastDieCameraHandle != null && instance.FindHandleDataByHandleId(LastDieCameraHandle.GetHandleId()) == LastDieCameraHandle)
		{
			UiCameraBlendComponent component = camera.GetMode<UiCameraNormalMode>().GetComponent<UiCameraBlendComponent>();
			if (component.IsBlending)
			{
				component.SnapToDesired();
			}
			if (boardPresentation.TryGetDieWorldLocation(dieIncId, out var location))
			{
				FVectorDouble val = (FollowCurrentCameraLocation = (FollowApexCameraLocation = component.CurrentLocation));
				FollowApexDieZ = location.Z;
				FollowArmOffset = new FVectorDouble(val.X - location.X, val.Y - location.Y, val.Z - location.Z);
				FollowingDieIncId = dieIncId;
				FollowingLastDie = true;
			}
		}
	}

	internal void StopLastDieFollow()
	{
		FollowingLastDie = false;
		FollowingDieIncId = -1L;
	}

	internal void EndLastDieCamera(bool blend = true)
	{
		StopLastDieFollow();
		UiCameraHandleData lastDieCameraHandle = LastDieCameraHandle;
		LastDieCameraHandle = null;
		if (lastDieCameraHandle == null)
		{
			return;
		}
		UiCameraModel instance = UiCameraModel.Instance;
		if (instance.FindHandleDataByHandleId(lastDieCameraHandle.GetHandleId()) != lastDieCameraHandle)
		{
			if (!blend)
			{
				StopSingleDieRollAudio();
			}
		}
		else if (blend && Visible && !IsDestroyOrDestroying)
		{
			instance.PopCameraHandle(lastDieCameraHandle, LastDieTimeline.ZoomOutBlendName);
			SingleDieRollAudioHandle = 0;
			AudioSystem.Instance.PostEvent("play_ui_dice_game_move_single_whoosh");
		}
		else
		{
			StopSingleDieRollAudio();
			instance.PopCameraHandle(lastDieCameraHandle);
		}
	}

	private void StopSingleDieRollAudio()
	{
		int singleDieRollAudioHandle = SingleDieRollAudioHandle;
		SingleDieRollAudioHandle = 0;
		if (singleDieRollAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(singleDieRollAudioHandle, (EAudioActionType)0, (Nullable)null);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitLastDieZoomOutFinishedAsync_003Ed__247))]
	internal UniTask WaitLastDieZoomOutFinishedAsync(CancellationToken ct, float speedRate = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitLastDieZoomOutFinishedAsync_003Ed__247 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj.speedRate = speedRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitLastDieZoomOutFinishedAsync_003Ed__247>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ResetLastDieCamera(bool immediate)
	{
		if (immediate)
		{
			StopSingleDieRollAudio();
		}
		EndLastDieCamera(!immediate);
	}

	private void TickLastDieSpringArmFollow(float deltaMilliseconds)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		if (FollowingLastDie && FollowingDieIncId > 0)
		{
			DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
			UiCameraModel instance = UiCameraModel.Instance;
			UiCamera camera = instance.Camera;
			FVectorDouble location;
			if (boardPresentation == null || camera == null || LastDieCameraHandle == null || instance.CurrentHandle != LastDieCameraHandle)
			{
				StopLastDieFollow();
			}
			else if (boardPresentation.TryGetDieWorldLocation(FollowingDieIncId, out location))
			{
				FVectorDouble val = new FVectorDouble(location.X + FollowArmOffset.X, location.Y + FollowArmOffset.Y, FollowApexCameraLocation.Z + (location.Z - FollowApexDieZ) * 0.7);
				float num = Math.Max(0f, deltaMilliseconds * 0.001f);
				float num2 = ((num > 0f) ? Math.Clamp(1f - MathF.Exp(-16f * num), 0f, 1f) : 1f);
				FollowCurrentCameraLocation = new FVectorDouble(FollowCurrentCameraLocation.X + (val.X - FollowCurrentCameraLocation.X) * (double)num2, FollowCurrentCameraLocation.Y + (val.Y - FollowCurrentCameraLocation.Y) * (double)num2, FollowCurrentCameraLocation.Z + (val.Z - FollowCurrentCameraLocation.Z) * (double)num2);
				camera.SetWorldLocation(FollowCurrentCameraLocation);
			}
		}
	}
}
