using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow.Prepare;

public class DartsPrepareSession
{
	private class DartsPrepareConfigSnapshot
	{
		public required int MachineEntityId { get; init; }

		public required int HelpId { get; init; }

		public required string TitleTextId { get; init; }

		public required EDartsPrepareLayoutMode LayoutMode { get; init; }

		public int? ChampionId { get; init; }

		public required bool IsFirstChallenge { get; init; }

		public required List<DartsOpponentDisplayData> Opponents { get; init; }

		public required Dictionary<string, List<DartsModeDisplayData>> ModesByOpponent { get; init; }
	}

	private class DartsPrepareState
	{
		public required string SelectedOpponentId { get; set; }

		public int? SelectedDartId { get; set; }

		public required EDartsMode SelectedMode { get; set; }

		public required EDartsPrepareStartState StartState { get; set; }

		public string? ErrorTextId { get; set; }
	}

	private class DartsResolvedLevelGroup
	{
		public required DartLevelGroup Group
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			init
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public required List<DartLevel> Levels { get; init; }
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareMatchResourcesAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<DartsPreparedResources>> _003C_003Et__builder;

		public DartsPrepareSession _003C_003E4__this;

		public DartsRuntimeConfig runtimeConfig;

		public DartsCancellationToken token;

		private DartsOpponentDisplayData _003Copponent_003E5__2;

		private DartsProjectileMeshRepository _003CprojectileMeshRepository_003E5__3;

		private DartsSequenceResourceRepository _003CsequenceRepository_003E5__4;

		private DartsSequencePlayerRepository _003CsequencePlayerRepository_003E5__5;

		private DartsValueResult<DartsProjectileActorPool> _003CpoolResult_003E5__6;

