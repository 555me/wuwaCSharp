using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

public class DiceGameBattleMainView : UiTickViewBase, IExtraShowCursor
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
		SelfSideDiceRoot
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass169_0
	{
		public Func<bool> isPlaybackValid;

		public UUIItem particleItem;

		public UUINiagara niagaraComponent;

		public DiceGameBattleMainView _003C_003E4__this;

		public int operationId;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass180_0
	{
		public DiceGameBattleMainView _003C_003E4__this;

		public int lifetime;

		public CancellationToken cancellationToken;

		public DiceGamePlayerViewComponent attackerView;

		internal bool _003CPlayAttackScoreAnimAsync_003Eb__0()
		{
			if (_003C_003E4__this.Valid(lifetime) && !cancellationToken.IsCancellationRequested)
			{
				return attackerView.IsViewValid();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass181_0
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
	private sealed class _003C_003Ec__DisplayClass182_0
	{
		public CancellationToken cancellationToken;

		internal bool _003CPlayRulesChangeNoticeAsync_003Eb__0()
		{
			return !cancellationToken.IsCancellationRequested;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindWeatherViewsAsync_003Ed__91 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindWeatherViewsAsync_003Ed__91>(ref val2, ref this);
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
	private struct _003CClearReleasedDicePressAsync_003Ed__129 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearReleasedDicePressAsync_003Ed__129>(ref val2, ref this);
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
					diceGameBattleMainView.CancelDicePress();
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
	private struct _003CCompleteTrialTaskAsync_003Ed__175 : IAsyncStateMachine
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
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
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
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_025a;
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteTrialTaskAsync_003Ed__175>(ref val, ref this);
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
						diceGameBattleMainView.PlayParticleFlightAsync(item, canvasPosition, canvasPosition2, diceGameBattleMainView.RulesNoticeCurve, diceGameBattleMainView.RulesNoticeCurve, () => diceGameBattleMainView2.Valid(lifetime) && !cancellationToken.IsCancellationRequested, cancellationToken, value).AsUniTask()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteTrialTaskAsync_003Ed__175>(ref val, ref this);
						return;
					}
					goto IL_025a;
				}
				goto end_IL_000e;
				IL_015a:
				val.GetResult();
				goto end_IL_000e;
				IL_025a:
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
	private struct _003CFinishTrialMarkAsync_003Ed__176 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTrialMarkAsync_003Ed__176>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTrialMarkAsync_003Ed__176>(ref val, ref this);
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
	private struct _003CLogDiceSceneCameraStateAfterDelayAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public int lifetime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(1000, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLogDiceSceneCameraStateAfterDelayAsync_003Ed__84>(ref val2, ref this);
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
				if (diceGameBattleMainView.Valid(lifetime))
				{
					diceGameBattleMainView.LogDiceSceneCameraState($"Delayed{1000}ms");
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
	private struct _003COnBeforeStartAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		private int _003Clifetime_003E5__2;

		private Awaiter _003C_003Eu__1;

		private int _003Cindex_003E5__3;

		private void MoveNext()
		{
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_0420: Unknown result type (might be due to invalid IL or missing references)
			//IL_0425: Unknown result type (might be due to invalid IL or missing references)
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Expected Obj, but got Unknown
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_048b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView CS_0024_003C_003E8__locals77 = _003C_003E4__this;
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
					_003Clifetime_003E5__2 = CS_0024_003C_003E8__locals77.Lifetime;
					CS_0024_003C_003E8__locals77.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals77.PlaybackSpeedButton = new DiceGameSpeedItem();
					CS_0024_003C_003E8__locals77.RollButton = new DiceGameBattleButton
					{
						ReleaseToClick = true,
						GamepadShortClickOnly = true
					};
					CS_0024_003C_003E8__locals77.ContinueButton = new DiceGameBattleButton();
					CS_0024_003C_003E8__locals77.StopButton = new DiceGameBattleButton();
					CS_0024_003C_003E8__locals77.ScoreSelf = new DiceGameScorePanel();
					CS_0024_003C_003E8__locals77.ScoreNpc = new DiceGameScorePanel();
					CS_0024_003C_003E8__locals77.InfoSelf = new DiceGameBattleInfoPanel();
					CS_0024_003C_003E8__locals77.InfoNpc = new DiceGameBattleInfoPanel();
					List<UniTask> list = new List<UniTask>
					{
						CS_0024_003C_003E8__locals77.PlaybackSpeedButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetButton(21)).GetOwner()),
						CS_0024_003C_003E8__locals77.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals77.RollButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(9)).GetOwner()),
						CS_0024_003C_003E8__locals77.ContinueButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(10)).GetOwner()),
						CS_0024_003C_003E8__locals77.StopButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(11)).GetOwner()),
						CS_0024_003C_003E8__locals77.ScoreSelf.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals77.ScoreNpc.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals77.InfoSelf.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals77.InfoNpc.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(3)).GetOwner())
					};
					UUIItem item = CS_0024_003C_003E8__locals77.GetItem(26);
					if (item != null && ((UnrealObject)item).IsValid())
					{
						CS_0024_003C_003E8__locals77.SelfSideDicePanel = new DiceGameSideDicePanel();
						list.Add(CS_0024_003C_003E8__locals77.SelfSideDicePanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_0256;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0256;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a8;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_043c;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04d7;
					}
					IL_04d7:
					val.GetResult();
					num2 = _003Cindex_003E5__3 + 1;
					_003Cindex_003E5__3 = num2;
					goto IL_04f0;
					IL_043c:
					val.GetResult();
					_003Cindex_003E5__3 = 0;
					goto IL_04f0;
					IL_03a8:
					val.GetResult();
					CS_0024_003C_003E8__locals77.TrialMission = new DiceGameTrialMissionPanel();
					val2 = CS_0024_003C_003E8__locals77.TrialMission.CreateThenShowByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DiceMission"), (UUIItem)((USceneComponent)CS_0024_003C_003E8__locals77.GetItem(19)).GetAttachParent());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_043c;
					IL_04f0:
					if (_003Cindex_003E5__3 < 8)
					{
						DiceGameAttackTipPanel diceGameAttackTipPanel = new DiceGameAttackTipPanel();
						CS_0024_003C_003E8__locals77.AttackTips.Add(diceGameAttackTipPanel);
						val2 = diceGameAttackTipPanel.CreateThenShowByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DiceAttackTip"), CS_0024_003C_003E8__locals77.GetItem(14));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
							return;
						}
						goto IL_04d7;
					}
					if (_003Clifetime_003E5__2 == CS_0024_003C_003E8__locals77.Lifetime)
					{
						CS_0024_003C_003E8__locals77.HideDieLabels();
						CS_0024_003C_003E8__locals77.ClearSideDicePanels();
						if (CS_0024_003C_003E8__locals77.SelfSideDicePanel != null)
						{
							CS_0024_003C_003E8__locals77.SelfSideDicePanel.DiceClicked = CS_0024_003C_003E8__locals77.OnGamepadSideDiceClicked;
						}
						CS_0024_003C_003E8__locals77.PlaybackSpeedButton.Clicked = DiceGameMatchController.Instance.OnPlaybackSpeedClicked;
						CS_0024_003C_003E8__locals77.Caption.SetCloseCallBack(DiceGameMatchController.Instance.OnQuitClicked);
						CS_0024_003C_003E8__locals77.Caption.SetHelpCallBack(CS_0024_003C_003E8__locals77.OnHelpClicked);
						CS_0024_003C_003E8__locals77.Caption.SetHomeBtnShowState(state: false);
						CS_0024_003C_003E8__locals77.EffectSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals77.RootItem);
						CS_0024_003C_003E8__locals77.FormalAnimationPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals77.RootItem);
						CS_0024_003C_003E8__locals77.LoadFlightCurves();
						CS_0024_003C_003E8__locals77.RollButton.SetLocalTextNew("PrefabTextItem_1991196864_Text");
						CS_0024_003C_003E8__locals77.ContinueButton.SetLocalTextNew("PrefabTextItem_56787115_Text");
						CS_0024_003C_003E8__locals77.StopButton.SetLocalTextNew("PrefabTextItem_354237621_Text");
						CS_0024_003C_003E8__locals77.RollButton.Clicked = DiceGameMatchController.Instance.OnRollClicked;
						CS_0024_003C_003E8__locals77.RollButton.HoldChanged = DiceGameMatchController.Instance.SetShakeHeld;
						CS_0024_003C_003E8__locals77.ContinueButton.Clicked = () =>
						{
							DiceGameMatchController.Instance.OnDecideClicked(continueRoll: true);
						};
						CS_0024_003C_003E8__locals77.StopButton.Clicked = () =>
						{
							DiceGameMatchController.Instance.OnDecideClicked(continueRoll: false);
						};
						UUIItem? item2 = CS_0024_003C_003E8__locals77.GetItem(7);
						if (item2 != null)
						{
							item2.SetUIActive(false);
						}
						UUIItem? item3 = CS_0024_003C_003E8__locals77.GetItem(13);
						if (item3 != null)
						{
							item3.SetUIActive(false);
						}
						UUIItem? item4 = CS_0024_003C_003E8__locals77.GetItem(15);
						if (item4 != null)
						{
							item4.SetUIActive(false);
						}
						UUISprite? sprite = CS_0024_003C_003E8__locals77.GetSprite(16);
						if (sprite != null)
						{
							((UUIItem)sprite).SetUIActive(false);
						}
						UUIItem? instructionPanel = CS_0024_003C_003E8__locals77.GetInstructionPanel();
						if (instructionPanel != null)
						{
							instructionPanel.SetUIActive(false);
						}
					}
					break;
					IL_0256:
					val.GetResult();
					if (_003Clifetime_003E5__2 != CS_0024_003C_003E8__locals77.Lifetime)
					{
						break;
					}
					CS_0024_003C_003E8__locals77.RollButton.SetVisible(visible: false);
					CS_0024_003C_003E8__locals77.ContinueButton.SetVisible(visible: false);
					CS_0024_003C_003E8__locals77.StopButton.SetVisible(visible: false);
					horizontalLayout = CS_0024_003C_003E8__locals77.GetHorizontalLayout(6);
					gridProxyCreateFunction = () => new DiceGameWeatherItem(CS_0024_003C_003E8__locals77);
					owner = ((UActorComponent)CS_0024_003C_003E8__locals77.GetItem(7)).GetOwner();
					CS_0024_003C_003E8__locals77.WeatherItems = new GenericLayout<DiceGameWeatherItem, DiceGameWeatherDataComponent>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: false, isGridShowWhenCreate: false);
					list2 = new List<UniTask>();
					for (int num3 = 0; num3 < 8; num3++)
					{
						DiceGameDieLabel diceGameDieLabel = new DiceGameDieLabel
						{
							GamepadPressStarted = CS_0024_003C_003E8__locals77.OnGamepadTableDicePressed,
							GamepadPressReleased = CS_0024_003C_003E8__locals77.OnGamepadTableDiceReleased,
							GamepadPressCancelled = CS_0024_003C_003E8__locals77.OnGamepadTableDiceCancelled
						};
						CS_0024_003C_003E8__locals77.DieLabels.Add(diceGameDieLabel);
						list2.Add(diceGameDieLabel.CreateThenShowByPathAsync(UiResourceConfig.Instance.GetResourcePath("TogDice"), CS_0024_003C_003E8__locals77.GetItem(14)));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_03a8;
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
	private struct _003CPlayAttackScoreAnimAsync_003Ed__180 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken cancellationToken;

		public DiceGamePlayerViewComponent attackerView;

		public bool self;

		private _003C_003Ec__DisplayClass180_0 _003C_003E8__1;

		private DiceGameScorePanel _003CscorePanel_003E5__2;

		private FVector2D _003CstartCanvasPosition_003E5__3;

		private FVector2D _003CendCanvasPosition_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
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
						goto IL_0203;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass180_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.cancellationToken = cancellationToken;
					_003C_003E8__1.attackerView = attackerView;
					_003C_003E8__1.cancellationToken.ThrowIfCancellationRequested();
					_003C_003E8__1.lifetime = diceGameBattleMainView.Lifetime;
					_003CscorePanel_003E5__2 = diceGameBattleMainView.GetScorePanel(self);
					_003CstartCanvasPosition_003E5__3 = diceGameBattleMainView.GetCanvasPosition(_003CscorePanel_003E5__2.GetScoreNumberItem());
					_003CendCanvasPosition_003E5__4 = _003C_003E8__1.attackerView.GetAnimPerformPosition();
					val2 = diceGameBattleMainView.PlayScoreClearAsync(self, _003C_003E8__1.cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAttackScoreAnimAsync_003Ed__180>(ref val, ref this);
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
				float playbackSpeed = DiceGameMatchModel.Instance.PlaybackSpeed;
				val2 = UniTask.WhenAll(new UniTask[2]
				{
					UniTask<bool>.op_Implicit(diceGameBattleMainView.PlayParticleFlightAsync(diceGameBattleMainView.GetItem(24), _003CstartCanvasPosition_003E5__3, _003CendCanvasPosition_003E5__4, diceGameBattleMainView.ScoreFlightCurveX, diceGameBattleMainView.ScoreFlightCurveY, () => _003C_003E8__1._003C_003E4__this.Valid(_003C_003E8__1.lifetime) && !_003C_003E8__1.cancellationToken.IsCancellationRequested && _003C_003E8__1.attackerView.IsViewValid(), _003C_003E8__1.cancellationToken, playbackSpeed)),
					_003CscorePanel_003E5__2.PlayCloseAsync(_003C_003E8__1.cancellationToken, playbackSpeed)
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAttackScoreAnimAsync_003Ed__180>(ref val, ref this);
					return;
				}
				goto IL_0203;
				IL_0203:
				val.GetResult();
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
				_003CscorePanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CscorePanel_003E5__2 = null;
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
	private struct _003CPlayBankAnimAsync_003Ed__6 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBankAnimAsync_003Ed__6>(ref val2, ref this);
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
	private struct _003CPlayBankBonusAsync_003Ed__178 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBankBonusAsync_003Ed__178>(ref val2, ref this);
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
	private struct _003CPlayContinueAnimAsync_003Ed__7 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayContinueAnimAsync_003Ed__7>(ref val2, ref this);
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
					diceGameBattleMainView.SetScoreRolling(self, rolling: true);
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
	private struct _003CPlayDamageFlightAsync_003Ed__181 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleMainView _003C_003E4__this;

		public CancellationToken cancellationToken;

		public DiceGameEntityViewComponent sourceView;

		public DiceGamePlayerViewComponent targetView;

		private _003C_003Ec__DisplayClass181_0 _003C_003E8__1;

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
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass181_0();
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
						Log.Instance.Info((ELogModule)202, (ELogAuthor)59, $"[DiceGame][AttackFlight] Step=Start MatchId={DiceGameMatchModel.Instance.MatchId} From={animPerformPosition} To={animPerformPosition2} DurationMs={300}", default(ReadOnlySpan<(string, object)>));
						_003ChitContainer_003E5__3.SetUIActive(true);
					}
					try
					{
						Awaiter<bool> val;
						if (num != 0)
						{
							val = diceGameBattleMainView.PlayParticleFlightAsync(_003ChitEffect_003E5__2, animPerformPosition, animPerformPosition2, diceGameBattleMainView.FlightCurveX, diceGameBattleMainView.FlightCurveY, () => _003C_003E8__1._003C_003E4__this.Valid(_003C_003E8__1.lifetimeVersion) && !_003C_003E8__1.cancellationToken.IsCancellationRequested && _003C_003E8__1.sourceView.IsViewValid() && _003C_003E8__1.targetView.IsViewValid(), _003C_003E8__1.cancellationToken).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayDamageFlightAsync_003Ed__181>(ref val, ref this);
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
	private struct _003CPlayParticleFlightAsync_003Ed__169 : IAsyncStateMachine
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

		public FVector2D endCanvasPosition;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass169_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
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
				_003C_003E8__1 = new _003C_003Ec__DisplayClass169_0();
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
				_003C_003Ec__DisplayClass169_0 obj = _003C_003E8__1;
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
						UniTask val5 = DiceGameUtil.PlayFlightAnimAsync(_003C_003E8__1.particleItem, UiLayer.Instance.UiRootItem, startCanvasPosition, endCanvasPosition, curveX, curveY, 300, _003C_003E8__1._003CPlayParticleFlightAsync_003Eg__IsFlightCurrent_007C0, cancellationToken);
						val6 = val5.GetAwaiter();
						if (!val6.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val6;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayParticleFlightAsync_003Ed__169>(ref val6, ref this);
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
	private struct _003CPlayRulesChangeNoticeAsync_003Ed__182 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public float? playRate;

		public DiceGameBattleMainView _003C_003E4__this;

		public DiceGameCoreBadgeViewComponent coreBadgeView;

		private float _003Crate_003E5__2;

		private UUIItem _003CnoticeContainer_003E5__3;

		private bool _003CflightCompleted_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleMainView diceGameBattleMainView = _003C_003E4__this;
			bool result2;
			try
			{
				_003C_003Ec__DisplayClass182_0 obj = default;
				UUIItem item = default;
				FVector2D animPerformPosition = default;
				FVector2D canvasPosition = default;
				if ((uint)num > 1u)
				{
					obj = new _003C_003Ec__DisplayClass182_0();
					obj.cancellationToken = cancellationToken;
					_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					item = diceGameBattleMainView.GetItem(22);
					_003CnoticeContainer_003E5__3 = (UUIItem)((USceneComponent)item).GetAttachParent();
					UUIItem uiItem = ((ULGUIBehaviour)diceGameBattleMainView.GetExtendToggle(8)).RootUIComp.Get();
					animPerformPosition = coreBadgeView.GetAnimPerformPosition();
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
							goto IL_01c2;
						}
						val2 = diceGameBattleMainView.PlayParticleFlightAsync(item, animPerformPosition, canvasPosition, diceGameBattleMainView.RulesNoticeCurve, diceGameBattleMainView.RulesNoticeCurve, obj._003CPlayRulesChangeNoticeAsync_003Eb__0, obj.cancellationToken, _003Crate_003E5__2).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayRulesChangeNoticeAsync_003Ed__182>(ref val2, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRulesChangeNoticeAsync_003Ed__182>(ref val, ref this);
						return;
					}
					goto IL_01c2;
					IL_01c2:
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
	private struct _003CPlayScoreChangeAnimAsync_003Ed__5 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayScoreChangeAnimAsync_003Ed__5>(ref val, ref this);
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
						_003Cpanel_003E5__3.SetVisible(_003Cmodel_003E5__4.Fsm.DicePhase == DiceGameDicePhase.Selecting || score > 0);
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
	private struct _003CPlayScoreClearAsync_003Ed__4 : IAsyncStateMachine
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
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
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
					UniTask val = scorePanel.ClearEntriesAndAnimateZeroAsync(token);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayScoreClearAsync_003Ed__4>(ref val2, ref this);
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
	private struct _003CPlayWeatherAnimAsync_003Ed__167 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayWeatherAnimAsync_003Ed__167>(ref val2, ref this);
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
	private struct _003CRefreshTrialTaskAsync_003Ed__174 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTrialTaskAsync_003Ed__174>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTrialTaskAsync_003Ed__174>(ref val, ref this);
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
	private struct _003CWaitForDiceLongPressAsync_003Ed__139 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public int version;

		public DiceGameBattleMainView _003C_003E4__this;

		public int lifetime;

		public long id;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForDiceLongPressAsync_003Ed__139>(ref val2, ref this);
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
					if (version == diceGameBattleMainView.DicePressVersion && diceGameBattleMainView.Valid(lifetime))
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

	private readonly List<DiceGameAttackTipPanel> AttackTips = new List<DiceGameAttackTipPanel>();

	private DiceGameTrialMissionPanel? TrialMission;

	private GenericLayout<DiceGameWeatherItem, DiceGameWeatherDataComponent>? WeatherItems;

	private int Lifetime;

	private int Generation;

	private bool Visible;

	private bool Playing;

	private bool ExtraCursorRegistered;

	private UCineCameraComponent? AspectConstraintCamera;

	private bool PreviousAspectConstraint;

	private LevelSequencePlayer? EffectSequencePlayer;

	private LevelSequencePlayer? FormalAnimationPlayer;

	private UUIButtonComponent? DiceRaycastButton;

	private ULGUIEventSystem? DiceInputEventSystem;

	private FLGUIDelegateHandleWrapper? DiceHitEventHandle;

	private FLGUIHitDynamicDelegate? DiceHitDelegate;

	private CancellationTokenSource? DiceLongPressCancellation;

	private long PressedDiceId = -1L;

	private int? PressedTouchId;

	private long HoveredDiceId = -1L;

	private bool DiceLongPressConsumed;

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

	internal int DiceShortClickCount { get; private set; }

	internal int DiceLongPressCount { get; private set; }

	private static (int Id, FVector2D Position)? DispatchingTouch => LguiEventSystemManager.Instance.LguiEventSystemActor?.DispatchingTouch;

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

	internal void SetScoreRolling(bool self, bool rolling)
	{
		GetScorePanel(self)?.SetRolling(rolling);
	}

	[AsyncStateMachine(typeof(_003CPlayScoreClearAsync_003Ed__4))]
	internal UniTask PlayScoreClearAsync(bool self, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScoreClearAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScoreClearAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayScoreChangeAnimAsync_003Ed__5))]
	internal UniTask PlayScoreChangeAnimAsync(bool self, int score, int durationMs, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScoreChangeAnimAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.score = score;
		obj.durationMs = durationMs;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScoreChangeAnimAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayBankAnimAsync_003Ed__6))]
	internal UniTask PlayBankAnimAsync(bool self, int score, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBankAnimAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.score = score;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBankAnimAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayContinueAnimAsync_003Ed__7))]
	internal UniTask PlayContinueAnimAsync(bool self, int score, int durationMs, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayContinueAnimAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.score = score;
		obj.durationMs = durationMs;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayContinueAnimAsync_003Ed__7>(ref obj);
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
		int num = 27;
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
		ComponentRegisterInfos = list;
		num2 = 4;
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
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__37))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__37>(ref obj);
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
			ContinueButton?.ResetHotDiceHint();
			TrialMission?.Clear();
			ResetFormalEffects();
			Playing = false;
			AutoFocusedTableDiceThisSelecting = false;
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
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		RegisterMainViewCursor();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		ref(string, object) reference = ref buffer[0];
		UWorld? world = GlobalData.World;
		reference = ("World", ((world != null) ? ((UnrealUObject)world).GetPathName() : null) ?? "null");
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("Lifetime", Lifetime);
		instance.Info((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] BattleMain OnAfterShow", (ReadOnlySpan<(string, object)>)buffer);
		UniTaskExtensions.Forget(LogDiceSceneCameraStateAfterDelayAsync(Lifetime));
		RefreshState();
		StartDiceInput();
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
		RestoreSceneCameraAspectConstraint();
		StopDiceInput();
		if (Visible)
		{
			Visible = false;
			ScoreSelf?.SetVisible(visible: false);
			ScoreNpc?.SetVisible(visible: false);
			ContinueButton?.ResetHotDiceHint();
			UnbindEntityViews();
			HideDieLabels();
			ClearSideDicePanels();
			AutoFocusedTableDiceThisSelecting = false;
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
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnWeatherViewOpened);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnWeatherViewClosed);
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnWeatherViewOpened));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnWeatherViewClosed));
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
					SetWeatherToggle(open: false);
				}
			})));
		}
	}

	private void OnWeatherViewOpened(EUiViewName view, int id)
	{
		if (view == EUiViewName.DiceGameWeatherView)
		{
			SetWeatherToggle(open: true);
		}
	}

	private void OnWeatherViewClosed(EUiViewName view, int id)
	{
		if (view == EUiViewName.DiceGameWeatherView)
		{
			SetWeatherToggle(open: false);
		}
	}

	private void SetWeatherToggle(bool open)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(open ? 1 : 0), false, false, false);
		}
	}

	private void OnRules(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			DiceGameBattlePopups.ShowRules();
		}
		else
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameRulesView);
		}
	}

	private void OnEmotes(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			DiceGameBattlePopups.ShowEmotes();
		}
		else
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameEmoteView);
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
			SetWeatherToggle(UiManager.Instance.IsViewOpen(EUiViewName.DiceGameWeatherView));
			RefreshInstruction(currentMatch);
			if (!Playing && !currentMatch.Fsm.IsBusy())
			{
				RefreshDieLabels(currentMatch);
				RefreshSideDicePanels(currentMatch);
			}
			else
			{
				ClearSideDicePanels();
			}
		}
	}

	private void RefreshPopupToggleStates()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(8);
		if (extendToggle != null)
		{
			EToggleState val = ((!UiManager.Instance.IsViewOpen(EUiViewName.DiceGameRulesView)) ? ((EToggleState)0) : ((EToggleState)1));
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
		UUIExtendToggle extendToggle2 = GetExtendToggle(12);
		if (extendToggle2 != null)
		{
			EToggleState val2 = ((!UiManager.Instance.IsViewOpen(EUiViewName.DiceGameEmoteView)) ? ((EToggleState)0) : ((EToggleState)1));
			extendToggle2.SetToggleStateForce(val2, false, false, false);
		}
	}

	internal void RefreshScores()
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (Visible && currentMatch != null)
		{
			bool flag = currentMatch.Fsm.DicePhase == DiceGameDicePhase.Selecting || currentMatch.RoundBank > 0;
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
		ScoreSelf?.SetVisible(visible: false);
		ScoreNpc?.SetVisible(visible: false);
		UUIItem? instructionPanel = GetInstructionPanel();
		if (instructionPanel != null)
		{
			instructionPanel.SetUIActive(false);
		}
		TrialMission?.SetUiActive(visibility: false);
		HideDieLabels();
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
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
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
			dieLabel.Bind(item2.Item1);
			dieLabel.SetScreenPosition(item2.Item4, uiRootItem);
			int item = item2.Item2;
			dieLabel.Refresh(item, item2.Item3);
			dieLabel.SetGamepadInteractive(Info.Instance.IsInGamepad());
			dieLabel.SetUiActive(visibility: true);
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
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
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
		bool flag = currentMatch.IsSelfTurn && DiceGameMatchController.Instance.LastSettleNotify == null;
		bool flag2 = DiceGameMatchController.Instance.CanOperateMatch() && !Playing;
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
		bool flag3 = DiceGameMatchController.Instance.CanRollDice() && !Playing;
		RollButton?.SetVisible(flag3);
		ContinueButton?.SetVisible(flag && dicePhase == DiceGameDicePhase.Selecting);
		StopButton?.SetVisible(flag && dicePhase == DiceGameDicePhase.Selecting);
		RollButton?.SetEnabled(flag3);
		ContinueButton?.SetEnabled(flag2 && DiceGameMatchController.Instance.CanContinueSelection());
		bool flag4 = DiceGameMatchController.Instance.ShouldShowHotDiceHint();
		ContinueButton?.SetHotDiceHint((flag && dicePhase == DiceGameDicePhase.Selecting && !Playing) & flag4);
		StopButton?.SetEnabled(DiceGameMatchController.Instance.CanSubmitSelection() && (flag2 || (flag && !Playing && DiceGameMatchController.Instance.IsSelectionRequestInFlight())));
		StopButton?.SetInputBlocked(!flag2 || !DiceGameMatchController.Instance.CanSubmitSelection());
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

	[AsyncStateMachine(typeof(_003CLogDiceSceneCameraStateAfterDelayAsync_003Ed__84))]
	private UniTask LogDiceSceneCameraStateAfterDelayAsync(int lifetime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLogDiceSceneCameraStateAfterDelayAsync_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.lifetime = lifetime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLogDiceSceneCameraStateAfterDelayAsync_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal bool PrepareSceneCamera()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		LogDiceSceneCameraState("BeforeApply");
		if (GlobalData.World == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] Apply aborted because GlobalData.World is null", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		ULevel loadedSceneLevel = DiceGameBattleMainViewInfoDynamicData.GetLoadedSceneLevel(GlobalData.World);
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClass((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(ACameraActor.StaticClass()), ref val);
		ACameraActor val2 = null;
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val3 = val.Get(i);
			ACameraActor val4 = (ACameraActor)(object)((val3 is ACameraActor) ? val3 : null);
			if (val4 != null && ((UnrealObject)val4).IsValid() && loadedSceneLevel != null && ((AActor)val4).GetLevel() == loadedSceneLevel)
			{
				val2 = val4;
				break;
			}
		}
		if (val2 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("World", ((UnrealUObject)GlobalData.World).GetPathName());
			buffer[1] = ("CameraCount", val.Num());
			instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] formal UI scene camera was not found", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UCineCameraComponent cineCameraComponent = orCreateCamera.CineCameraComponent;
		if (cineCameraComponent == null || !((UnrealObject)cineCameraComponent).IsValid())
		{
			return false;
		}
		if (AspectConstraintCamera != cineCameraComponent)
		{
			RestoreSceneCameraAspectConstraint();
			AspectConstraintCamera = cineCameraComponent;
			PreviousAspectConstraint = ((UCameraComponent)cineCameraComponent).bConstrainAspectRatio;
		}
		BP_CineCamera_C cameraActor = orCreateCamera.GetCameraActor();
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("Source", ((UnrealUObject)val2).GetPathName());
		buffer2[1] = ("SourceLocation", ((object)((AActor)val2).D_K2_GetActorLocation()/*cast due to constrained. prefix*/).ToString());
		buffer2[2] = ("SourceRotation", ((object)((AActor)val2).K2_GetActorRotation()/*cast due to constrained. prefix*/).ToString());
		buffer2[3] = ("OldTarget", ((cameraActor != null) ? ((UnrealUObject)cameraActor).GetPathName() : null) ?? "null");
		buffer2[4] = ("OldTargetLocation", ((cameraActor != null) ? ((object)((AActor)cameraActor).D_K2_GetActorLocation()/*cast due to constrained. prefix*/).ToString() : null) ?? "null");
		buffer2[5] = ("OldTargetRotation", ((cameraActor != null) ? ((object)((AActor)cameraActor).K2_GetActorRotation()/*cast due to constrained. prefix*/).ToString() : null) ?? "null");
		instance2.Info((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] applying formal scene camera", (ReadOnlySpan<(string, object)>)buffer2);
		UiCameraController.Instance.DeepCopyCamera(val2, copyCameraSettings: true);
		BP_CineCamera_C bP_CineCamera_C = UiCameraModel.Instance.UiCamera?.GetCameraActor();
		if (bP_CineCamera_C == null || !((UnrealObject)bP_CineCamera_C).IsValid())
		{
			return false;
		}
		UCineCameraComponent cineCameraComponent2 = ((ACineCameraActor)bP_CineCamera_C).GetCineCameraComponent();
		if (cineCameraComponent2 == null || !((UnrealObject)cineCameraComponent2).IsValid())
		{
			return false;
		}
		((UCameraComponent)cineCameraComponent2).bConstrainAspectRatio = false;
		CameraController.Instance.SetViewTarget((AActor?)(object)bP_CineCamera_C, "DiceGameBattleMainView.SceneCamera", 0f, (EViewTargetBlendFunction)0);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
		buffer3[0] = ("Source", ((UnrealUObject)val2).GetPathName());
		buffer3[1] = ("Target", ((bP_CineCamera_C != null) ? ((UnrealUObject)bP_CineCamera_C).GetPathName() : null) ?? "null");
		buffer3[2] = ("TargetValid", bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid());
		buffer3[3] = ("TargetLocation", ((bP_CineCamera_C != null) ? ((object)((AActor)bP_CineCamera_C).D_K2_GetActorLocation()/*cast due to constrained. prefix*/).ToString() : null) ?? "null");
		buffer3[4] = ("TargetRotation", ((bP_CineCamera_C != null) ? ((object)((AActor)bP_CineCamera_C).K2_GetActorRotation()/*cast due to constrained. prefix*/).ToString() : null) ?? "null");
		instance3.Info((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] formal UI scene camera applied", (ReadOnlySpan<(string, object)>)buffer3);
		return true;
	}

	private void RestoreSceneCameraAspectConstraint()
	{
		UCineCameraComponent aspectConstraintCamera = AspectConstraintCamera;
		AspectConstraintCamera = null;
		if (aspectConstraintCamera != null && ((UnrealObject)aspectConstraintCamera).IsValid())
		{
			((UCameraComponent)aspectConstraintCamera).bConstrainAspectRatio = PreviousAspectConstraint;
		}
	}

	private void LogDiceSceneCameraState(string phase)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] camera scan has no world", new ReadOnlySpan<(string, object)>(("Phase", (object)phase)));
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClass((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(ACameraActor.StaticClass()), ref val);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Phase", phase);
		buffer[1] = ("World", ((UnrealUObject)GlobalData.World).GetPathName());
		buffer[2] = ("CameraCount", val.Num());
		instance.Info((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] camera scan", (ReadOnlySpan<(string, object)>)buffer);
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val2 = val.Get(i);
			ACameraActor val3 = (ACameraActor)(object)((val2 is ACameraActor) ? val2 : null);
			if (val3 == null || !((UnrealObject)val3).IsValid())
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Phase", phase);
				buffer2[1] = ("Index", i);
				instance2.Warn((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] invalid camera entry", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
				buffer3[0] = ("Phase", phase);
				buffer3[1] = ("Index", i);
				buffer3[2] = ("Path", ((UnrealUObject)val3).GetPathName());
				buffer3[3] = ("Location", ((object)((AActor)val3).D_K2_GetActorLocation()/*cast due to constrained. prefix*/).ToString());
				buffer3[4] = ("Rotation", ((object)((AActor)val3).K2_GetActorRotation()/*cast due to constrained. prefix*/).ToString());
				instance3.Info((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] camera candidate", (ReadOnlySpan<(string, object)>)buffer3);
			}
		}
		BP_CineCamera_C bP_CineCamera_C = UiCameraModel.Instance.UiCamera?.GetCameraActor();
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
		buffer4[0] = ("Phase", phase);
		buffer4[1] = ("Target", ((bP_CineCamera_C != null) ? ((UnrealUObject)bP_CineCamera_C).GetPathName() : null) ?? "null");
		buffer4[2] = ("TargetValid", bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid());
		buffer4[3] = ("Location", ((bP_CineCamera_C != null) ? ((object)((AActor)bP_CineCamera_C).D_K2_GetActorLocation()/*cast due to constrained. prefix*/).ToString() : null) ?? "null");
		buffer4[4] = ("Rotation", ((bP_CineCamera_C != null) ? ((object)((AActor)bP_CineCamera_C).K2_GetActorRotation()/*cast due to constrained. prefix*/).ToString() : null) ?? "null");
		instance4.Info((ELogModule)202, (ELogAuthor)44, "[DiceGame.SceneDiag] widget camera state", (ReadOnlySpan<(string, object)>)buffer4);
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

	[AsyncStateMachine(typeof(_003CBindWeatherViewsAsync_003Ed__91))]
	internal UniTask BindWeatherViewsAsync(DiceGameMatchModel model, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBindWeatherViewsAsync_003Ed__91 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.model = model;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindWeatherViewsAsync_003Ed__91>(ref obj);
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

	private void StartDiceInput()
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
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

	private bool TryResolveMouseDicePointer(out long id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		id = -1L;
		bool flag = CanReceiveDicePointer();
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		if (!flag || pointerEventData == null || (int)pointerEventData.inputType != 0 || (int)pointerEventData.mouseButtonType != 0 || pointerEventData.isDragging)
		{
			return false;
		}
		bool num = DiceGameMatchController.Instance.BoardPresentation?.TryHitDice(out id) ?? false;
		FVector pointerPosition = pointerEventData.pointerPosition;
		if (!num && HoveredDiceId >= 0 && MathF.Abs(pointerPosition.X - LastDicePointerX) <= 1E-08f && MathF.Abs(pointerPosition.Y - LastDicePointerY) <= 1E-08f)
		{
			id = HoveredDiceId;
		}
		LastDicePointerX = pointerPosition.X;
		LastDicePointerY = pointerPosition.Y;
		return true;
	}

	private long HitDiceAtTouchPoint(FVector2D position)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		DiceGameBoardPresentation boardPresentation = DiceGameMatchController.Instance.BoardPresentation;
		if (!CanReceiveDicePointer() || boardPresentation == null || !boardPresentation.TryHitDiceAtScreenPosition(position, out var id))
		{
			return -1L;
		}
		return id;
	}

	private void OnDiceRaycastPressed()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		(int, FVector2D)? dispatchingTouch = DispatchingTouch;
		if (dispatchingTouch.HasValue)
		{
			(int, FVector2D) valueOrDefault = dispatchingTouch.GetValueOrDefault();
			if (!PressedTouchId.HasValue)
			{
				SetDiceHovered(-1L);
				BeginDicePress(HitDiceAtTouchPoint(valueOrDefault.Item2));
				if (PressedDiceId >= 0)
				{
					PressedTouchId = valueOrDefault.Item1;
				}
			}
		}
		else if (!PressedTouchId.HasValue && !Info.Instance.IsInGamepad())
		{
			if (!TryResolveMouseDicePointer(out var id))
			{
				CancelDicePress();
			}
			else
			{
				BeginDicePress(id);
			}
		}
	}

	private void OnDiceRaycastReleased()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if ((DispatchingTouch.HasValue || !Info.Instance.IsInGamepad()) && PressedTouchId == DispatchingTouch?.Id)
		{
			StopDiceLongPressTimer();
			int dicePressVersion = DicePressVersion;
			UniTaskExtensions.Forget(ClearReleasedDicePressAsync(dicePressVersion));
		}
	}

	[AsyncStateMachine(typeof(_003CClearReleasedDicePressAsync_003Ed__129))]
	private UniTask ClearReleasedDicePressAsync(int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearReleasedDicePressAsync_003Ed__129 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearReleasedDicePressAsync_003Ed__129>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnDiceRaycastClicked()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (PressedTouchId != DispatchingTouch?.Id)
		{
			return;
		}
		(int, FVector2D)? dispatchingTouch = DispatchingTouch;
		if (dispatchingTouch.HasValue)
		{
			CompleteDiceClick(HitDiceAtTouchPoint(dispatchingTouch.GetValueOrDefault().Item2));
		}
		else if (!Info.Instance.IsInGamepad())
		{
			if (!TryResolveMouseDicePointer(out var id))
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
		CancelDicePress();
	}

	private bool OnDiceRaycastBeginDrag(ULGUIPointerEventData? pointer)
	{
		int? pressedTouchId = PressedTouchId;
		if (pressedTouchId.HasValue)
		{
			int valueOrDefault = pressedTouchId.GetValueOrDefault();
			if (pointer != null && pointer.pointerID == valueOrDefault)
			{
				CancelDicePress();
			}
		}
		return true;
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
		CancelDicePress();
		SetDiceHovered(-1L);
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
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!DispatchingTouch.HasValue && !PressedTouchId.HasValue && !Info.Instance.IsInTouch() && !Info.Instance.IsInGamepad())
		{
			UUIButtonComponent? diceRaycastButton = DiceRaycastButton;
			UUIItem val = ((diceRaycastButton != null) ? ((ULGUIBehaviour)diceRaycastButton).RootUIComp.Get() : null);
			long id;
			if (!isHit || val == null)
			{
				CancelDicePress();
				SetDiceHovered(-1L);
			}
			else if (!TryResolveMouseDicePointer(out id))
			{
				CancelDicePress();
				SetDiceHovered(-1L);
			}
			else
			{
				UpdateDiceHover(id);
			}
		}
	}

	internal void UpdateDiceHover(long id)
	{
		if (PressedDiceId >= 0 && PressedDiceId != id)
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
			PressedDiceId = id;
			DiceLongPressConsumed = false;
			if (!DiceGameMatchController.Instance.IsGrabbedDice(id))
			{
				int dicePressVersion = DicePressVersion;
				int lifetime = Lifetime;
				UniTaskExtensions.Forget(WaitForDiceLongPressAsync(id, dicePressVersion, lifetime, (DiceLongPressCancellation = new CancellationTokenSource()).Token));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForDiceLongPressAsync_003Ed__139))]
	private UniTask WaitForDiceLongPressAsync(long id, int version, int lifetime, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForDiceLongPressAsync_003Ed__139 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.version = version;
		obj.lifetime = lifetime;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForDiceLongPressAsync_003Ed__139>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ConsumeDiceLongPress(long id)
	{
		if (PressedDiceId == id && !DiceLongPressConsumed)
		{
			DiceGameMatchController instance = DiceGameMatchController.Instance;
			if (!instance.IsGrabbedDice(id))
			{
				DiceLongPressConsumed = true;
				DiceLongPressCount++;
				instance.OnDieDetailsRequested(id);
			}
		}
	}

	internal void CompleteDiceClick(long hitId)
	{
		long pressedDiceId = PressedDiceId;
		bool diceLongPressConsumed = DiceLongPressConsumed;
		CancelDicePress();
		if (!diceLongPressConsumed && pressedDiceId >= 0 && pressedDiceId == hitId && hitId >= int.MinValue && hitId <= int.MaxValue)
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
		StopDiceLongPressTimer();
		DicePressVersion++;
		PressedDiceId = -1L;
		PressedTouchId = null;
		DiceLongPressConsumed = false;
	}

	private void ClearSideDicePanels()
	{
		SelfSideDicePanel?.ClearBindings();
		if (Visible && Info.Instance.IsInGamepad())
		{
			UiNavigationViewManager.Instance.GetCurrentViewHandle()?.MarkRefreshHotKeyDirty();
		}
	}

	private void RefreshSideDicePanels(DiceGameMatchModel runtime)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (!Visible || !Info.Instance.IsInGamepad() || Playing)
		{
			ClearSideDicePanels();
			return;
		}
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
				if (dicePresentation != null && dicePresentation.State != DiceGameDiceState.OnTable && instance.GetDiceInteraction(num) == DiceGameDiceInteraction.Inspect && boardPresentation.GetDieScreenPosition(num, out var position))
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
		if (Visible && !AutoFocusedTableDiceThisSelecting && Info.Instance.IsInGamepad())
		{
			UUIItem val = FindLeftmostVisibleDieLabel()?.GetRootItem();
			if (val != null && ((UnrealObject)val).IsValid() && UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true))
			{
				AutoFocusedTableDiceThisSelecting = true;
			}
		}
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
			UpdateDiceHover(incId);
			return;
		}
		CancelDicePress();
		SetDiceHovered(-1L);
		if (currentNavigationFocusListener == null || !((UnrealObject)currentNavigationFocusListener).IsValid() || !(currentNavigationFocusListener.GroupName == "Group1"))
		{
			return;
		}
		DiceGameMatchModel? currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch != null && currentMatch.Fsm.DicePhase == DiceGameDicePhase.Selecting)
		{
			UUIItem val = FindLeftmostVisibleDieLabel()?.GetRootItem();
			if (val != null && ((UnrealObject)val).IsValid())
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true);
			}
		}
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
			OnNavigationFocusChanged();
		}
		else
		{
			ClearSideDicePanels();
			SetDiceHovered(-1L);
		}
	}

	protected override void OnAfterTick(float delta)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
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
			val = list[result - 1].GetGuidePanel();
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

	[AsyncStateMachine(typeof(_003CPlayWeatherAnimAsync_003Ed__167))]
	internal UniTask PlayWeatherAnimAsync(string sequenceName, float playRate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayWeatherAnimAsync_003Ed__167 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayWeatherAnimAsync_003Ed__167>(ref obj);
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

	[AsyncStateMachine(typeof(_003CPlayParticleFlightAsync_003Ed__169))]
	private UniTask<bool> PlayParticleFlightAsync(UUIItem? particleItem, FVector2D startCanvasPosition, FVector2D endCanvasPosition, UCurveFloat? curveX, UCurveFloat? curveY, Func<bool> isPlaybackValid, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayParticleFlightAsync_003Ed__169 obj = default;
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
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayParticleFlightAsync_003Ed__169>(ref obj);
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

	[AsyncStateMachine(typeof(_003CRefreshTrialTaskAsync_003Ed__174))]
	internal UniTask RefreshTrialTaskAsync(DiceGameBadgeTrialTaskInfo trialTaskInfo, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTrialTaskAsync_003Ed__174 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.trialTaskInfo = trialTaskInfo;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTrialTaskAsync_003Ed__174>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCompleteTrialTaskAsync_003Ed__175))]
	internal UniTask CompleteTrialTaskAsync(int starIndex, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteTrialTaskAsync_003Ed__175 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.starIndex = starIndex;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteTrialTaskAsync_003Ed__175>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFinishTrialMarkAsync_003Ed__176))]
	internal UniTask FinishTrialMarkAsync(DiceGameBadgeDataComponent badge, bool allStarsActive, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishTrialMarkAsync_003Ed__176 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.badge = badge;
		obj.allStarsActive = allStarsActive;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishTrialMarkAsync_003Ed__176>(ref obj);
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

	[AsyncStateMachine(typeof(_003CPlayBankBonusAsync_003Ed__178))]
	internal UniTask PlayBankBonusAsync(int bankBonusPercent, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBankBonusAsync_003Ed__178 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bankBonusPercent = bankBonusPercent;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBankBonusAsync_003Ed__178>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBankBonus(DiceGameMatchModel matchModel)
	{
		if (StopButton != null)
		{
			StopButton.SetBonus(matchModel.BankBonusPercent);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayAttackScoreAnimAsync_003Ed__180))]
	internal UniTask PlayAttackScoreAnimAsync(bool self, DiceGamePlayerViewComponent attackerView, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAttackScoreAnimAsync_003Ed__180 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.attackerView = attackerView;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAttackScoreAnimAsync_003Ed__180>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDamageFlightAsync_003Ed__181))]
	internal UniTask PlayDamageFlightAsync(DiceGameEntityViewComponent sourceView, DiceGamePlayerViewComponent targetView, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDamageFlightAsync_003Ed__181 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sourceView = sourceView;
		obj.targetView = targetView;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDamageFlightAsync_003Ed__181>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRulesChangeNoticeAsync_003Ed__182))]
	internal UniTask<bool> PlayRulesChangeNoticeAsync(DiceGameCoreBadgeViewComponent coreBadgeView, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRulesChangeNoticeAsync_003Ed__182 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.coreBadgeView = coreBadgeView;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRulesChangeNoticeAsync_003Ed__182>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FVector2D GetCanvasPosition(UUIItem uiItem)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return DiceGameUtil.ConvertItemToCanvasPosition(uiItem, UiLayer.Instance.UiRootItem);
	}
}
