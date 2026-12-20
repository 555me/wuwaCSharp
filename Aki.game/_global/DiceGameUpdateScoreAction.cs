using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameUpdateScoreAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameUpdateScoreAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameUpdateScoreAction diceGameUpdateScoreAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				}
				cancellationToken.ThrowIfCancellationRequested();
				diceGameUpdateScoreAction.ApplyScoreDisplay();
				DiceGameBattleMainView battleView = diceGameUpdateScoreAction.GetBattleView();
				if (diceGameUpdateScoreAction.Model.Fsm.GetCurrentState() is DiceGameSelectDiceStage)
				{
					battleView?.RefreshScorePreview();
				}
				else
				{
					diceGameUpdateScoreAction.Model.SetRoundBank(diceGameUpdateScoreAction.Action.UpdateScore.CurScore);
					diceGameUpdateScoreAction.Model.ClearPreviewScore();
					if (battleView != null)
					{
						UniTask val2 = battleView.PlayScoreChangeAnimAsync(diceGameUpdateScoreAction.IsSelfTurn(), diceGameUpdateScoreAction.Model.DisplayScore, 320, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_00eb;
					}
				}
				goto end_IL_000e;
				IL_00eb:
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

	internal DiceGameUpdateScoreAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__1))]
	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ApplyScoreDisplay()
	{
		DiceGameMatchUpdateScoreAction updateScore = Action.UpdateScore;
		DiceGameScoreDisplayStyle diceGameScoreDisplayStyle = (((Action.OwnerUnitIncId == 0) ? IsSelfTurn() : (Action.OwnerUnitIncId == Model.SelfPlayer.IncId)) ? DiceGameScoreDisplayStyle.SelfCurrent : DiceGameScoreDisplayStyle.NpcCurrent);
		List<DiceGameBattleScoreEntryData> list = new List<DiceGameBattleScoreEntryData>(updateScore.ScoreList.Count);
		long num = 0L;
		foreach (DiceGameMatchScoreInfo score in updateScore.ScoreList)
		{
			DiceGameScoreDisplayStyle displayStyle = (score.IsNew ? diceGameScoreDisplayStyle : DiceGameScoreDisplayStyle.History);
			list.Add(BuildScoreDisplay(score, displayStyle));
			num += score.Score;
		}
		Model.ReplaceScoreDisplay(updateScore.CurScore, list);
		if (num != updateScore.CurScore)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreSync] full score sum mismatch MatchId={Model.MatchId} Stage={Model.Fsm.GetCurrentState()?.GetType().Name} Expected={updateScore.CurScore} Actual={num} Rows={list.Count}", default(ReadOnlySpan<(string, object)>));
		}
	}

	private DiceGameBattleScoreEntryData BuildScoreDisplay(DiceGameMatchScoreInfo scoreInfo, DiceGameScoreDisplayStyle displayStyle)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Invalid comparison between Unknown and I4
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Invalid comparison between Unknown and I4
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		string text = null;
		string text2 = null;
		bool isCoreBadge = false;
		foreach (DiceGameMatchScoreInfoUnit unit in scoreInfo.UnitList)
		{
			if ((int)unit.Type == 1)
			{
				int point = unit.Point;
				if (point >= 1 && point <= 6)
				{
					list.Add(unit.Point);
					continue;
				}
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] source dice point invalid MatchId={Model.MatchId} Source={unit.IncId} Point={unit.Point} Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			if (!Model.EntitiesByIncId.TryGetValue(unit.IncId, out DiceGameEntityDataComponent value))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] source entity missing MatchId={Model.MatchId} Source={unit.IncId} Type={unit.Type} Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			DiceGameMatchUnitType type = unit.Type;
			if (type - 2 > 1)
			{
				continue;
			}
			string entryScoreIcon = value.GetEntryScoreIcon();
			if (!DiceGamePresentationConfig.IsValidAssetPath(entryScoreIcon))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] source icon missing MatchId={Model.MatchId} Source={unit.IncId} Type={unit.Type} ConfigId={value.ConfId} Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
			}
			else if ((int)unit.Type == 3)
			{
				if (text == null)
				{
					text = entryScoreIcon;
				}
			}
			else if (text2 == null)
			{
				text2 = entryScoreIcon;
				isCoreBadge = value.IsCore();
			}
		}
		if (scoreInfo.UnitList.Count == 0 && scoreInfo.Score != 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] source list empty MatchId={Model.MatchId} Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
		}
		list.Sort();
		return new DiceGameBattleScoreEntryData(scoreInfo.Score, list, text, text2, isCoreBadge, displayStyle);
	}
}