		private DartsBubblePortraitRepository _003CbubblePortraitRepository_003E5__7;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_044e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0426: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPrepareSession dartsPrepareSession = _003C_003E4__this;
			DartsValueResult<DartsPreparedResources> result;
			try
			{
				Awaiter<DartsResult> val;
				DartsResult result2;
				DartsResult result3;
				DartsResult result4;
				switch (num)
				{
				default:
				{
					DartsPrepareState state = dartsPrepareSession.State;
					List<DartsOpponentDisplayData> opponents = dartsPrepareSession.Opponents;
					if (state == null || opponents == null || !state.SelectedDartId.HasValue)
					{
						result = DartsResult.FailValue<DartsPreparedResources>(EDartsResultCode.InvalidState, "Darts prepare selection is incomplete");
					}
					else
					{
						_003Copponent_003E5__2 = opponents.Find((DartsOpponentDisplayData value) => value.OpponentId == state.SelectedOpponentId && value.CanChallenge);
						if (_003Copponent_003E5__2 != null)
						{
							dartsPrepareSession.DisposePreparedResources();
							_003CprojectileMeshRepository_003E5__3 = new DartsProjectileMeshRepository();
							val = _003CprojectileMeshRepository_003E5__3.PrepareAsync(runtimeConfig, state.SelectedDartId.Value, _003Copponent_003E5__2.CompetitorId, token).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareMatchResourcesAsync_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_013f;
						}
						result = DartsResult.FailValue<DartsPreparedResources>(EDartsResultCode.InvalidState, "Selected darts opponent is unavailable");
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f7;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02b9;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01f7:
					result2 = val.GetResult();
					if (result2.Success)
					{
						_003CsequencePlayerRepository_003E5__5 = new DartsSequencePlayerRepository();
						val = _003CsequencePlayerRepository_003E5__5.PrepareAsync(runtimeConfig.Ai.PresentationBarrierTimeoutSeconds, token).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareMatchResourcesAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_02b9;
					}
					_003CsequenceRepository_003E5__4.Dispose();
					_003CprojectileMeshRepository_003E5__3.Dispose();
					result = DartsResult.FailValue<DartsPreparedResources>(result2.Code, result2.Message);
					goto end_IL_000e;
					IL_02b9:
					result3 = val.GetResult();
					if (!result3.Success)
					{
						_003CsequencePlayerRepository_003E5__5.Dispose();
						_003CsequenceRepository_003E5__4.Dispose();
						_003CprojectileMeshRepository_003E5__3.Dispose();
						result = DartsResult.FailValue<DartsPreparedResources>(result3.Code, result3.Message);
					}
					else
					{
						_003CpoolResult_003E5__6 = DartsProjectileActorPool.Create(runtimeConfig.ProjectilePresentation.ProjectileActorPoolCapacity, runtimeConfig.ProjectilePresentation.ProjectileScale);
						if (!_003CpoolResult_003E5__6.Success || _003CpoolResult_003E5__6.Value == null)
						{
							_003CsequencePlayerRepository_003E5__5.Dispose();
							_003CsequenceRepository_003E5__4.Dispose();
							_003CprojectileMeshRepository_003E5__3.Dispose();
							result = DartsResult.FailValue<DartsPreparedResources>(_003CpoolResult_003E5__6.Code, _003CpoolResult_003E5__6.Message);
						}
						else
						{
							if (!token.IsCancelled)
							{
								_003CbubblePortraitRepository_003E5__7 = new DartsBubblePortraitRepository();
								val = _003CbubblePortraitRepository_003E5__7.PrepareAsync(runtimeConfig, _003Copponent_003E5__2.CompetitorId, token).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareMatchResourcesAsync_003Ed__24>(ref val, ref this);
									return;
								}
								break;
							}
							_003CpoolResult_003E5__6.Value.Destroy();
							_003CsequencePlayerRepository_003E5__5.Dispose();
							_003CsequenceRepository_003E5__4.Dispose();
							_003CprojectileMeshRepository_003E5__3.Dispose();
							result = DartsResult.FailValue<DartsPreparedResources>(EDartsResultCode.Cancelled, "Darts resource preparation was cancelled");
						}
					}
					goto end_IL_000e;
					IL_013f:
					result4 = val.GetResult();
					if (result4.Success)
					{
						_003CsequenceRepository_003E5__4 = new DartsSequenceResourceRepository();
						val = _003CsequenceRepository_003E5__4.PrepareAsync(runtimeConfig, _003Copponent_003E5__2.CompetitorId, token).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareMatchResourcesAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_01f7;
					}
					_003CprojectileMeshRepository_003E5__3.Dispose();
					result = DartsResult.FailValue<DartsPreparedResources>(result4.Code, result4.Message);
					goto end_IL_000e;
				}
				DartsResult result5 = val.GetResult();
				if (!result5.Success)
				{
					_003CbubblePortraitRepository_003E5__7.Dispose();
					_003CpoolResult_003E5__6.Value.Destroy();
					_003CsequencePlayerRepository_003E5__5.Dispose();
					_003CsequenceRepository_003E5__4.Dispose();
					_003CprojectileMeshRepository_003E5__3.Dispose();
					result = DartsResult.FailValue<DartsPreparedResources>(result5.Code, result5.Message);
				}
				else
				{
					dartsPrepareSession.PreparedResourcesInternal = new DartsPreparedResources(_003CprojectileMeshRepository_003E5__3, _003CpoolResult_003E5__6.Value, _003CsequenceRepository_003E5__4, _003CsequencePlayerRepository_003E5__5, _003CbubblePortraitRepository_003E5__7);
					result = DartsResult.OkValue(dartsPrepareSession.PreparedResourcesInternal);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Copponent_003E5__2 = null;
				_003CprojectileMeshRepository_003E5__3 = null;
				_003CsequenceRepository_003E5__4 = null;
				_003CsequencePlayerRepository_003E5__5 = null;
				_003CpoolResult_003E5__6 = null;
				_003CbubblePortraitRepository_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Copponent_003E5__2 = null;
			_003CprojectileMeshRepository_003E5__3 = null;
			_003CsequenceRepository_003E5__4 = null;
			_003CsequencePlayerRepository_003E5__5 = null;
			_003CpoolResult_003E5__6 = null;
			_003CbubblePortraitRepository_003E5__7 = null;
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

	private const float DISPLAY_ABILITY_MAX_VALUE = 10f;

	private const int SINGLE_OPPONENT_COUNT = 1;

	private DartsPrepareConfigSnapshot? PrepareConfig;

	private List<DartsDartDisplayData>? Darts;

	private List<DartsOpponentDisplayData>? Opponents;

	private DartsPrepareState? State;

	private DartsPreparedResources? PreparedResourcesInternal;

	public DartsPrepareSnapshot? Snapshot => BuildSnapshot();

	public int? SelectedDartId => State?.SelectedDartId;

	public DartsPreparedResources? PreparedResources => PreparedResourcesInternal;

	public DartsResult Open(DartsPrepareOpenContext openContext, DartsRuntimeConfig runtimeConfig, IReadOnlyDictionary<int, HashSet<int>> completedLevelIdsByGroup, int preferredDartItemId)
	{
		DisposePreparedResources();
		DartsValueResult<DartsPrepareConfigSnapshot> dartsValueResult = BuildPrepareConfig(openContext, runtimeConfig, completedLevelIdsByGroup);
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.Fail(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsValueResult<List<DartsDartDisplayData>> allDarts = GetAllDarts();
		if (!allDarts.Success || allDarts.Value == null || allDarts.Value.Count == 0)
		{
			return DartsResult.Fail(allDarts.Code, allDarts.Message);
		}
		DartsPrepareConfigSnapshot value = dartsValueResult.Value;
		DartsOpponentDisplayData dartsOpponentDisplayData = value.Opponents.Find((DartsOpponentDisplayData dartsOpponentDisplayData2) => dartsOpponentDisplayData2.CanChallenge) ?? value.Opponents.Find((DartsOpponentDisplayData _) => true);
		if (dartsOpponentDisplayData == null)
		{
			return DartsResult.Fail(EDartsResultCode.MissingData, "Darts prepare has no opponent");
		}
		PrepareConfig = value;
		Darts = allDarts.Value;
		Opponents = value.Opponents;
		List<DartsModeDisplayData> modes = GetModes(dartsOpponentDisplayData.OpponentId);
		DartsModeDisplayData dartsModeDisplayData = modes.Find((DartsModeDisplayData dartsModeDisplayData2) => dartsModeDisplayData2.Mode == EDartsMode.M301 && dartsModeDisplayData2.IsUnlocked) ?? modes.Find((DartsModeDisplayData dartsModeDisplayData2) => dartsModeDisplayData2.IsUnlocked) ?? modes.Find((DartsModeDisplayData _) => true);
		if (dartsModeDisplayData == null)
		{
			Close();
			return DartsResult.Fail(EDartsResultCode.MissingData, "Darts prepare has no mode");
		}
		DartsDartDisplayData dartsDartDisplayData = ((preferredDartItemId > 0) ? Darts.Find((DartsDartDisplayData dartsDartDisplayData2) => dartsDartDisplayData2.DartItemId == preferredDartItemId && dartsDartDisplayData2.IsUnlocked) : null);
		if (dartsDartDisplayData == null)
		{
			dartsDartDisplayData = Darts.Find((DartsDartDisplayData dartsDartDisplayData2) => dartsDartDisplayData2.IsUnlocked);
		}
		State = new DartsPrepareState
		{
			SelectedOpponentId = dartsOpponentDisplayData.OpponentId,
			SelectedDartId = dartsDartDisplayData?.DartItemId,
			SelectedMode = dartsModeDisplayData.Mode,
			StartState = EDartsPrepareStartState.Idle,
			ErrorTextId = null
		};
		return DartsResult.Ok();
	}

	public void Close()
	{
		DisposePreparedResources();
		PrepareConfig = null;
		Darts = null;
		Opponents = null;
		State = null;
	}

	public DartsResult SelectOpponent(string opponentId)
	{
		DartsPrepareState state = State;
		List<DartsOpponentDisplayData> opponents = Opponents;
		if (state == null || opponents == null)
		{
			return NotOpen();
		}
		if (PrepareConfig.LayoutMode == EDartsPrepareLayoutMode.PlayableRole && opponentId != state.SelectedOpponentId)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "First darts challenge locks the local opponent");
		}
		if (opponents.Find((DartsOpponentDisplayData value) => value.OpponentId == opponentId) == null)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts opponent is not visible: " + opponentId);
		}
		List<DartsModeDisplayData> modes = GetModes(opponentId);
		DartsModeDisplayData dartsModeDisplayData = modes.Find((DartsModeDisplayData value) => value.Mode == state.SelectedMode) ?? modes.Find((DartsModeDisplayData value) => value.IsUnlocked) ?? modes.Find((DartsModeDisplayData _) => true);
		if (dartsModeDisplayData == null)
		{
			return DartsResult.Fail(EDartsResultCode.MissingData, "Darts opponent has no mode: " + opponentId);
		}
		state.SelectedOpponentId = opponentId;
		state.SelectedMode = dartsModeDisplayData.Mode;
		state.StartState = EDartsPrepareStartState.Idle;
		state.ErrorTextId = null;
		DisposePreparedResources();
		return DartsResult.Ok();
	}

	public DartsResult SelectMode(EDartsMode mode)
	{
		DartsPrepareState state = State;
		if (state == null)
		{
			return NotOpen();
		}
		if (GetModes(state.SelectedOpponentId).Find((DartsModeDisplayData value) => value.Mode == mode) == null)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, $"Darts mode is unavailable: {mode}");
		}
		state.SelectedMode = mode;
		state.StartState = EDartsPrepareStartState.Idle;
		state.ErrorTextId = null;
		return DartsResult.Ok();
	}

