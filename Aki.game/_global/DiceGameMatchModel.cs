using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Model(0)]
public class DiceGameMatchModel : ModelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass180_0
	{
		public UniTaskCompletionSource completion;

		public CancellationTokenSource cancellation;

		internal void _003CWaitPresentationAsync_003Eb__0(float _)
		{
			completion.TrySetResult();
		}

		internal void _003CWaitPresentationAsync_003Eb__1()
		{
			completion.TrySetCanceled(cancellation.Token);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitPresentationAsync_003Ed__180 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public int durationMs;

		public DiceGameMatchModel _003C_003E4__this;

		private _003C_003Ec__DisplayClass180_0 _003C_003E8__1;

		private TimerHandle _003Chandle_003E5__2;

		private CancellationTokenRegistration _003CcancellationRegistration_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected Obj, but got Unknown
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchModel diceGameMatchModel = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0052;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass180_0();
				cancellationToken.ThrowIfCancellationRequested();
				if (durationMs > 0)
				{
					_003C_003E8__1.cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, diceGameMatchModel.GetPresentationCancellationToken());
					goto IL_0052;
				}
				goto end_IL_000e;
				IL_0052:
				try
				{
					if (num != 0)
					{
						_003C_003E8__1.completion = new UniTaskCompletionSource();
						_003Chandle_003E5__2 = diceGameMatchModel.PresentationTimerSystem.Delay((TTimerAction)((float _) =>
						{
							_003C_003E8__1.completion.TrySetResult();
						}), (float)Math.Max(20, durationMs), (Stat)null, "DiceGamePresentationWait", true, 1f);
						if (_003Chandle_003E5__2 == null)
						{
							throw new InvalidOperationException("Dice presentation Timer was rejected.");
						}
						_003CcancellationRegistration_003E5__3 = _003C_003E8__1.cancellation.Token.Register(() =>
						{
							_003C_003E8__1.completion.TrySetCanceled(_003C_003E8__1.cancellation.Token);
						});
					}
					try
					{
						try
						{
							Awaiter val;
							if (num != 0)
							{
								UniTask task = _003C_003E8__1.completion.Task;
								val = task.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitPresentationAsync_003Ed__180>(ref val, ref this);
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
							if (num < 0 && _003Chandle_003E5__2.Valid())
							{
								_003Chandle_003E5__2.Remove();
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003CcancellationRegistration_003E5__3/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				finally
				{
					if (num < 0 && _003C_003E8__1.cancellation != null)
					{
						((IDisposable)_003C_003E8__1.cancellation).Dispose();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Chandle_003E5__2 = null;
				_003CcancellationRegistration_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Chandle_003E5__2 = null;
			_003CcancellationRegistration_003E5__3 = default;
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

	private readonly DiceGameMatchEntityMap Entities;

	private readonly Dictionary<int, IReadOnlyList<int>> OwnerIndexInternal = new Dictionary<int, IReadOnlyList<int>>();

	private readonly List<int> DiceThrowIncIds = new List<int>();

	private readonly List<DiceGameBattleScoreEntryData> ScoreDisplayEntriesInternal = new List<DiceGameBattleScoreEntryData>();

	private readonly List<int> LockedDiceIncIdsInternal = new List<int>();

	private readonly List<DiceGameLegalGrab> LegalGrabsInternal = new List<DiceGameLegalGrab>();

	private readonly HashSet<int> LessScoreDiceIncIdsInternal = new HashSet<int>();

	private readonly Dictionary<int, int> BountyPreviewCounts = new Dictionary<int, int>();

	private int GuideRollNumber;

	private bool? InitialTurnSelf;

	private bool? LastTurnSelf;

	internal bool SnapshotAccepted;

	internal int MatchVersion;

	internal bool Exiting;

	internal bool SettleLeaveRequested;

	internal DiceGameQuitProgress QuitProgress;

	internal bool PresentationReady;

	internal bool SettlementPresented;

	internal bool EmojiPending;

	internal long NextEmojiTime;

	internal int PendingPreviewScore;

	internal int PendingPreviewDamage;

	internal bool PendingPreviewConfirmed;

	internal bool FailureDialogShown;

	internal bool ActionGateClosed;

	internal List<int>? PendingSelectionRollback;

	internal List<int>? PendingDiceSelection;

	private TimerHandle? PresentationTick;

	private CancellationTokenSource? PresentationCancellation;

	private int PresentationClockPauseCount;

	private static DiceGameMatchModel? _Instance;

	internal int DisplayScore { get; private set; }

	internal DiceSelectionState SelectionState { get; } = new DiceSelectionState();

	internal int BankBonusPercent { get; private set; }

	internal IReadOnlyList<int> BountyGrabDiceIncIds { get; private set; } = Array.Empty<int>();

	public long MatchId { get; private set; }

	public int WeatherId { get; private set; }

	public bool IsFirst { get; private set; }

	public int? SelfIncId { get; private set; }

	public int? NpcIncId { get; private set; }

	internal DiceGamePlayerDataComponent? SelfPlayer { get; private set; }

	internal DiceGamePlayerDataComponent? NpcPlayer { get; private set; }

	public IReadOnlyDictionary<int, IReadOnlyList<int>> OwnerIndex => OwnerIndexInternal;

	public IReadOnlyDictionary<int, DiceGameEntityDataComponent> EntitiesByIncId => Entities;

	public bool IsSelfTurn { get; private set; }

	public int RoundBank { get; private set; }

	internal IReadOnlyList<DiceGameBattleScoreEntryData> ScoreDisplayEntries => ScoreDisplayEntriesInternal;

	public bool PreviewConfirmed { get; private set; }

	public int PreviewScore { get; private set; }

	public int PreviewDamage { get; private set; }

	public IReadOnlyList<int> LockedDiceIncIds => LockedDiceIncIdsInternal;

	public IReadOnlyCollection<int> LessScoreDiceIncIds => LessScoreDiceIncIdsInternal;

	public IReadOnlyList<DiceGameLegalGrab> LegalGrabs => LegalGrabsInternal;

	internal int LocalRoundNumber { get; private set; } = 1;

	internal DiceGameMatchStageFsm Fsm { get; }

	internal bool HasMatch { get; private set; }

	internal bool QuitRequested => QuitProgress != DiceGameQuitProgress.None;

	internal float PlaybackSpeed { get; private set; } = 1f;

	internal TimerSystemInstance PresentationTimerSystem { get; } = new TimerSystemInstance();

	public static DiceGameMatchModel Instance => _Instance;

	internal void SetBankBonusPercent(int percent)
	{
		BankBonusPercent = percent;
	}

	internal DiceGameDiceDataComponent? GetDicePresentation(int incId)
	{
		return Entities.GetDicePresentation(incId);
	}

	internal int GetBountyPreviewCount(int ownerIncId, int confirmed)
	{
		return BountyPreviewCounts.GetValueOrDefault(ownerIncId, confirmed);
	}

	internal ActivityGameplayEntity? GetEntity(int incId)
	{
		return Entities.GetEntity(incId);
	}

	internal void ClearEntities()
	{
		Entities.Clear();
		OwnerIndexInternal.Clear();
		SelfIncId = null;
		NpcIncId = null;
		SelfPlayer = null;
		NpcPlayer = null;
	}

	internal void RebuildEntityIndexes()
	{
		if (!Entities.RelationshipsDirty)
		{
			return;
		}
		OwnerIndexInternal.Clear();
		SelfIncId = null;
		NpcIncId = null;
		SelfPlayer = null;
		NpcPlayer = null;
		Dictionary<int, DiceGamePlayerDataComponent> dictionary = new Dictionary<int, DiceGamePlayerDataComponent>();
		foreach (DiceGameEntityDataComponent value3 in Entities.Values)
		{
			if (!(value3 is DiceGamePlayerDataComponent diceGamePlayerDataComponent))
			{
				continue;
			}
			diceGamePlayerDataComponent.ClearOwnedEntities();
			diceGamePlayerDataComponent.BindOwnerPlayer(diceGamePlayerDataComponent);
			dictionary.Add(diceGamePlayerDataComponent.IncId, diceGamePlayerDataComponent);
			if (diceGamePlayerDataComponent.IsNpc())
			{
				if (NpcPlayer == null)
				{
					NpcPlayer = diceGamePlayerDataComponent;
					NpcIncId = diceGamePlayerDataComponent.IncId;
				}
			}
			else if (SelfPlayer == null)
			{
				SelfPlayer = diceGamePlayerDataComponent;
				SelfIncId = diceGamePlayerDataComponent.IncId;
			}
		}
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		foreach (DiceGameEntityDataComponent value4 in Entities.Values)
		{
			if (!(value4 is DiceGamePlayerDataComponent))
			{
				value4.BindOwnerPlayer(null);
			}
			if (value4.OwnerIncId != 0 && value4.OwnerIncId != value4.IncId && Entities.ContainsKey(value4.OwnerIncId))
			{
				if (!dictionary2.TryGetValue(value4.OwnerIncId, out var value))
				{
					value = new List<int>();
					dictionary2.Add(value4.OwnerIncId, value);
				}
				value.Add(value4.IncId);
				if (!(value4 is DiceGamePlayerDataComponent) && dictionary.TryGetValue(value4.OwnerIncId, out var value2))
				{
					value2.BindOwnedEntity(value4);
				}
			}
		}
		foreach (KeyValuePair<int, List<int>> item in dictionary2)
		{
			OwnerIndexInternal.Add(item.Key, item.Value);
		}
		foreach (DiceGamePlayerDataComponent value5 in dictionary.Values)
		{
			value5.CompleteEntityBinding();
		}
		Entities.CompleteRelationshipBinding();
	}

	public IReadOnlyList<DiceGameDiceThrowResult> GetDiceThrowResults()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		List<DiceGameDiceThrowResult> list = new List<DiceGameDiceThrowResult>(DiceThrowIncIds.Count);
		foreach (int diceThrowIncId in DiceThrowIncIds)
		{
			if (Entities.TryGetDiceFace(diceThrowIncId, out var faceIndex, out var _))
			{
				DiceGameDiceThrowResult item = new DiceGameDiceThrowResult
				{
					DiceUnitIncId = diceThrowIncId,
					FaceIndex = faceIndex
				};
				list.Add(item);
			}
		}
		return list;
	}

	public IReadOnlyDictionary<int, int> CaptureDicePoints()
	{
		return Entities.CaptureDicePoints();
	}

	internal int GetDiceThrowCount()
	{
		return DiceThrowIncIds.Count;
	}

	internal IReadOnlyList<int> GetDiceThrowIncIds()
	{
		return DiceThrowIncIds;
	}

	internal bool TryGetDicePoint(int incId, out int point)
	{
		int faceIndex;
		return Entities.TryGetDiceFace(incId, out faceIndex, out point);
	}

	internal DiceGamePlayerDataComponent? GetPlayer(int incId)
	{
		DiceGamePlayerDataComponent? selfPlayer = SelfPlayer;
		if (selfPlayer != null && selfPlayer.IncId == incId)
		{
			return SelfPlayer;
		}
		DiceGamePlayerDataComponent? npcPlayer = NpcPlayer;
		if (npcPlayer != null && npcPlayer.IncId == incId)
		{
			return NpcPlayer;
		}
		if (!Entities.TryGetValue(incId, out DiceGameEntityDataComponent value))
		{
			return null;
		}
		return value as DiceGamePlayerDataComponent;
	}

	public DiceGameMatchModel()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		Entities = new DiceGameMatchEntityMap(BindEntityRelationship, UnbindEntityRelationship, RemoveEntityIndexes);
		Fsm = new DiceGameMatchStageFsm();
		Fsm.BindModel(this);
		Fsm.Init();
	}

	internal void ApplyInitNotify(DiceGameMatchInitNotify notify)
	{
		ResetMatchData();
		MatchId = notify.MatchId;
		WeatherId = notify.WeatherId;
		IsFirst = notify.IsFirst;
		ReplaceEntities((IEnumerable<DiceGameMatchUnit>)notify.Units);
		SetLegalGrabs((IEnumerable<DiceGameLegalGrab>)notify.LegalGrabList);
		IsSelfTurn = notify.IsFirst;
		SetRoundBank(0);
		SetThrowResults(Array.Empty<DiceGameDiceThrowResult>());
		ReplaceScoreDisplay(0, Array.Empty<DiceGameBattleScoreEntryData>());
		SetPreviewScore(0);
		StartPresentationClock();
		HasMatch = true;
	}

	internal void ApplySnapshotNotify(DiceGameMatchSnapshotNotify notify)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		ResetMatchData();
		MatchId = notify.MatchId;
		WeatherId = notify.WeatherId;
		ReplaceEntities((IEnumerable<DiceGameMatchUnit>)notify.Units);
		IsSelfTurn = notify.IsSelfTurn;
		SetRoundBank(notify.RoundBank);
		SetThrowResults((IEnumerable<DiceGameDiceThrowResult>)notify.DiceThrowResult);
		SetLegalGrabs((IEnumerable<DiceGameLegalGrab>)notify.LegalGrabList);
		DiceGameMatchActionMsg val = new DiceGameMatchActionMsg
		{
			ActionType = (DiceGameMatchActionType)15,
			UpdateScore = new DiceGameMatchUpdateScoreAction
			{
				CurScore = notify.RoundBank
			}
		};
		val.UpdateScore.ScoreList.AddRange((IEnumerable<DiceGameMatchScoreInfo>)notify.ScoreList);
		new DiceGameUpdateScoreAction(val).ApplyScoreDisplay();
		SetLockedDiceFromScoreEntries((IEnumerable<DiceGameMatchScoreEntry>)notify.ScoreEntryList);
		SetLessScoreDice((IEnumerable<int>)notify.RoundCurseDiceIncIds);
		if (notify.RoundDirectDamagePoint > 0 && TryGetCurrentPlayerIncId(out var entityIncId))
		{
			GetPlayer(entityIncId)?.AddBountyPoint(notify.RoundDirectDamagePoint);
		}
		StartPresentationClock();
		HasMatch = true;
	}

	internal IReadOnlyList<DiceGameDiceEntityRecord> GetDicePresentationRecords(int? selfIncId = null, int? npcIncId = null)
	{
		DiceGamePlayerDataComponent diceGamePlayerDataComponent = SelfPlayer;
		DiceGamePlayerDataComponent diceGamePlayerDataComponent2 = NpcPlayer;
		if (selfIncId.HasValue)
		{
			diceGamePlayerDataComponent = GetPlayer(selfIncId.Value);
		}
		if (npcIncId.HasValue)
		{
			diceGamePlayerDataComponent2 = GetPlayer(npcIncId.Value);
		}
		if (diceGamePlayerDataComponent == null || diceGamePlayerDataComponent2 == null)
		{
			throw new InvalidOperationException("Cannot capture dice presentation without both player entities.");
		}
		List<DiceGameDiceEntityRecord> list = new List<DiceGameDiceEntityRecord>(diceGamePlayerDataComponent.Dice.Count + diceGamePlayerDataComponent2.Dice.Count);
		AppendDicePresentationRecords(list, diceGamePlayerDataComponent.Dice, isPlayer1: true);
		AppendDicePresentationRecords(list, diceGamePlayerDataComponent2.Dice, isPlayer1: false);
		return list;
	}

	private static void AppendDicePresentationRecords(List<DiceGameDiceEntityRecord> records, IReadOnlyList<DiceGameDiceDataComponent> dice, bool isPlayer1)
	{
		for (int i = 0; i < dice.Count; i++)
		{
			records.Add(new DiceGameDiceEntityRecord(dice[i].IncId, isPlayer1, i, records.Count));
		}
	}

	internal DiceGameMatchEntityMap GetEntityIndex()
	{
		return Entities;
	}

	internal ActivityGameplayEntity? AddEntity(DiceGameMatchUnit entityInfo)
	{
		if (entityInfo == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] add entity data missing", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return Entities.Add(entityInfo.IncId, entityInfo);
	}

	internal ActivityGameplayEntity? UpdateEntity(DiceGameMatchUnit entityInfo)
	{
		if (entityInfo == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] update entity data missing", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return Entities.ApplyEntity(entityInfo.IncId, entityInfo);
	}

	private void BindEntityRelationship(DiceGameEntityDataComponent entityData)
	{
		if (entityData is DiceGamePlayerDataComponent diceGamePlayerDataComponent)
		{
			diceGamePlayerDataComponent.BindOwnerPlayer(diceGamePlayerDataComponent);
			RefreshPlayerReferences(null);
			foreach (DiceGameEntityDataComponent value in Entities.Values)
			{
				if (value != diceGamePlayerDataComponent && value.OwnerIncId == diceGamePlayerDataComponent.IncId)
				{
					BindEntityOwner(value);
				}
			}
		}
		BindEntityOwner(entityData);
	}

	private void RefreshPlayerReferences(DiceGamePlayerDataComponent? excluded)
	{
		SelfPlayer = null;
		SelfIncId = null;
		NpcPlayer = null;
		NpcIncId = null;
		foreach (DiceGameEntityDataComponent value in Entities.Values)
		{
			if (!(value is DiceGamePlayerDataComponent diceGamePlayerDataComponent) || diceGamePlayerDataComponent == excluded)
			{
				continue;
			}
			if (diceGamePlayerDataComponent.IsNpc())
			{
				if (NpcPlayer == null)
				{
					NpcPlayer = diceGamePlayerDataComponent;
					NpcIncId = diceGamePlayerDataComponent.IncId;
				}
			}
			else if (SelfPlayer == null)
			{
				SelfPlayer = diceGamePlayerDataComponent;
				SelfIncId = diceGamePlayerDataComponent.IncId;
			}
		}
	}

	private void BindEntityOwner(DiceGameEntityDataComponent entityData)
	{
		int ownerIncId = entityData.OwnerIncId;
		if (ownerIncId == 0 || ownerIncId == entityData.IncId)
		{
			return;
		}
		if (!Entities.TryGetValue(ownerIncId, out DiceGameEntityDataComponent value))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity owner missing IncId={entityData.IncId} Owner={ownerIncId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<int> list = new List<int>();
		if (OwnerIndexInternal.TryGetValue(ownerIncId, out IReadOnlyList<int> value2))
		{
			list.AddRange(value2);
		}
		if (!list.Contains(entityData.IncId))
		{
			list.Add(entityData.IncId);
			list.Sort();
			OwnerIndexInternal[ownerIncId] = list;
		}
		if (!(entityData is DiceGamePlayerDataComponent) && value is DiceGamePlayerDataComponent diceGamePlayerDataComponent)
		{
			diceGamePlayerDataComponent.BindOwnedEntity(entityData);
			diceGamePlayerDataComponent.CompleteEntityBinding();
		}
	}

	private void UnbindEntityRelationship(DiceGameEntityDataComponent entityData)
	{
		DiceGamePlayerDataComponent ownerPlayer = entityData.OwnerPlayer;
		if (ownerPlayer != null && ownerPlayer != entityData)
		{
			ownerPlayer.UnbindOwnedEntity(entityData);
		}
		int ownerIncId = entityData.OwnerIncId;
		if (OwnerIndexInternal.TryGetValue(ownerIncId, out IReadOnlyList<int> value))
		{
			List<int> list = new List<int>(value);
			list.Remove(entityData.IncId);
			if (list.Count == 0)
			{
				OwnerIndexInternal.Remove(ownerIncId);
			}
			else
			{
				OwnerIndexInternal[ownerIncId] = list;
			}
		}
		if (entityData is DiceGamePlayerDataComponent diceGamePlayerDataComponent)
		{
			diceGamePlayerDataComponent.ClearOwnedEntities();
			diceGamePlayerDataComponent.BindOwnerPlayer(null);
			OwnerIndexInternal.Remove(diceGamePlayerDataComponent.IncId);
			RefreshPlayerReferences(diceGamePlayerDataComponent);
		}
	}

	private void RemoveEntityIndexes(int incId)
	{
		DiceThrowIncIds.Remove(incId);
		LockedDiceIncIdsInternal.Remove(incId);
		LessScoreDiceIncIdsInternal.Remove(incId);
		SelectionState.Remove(incId);
		PendingSelectionRollback?.Remove(incId);
		PendingDiceSelection?.Remove(incId);
		BountyPreviewCounts.Remove(incId);
	}

	internal bool RemoveEntity(int incId)
	{
		return Entities.Remove(incId);
	}

	internal void ReplaceEntities(IEnumerable<DiceGameMatchUnit> entities)
	{
		ClearEntities();
		if (entities == null)
		{
			return;
		}
		Entities.BeginRelationshipBinding();
		foreach (DiceGameMatchUnit entity in entities)
		{
			if (entity != null)
			{
				if (Entities.ContainsKey(entity.IncId))
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGameMatchModel] duplicate entity IncId {entity.IncId}, keep first", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					Entities.Add(entity.IncId, entity);
				}
			}
		}
		RebuildEntityIndexes();
	}

	internal void MergeEntitiesByIncId(IEnumerable<DiceGameMatchUnit> entities)
	{
		if (entities == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DiceGameMatchUnit entity in entities)
		{
			if (entity != null)
			{
				if (!hashSet.Add(entity.IncId))
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGameMatchModel] duplicate incremental entity IncId {entity.IncId}, keep first", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					UpdateEntity(entity);
				}
			}
		}
	}

	private bool TryGetCurrentPlayerIncId(out int entityIncId)
	{
		DiceGamePlayerDataComponent diceGamePlayerDataComponent = SelfPlayer;
		if (!IsSelfTurn)
		{
			diceGamePlayerDataComponent = NpcPlayer;
		}
		entityIncId = 0;
		if (diceGamePlayerDataComponent == null)
		{
			return false;
		}
		entityIncId = diceGamePlayerDataComponent.IncId;
		return true;
	}

	internal bool IsBadgeMarkActive(int entityIncId, DiceGameBadgeMarkType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Entities.IsBadgeMarkActive(entityIncId, type);
	}

	internal void SetLessScoreDice(IEnumerable<int> diceEntityIncIds)
	{
		LessScoreDiceIncIdsInternal.Clear();
		if (diceEntityIncIds != null)
		{
			LessScoreDiceIncIdsInternal.UnionWith(diceEntityIncIds);
		}
	}

	internal void SetThrowResults(IEnumerable<DiceGameDiceThrowResult> throws)
	{
		PrepareRemainingDice();
		if (throws == null)
		{
			return;
		}
		foreach (DiceGameDiceThrowResult @throw in throws)
		{
			DiceThrowIncIds.Add(@throw.DiceUnitIncId);
			LockedDiceIncIdsInternal.Remove(@throw.DiceUnitIncId);
			(GetEntity(@throw.DiceUnitIncId)?.GetComponent<DiceGameDiceDataComponent>() ?? throw new InvalidOperationException("Dice throw target is missing.")).ApplyThrowResult(@throw.FaceIndex);
		}
	}

	internal void ReplaceScoreDisplay(int displayScore, IReadOnlyList<DiceGameBattleScoreEntryData> entries)
	{
		ScoreDisplayEntriesInternal.Clear();
		ScoreDisplayEntriesInternal.AddRange(entries);
		DisplayScore = displayScore;
	}

	internal void ValidateRoundScoreDetails(string phase)
	{
		if (DisplayScore != RoundBank)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreSync] formal total missing full update Phase={phase} MatchId={MatchId} RoundBank={RoundBank} DisplayScore={DisplayScore}", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void SetLockedDiceFromScoreEntries(IEnumerable<DiceGameMatchScoreEntry> entries)
	{
		LockedDiceIncIdsInternal.Clear();
		if (entries == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DiceGameDiceThrowResult diceThrowResult in GetDiceThrowResults())
		{
			hashSet.Add(diceThrowResult.DiceUnitIncId);
		}
		if (!TryGetCurrentPlayerIncId(out var entityIncId))
		{
			return;
		}
		foreach (DiceGameMatchScoreEntry entry in entries)
		{
			foreach (int diceUnitIncId in entry.DiceUnitIncIds)
			{
				if (!hashSet.Contains(diceUnitIncId) && Entities.TryGetValue(diceUnitIncId, out DiceGameEntityDataComponent value) && value.IsDice() && value.OwnerIncId == entityIncId && !LockedDiceIncIdsInternal.Contains(diceUnitIncId))
				{
					(value as DiceGameDiceDataComponent)?.MarkGrabbed();
					LockedDiceIncIdsInternal.Add(diceUnitIncId);
				}
			}
		}
	}

	internal void SetRoundBank(int roundBank)
	{
		RoundBank = roundBank;
	}

	internal int IncrementGuideRollNumber()
	{
		return ++GuideRollNumber;
	}

	private void UpdateLocalRoundNumber(bool self)
	{
		if (!InitialTurnSelf.HasValue)
		{
			InitialTurnSelf = self;
		}
		else if (LastTurnSelf != self && InitialTurnSelf == self)
		{
			LocalRoundNumber++;
		}
		if (self && LastTurnSelf != self)
		{
			GuideRollNumber = 0;
		}
		LastTurnSelf = self;
	}

	internal void SetTurn(bool isSelfTurn, bool startNewTurn)
	{
		IsSelfTurn = isSelfTurn;
		if (startNewTurn)
		{
			UpdateLocalRoundNumber(isSelfTurn);
			SelfPlayer?.ClearBountyPoints();
			NpcPlayer?.ClearBountyPoints();
			RoundBank = 0;
			PreviewScore = 0;
			PreviewDamage = 0;
			DiceThrowIncIds.Clear();
			Entities.ClearDiceFaces();
			ScoreDisplayEntriesInternal.Clear();
			DisplayScore = 0;
			PreviewConfirmed = false;
			SelectionState.Clear();
			PendingDiceSelection = null;
			BountyPreviewCounts.Clear();
			BountyGrabDiceIncIds = Array.Empty<int>();
			LockedDiceIncIdsInternal.Clear();
			LessScoreDiceIncIdsInternal.Clear();
		}
	}

	internal void CommitPendingDiceSelection()
	{
		if (PendingDiceSelection != null)
		{
			SelectionState.ReplaceWith(PendingDiceSelection);
			PendingDiceSelection = null;
		}
	}

	internal void SetPreviewScore(int previewScore, bool confirmed = true)
	{
		PreviewScore = previewScore;
		PreviewConfirmed = confirmed;
	}

	internal void AddPreviewDamage(int damage)
	{
		checked
		{
			PreviewDamage += damage;
		}
	}

	internal void SetPreviewDamage(int damage)
	{
		PreviewDamage = damage;
		if (damage == 0)
		{
			ClearHealthPreview();
		}
	}

	private void ClearHealthPreview()
	{
		SelfPlayer?.ClearHealthPreview();
		NpcPlayer?.ClearHealthPreview();
		if (SelfPlayer != null)
		{
			foreach (DiceGameDiceDataComponent die in SelfPlayer.Dice)
			{
				die.ClearPreviewDamage();
			}
		}
		if (NpcPlayer == null)
		{
			return;
		}
		foreach (DiceGameDiceDataComponent die2 in NpcPlayer.Dice)
		{
			die2.ClearPreviewDamage();
		}
	}

	internal void ClearPreviewScore()
	{
		PreviewScore = 0;
		SetPreviewDamage(0);
		PreviewConfirmed = false;
	}

	internal void SetLockedDice(IReadOnlyList<int> incIds)
	{
		if (incIds == null)
		{
			return;
		}
		foreach (int incId in incIds)
		{
			GetEntity(incId)?.GetComponent<DiceGameDiceDataComponent>()?.MarkGrabbed();
			if (!LockedDiceIncIdsInternal.Contains(incId))
			{
				LockedDiceIncIdsInternal.Add(incId);
			}
		}
	}

	internal void SetLegalGrabs(IEnumerable<DiceGameLegalGrab> grabs)
	{
		LegalGrabsInternal.Clear();
		if (grabs != null)
		{
			LegalGrabsInternal.AddRange(grabs);
		}
	}

	internal void PrepareRemainingDice()
	{
		foreach (int diceThrowIncId in DiceThrowIncIds)
		{
			DiceGameDiceDataComponent diceGameDiceDataComponent = GetEntity(diceThrowIncId)?.GetComponent<DiceGameDiceDataComponent>();
			if (diceGameDiceDataComponent != null && diceGameDiceDataComponent.State == DiceGameDiceState.OnTable)
			{
				diceGameDiceDataComponent.PrepareForNextRoll();
			}
		}
		DiceThrowIncIds.Clear();
		ClearPreviewScore();
	}

	internal void ClearTableDice()
	{
		DiceThrowIncIds.Clear();
		Entities.ClearDiceFaces();
		LockedDiceIncIdsInternal.Clear();
		ClearPreviewScore();
	}

	internal void SetPresentationClockPaused(bool paused)
	{
		if (paused)
		{
			PresentationClockPauseCount++;
		}
		else if (PresentationClockPauseCount > 0)
		{
			PresentationClockPauseCount--;
		}
	}

	internal void SetPlaybackSpeed(float speed)
	{
		if (!NoLinq.Contains<float>((IEnumerable<float>)DiceGameMatchDefine.SpeedList, speed))
		{
			throw new ArgumentOutOfRangeException("speed");
		}
		PlaybackSpeed = speed;
	}

	private void StartPresentationClock()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		ClearPresentationClock();
		if (LocalStorage.HasPlayerId())
		{
			int player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.DiceGamePlaybackSpeed, 1);
			IReadOnlyList<float> speedList = DiceGameMatchDefine.SpeedList;
			if (player > 0 && player <= speedList.Count)
			{
				PlaybackSpeed = speedList[player - 1];
			}
		}
		PresentationCancellation = new CancellationTokenSource();
		PresentationTick = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnPresentationTick, 20f, 1f, (Stat)null, "DiceGamePresentationClock", true);
	}

	private void OnPresentationTick(float deltaTime)
	{
		if (PresentationClockPauseCount <= 0)
		{
			PresentationTimerSystem.Tick((double)(deltaTime * PlaybackSpeed));
		}
	}

	private void ClearPresentationClock()
	{
		PresentationClockPauseCount = 0;
		TimerHandle? presentationTick = PresentationTick;
		if (presentationTick != null)
		{
			presentationTick.Remove();
		}
		PresentationTick = null;
		CancellationTokenSource? presentationCancellation = PresentationCancellation;
		PresentationCancellation = null;
		presentationCancellation?.Cancel();
		PresentationTimerSystem.Clear();
		presentationCancellation?.Dispose();
		PlaybackSpeed = 1f;
	}

	internal CancellationToken GetPresentationCancellationToken()
	{
		return (PresentationCancellation ?? throw new OperationCanceledException()).Token;
	}

	[AsyncStateMachine(typeof(_003CWaitPresentationAsync_003Ed__180))]
	internal UniTask WaitPresentationAsync(int durationMs, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitPresentationAsync_003Ed__180 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.durationMs = durationMs;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitPresentationAsync_003Ed__180>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnClear()
	{
		ClearPresentationClock();
		DiceGameMatchController.Instance.ClearGate();
		return ((ModelBase)this).OnClear();
	}

	internal void InvalidateMatch()
	{
		MatchVersion++;
		HasMatch = false;
		Fsm.CancelAll();
		ClearPresentationClock();
	}

	internal void ResetMatchData()
	{
		ClearPresentationClock();
		ClearEntities();
		SelectionState.Clear();
		OwnerIndexInternal.Clear();
		DiceThrowIncIds.Clear();
		ScoreDisplayEntriesInternal.Clear();
		DisplayScore = 0;
		LockedDiceIncIdsInternal.Clear();
		LegalGrabsInternal.Clear();
		LessScoreDiceIncIdsInternal.Clear();
		BountyPreviewCounts.Clear();
		BankBonusPercent = 0;
		BountyGrabDiceIncIds = Array.Empty<int>();
		MatchId = 0L;
		WeatherId = 0;
		IsFirst = false;
		SelfIncId = null;
		NpcIncId = null;
		SelfPlayer = null;
		NpcPlayer = null;
		IsSelfTurn = false;
		LocalRoundNumber = 1;
		GuideRollNumber = 0;
		InitialTurnSelf = null;
		LastTurnSelf = null;
		RoundBank = 0;
		PreviewConfirmed = false;
		PreviewScore = 0;
		PreviewDamage = 0;
		PendingPreviewScore = 0;
		PendingPreviewDamage = 0;
		PendingPreviewConfirmed = false;
		PendingSelectionRollback = null;
		PendingDiceSelection = null;
		HasMatch = false;
		Fsm.ResetDicePhase();
	}

	public static DiceGameMatchModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DiceGameMatchModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DiceGameMatchModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