	public DartsResult EquipDart(int dartItemId)
	{
		DartsPrepareState state = State;
		if (state == null)
		{
			return NotOpen();
		}
		DartsResult dartsResult = ValidateDartSelection(dartItemId);
		if (!dartsResult.Success)
		{
			return dartsResult;
		}
		state.SelectedDartId = dartItemId;
		state.StartState = EDartsPrepareStartState.Idle;
		state.ErrorTextId = null;
		DisposePreparedResources();
		return DartsResult.Ok();
	}

	public DartsResult ValidateDartSelection(int dartItemId)
	{
		List<DartsDartDisplayData> darts = Darts;
		if (State == null || darts == null)
		{
			return NotOpen();
		}
		DartsDartDisplayData dartsDartDisplayData = darts.Find((DartsDartDisplayData value) => value.DartItemId == dartItemId);
		if (dartsDartDisplayData == null || !dartsDartDisplayData.IsUnlocked)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, $"Darts item is unavailable: {dartItemId}");
		}
		return DartsResult.Ok();
	}

	public bool AcknowledgeDartNew(int dartItemId)
	{
		List<DartsDartDisplayData> darts = Darts;
		if (darts == null)
		{
			return false;
		}
		int num = darts.FindIndex((DartsDartDisplayData value) => value.DartItemId == dartItemId);
		if (num >= 0)
		{
			DartsDartDisplayData dartsDartDisplayData = darts[num];
			if (dartsDartDisplayData != null && dartsDartDisplayData.IsNew)
			{
				InventoryModel instance = InventoryModel.Instance;
				instance.RemoveNewCommonItem(dartsDartDisplayData.RelatedItemId);
				instance.SaveNewCommonItemConfigIdList();
				darts[num] = new DartsDartDisplayData
				{
					DartItemId = dartsDartDisplayData.DartItemId,
					RelatedItemId = dartsDartDisplayData.RelatedItemId,
					NameTextId = dartsDartDisplayData.NameTextId,
					DescriptionTextId = dartsDartDisplayData.DescriptionTextId,
					IconPath = dartsDartDisplayData.IconPath,
					QualityId = dartsDartDisplayData.QualityId,
					AccessPathId = dartsDartDisplayData.AccessPathId,
					DisplayAbilities = dartsDartDisplayData.DisplayAbilities,
					IsUnlocked = dartsDartDisplayData.IsUnlocked,
					IsNew = false
				};
				return true;
			}
		}
		return false;
	}

	public DartsValueResult<DartsFormalStartRequest> BuildStartRequest()
	{
		DartsPrepareState state = State;
		List<DartsOpponentDisplayData> opponents = Opponents;
		if (state == null || opponents == null)
		{
			return DartsResult.FailValue<DartsFormalStartRequest>(EDartsResultCode.InvalidState, "Darts prepare is not open");
		}
		if (!state.SelectedDartId.HasValue)
		{
			return DartsResult.FailValue<DartsFormalStartRequest>(EDartsResultCode.InvalidState, "Darts_DartSelect_Required");
		}
		DartsOpponentDisplayData dartsOpponentDisplayData = opponents.Find((DartsOpponentDisplayData value) => value.OpponentId == state.SelectedOpponentId && value.CanChallenge);
		DartsModeDisplayData dartsModeDisplayData = GetModes(state.SelectedOpponentId).Find((DartsModeDisplayData value) => value.Mode == state.SelectedMode && value.IsUnlocked);
		if (dartsOpponentDisplayData == null || dartsModeDisplayData == null || !dartsModeDisplayData.LevelId.HasValue)
		{
			return DartsResult.FailValue<DartsFormalStartRequest>(EDartsResultCode.InvalidState, "Darts selected config is unavailable");
		}
		bool useOpponentHologram = DartsSequencePolicy.ShouldUseOpponentHologram(PrepareConfig.LayoutMode, PrepareConfig.ChampionId, dartsOpponentDisplayData.CompetitorId);
		return DartsResult.OkValue(new DartsFormalStartRequest
		{
			Mode = state.SelectedMode,
			OpponentId = dartsOpponentDisplayData.MatchOpponentId,
			CompetitorId = dartsOpponentDisplayData.CompetitorId,
			UseOpponentHologram = useOpponentHologram,
			DartId = state.SelectedDartId.Value,
			MachineEntityId = PrepareConfig.MachineEntityId,
			LevelGroupId = dartsOpponentDisplayData.LevelGroupId,
			LevelId = dartsModeDisplayData.LevelId.Value
		});
	}

	[AsyncStateMachine(typeof(_003CPrepareMatchResourcesAsync_003Ed__24))]
	public UniTask<DartsValueResult<DartsPreparedResources>> PrepareMatchResourcesAsync(DartsRuntimeConfig runtimeConfig, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareMatchResourcesAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<DartsPreparedResources>>.Create();
		obj._003C_003E4__this = this;
		obj.runtimeConfig = runtimeConfig;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareMatchResourcesAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public DartsPreparedResources? TakePreparedResources()
	{
		DartsPreparedResources? preparedResourcesInternal = PreparedResourcesInternal;
		PreparedResourcesInternal = null;
		return preparedResourcesInternal;
	}

	public void SetStartState(EDartsPrepareStartState state, string? errorTextId = null)
	{
		if (State != null)
		{
			State.StartState = state;
			State.ErrorTextId = errorTextId;
		}
	}

	private List<DartsModeDisplayData> GetModes(string opponentId)
	{
		DartsPrepareConfigSnapshot? prepareConfig = PrepareConfig;
		return ((prepareConfig != null) ? prepareConfig.ModesByOpponent.GetValueOrDefault(opponentId) : null) ?? new List<DartsModeDisplayData>();
	}

	private DartsPrepareSnapshot? BuildSnapshot()
	{
		DartsPrepareConfigSnapshot prepareConfig = PrepareConfig;
		DartsPrepareState state = State;
		List<DartsDartDisplayData> darts = Darts;
		List<DartsOpponentDisplayData> opponents = Opponents;
		if (prepareConfig == null || state == null || darts == null || opponents == null)
		{
			return null;
		}
		List<DartsModeDisplayData> modes = GetModes(state.SelectedOpponentId);
		DartsModeDisplayData dartsModeDisplayData = modes.Find((DartsModeDisplayData value) => value.Mode == state.SelectedMode);
		DartsOpponentDisplayData dartsOpponentDisplayData = opponents.Find((DartsOpponentDisplayData value) => value.OpponentId == state.SelectedOpponentId);
		return new DartsPrepareSnapshot
		{
			MachineEntityId = prepareConfig.MachineEntityId,
			HelpId = prepareConfig.HelpId,
			LevelGroupId = (dartsOpponentDisplayData?.LevelGroupId ?? 0),
			MapMarkId = (dartsOpponentDisplayData?.MapMarkId ?? 0),
			TitleTextId = prepareConfig.TitleTextId,
			LayoutMode = prepareConfig.LayoutMode,
			IsFirstChallenge = prepareConfig.IsFirstChallenge,
			Opponents = NoLinq.ToList<DartsOpponentDisplayData>((IEnumerable<DartsOpponentDisplayData>)opponents),
			Darts = NoLinq.ToList<DartsDartDisplayData>((IEnumerable<DartsDartDisplayData>)darts),
			Modes = NoLinq.ToList<DartsModeDisplayData>((IEnumerable<DartsModeDisplayData>)modes),
			SelectedOpponentId = state.SelectedOpponentId,
			SelectedDartId = state.SelectedDartId,
			SelectedMode = state.SelectedMode,
			SelectedLevelId = dartsModeDisplayData?.LevelId,
			RewardPreview = (dartsModeDisplayData?.RewardPreview ?? new List<DartsRewardItem>()),
			IsRewardClaimed = (dartsModeDisplayData?.IsCompleted ?? false),
			StartState = state.StartState,
			ErrorTextId = state.ErrorTextId
		};
	}

	private static DartsResult NotOpen()
	{
		return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts prepare session is not open");
	}

	private void DisposePreparedResources()
	{
		PreparedResourcesInternal?.Dispose();
		PreparedResourcesInternal = null;
	}

	private static DartsValueResult<DartsPrepareConfigSnapshot> BuildPrepareConfig(DartsPrepareOpenContext openContext, DartsRuntimeConfig runtimeConfig, IReadOnlyDictionary<int, HashSet<int>> completedLevelIdsByGroup)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int competitorId in openContext.CompetitorIds)
		{
			if (competitorId <= 0 || !hashSet.Add(competitorId))
			{
				return DartsResult.FailValue<DartsPrepareConfigSnapshot>(EDartsResultCode.InvalidConfig, $"Darts prepare competitor id is invalid or duplicated: {competitorId}");
			}
			if (!runtimeConfig.CompetitorsById.ContainsKey(competitorId))
			{
				return DartsResult.FailValue<DartsPrepareConfigSnapshot>(EDartsResultCode.MissingData, $"DartCompetitorConfig is missing: {competitorId}");
			}
			list.Add(competitorId);
		}
		if (list.Count == 0)
		{
			return DartsResult.FailValue<DartsPrepareConfigSnapshot>(EDartsResultCode.MissingData, "Darts prepare requires at least one competitor");
		}
		List<DartsOpponentDisplayData> list2 = new List<DartsOpponentDisplayData>();
		Dictionary<string, List<DartsModeDisplayData>> dictionary = new Dictionary<string, List<DartsModeDisplayData>>();
		HashSet<int> allCompletedLevelIds = BuildCompletedLevelIds(completedLevelIdsByGroup);
		string text = "";
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			DartsOpponentRuntimeConfig dartsOpponentRuntimeConfig = runtimeConfig.CompetitorsById[num];
			DartsValueResult<DartsResolvedLevelGroup> dartsValueResult = FindLevelGroupForOpponent(num);
			if (!dartsValueResult.Success || dartsValueResult.Value == null)
			{
				return DartsResult.FailValue<DartsPrepareConfigSnapshot>(dartsValueResult.Code, dartsValueResult.Message);
			}
			DartLevelGroup val = dartsValueResult.Value.Group;
			DartsValueResult<List<DartsModeDisplayData>> dartsValueResult2 = BuildDisplayModes(dartsValueResult.Value.Levels, num, dartsOpponentRuntimeConfig, allCompletedLevelIds);
			if (!dartsValueResult2.Success || dartsValueResult2.Value == null)
			{
				return DartsResult.FailValue<DartsPrepareConfigSnapshot>(dartsValueResult2.Code, dartsValueResult2.Message);
			}
			List<DartsModeDisplayData> value = dartsValueResult2.Value;
			bool flag = CheckOpponentUnlocked(value, dartsOpponentRuntimeConfig.FormalConfig.IsInitialUnlocked);
			bool canChallenge = flag || openContext.LayoutMode == EDartsPrepareLayoutMode.PlayableRole || openContext.LayoutMode == EDartsPrepareLayoutMode.ChampionOwner;
			bool flag2 = openContext.LayoutMode == EDartsPrepareLayoutMode.Machine && !flag;
			string text2 = num.ToString();
			if (!dictionary.TryAdd(text2, value))
			{
				return DartsResult.FailValue<DartsPrepareConfigSnapshot>(EDartsResultCode.InvalidConfig, "Duplicate darts prepare opponent key: " + text2);
			}
			list2.Add(new DartsOpponentDisplayData
			{
				OpponentId = text2,
				MatchOpponentId = num.ToString(),
				CompetitorId = num,
				LevelGroupId = val.Id,
				MapMarkId = val.MapMarkId,
				NameTextId = (flag2 ? "Text_Unknown_Text" : dartsOpponentRuntimeConfig.FormalConfig.NameTextId),
				LevelTextId = val.OpponentLevelDesc,
				IconPath = dartsOpponentRuntimeConfig.FormalConfig.HeadIconAsset,
				LockedDescTextId = value.Find((DartsModeDisplayData dartsModeDisplayData) => !dartsModeDisplayData.IsUnlocked)?.LockedDescTextId,
				SortOrder = i,
				IsUnlocked = flag,
				CanChallenge = canChallenge,
				IsIdentityHidden = flag2,
				IsCompleted = AreAllModesCompleted(value)
			});
			if (text.Length != 0)
			{
				continue;
			}
			if (list.Count == 1)
			{
				text = val.LevelName;
				continue;
			}
			Nullable config = ConfigMapMarkByMarkId.GetConfig(val.MapMarkId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				MapMark valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.MarkTitle;
			}
			if (obj == null)
			{
				obj = "";
			}
			text = (string)obj;
		}
		return DartsResult.OkValue(new DartsPrepareConfigSnapshot
		{
			MachineEntityId = openContext.MachineEntityId,
			HelpId = runtimeConfig.HelpId,
			TitleTextId = text,
			LayoutMode = openContext.LayoutMode,
			ChampionId = openContext.ChampionId,
			IsFirstChallenge = !list2.Exists((DartsOpponentDisplayData dartsOpponentDisplayData) => dartsOpponentDisplayData.IsUnlocked),
			Opponents = list2,
			ModesByOpponent = dictionary
		});
	}

	public static DartsValueResult<List<int>> ResolveLevelGroupIds(DartsPrepareOpenContext openContext, DartsRuntimeConfig runtimeConfig)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		DartsValueResult<Dictionary<int, int>> dartsValueResult = BuildLevelGroupIdsByLevelId();
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.FailValue<List<int>>(dartsValueResult.Code, dartsValueResult.Message);
		}
		Dictionary<int, int> value = dartsValueResult.Value;
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int competitorId in openContext.CompetitorIds)
		{
			if (!runtimeConfig.CompetitorsById.ContainsKey(competitorId))
			{
				return DartsResult.FailValue<List<int>>(EDartsResultCode.MissingData, $"DartCompetitorConfig is missing: {competitorId}");
			}
			DartsValueResult<DartsResolvedLevelGroup> dartsValueResult2 = FindLevelGroupForOpponent(competitorId);
			if (!dartsValueResult2.Success || dartsValueResult2.Value == null)
			{
				return DartsResult.FailValue<List<int>>(dartsValueResult2.Code, dartsValueResult2.Message);
			}
			DartLevelGroup val = dartsValueResult2.Value.Group;
			if (hashSet.Add(val.Id))
			{
				val = dartsValueResult2.Value.Group;
				list.Add(val.Id);
			}
			foreach (DartLevel level in dartsValueResult2.Value.Levels)
			{
				DartLevel current2 = level;
				for (int i = 0; i < current2.UnlockIdLength; i++)
				{
					int num = current2.UnlockId(i);
					if (!value.TryGetValue(num, out var value2))
					{
						return DartsResult.FailValue<List<int>>(EDartsResultCode.InvalidConfig, $"DartLevel {current2.Id} references unlock level outside any group: {num}");
					}
					if (hashSet.Add(value2))
					{
						list.Add(value2);
					}
				}
			}
		}
		if (list.Count <= 0)
		{
			return DartsResult.FailValue<List<int>>(EDartsResultCode.MissingData, "Darts prepare requires at least one competitor");
		}
		return DartsResult.OkValue(list);
	}

	private static DartsValueResult<Dictionary<int, int>> BuildLevelGroupIdsByLevelId()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DartLevelGroup> levelGroups = DartsConfig.Instance.GetLevelGroups();
		if (levelGroups == null || levelGroups.Count == 0)
		{
			return DartsResult.FailValue<Dictionary<int, int>>(EDartsResultCode.MissingData, "DartLevelGroup config is empty");
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (DartLevelGroup item in levelGroups)
		{
			DartLevelGroup current = item;
			for (int i = 0; i < current.LevelGroupLength; i++)
			{
				int num = current.LevelGroup(i);
				if (!dictionary.TryAdd(num, current.Id))
				{
					return DartsResult.FailValue<Dictionary<int, int>>(EDartsResultCode.InvalidConfig, $"DartLevel {num} belongs to multiple DartLevelGroup rows");
				}
			}
		}
		return DartsResult.OkValue(dictionary);
	}

	private static DartsValueResult<DartsResolvedLevelGroup> FindLevelGroupForOpponent(int opponentId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		DartsConfig instance = DartsConfig.Instance;
		IReadOnlyList<DartLevelGroup> levelGroups = instance.GetLevelGroups();
		if (levelGroups == null || levelGroups.Count == 0)
		{
			return DartsResult.FailValue<DartsResolvedLevelGroup>(EDartsResultCode.MissingData, "DartLevelGroup config is empty");
		}
		DartsResolvedLevelGroup dartsResolvedLevelGroup = null;
		foreach (DartLevelGroup item in levelGroups)
		{
			DartLevelGroup current = item;
			List<DartLevel> list = new List<DartLevel>();
			HashSet<int> hashSet = new HashSet<int>();
			int[] levelGroupArray = current.GetLevelGroupArray();
			foreach (int num in levelGroupArray)
			{
				Nullable level = instance.GetLevel(num);
				if (!level.HasValue)
				{
					return DartsResult.FailValue<DartsResolvedLevelGroup>(EDartsResultCode.InvalidConfig, $"DartLevelGroup {current.Id} references missing DartLevel {num}");
				}
				list.Add(level.Value);
				DartLevel value = level.Value;
				hashSet.Add(value.OpponentId);
			}
			if (list.Count == 0 || hashSet.Count != 1)
			{
				return DartsResult.FailValue<DartsResolvedLevelGroup>(EDartsResultCode.InvalidConfig, $"DartLevelGroup {current.Id} must describe exactly one opponent");
			}
			if (hashSet.Contains(opponentId))
			{
				if (dartsResolvedLevelGroup != null)
				{
					return DartsResult.FailValue<DartsResolvedLevelGroup>(EDartsResultCode.InvalidConfig, $"Multiple DartLevelGroup rows describe opponent {opponentId}");
				}
				dartsResolvedLevelGroup = new DartsResolvedLevelGroup
				{
					Group = current,
					Levels = list
				};
			}
		}
		if (dartsResolvedLevelGroup == null)
		{
			return DartsResult.FailValue<DartsResolvedLevelGroup>(EDartsResultCode.MissingData, $"DartLevelGroup is missing for opponent {opponentId}");
		}
		return DartsResult.OkValue(dartsResolvedLevelGroup);
	}

	private static DartsValueResult<List<DartsModeDisplayData>> BuildDisplayModes(List<DartLevel> levels, int competitorId, DartsOpponentRuntimeConfig competitor, IReadOnlySet<int> allCompletedLevelIds)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		DartsConfig instance = DartsConfig.Instance;
		List<DartsModeDisplayData> list = new List<DartsModeDisplayData>();
		foreach (DartLevel level in levels)
		{
			DartLevel current = level;
			Nullable mode = instance.GetMode(current.ModeId);
			if (mode.HasValue && DartsConfig.TryParseMode(current.ModeId, out var mode2))
			{
				DartMode value = mode.Value;
				if (value.MaxTurn > 0)
				{
					DartsValueResult<List<DartsRewardItem>> dartsValueResult = DartsRewardPreviewBuilder.Build(current.RewardId);
					if (!dartsValueResult.Success || dartsValueResult.Value == null)
					{
						return DartsResult.FailValue<List<DartsModeDisplayData>>(dartsValueResult.Code, dartsValueResult.Message);
					}
					if (!competitor.SkillsByMode.TryGetValue(mode2, out DartsSkillConfig value2))
					{
						return DartsResult.FailValue<List<DartsModeDisplayData>>(EDartsResultCode.MissingData, $"Competitor {competitorId} has no skill for mode {mode2}");
					}
					DartsModeDisplayData dartsModeDisplayData = new DartsModeDisplayData
					{
						Mode = mode2,
						LevelId = current.Id
					};
					value = mode.Value;
					dartsModeDisplayData.InitialScore = value.Total;
					value = mode.Value;
					dartsModeDisplayData.RoundLimit = value.MaxTurn;
					dartsModeDisplayData.SkillDescriptionTextId = value2.DescriptionTextId;
					dartsModeDisplayData.RewardPreview = dartsValueResult.Value;
					dartsModeDisplayData.IsDefaultUnlocked = current.UnlockIdLength == 0;
					dartsModeDisplayData.IsUnlocked = CheckUnlock(current, allCompletedLevelIds);
					dartsModeDisplayData.IsCompleted = allCompletedLevelIds.Contains(current.Id);
					dartsModeDisplayData.LockedDescTextId = (string.IsNullOrEmpty(current.UnlockDesc) ? null : current.UnlockDesc);
					list.Add(dartsModeDisplayData);
					continue;
				}
			}
			return DartsResult.FailValue<List<DartsModeDisplayData>>(EDartsResultCode.InvalidConfig, $"DartLevel {current.Id} references invalid DartMode {current.ModeId}");
		}
		list.Sort((DartsModeDisplayData left, DartsModeDisplayData right) => left.Mode.CompareTo(right.Mode));
		return DartsResult.OkValue(list);
	}

	private static HashSet<int> BuildCompletedLevelIds(IReadOnlyDictionary<int, HashSet<int>> completedLevelIdsByGroup)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (HashSet<int> value in completedLevelIdsByGroup.Values)
		{
			hashSet.UnionWith(value);
		}
		return hashSet;
	}

	private static bool CheckOpponentUnlocked(IReadOnlyList<DartsModeDisplayData> modes, bool isInitialUnlocked)
	{
		if (isInitialUnlocked)
		{
			return true;
		}
		foreach (DartsModeDisplayData mode in modes)
		{
			if (mode.IsDefaultUnlocked ? mode.IsCompleted : mode.IsUnlocked)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckUnlock(DartLevel level, IReadOnlySet<int> completedLevelIds)
	{
		for (int i = 0; i < level.UnlockIdLength; i++)
		{
			if (!completedLevelIds.Contains(level.UnlockId(i)))
			{
				return false;
			}
		}
		return true;
	}

	private static bool AreAllModesCompleted(IReadOnlyList<DartsModeDisplayData> modes)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (DartsModeDisplayData mode in modes)
		{
			if (mode.IsCompleted)
			{
				switch (mode.Mode)
				{
				case EDartsMode.M301:
					flag = true;
					break;
				case EDartsMode.M501:
					flag2 = true;
					break;
				case EDartsMode.M701:
					flag3 = true;
					break;
				}
			}
		}
		return flag & flag2 & flag3;
	}

	private static DartsValueResult<List<DartsDartDisplayData>> GetAllDarts()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DartItem> items = DartsConfig.Instance.GetItems();
		if (items == null || items.Count == 0)
		{
			return DartsResult.FailValue<List<DartsDartDisplayData>>(EDartsResultCode.MissingData, "DartItem config is empty");
		}
		List<DartsDartDisplayData> list = new List<DartsDartDisplayData>();
		foreach (DartItem item in items)
		{
			DartItem current = item;
			Nullable config = ConfigItemInfoById.GetConfig(current.ItemId, true);
			if (!config.HasValue)
			{
				return DartsResult.FailValue<List<DartsDartDisplayData>>(EDartsResultCode.InvalidConfig, $"DartItem {current.Id} references missing ItemInfo {current.ItemId}");
			}
			List<DartsDisplayAbility> list2 = new List<DartsDisplayAbility>();
			for (int i = 0; i < current.AbilityLength; i++)
			{
				list2.Add(new DartsDisplayAbility
				{
					AbilityId = i,
					Value = current.Ability(i),
					MaxValue = 10f,
					SortOrder = i
				});
			}
			ItemInfo value = config.Value;
			list.Add(new DartsDartDisplayData
			{
				DartItemId = current.Id,
				RelatedItemId = current.ItemId,
				NameTextId = value.Name,
				DescriptionTextId = value.AttributesDescription,
				IconPath = value.Icon,
				QualityId = value.QualityId,
				AccessPathId = current.AccessPathId,
				DisplayAbilities = list2,
				IsUnlocked = (InventoryModel.Instance.GetItemCountByConfigId(current.ItemId) > 0),
				IsNew = InventoryModel.Instance.IsNewCommonItem(current.ItemId)
			});
		}
		list.Sort(CompareDisplayRows);
		return DartsResult.OkValue(list);
	}

	private static int CompareDisplayRows(DartsDartDisplayData left, DartsDartDisplayData right)
	{
		if (left.IsUnlocked != right.IsUnlocked)
		{
			if (!left.IsUnlocked)
			{
				return 1;
			}
			return -1;
		}
		int num = right.QualityId.CompareTo(left.QualityId);
		if (num == 0)
		{
			return right.DartItemId.CompareTo(left.DartItemId);
		}
		return num;
	}
}
