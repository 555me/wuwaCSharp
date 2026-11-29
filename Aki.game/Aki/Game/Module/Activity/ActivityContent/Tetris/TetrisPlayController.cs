using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using Aki.Game.Module.Activity.ActivityContent.Tetris.View;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class TetrisPlayController
{
	public delegate void Delegate_OnPlaceAnimation(IReadOnlyList<(int Row, int Column)> positions, Action? onComplete = null);

	public delegate void Delegate_OnRemoveAnimation(TetrisClearInfo clearInfo, Action? onNext = null, Action? onComplete = null);

	public delegate void Delegate_OnCleanAnimation(bool isReset, Action? onComplete = null);

	public delegate void Delegate_OnLoseBoardAnimation(Action? onComplete);

	private readonly TetrisBoardData GridModel = new TetrisBoardData();

	private readonly TetrisScoreData ScoreModel = new TetrisScoreData();

	private readonly TetrisGemData GemModel = new TetrisGemData();

	private List<ShapeConfig> AllShapes = new List<ShapeConfig>();

	public List<BlockInstance?> HandShapes = new List<BlockInstance>();

	public Nullable CurrentLevelConfig;

	public bool IsGameOver;

	public int CurrentRoundIndex;

	private int LoseCount;

	public ETetrisDifficulty CurrentDifficulty;

	private int TakeBackCount;

	private TetrisGameSnapshot? TakeBackSnapshot;

	private long LevelStartTime;

	private string CurrentTraceId = "";

	private int PlaceCount;

	private string FirstRefillHandShapesSerialized = "";

	private string CurrentRoundRefillHandShapesSerialized = "";

	private int CurrentStageIndex;

	private int RotateCount1;

	private int RotateCount2;

	private int RotateCount3;

	private int RotateCount4;

	private int ExplosionCount;

	private int CurrentRoundRotateCount1;

	private int CurrentRoundRotateCount2;

	private int CurrentRoundRotateCount3;

	private int CurrentRoundRotateCount4;

	private int CurrentRoundExplosionCount;

	private List<RewardItemData> PendingFirstTimeRewards = new List<RewardItemData>();

	private bool IsAnimatingInternal;

	public Action<bool>? OnAnimatingChanged;

	private bool IsSettlingScoreInternal;

	internal Action? OnScoreSettlementChanged;

	private bool UseDialogWinOnly;

	public Action<bool, bool>? OnDataUpdate;

	public Action<ComboData>? OnCombo;

	public Action? OnRefillHandShapes;

	public Action? OnHandShapesCleared;

	internal Action? OnBeforeOpenPopup;

	public Delegate_OnPlaceAnimation? OnPlaceAnimation;

	public Delegate_OnRemoveAnimation? OnRemoveAnimation;

	public Delegate_OnCleanAnimation? OnCleanAnimation;

	public Delegate_OnLoseBoardAnimation? OnLoseBoardAnimation;

	private readonly byte[,] BombCoverage = new byte[8, 8];

	private readonly Random RandomNumberGenerator = new Random();

	public bool HasPendingFirstTimeRewards => PendingFirstTimeRewards.Count != 0;

	public bool IsAnimating
	{
		get
		{
			return IsAnimatingInternal;
		}
		private set
		{
			if (IsAnimatingInternal != value)
			{
				IsAnimatingInternal = value;
				OnAnimatingChanged?.Invoke(value);
			}
		}
	}

	internal bool IsSettlingScore
	{
		get
		{
			return IsSettlingScoreInternal;
		}
		private set
		{
			if (IsSettlingScoreInternal != value)
			{
				IsSettlingScoreInternal = value;
				OnScoreSettlementChanged?.Invoke();
			}
		}
	}

	public float GetRandomFloat()
	{
		return RandomNumberGenerator.NextSingle();
	}

	private bool IsTriggered(int probability)
	{
		if (probability > 0)
		{
			return RandomNumberGenerator.Next(10000) < probability;
		}
		return false;
	}

	private int GetRandomIntInRange(Nullable range)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!range.HasValue)
		{
			return 0;
		}
		Random randomNumberGenerator = RandomNumberGenerator;
		IntRange value = range.Value;
		int min = value.Min;
		value = range.Value;
		return randomNumberGenerator.Next(min, value.Max + 1);
	}

	private int[] GetRandomIndices(int startIndex, int arrayLength, int indicesCount)
	{
		if (arrayLength <= 0)
		{
			throw new ArgumentOutOfRangeException("arrayLength", arrayLength, "数组长度必须大于0");
		}
		if (indicesCount <= 0)
		{
			throw new ArgumentOutOfRangeException("indicesCount", indicesCount, "下标数量必须大于0");
		}
		if (indicesCount > arrayLength)
		{
			throw new ArgumentException("下标数量必须小于等于数组长度", "indicesCount");
		}
		int[] array = new int[arrayLength];
		for (int i = 0; i < arrayLength; i++)
		{
			array[i] = startIndex + i;
		}
		RandomNumberGenerator.Shuffle(array);
		return array[..indicesCount];
	}

	public void InitLevel(int id)
	{
		LevelStartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		ResetTraceId();
		PlaceCount = 0;
		FirstRefillHandShapesSerialized = "";
		CurrentRoundRefillHandShapesSerialized = "";
		CurrentStageIndex = 1;
		CurrentRoundIndex = 1;
		RotateCount1 = 0;
		RotateCount2 = 0;
		RotateCount3 = 0;
		RotateCount4 = 0;
		ExplosionCount = 0;
		CurrentRoundRotateCount1 = 0;
		CurrentRoundRotateCount2 = 0;
		CurrentRoundRotateCount3 = 0;
		CurrentRoundRotateCount4 = 0;
		CurrentRoundExplosionCount = 0;
		InitLevelConfig(id);
		InitBoard(id);
		InitGenerateShape();
		SendStartLogData();
	}

	public void SetUseDialogWinOnly(bool value)
	{
		UseDialogWinOnly = value;
	}

	public void ResetLevel(int id)
	{
		LevelStartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		ResetTraceId();
		PlaceCount = 0;
		FirstRefillHandShapesSerialized = "";
		CurrentRoundRefillHandShapesSerialized = "";
		CurrentStageIndex = 1;
		CurrentRoundIndex = 1;
		RotateCount1 = 0;
		RotateCount2 = 0;
		RotateCount3 = 0;
		RotateCount4 = 0;
		ExplosionCount = 0;
		CurrentRoundRotateCount1 = 0;
		CurrentRoundRotateCount2 = 0;
		CurrentRoundRotateCount3 = 0;
		CurrentRoundRotateCount4 = 0;
		CurrentRoundExplosionCount = 0;
		GridModel.Reset();
		ScoreModel.Reset();
		GemModel.Reset();
		HandShapes = new List<BlockInstance>();
		IsGameOver = false;
		IsAnimating = false;
		IsSettlingScore = false;
		TakeBackCount = 0;
		TakeBackSnapshot = null;
		InitBoard(id);
		SendStartLogData();
	}

	public void ClearCallback()
	{
		OnAnimatingChanged = null;
		OnScoreSettlementChanged = null;
		OnDataUpdate = null;
		OnCombo = null;
		OnRefillHandShapes = null;
		OnHandShapesCleared = null;
		OnBeforeOpenPopup = null;
		OnPlaceAnimation = null;
		OnRemoveAnimation = null;
		OnCleanAnimation = null;
		OnLoseBoardAnimation = null;
	}

	private void InitLevelConfig(int id)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CurrentLevelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(id);
	}

	public Nullable GetCurrentConfig()
	{
		return CurrentLevelConfig;
	}

	public EGameMode GetGameMode()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return TetrisUtils.CheckLevelMode(CurrentLevelConfig.Value);
	}

	public Dictionary<int, int> GetCurrentTarget()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Tetris value = CurrentLevelConfig.Value;
		IntIntMap value2 = value.TargetResults((int)CurrentDifficulty).Value;
		int mapIntIntLength = value2.MapIntIntLength;
		for (int i = 0; i < mapIntIntLength; i++)
		{
			DicIntInt value3 = value2.MapIntInt(i).Value;
			dictionary[value3.Key] = value3.Value;
		}
		return dictionary;
	}

	public Dictionary<int, int> GetCurrentTargetRecord()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in GetCurrentTarget())
		{
			dictionary[item.Key] = item.Value;
		}
		return dictionary;
	}

	public bool IsAllTargetsCompleted(bool shouldConsiderRecord)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, int> item in GetCurrentTarget())
		{
			if (item.Key == 0)
			{
				int num = GetCurrentScore();
				if (shouldConsiderRecord)
				{
					long? highestScore = GetHighestScore();
					if (highestScore.HasValue)
					{
						long valueOrDefault = highestScore.GetValueOrDefault();
						num = Math.Max(num, (int)valueOrDefault);
					}
				}
				if (num < item.Value)
				{
					return false;
				}
				continue;
			}
			int num2 = GemModel.GetGem((EGemType)item.Key);
			if (shouldConsiderRecord)
			{
				ActivityTetrisData? tetrisData = ActivityTetrisController.Instance.GetTetrisData();
				int? num3;
				if (tetrisData == null)
				{
					num3 = null;
				}
				else
				{
					Tetris value = CurrentLevelConfig.Value;
					num3 = tetrisData.GetChallengeRecord(value.Id, item.Key);
				}
				int? num4 = num3;
				if (num4.HasValue)
				{
					int valueOrDefault2 = num4.GetValueOrDefault();
					num2 = Math.Max(num2, valueOrDefault2);
				}
			}
			if (num2 < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsActivityLevel()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable currentLevelConfig = ref CurrentLevelConfig;
		if (!currentLevelConfig.HasValue)
		{
			return true;
		}
		Tetris valueOrDefault = currentLevelConfig.GetValueOrDefault();
		return valueOrDefault.ActivityId != 0;
	}

	public void OnPlayerDropShape(int handIndex, int targetR, int targetC)
	{
		if (IsGameOver || IsAnimating)
		{
			return;
		}
		BlockInstance blockInstance = HandShapes[handIndex];
		if ((object)blockInstance != null && PlaceShape(blockInstance, targetR, targetC))
		{
			PlaceCount++;
			IsAnimating = true;
			HandShapes[handIndex] = null;
			ProcessElimination(OnEliminationComplete);
			int boundRectWidth = blockInstance.BoundRectWidth;
			int boundRectHeight = blockInstance.BoundRectHeight;
			List<(int, int)> list = new List<(int, int)>();
			(int, int)[] offsets = blockInstance.Offsets;
			for (int i = 0; i < offsets.Length; i++)
			{
				(int, int) rotatedOffset = TetrisUtils.GetRotatedOffset(offsets[i], boundRectWidth, boundRectHeight, blockInstance.Rotation);
				list.Add((targetR + rotatedOffset.Item1, targetC + rotatedOffset.Item2));
			}
			OnPlaceAnimation?.Invoke(list);
		}
	}

	private void ProcessElimination(Action? onComplete = null)
	{
		IsSettlingScore = true;
		ProcessClearInfo(CheckAndClear(), () =>
		{
			if (IsBoardEmpty() && OnCleanAnimation != null)
			{
				OnCleanAnimation(isReset: false, onComplete);
			}
			else
			{
				onComplete?.Invoke();
			}
		});
	}

	private void ProcessClearInfo(TetrisClearInfo clearInfo, Action? onEliminationComplete = null)
	{
		int num = Calculate(clearInfo);
		if (num != 0)
		{
			EmitScoreChanged();
		}
		foreach (KeyValuePair<EGemType, int> collectedGem in clearInfo.CollectedGems)
		{
			GemModel.AddGem(collectedGem.Key, collectedGem.Value);
		}
		CurrentRoundExplosionCount += clearInfo.BombCount;
		bool hasTriggeredBombs = clearInfo.HasTriggeredBombs;
		if (!hasTriggeredBombs)
		{
			UpdateHandShapes();
		}
		NotifyUi();
		if (!hasTriggeredBombs)
		{
			IsSettlingScore = false;
		}
		if (clearInfo.ClearedPositions.Length != 0 || clearInfo.IsBombExplosion)
		{
			OnCombo?.Invoke(new ComboData
			{
				ClearInfo = clearInfo,
				ComboCount = ScoreModel.GetComboCount(),
				Score = num,
				GameMode = GetGameMode()
			});
		}
		bool isCurrentAnimationCompleted;
		bool isNextEliminationCompleted;
		bool isNextEliminationStarted;
		bool isChainCompleted;
		if (!clearInfo.HasRemoveAnimation)
		{
			if (hasTriggeredBombs)
			{
				ProcessClearInfo(DetonateBombs(clearInfo), onEliminationComplete);
			}
			else
			{
				onEliminationComplete?.Invoke();
			}
		}
		else if (OnRemoveAnimation != null)
		{
			if (hasTriggeredBombs)
			{
				isCurrentAnimationCompleted = false;
				isNextEliminationCompleted = false;
				isNextEliminationStarted = false;
				isChainCompleted = false;
				OnRemoveAnimation(clearInfo, onNext, onCurrentAnimationComplete);
			}
			else
			{
				OnRemoveAnimation(clearInfo, null, onEliminationComplete);
			}
		}
		else if (hasTriggeredBombs)
		{
			ProcessClearInfo(DetonateBombs(clearInfo), onEliminationComplete);
		}
		else
		{
			onEliminationComplete?.Invoke();
		}
		void onCurrentAnimationComplete()
		{
			isCurrentAnimationCompleted = true;
			tryCompleteChain();
		}
		void onNext()
		{
			if (!isNextEliminationStarted)
			{
				isNextEliminationStarted = true;
				ProcessClearInfo(DetonateBombs(clearInfo), () =>
				{
					isNextEliminationCompleted = true;
					tryCompleteChain();
				});
			}
		}
		void tryCompleteChain()
		{
			if (!isChainCompleted && isCurrentAnimationCompleted && isNextEliminationCompleted)
			{
				isChainCompleted = true;
				onEliminationComplete?.Invoke();
			}
		}
	}

	private void OnEliminationComplete()
	{
		UpdateGameState();
		CurrentRoundIndex++;
		if (!IsGameOver)
		{
			IsAnimating = false;
		}
	}

	public void UpdateGameState()
	{
		if (CheckWinCondition())
		{
			IsGameOver = true;
			OnGameWin();
			SendResultLogData(1);
		}
		else if (CheckLossCondition())
		{
			IsGameOver = true;
			OnNoMovesAvailable();
		}
	}

	private void UpdateHandShapes()
	{
		bool flag = true;
		foreach (BlockInstance handShape in HandShapes)
		{
			if (handShape != null)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			CurrentStageIndex++;
			RotateCount1 += CurrentRoundRotateCount1;
			RotateCount2 += CurrentRoundRotateCount2;
			RotateCount3 += CurrentRoundRotateCount3;
			RotateCount4 += CurrentRoundRotateCount4;
			ExplosionCount += CurrentRoundExplosionCount;
			RefillHandShapes();
			CurrentRoundRotateCount1 = 0;
			CurrentRoundRotateCount2 = 0;
			CurrentRoundRotateCount3 = 0;
			CurrentRoundRotateCount4 = 0;
			CurrentRoundExplosionCount = 0;
		}
	}

	public void RefillHandShapes()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Tetris value = CurrentLevelConfig.Value;
		HandShapes = GenerateBlocks(value.BlockNum);
		string text = SerializeHandShapes(HandShapes);
		if (FirstRefillHandShapesSerialized == "")
		{
			FirstRefillHandShapesSerialized = text;
		}
		CurrentRoundRefillHandShapesSerialized = text;
		SaveTakeBackSnapshot();
		SendRoundLogData();
		OnRefillHandShapes?.Invoke();
	}

	private void SaveTakeBackSnapshot()
	{
		TakeBackSnapshot = new TetrisGameSnapshot
		{
			BoardCells = GridModel.CloneCells(),
			HandShapes = CloneHandShapes(),
			ScoreSnapshot = ScoreModel.CreateSnapshot(),
			GemSnapshot = GemModel.CreateSnapshot(),
			CurrentRoundIndex = CurrentRoundIndex,
			CurrentStageIndex = CurrentStageIndex,
			PlaceCount = PlaceCount
		};
	}

	private List<BlockInstance?> CloneHandShapes()
	{
		List<BlockInstance> list = new List<BlockInstance>();
		foreach (BlockInstance handShape in HandShapes)
		{
			if ((object)handShape == null)
			{
				list.Add(null);
				continue;
			}
			list.Add(handShape with
			{
				Offsets = NoLinq.ToArray<(int, int)>((IEnumerable<(int, int)>)handShape.Offsets)
			});
		}
		return list;
	}

	private bool CheckWinCondition()
	{
		if (!CurrentLevelConfig.HasValue)
		{
			return false;
		}
		if (UseDialogWinOnly)
		{
			return false;
		}
		switch (GetGameMode())
		{
		case EGameMode.Score:
			return GetCurrentScore() >= GetCurrentTarget()[0];
		case EGameMode.GemCollection:
			foreach (KeyValuePair<int, int> item in GetCurrentTarget())
			{
				if (GemModel.GetGem((EGemType)item.Key) < item.Value)
				{
					return false;
				}
			}
			return true;
		default:
			return false;
		}
	}

	private bool CheckLossCondition()
	{
		foreach (BlockInstance handShape in HandShapes)
		{
			if (handShape == null)
			{
				continue;
			}
			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					if (CanPlaceShape(handShape, i, j, IsRotationEnabled()))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public void NotifyUi(bool isInit = false, bool isTakeBack = false)
	{
		OnDataUpdate?.Invoke(isInit, isTakeBack);
	}

	public TetrisBoardData GetGridModel()
	{
		return GridModel;
	}

	public List<BlockInstance?> GetHandShapes()
	{
		return HandShapes;
	}

	private void OnNoMovesAvailable()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		UiLayer.Instance.SetShowMaskLayer("TetrisNoMovesAvailable", show: true);
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UiLayer.Instance.SetShowMaskLayer("TetrisNoMovesAvailable", show: false);
			if (CanTakeBack())
			{
				ShowTakeBackConfirmBox();
			}
			else
			{
				OnGameLose();
			}
		}), 500f, (Stat)null, (string)null, true, 1f);
	}

	private void OnGameLose()
	{
		SetEmptyCellsColorIdFixed();
		OnHandShapesCleared?.Invoke();
		if (OnLoseBoardAnimation != null)
		{
			IsAnimating = true;
			OnLoseBoardAnimation(() =>
			{
				IsAnimating = false;
				DoGameLose();
			});
		}
		else
		{
			DoGameLose();
		}
	}

	private void DoGameLose()
	{
		LoseCount++;
		if (GetGameMode() == EGameMode.Infinite)
		{
			SendInfiniteFinishRequest(OpenEndlessLevelLoseView);
			return;
		}
		OnBeforeOpenPopup?.Invoke();
		UiManager.Instance.OpenView(EUiViewName.TetrisTipsLoseView);
	}

	private void SetEmptyCellsColorIdFixed()
	{
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				TetrisCellData tetrisCellData = GridModel.Cells[i, j];
				tetrisCellData.Reset();
				tetrisCellData.ColorId = 7;
			}
		}
	}

	private void OpenEndlessLevelLoseView()
	{
		OnBeforeOpenPopup?.Invoke();
		UiManager.Instance.OpenView(EUiViewName.TetrisTipsEndLessEndView, new EndLessEndOpenParam
		{
			Score = ScoreModel.GetScore(),
			IsAutoClose = !IsActivityLevel()
		});
	}

	public void OnLoseReset()
	{
		if (!TryChangeLevelDifficulty())
		{
			DoResetTetris();
		}
	}

	public void OnGameWin()
	{
		DoGameWin(GenRequestMsg());
	}

	public void OnGameWinQuickComplete()
	{
		DoGameWin(GenRequestMsgWithTargetResult());
	}

	private void DoGameWin(TetrisUpdateRequest? requestMsg)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Tetris value = CurrentLevelConfig.Value;
		int levelId = value.Id;
		bool isHardLevel = TetrisUtils.IsHardLevel(CurrentLevelConfig.Value);
		bool isEggLevel = TetrisUtils.IsEggLevel(CurrentLevelConfig.Value);
		bool? isAlreadyComplete = ActivityTetrisController.Instance.GetTetrisData()?.CheckChallengeComplete(levelId);
		TetrisUpdateRequest msgToSend = ((isAlreadyComplete == true) ? null : requestMsg);
		OnBeforeOpenPopup?.Invoke();
		UiManager.Instance.OpenView(EUiViewName.TetrisTipsWinView, new Action(onWinCallback));
		void onWinCallback()
		{
			if (isAlreadyComplete == true || msgToSend == null)
			{
				if (isHardLevel | isEggLevel)
				{
					UiManager.Instance.CloseView(EUiViewName.TetrisLevelDetailView);
				}
				UiManager.Instance.CloseView(EUiViewName.TetrisPlayView);
			}
			else
			{
				ActivityTetrisController.Instance.SendCompleteRequest(msgToSend, (List<RewardItemData> _) =>
				{
					ActivityTetrisController.Instance.GetTetrisData()?.UpdateChallengeState(levelId, (TetrisState)2);
				});
			}
		}
	}

	private bool CanTakeBack()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentLevelConfig.HasValue)
		{
			return false;
		}
		Tetris value = CurrentLevelConfig.Value;
		int takeBackCnt = value.TakeBackCnt;
		if (TakeBackCount >= takeBackCnt)
		{
			return false;
		}
		if (TakeBackSnapshot == null)
		{
			return false;
		}
		return true;
	}

	private void ShowTakeBackConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TetrisTakeBackConfirm);
		confirmBoxDataNew.FunctionMap.Add(1, cancelCallback);
		confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
		OnBeforeOpenPopup?.Invoke();
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void cancelCallback()
		{
			OnHandShapesCleared?.Invoke();
			DoGameLose();
		}
		void confirmCallback()
		{
			DoTakeBack();
		}
	}

	public void DoTakeBack()
	{
		if (!(TakeBackSnapshot == null))
		{
			TakeBackCount++;
			int currentScore = GetCurrentScore();
			GridModel.RestoreFromSnapshot(TakeBackSnapshot.BoardCells);
			RestoreHandShapesFromSnapshot(TakeBackSnapshot.HandShapes);
			ScoreModel.RestoreFromSnapshot(TakeBackSnapshot.ScoreSnapshot);
			GemModel.RestoreFromSnapshot(TakeBackSnapshot.GemSnapshot);
			CurrentRoundIndex = TakeBackSnapshot.CurrentRoundIndex;
			CurrentStageIndex = TakeBackSnapshot.CurrentStageIndex;
			PlaceCount = TakeBackSnapshot.PlaceCount;
			CurrentRoundRotateCount1 = 0;
			CurrentRoundRotateCount2 = 0;
			CurrentRoundRotateCount3 = 0;
			CurrentRoundRotateCount4 = 0;
			CurrentRoundExplosionCount = 0;
			IsGameOver = false;
			IsAnimating = false;
			if (currentScore != GetCurrentScore())
			{
				EmitScoreChanged();
			}
			NotifyUi(isInit: false, isTakeBack: true);
		}
	}

	private void RestoreHandShapesFromSnapshot(List<BlockInstance?> snapshotShapes)
	{
		HandShapes.Clear();
		foreach (BlockInstance snapshotShape in snapshotShapes)
		{
			if ((object)snapshotShape == null)
			{
				HandShapes.Add(null);
				continue;
			}
			HandShapes.Add(snapshotShape with
			{
				Offsets = NoLinq.ToArray<(int, int)>((IEnumerable<(int, int)>)snapshotShape.Offsets)
			});
		}
	}

	public int GetRemainingTakeBackCount()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentLevelConfig.HasValue)
		{
			return 0;
		}
		Tetris value = CurrentLevelConfig.Value;
		return Math.Max(0, value.TakeBackCnt - TakeBackCount);
	}

	public void DoResetTetris()
	{
		OnHandShapesCleared?.Invoke();
		if (OnCleanAnimation != null)
		{
			IsAnimating = true;
			OnCleanAnimation(isReset: true, () =>
			{
				IsAnimating = false;
				ExecuteReset();
			});
		}
		else
		{
			ExecuteReset();
		}
	}

	private void ExecuteReset()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SendResultLogData(3);
		Tetris value = CurrentLevelConfig.Value;
		ResetLevel(value.Id);
		RefillHandShapes();
		NotifyUi(isInit: true);
	}

	private bool TryChangeLevelDifficulty()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int targetDifficulty = 0;
		int num = (int)CurrentDifficulty;
		while (true)
		{
			int num2 = num;
			Tetris value = CurrentLevelConfig.Value;
			if (num2 >= value.ReduceDiffCntLength)
			{
				break;
			}
			value = CurrentLevelConfig.Value;
			int num3 = value.ReduceDiffCnt(num);
			if (LoseCount >= num3)
			{
				targetDifficulty = num + 1;
				flag = true;
			}
			num++;
		}
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TetrisDifficultyChangeConfirm);
			confirmBoxDataNew.FunctionMap.Add(1, cancelCallback);
			confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
			OnBeforeOpenPopup?.Invoke();
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		return flag;
		void cancelCallback()
		{
			DoResetTetris();
		}
		void confirmCallback()
		{
			CurrentDifficulty = (ETetrisDifficulty)targetDifficulty;
			DoResetTetris();
			OnBeforeOpenPopup?.Invoke();
			UiManager.Instance.OpenView(EUiViewName.TetrisTipsTargetView, GetCurrentTarget());
		}
	}

	private TetrisUpdateRequest GenRequestMsg()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		TetrisUpdateRequest val = TetrisUpdateRequest.Create();
		val.ActivityId = ActivityTetrisController.Instance.ActivityId;
		TetrisLevelInfo val2 = new TetrisLevelInfo();
		Tetris value = CurrentLevelConfig.Value;
		val2.Id = value.Id;
		val2.State = (TetrisState)1;
		val2.DifficultyIdx = (int)CurrentDifficulty;
		val.TetrisLevelInfo = val2;
		val.TetrisLevelInfo.Results.MergeFrom((IDictionary<int, int>)GenResult());
		return val;
	}

	private TetrisUpdateRequest GenRequestMsgWithTargetResult()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		TetrisUpdateRequest val = TetrisUpdateRequest.Create();
		val.ActivityId = ActivityTetrisController.Instance.ActivityId;
		TetrisLevelInfo val2 = new TetrisLevelInfo();
		Tetris value = CurrentLevelConfig.Value;
		val2.Id = value.Id;
		val2.State = (TetrisState)1;
		val2.DifficultyIdx = (int)CurrentDifficulty;
		val.TetrisLevelInfo = val2;
		val.TetrisLevelInfo.Results.MergeFrom((IDictionary<int, int>)GetCurrentTargetRecord());
		return val;
	}

	private TetrisFinishRequest GenInfiniteRequestMsg()
	{
		TetrisFinishRequest val = TetrisFinishRequest.Create();
		val.HostPlayerId = CreatureModel.Instance.GetWorldOwner();
		val.EntityId = TetrisController.Instance.GetEntityId();
		int? num = (GetCurrentTarget().ContainsKey(0) ? new int?(GetCurrentTarget()[0]) : ((int?)null));
		val.Score = (num.HasValue ? Math.Min(ScoreModel.GetScore(), num.Value) : ScoreModel.GetScore());
		return val;
	}

	private (TetrisUpdateRequest?, Dictionary<int, int>) GenActivityInfiniteRequestMsg()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		Tetris value = CurrentLevelConfig.Value;
		int id = value.Id;
		Dictionary<int, int> dictionary = GenActivityInfiniteResult(id);
		if (dictionary.Count == 0)
		{
			return (null, dictionary);
		}
		TetrisUpdateRequest val = TetrisUpdateRequest.Create();
		val.ActivityId = ActivityTetrisController.Instance.ActivityId;
		val.TetrisLevelInfo = new TetrisLevelInfo
		{
			Id = id,
			State = (TetrisState)1,
			DifficultyIdx = (int)CurrentDifficulty
		};
		val.TetrisLevelInfo.Results.MergeFrom((IDictionary<int, int>)dictionary);
		return (val, dictionary);
	}

	private Dictionary<int, int> GenResult()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in GetCurrentTarget())
		{
			int val = ((item.Key == 0) ? ScoreModel.GetScore() : GemModel.GetGem((EGemType)item.Key));
			dictionary[item.Key] = Math.Min(val, item.Value);
		}
		return dictionary;
	}

	private Dictionary<int, int> GenActivityInfiniteResult(int challengeId)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key in GetCurrentTarget().Keys)
		{
			int? num = ActivityTetrisController.Instance.GetTetrisData()?.GetChallengeRecord(challengeId, key);
			int num2 = ((key == 0) ? ScoreModel.GetScore() : GemModel.GetGem((EGemType)key));
			if (num < num2)
			{
				dictionary[key] = num2;
			}
		}
		return dictionary;
	}

	public void SendInfiniteFinishRequest(Action? callback = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Tetris value = CurrentLevelConfig.Value;
		if (value.ActivityId == 0)
		{
			TetrisController.Instance.SendCompleteRequest(GenInfiniteRequestMsg(), callback);
			return;
		}
		var (val, results) = GenActivityInfiniteRequestMsg();
		if (val != null)
		{
			ActivityTetrisController.Instance.SendCompleteRequest(val, (List<RewardItemData> rewards) =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
				if (tetrisData != null)
				{
					Tetris value2 = GetCurrentConfig().Value;
					int id = value2.Id;
					bool flag = tetrisData.UpdateLocalChallengeRecords(id, results);
					bool flag2 = IsAllTargetsCompleted(shouldConsiderRecord: true);
					bool flag3 = false;
					if (flag2)
					{
						flag3 = tetrisData.UpdateChallengeState(id, (TetrisState)2);
					}
					if (PendingFirstTimeRewards.Count == 0 && rewards.Count > 0)
					{
						PendingFirstTimeRewards = rewards;
					}
					if (flag && !flag3)
					{
						EventSystem.Instance.Emit(EEventName.OnTetrisChallengeStateUpdate, id);
					}
					callback?.Invoke();
				}
			});
		}
		else
		{
			callback?.Invoke();
		}
	}

	public void QuitEndlessLevel()
	{
		OnBeforeOpenPopup?.Invoke();
		UiManager.Instance.OpenView(EUiViewName.TetrisTipsEndLessEndView, new EndLessEndOpenParam
		{
			Score = ScoreModel.GetScore(),
			IsQuit = true,
			IsAutoClose = !IsActivityLevel(),
			Rewards = PendingFirstTimeRewards
		});
	}

	public void TryShowPendingFirstTimeRewards(Action? callback = null)
	{
		List<RewardItemData> pendingFirstTimeRewards = PendingFirstTimeRewards;
		if (pendingFirstTimeRewards != null && pendingFirstTimeRewards.Count != 0)
		{
			OnBeforeOpenPopup?.Invoke();
			ItemRewardController.Instance.OpenCommonRewardView(1009, PendingFirstTimeRewards, callback);
		}
		else
		{
			callback?.Invoke();
		}
	}

	private void InitGenerateShape()
	{
		AllShapes = ActivityTetrisConfig.GetAllShape();
	}

	public List<BlockInstance?> GenerateBlocks(int count)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		List<BlockInstance> list = new List<BlockInstance>();
		bool[,] boardOccupancy = GetBoardOccupancy();
		ActivityTetrisConfig instance = ActivityTetrisConfig.Instance;
		Tetris value = CurrentLevelConfig.Value;
		IReadOnlyList<TetrisPreset> presetConfigList = instance.GetPresetConfigList(value.Id, CurrentRoundIndex);
		List<int> list2 = new List<int>();
		for (int i = 0; i < count; i++)
		{
			ShapeConfig shapeConfig;
			if (presetConfigList != null && i < presetConfigList.Count)
			{
				TetrisPreset val = presetConfigList[i];
				shapeConfig = ActivityTetrisConfig.GetTetrisShape(val.ShapeId);
			}
			else
			{
				List<ShapeConfig> placeableShapes = GetPlaceableShapes(boardOccupancy);
				if (placeableShapes.Count == 0)
				{
					shapeConfig = GetRandomShapeFromList(AllShapes);
				}
				else
				{
					List<ShapeConfig> list3 = new List<ShapeConfig>();
					foreach (ShapeConfig item2 in placeableShapes)
					{
						if (!list2.Contains(item2.Id))
						{
							list3.Add(item2);
						}
					}
					shapeConfig = GetRandomShapeFromList((list3.Count > 0) ? list3 : placeableShapes);
				}
			}
			if (shapeConfig.Id != 0)
			{
				list2.Add(shapeConfig.Id);
				BlockInstance item = TetrisUtils.Instance.CreateInstance(shapeConfig);
				OccupyVirtualGrid(boardOccupancy, shapeConfig);
				list.Add(item);
			}
		}
		ApplyGemsAndColors(list, presetConfigList);
		ApplyRotations(list, presetConfigList?.Count ?? 0);
		ApplyBombs(list);
		return list;
	}

	private List<ShapeConfig> GetPlaceableShapes(bool[,] virtualGrid)
	{
		List<ShapeConfig> list = new List<ShapeConfig>();
		int length = virtualGrid.GetLength(0);
		int length2 = virtualGrid.GetLength(1);
		foreach (ShapeConfig allShape in AllShapes)
		{
			if (CheckShapeCanFitAnywhere(virtualGrid, allShape, length, length2))
			{
				list.Add(allShape);
			}
		}
		return list;
	}

	private bool CheckShapeCanFitAnywhere(bool[,] grid, ShapeConfig shape, int rows, int cols)
	{
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < cols; j++)
			{
				if (!IsRotationEnabled())
				{
					if (TryPlaceOnVirtual(grid, shape.Matrix, i, j, ETetrisRotation.Origin, isDryRun: true))
					{
						return true;
					}
					continue;
				}
				bool flag = false;
				ETetrisRotation[] distinctRotations = shape.DistinctRotations;
				foreach (ETetrisRotation rotation in distinctRotations)
				{
					if (flag)
					{
						break;
					}
					flag = flag || TryPlaceOnVirtual(grid, shape.Matrix, i, j, rotation, isDryRun: true);
				}
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool TryPlaceOnVirtual(bool[,] grid, byte[,] matrix, int startR, int startC, ETetrisRotation rotation, bool isDryRun)
	{
		int length;
		int length2;
		switch (rotation)
		{
		case ETetrisRotation.Origin:
		case ETetrisRotation.Clockwise180:
			length = matrix.GetLength(0);
			length2 = matrix.GetLength(1);
			break;
		case ETetrisRotation.Clockwise90:
		case ETetrisRotation.Clockwise270:
			length = matrix.GetLength(1);
			length2 = matrix.GetLength(0);
			break;
		default:
			throw new ArgumentOutOfRangeException("rotation", rotation, null);
		}
		if (length == 0 || length2 == 0)
		{
			return true;
		}
		int length3 = grid.GetLength(0);
		int length4 = grid.GetLength(1);
		if (startR + length > length3 || startC + length2 > length4)
		{
			return false;
		}
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				if (GetMatrixCell(matrix, length2, length, i, j, rotation) == 1 && grid[startR + i, startC + j])
				{
					return false;
				}
			}
		}
		if (!isDryRun)
		{
			for (int k = 0; k < length; k++)
			{
				for (int l = 0; l < length2; l++)
				{
					if (GetMatrixCell(matrix, length2, length, k, l, rotation) == 1)
					{
						grid[startR + k, startC + l] = true;
					}
				}
			}
		}
		return true;
	}

	private static byte GetMatrixCell(byte[,] matrix, int shapeW, int shapeH, int r, int c, ETetrisRotation rotation)
	{
		return rotation switch
		{
			ETetrisRotation.Origin => matrix[r, c], 
			ETetrisRotation.Clockwise90 => matrix[shapeW - 1 - c, r], 
			ETetrisRotation.Clockwise180 => matrix[shapeH - 1 - r, shapeW - 1 - c], 
			ETetrisRotation.Clockwise270 => matrix[c, shapeH - 1 - r], 
			_ => throw new ArgumentOutOfRangeException("rotation", rotation, null), 
		};
	}

	private void OccupyVirtualGrid(bool[,] grid, ShapeConfig config)
	{
		int length = grid.GetLength(0);
		int length2 = grid.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				if (TryPlaceOnVirtual(grid, config.Matrix, i, j, ETetrisRotation.Origin, isDryRun: false))
				{
					return;
				}
				if (!IsRotationEnabled())
				{
					continue;
				}
				ETetrisRotation[] subArray = config.DistinctRotations[1..];
				foreach (ETetrisRotation rotation in subArray)
				{
					if (TryPlaceOnVirtual(grid, config.Matrix, i, j, rotation, isDryRun: false))
					{
						return;
					}
				}
			}
		}
	}

	private ShapeConfig GetRandomShapeFromList(List<ShapeConfig> list)
	{
		if (list.Count == 0)
		{
			return AllShapes[0];
		}
		int num = 0;
		foreach (ShapeConfig item in list)
		{
			num += item.Weight;
		}
		if (num <= 0)
		{
			return list[RandomNumberGenerator.Next(list.Count)];
		}
		double num2 = RandomNumberGenerator.NextDouble() * (double)num;
		foreach (ShapeConfig item2 in list)
		{
			num2 -= (double)item2.Weight;
			if (num2 < 0.0)
			{
				return item2;
			}
		}
		return list[list.Count - 1];
	}

	private void ApplyGemsAndColors(List<BlockInstance?> blocks, IReadOnlyList<TetrisPreset>? presetConfigList)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		int num = Math.Min(presetConfigList?.Count ?? 0, blocks.Count);
		if (GetGameMode() == EGameMode.GemCollection)
		{
			List<EGemType> list = CalcRestGems();
			if (list == null || list.Count <= 0)
			{
				return;
			}
			int num2 = blocks.Count - num;
			int[] array = ((num2 > 0) ? GetRandomIndices(num, num2, RandomNumberGenerator.Next(1, Math.Min(list.Count, num2) + 1)) : Array.Empty<int>());
			for (int i = 0; i < blocks.Count; i++)
			{
				BlockInstance blockInstance = blocks[i];
				if (i < num)
				{
					TetrisPreset val = presetConfigList[i];
					EGemType eGemType = (blockInstance.GemType = (EGemType)val.Gem);
					blockInstance.ColorId = val.Color;
					blockInstance.GemFill = ((eGemType != EGemType.None) ? GetGemFillType(eGemType) : EGemFillType.None);
					if (blockInstance.GemFill == EGemFillType.Single)
					{
						int gemOffSet = RandomNumberGenerator.Next(blockInstance.Offsets.Length);
						blockInstance.GemOffSet = gemOffSet;
					}
				}
				else if (Array.IndexOf(array, i) >= 0)
				{
					EGemType gemType = (EGemType)(blockInstance.ColorId = (int)(blockInstance.GemType = GetNextGemType(list)));
					blockInstance.GemFill = GetGemFillType(gemType);
					if (blockInstance.GemFill == EGemFillType.Single)
					{
						int gemOffSet2 = RandomNumberGenerator.Next(blockInstance.Offsets.Length);
						blockInstance.GemOffSet = gemOffSet2;
					}
				}
				else
				{
					blockInstance.ColorId = RandomNumberGenerator.Next(1, 7);
					blockInstance.GemType = EGemType.None;
				}
			}
			return;
		}
		for (int j = 0; j < blocks.Count; j++)
		{
			BlockInstance? blockInstance2 = blocks[j];
			int colorId;
			if (j >= num)
			{
				colorId = RandomNumberGenerator.Next(1, 7);
			}
			else
			{
				TetrisPreset val2 = presetConfigList[j];
				colorId = val2.Color;
			}
			blockInstance2.ColorId = colorId;
			blockInstance2.GemType = EGemType.None;
		}
	}

	private EGemType GetNextGemType(List<EGemType> neededGems)
	{
		GemModel.CurrentGemBag = GemModel.CurrentGemBag.FindAll(neededGems.Contains);
		if (GemModel.CurrentGemBag.Count == 0)
		{
			EGemType[] array = neededGems.ToArray();
			RandomNumberGenerator.Shuffle(array);
			GemModel.CurrentGemBag = NoLinq.ToList<EGemType>((IEnumerable<EGemType>)array);
		}
		List<EGemType> currentGemBag = GemModel.CurrentGemBag;
		EGemType result = currentGemBag[currentGemBag.Count - 1];
		GemModel.CurrentGemBag.RemoveAt(GemModel.CurrentGemBag.Count - 1);
		return result;
	}

	private EGemFillType GetGemFillType(EGemType gemType)
	{
		int spawnCount = GemModel.GetSpawnCount(gemType);
		spawnCount++;
		GemModel.SetSpawnCount(gemType, spawnCount);
		if (spawnCount % 5 == 0)
		{
			return EGemFillType.Full;
		}
		return EGemFillType.Single;
	}

	private List<EGemType>? CalcRestGems()
	{
		Dictionary<int, int> currentTarget = GetCurrentTarget();
		if (currentTarget.Count == 0)
		{
			return null;
		}
		List<EGemType> list = new List<EGemType>();
		foreach (KeyValuePair<int, int> item in currentTarget)
		{
			if (item.Value - GemModel.GetGem((EGemType)item.Key) > 0)
			{
				list.Add((EGemType)item.Key);
			}
		}
		return list;
	}

	private void ApplyRotations(List<BlockInstance?> blocks, int configBlockCount)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (!IsRotationEnabled())
		{
			return;
		}
		int num = blocks.Count - configBlockCount;
		if (num <= 0)
		{
			return;
		}
		Tetris value = CurrentLevelConfig.Value;
		Nullable rotationConfig = value.RotationConfig;
		if (!rotationConfig.HasValue)
		{
			return;
		}
		TetrisRotationConfig val = rotationConfig.GetValueOrDefault();
		if (!val.ObjectCount.HasValue || !val.RotationCount.HasValue)
		{
			return;
		}
		val = rotationConfig.Value;
		if (IsTriggered(val.Probability))
		{
			val = rotationConfig.Value;
			int indicesCount = Math.Min(GetRandomIntInRange(val.ObjectCount), num);
			int[] randomIndices = GetRandomIndices(configBlockCount, num, indicesCount);
			foreach (int index in randomIndices)
			{
				val = rotationConfig.Value;
				int randomIntInRange = GetRandomIntInRange(val.RotationCount);
				BlockInstance blockInstance = blocks[index];
				blockInstance.Rotation = randomIntInRange switch
				{
					1 => ETetrisRotation.Clockwise90, 
					2 => ETetrisRotation.Clockwise180, 
					3 => ETetrisRotation.Clockwise270, 
					_ => ETetrisRotation.Origin, 
				};
			}
		}
	}

	private void ApplyBombs(List<BlockInstance?> blocks)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Tetris value = CurrentLevelConfig.Value;
		Nullable bombConfig = value.BombConfig;
		if (!bombConfig.HasValue)
		{
			return;
		}
		TetrisBombConfig valueOrDefault = bombConfig.GetValueOrDefault();
		foreach (BlockInstance block in blocks)
		{
			EGemType? eGemType = block?.GemType;
			bool flag;
			if (eGemType.HasValue)
			{
				EGemType valueOrDefault2 = eGemType.GetValueOrDefault();
				if ((uint)(valueOrDefault2 - 1) <= 5u)
				{
					flag = true;
					goto IL_007c;
				}
			}
			flag = false;
			goto IL_007c;
			IL_007c:
			if (flag && block.GemFill != EGemFillType.None)
			{
				continue;
			}
			if (IsTriggered(valueOrDefault.BombProbability))
			{
				block.BombType = ((!IsTriggered(valueOrDefault.SuperBombProbability)) ? EBombType.Bomb : EBombType.SuperBomb);
				if (IsTriggered(valueOrDefault.AllBombProbability))
				{
					block.BombFillType = EBombFillType.All;
					block.GemType = EGemType.None;
					block.GemFill = EGemFillType.None;
					block.GemOffSet = 0;
					continue;
				}
				block.BombFillType = EBombFillType.Single;
				switch (block.GemFill)
				{
				case EGemFillType.None:
					block.BombOffsetIndex = RandomNumberGenerator.Next(block.Offsets.Length);
					break;
				case EGemFillType.Single:
				{
					int num = block.Offsets.Length;
					if (num <= 1)
					{
						if (num == 1)
						{
							block.BombOffsetIndex = 0;
							block.GemType = EGemType.None;
							block.GemFill = EGemFillType.None;
						}
						break;
					}
					int[] array = new int[block.Offsets.Length - 1];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = ((i < block.GemOffSet) ? i : (i + 1));
					}
					RandomNumberGenerator.Shuffle(array);
					block.BombOffsetIndex = array[0];
					break;
				}
				case EGemFillType.Full:
					block.BombOffsetIndex = RandomNumberGenerator.Next(block.Offsets.Length);
					break;
				default:
					block.GemType = EGemType.None;
					block.GemFill = EGemFillType.None;
					block.GemOffSet = 0;
					break;
				}
			}
			else
			{
				block.BombType = EBombType.None;
				block.BombFillType = EBombFillType.None;
				block.BombOffsetIndex = 0;
			}
		}
	}

	public Dictionary<EGemType, int> GetCurrentGems()
	{
		return GemModel.GetCurrentGem();
	}

	public int GetCurrentGem(int gemId)
	{
		return GemModel.GetCurrentGem().GetValueOrDefault((EGemType)gemId, 0);
	}

	public int GetCurrentScore()
	{
		return ScoreModel.GetScore();
	}

	private void EmitScoreChanged()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable currentLevelConfig = ref CurrentLevelConfig;
		int? num;
		if (!currentLevelConfig.HasValue)
		{
			num = null;
		}
		else
		{
			Tetris valueOrDefault = currentLevelConfig.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			int valueOrDefault2 = num2.GetValueOrDefault();
			EventSystem.Instance.Emit(EEventName.OnTetrisScoreChanged, valueOrDefault2, GetCurrentScore());
		}
	}

	public void SetComboCount(int count)
	{
		ScoreModel.SetComboCount(count, CurrentRoundIndex);
	}

	public TetrisScoreData GetScoreModel()
	{
		return ScoreModel;
	}

	public int Calculate(TetrisClearInfo clearInfo)
	{
		return ScoreModel.Calculate(clearInfo, CurrentRoundIndex);
	}

	public long? GetHighestScore()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (IsActivityLevel())
		{
			ActivityTetrisData? tetrisData = ActivityTetrisController.Instance.GetTetrisData();
			int? num;
			if (tetrisData == null)
			{
				num = null;
			}
			else
			{
				Tetris value = CurrentLevelConfig.Value;
				num = tetrisData.GetChallengeRecord(value.Id, 0);
			}
			return num;
		}
		return TetrisController.Instance.GetHighestScore();
	}

	public bool IsRotationEnabled()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable currentLevelConfig = ref CurrentLevelConfig;
		if (!currentLevelConfig.HasValue)
		{
			return false;
		}
		Tetris valueOrDefault = currentLevelConfig.GetValueOrDefault();
		return valueOrDefault.EnableRotation;
	}

	public void RecordRotation(int index)
	{
		switch (index)
		{
		case 0:
			CurrentRoundRotateCount1++;
			break;
		case 1:
			CurrentRoundRotateCount2++;
			break;
		case 2:
			CurrentRoundRotateCount3++;
			break;
		case 3:
			CurrentRoundRotateCount4++;
			break;
		}
	}

	private void InitBoard(int id)
	{
		TetrisBoardItemConfig[,] tetrisMap = ActivityTetrisConfig.Instance.GetTetrisMap(id);
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				GridModel.Cells[i, j] = ParseSingleCell(in tetrisMap[i, j]);
			}
		}
	}

	private static TetrisCellData ParseSingleCell(in TetrisBoardItemConfig itemData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		TetrisCellData tetrisCellData = new TetrisCellData();
		TetrisBoardItemConfig val = itemData;
		if (val.Block)
		{
			tetrisCellData.Type = ECellType.Fixed;
			tetrisCellData.ColorId = 7;
		}
		else
		{
			val = itemData;
			if (val.Color == 0)
			{
				tetrisCellData.Type = ECellType.Empty;
			}
			else
			{
				tetrisCellData.Type = ECellType.Normal;
				val = itemData;
				tetrisCellData.ColorId = val.Color;
				val = itemData;
				tetrisCellData.SealState = (ESealState)val.Seal;
				val = itemData;
				switch (val.Gem)
				{
				case 1:
					tetrisCellData.GemType = EGemType.Orange;
					break;
				case 2:
					tetrisCellData.GemType = EGemType.Blue;
					break;
				case 3:
					tetrisCellData.GemType = EGemType.Green;
					break;
				case 4:
					tetrisCellData.GemType = EGemType.Purple;
					break;
				case 5:
					tetrisCellData.GemType = EGemType.Yellow;
					break;
				case 6:
					tetrisCellData.GemType = EGemType.Red;
					break;
				case 8:
					tetrisCellData.BombType = EBombType.Bomb;
					break;
				case 9:
					tetrisCellData.BombType = EBombType.SuperBomb;
					break;
				}
			}
		}
		return tetrisCellData;
	}

	public bool CanPlaceShape(BlockInstance? block, int targetR, int targetC, bool checkAllRotations)
	{
		if ((object)block == null)
		{
			return false;
		}
		int boundRectWidth = block.BoundRectWidth;
		int boundRectHeight = block.BoundRectHeight;
		(int, int)[] offsets = block.Offsets;
		if (!checkAllRotations)
		{
			return CanPlaceShapeInternal(targetR, targetC, offsets, boundRectWidth, boundRectHeight, block.Rotation);
		}
		bool flag = false;
		ETetrisRotation[] distinctRotations = block.DistinctRotations;
		foreach (ETetrisRotation rotation in distinctRotations)
		{
			if (flag)
			{
				break;
			}
			flag = flag || CanPlaceShapeInternal(targetR, targetC, offsets, boundRectWidth, boundRectHeight, rotation);
		}
		return flag;
	}

	private bool CanPlaceShapeInternal(int targetR, int targetC, (int Row, int Column)[] shapeOffsets, int boundRectWidth, int boundRectHeight, ETetrisRotation rotation)
	{
		for (int i = 0; i < shapeOffsets.Length; i++)
		{
			(int, int) rotatedOffset = TetrisUtils.GetRotatedOffset(shapeOffsets[i], boundRectWidth, boundRectHeight, rotation);
			int num = targetR + rotatedOffset.Item1;
			int num2 = targetC + rotatedOffset.Item2;
			if (num < 0 || num >= 8 || num2 < 0 || num2 >= 8)
			{
				return false;
			}
			if (GridModel.Cells[num, num2].IsOccupied)
			{
				return false;
			}
		}
		return true;
	}

	public bool PlaceShape(BlockInstance shape, int targetR, int targetC)
	{
		if (!CanPlaceShape(shape, targetR, targetC, checkAllRotations: false))
		{
			return false;
		}
		int boundRectWidth = shape.BoundRectWidth;
		int boundRectHeight = shape.BoundRectHeight;
		for (int i = 0; i < shape.Offsets.Length; i++)
		{
			(int, int) rotatedOffset = TetrisUtils.GetRotatedOffset(shape.Offsets[i], boundRectWidth, boundRectHeight, shape.Rotation);
			TetrisCellData tetrisCellData = GridModel.Cells[targetR + rotatedOffset.Item1, targetC + rotatedOffset.Item2];
			tetrisCellData.Type = ECellType.Normal;
			tetrisCellData.ColorId = shape.ColorId;
			tetrisCellData.SealState = ESealState.None;
			TetrisCellData tetrisCellData2 = tetrisCellData;
			(EGemType, EBombType) cellAttachmentTypes = shape.GetCellAttachmentTypes(i);
			tetrisCellData2.GemType = cellAttachmentTypes.Item1;
			tetrisCellData.BombType = cellAttachmentTypes.Item2;
		}
		return true;
	}

	private TetrisClearInfo CheckAndClear()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Dictionary<EGemType, int> collectedGems = new Dictionary<EGemType, int>();
		List<(int, int, int)> list3 = new List<(int, int, int)>();
		List<(int, int, int)> list4 = new List<(int, int, int)>();
		List<(int, int, int)> list5 = new List<(int, int, int)>();
		List<(int, int, int)> list6 = new List<(int, int, int)>();
		for (int i = 0; i < 8; i++)
		{
			bool flag = true;
			for (int j = 0; j < 8; j++)
			{
				if (!GridModel.Cells[i, j].IsOccupied)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(i);
			}
		}
		for (int k = 0; k < 8; k++)
		{
			bool flag2 = true;
			for (int l = 0; l < 8; l++)
			{
				if (!GridModel.Cells[l, k].IsOccupied)
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				list2.Add(k);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in list)
		{
			for (int m = 0; m < 8; m++)
			{
				hashSet.Add(TetrisUtils.GenPosKey(item, m));
			}
		}
		foreach (int item2 in list2)
		{
			for (int n = 0; n < 8; n++)
			{
				hashSet.Add(TetrisUtils.GenPosKey(n, item2));
			}
		}
		foreach (int item3 in hashSet)
		{
			(int, int) position = TetrisUtils.ParsePosKey(item3);
			TetrisCellData tetrisCellData = GridModel.Cells[position.Item1, position.Item2];
			if (tetrisCellData.Type != ECellType.Fixed)
			{
				switch (tetrisCellData.SealState)
				{
				case ESealState.Layer2:
					SetCellSealLayer1(position, tetrisCellData, list4);
					break;
				case ESealState.Layer1:
					UnsealCell(position, tetrisCellData, list4);
					break;
				default:
					ClearCell(position, tetrisCellData, collectedGems, list3, list5, list6);
					break;
				}
			}
		}
		return new TetrisClearInfo
		{
			ClearedRows = list.ToArray(),
			ClearedCols = list2.ToArray(),
			CollectedGems = collectedGems,
			ClearedPositions = list3.ToArray(),
			SealChangePositions = list4.ToArray(),
			Bombs = Array.Empty<(int, int, int)>(),
			SuperBombs = Array.Empty<(int, int, int)>(),
			TriggeredBombs = list5.ToArray(),
			TriggeredSuperBombs = list6.ToArray(),
			CumulateBombCount = 0,
			IsBoardAllCleared = (list5.Count + list6.Count == 0 && IsBoardEmpty())
		};
	}

	private TetrisClearInfo DetonateBombs(TetrisClearInfo previousClearInfo)
	{
		Dictionary<EGemType, int> collectedGems = new Dictionary<EGemType, int>();
		List<(int, int, int)> list = new List<(int, int, int)>();
		List<(int, int, int)> list2 = new List<(int, int, int)>();
		List<(int, int, int)> list3 = new List<(int, int, int)>();
		List<(int, int, int)> list4 = new List<(int, int, int)>();
		Array.Clear(BombCoverage, 0, BombCoverage.Length);
		HashSet<int> hashSet = new HashSet<int>();
		(int, int, int)[] triggeredBombs = previousClearInfo.TriggeredBombs;
		for (int i = 0; i < triggeredBombs.Length; i++)
		{
			(int, int, int) tuple = triggeredBombs[i];
			for (int j = Math.Max(tuple.Item1 - 1, 0); j <= Math.Min(tuple.Item1 + 1, 7); j++)
			{
				for (int k = Math.Max(tuple.Item2 - 1, 0); k <= Math.Min(tuple.Item2 + 1, 7); k++)
				{
					BombCoverage[j, k]++;
					hashSet.Add(TetrisUtils.GenPosKey(j, k));
				}
			}
		}
		triggeredBombs = previousClearInfo.TriggeredSuperBombs;
		for (int i = 0; i < triggeredBombs.Length; i++)
		{
			(int, int, int) tuple2 = triggeredBombs[i];
			for (int l = Math.Max(tuple2.Item1 - 2, 0); l <= Math.Min(tuple2.Item1 + 2, 7); l++)
			{
				for (int m = Math.Max(tuple2.Item2 - 2, 0); m <= Math.Min(tuple2.Item2 + 2, 7); m++)
				{
					BombCoverage[l, m]++;
					hashSet.Add(TetrisUtils.GenPosKey(l, m));
				}
			}
		}
		foreach (int item in hashSet)
		{
			(int, int) position = TetrisUtils.ParsePosKey(item);
			TetrisCellData tetrisCellData = GridModel.Cells[position.Item1, position.Item2];
			if (tetrisCellData.Type != ECellType.Normal)
			{
				continue;
			}
			switch (tetrisCellData.SealState)
			{
			case ESealState.Layer2:
			{
				byte b = BombCoverage[position.Item1, position.Item2];
				if (b < 3)
				{
					switch (b)
					{
					case 1:
						SetCellSealLayer1(position, tetrisCellData, list2);
						break;
					case 2:
						UnsealCell(position, tetrisCellData, list2);
						break;
					}
				}
				else
				{
					ClearCell(position, tetrisCellData, collectedGems, list, list3, list4);
				}
				break;
			}
			case ESealState.Layer1:
			{
				byte b = BombCoverage[position.Item1, position.Item2];
				if (b < 2)
				{
					if (b == 1)
					{
						UnsealCell(position, tetrisCellData, list2);
					}
				}
				else
				{
					ClearCell(position, tetrisCellData, collectedGems, list, list3, list4);
				}
				break;
			}
			default:
				ClearCell(position, tetrisCellData, collectedGems, list, list3, list4);
				break;
			}
		}
		return new TetrisClearInfo
		{
			ClearedRows = Array.Empty<int>(),
			ClearedCols = Array.Empty<int>(),
			CollectedGems = collectedGems,
			ClearedPositions = list.ToArray(),
			SealChangePositions = list2.ToArray(),
			Bombs = previousClearInfo.TriggeredBombs,
			SuperBombs = previousClearInfo.TriggeredSuperBombs,
			TriggeredBombs = list3.ToArray(),
			TriggeredSuperBombs = list4.ToArray(),
			CumulateBombCount = previousClearInfo.CumulateBombCount + previousClearInfo.TriggeredBombCount,
			IsBoardAllCleared = (list3.Count + list4.Count == 0 && IsBoardEmpty())
		};
	}

	private static void SetCellSealLayer1((int Row, int Column) position, TetrisCellData cell, List<(int Row, int Column, int ColorId)> sealChangePositions)
	{
		sealChangePositions.Add((position.Row, position.Column, cell.ColorId));
		cell.SealState = ESealState.Layer1;
	}

	private static void UnsealCell((int Row, int Column) position, TetrisCellData cell, List<(int Row, int Column, int ColorId)> sealChangePositions)
	{
		sealChangePositions.Add((position.Row, position.Column, cell.ColorId));
		cell.SealState = ESealState.None;
	}

	private static void ClearCell((int Row, int Column) position, TetrisCellData cell, Dictionary<EGemType, int> collectedGems, List<(int Row, int Column, int ColorId)> clearedPositions, List<(int Row, int Column, int ColorId)> triggeredBombs, List<(int Row, int Column, int ColorId)> triggeredSuperBombs)
	{
		switch (cell.BombType)
		{
		case EBombType.Bomb:
			triggeredBombs.Add((position.Row, position.Column, cell.ColorId));
			break;
		case EBombType.SuperBomb:
			triggeredSuperBombs.Add((position.Row, position.Column, cell.ColorId));
			break;
		default:
		{
			EGemType gemType = cell.GemType;
			if ((uint)(gemType - 1) <= 5u)
			{
				collectedGems[cell.GemType] = ((!collectedGems.TryGetValue(cell.GemType, out var value)) ? 1 : (value + 1));
			}
			break;
		}
		}
		clearedPositions.Add((position.Row, position.Column, cell.ColorId));
		cell.Reset();
	}

	public bool IsBoardEmpty()
	{
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				if (GridModel.Cells[i, j].Type == ECellType.Normal)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool[,] GetBoardOccupancy()
	{
		return GridModel.GetBoardOccupancy();
	}

	public (List<int> Rows, List<int> Cols) GetClearableRowsAndColsIfPlace(List<(int Row, int Column)> positions)
	{
		bool[,] boardOccupancy = GridModel.GetBoardOccupancy();
		bool[,] array = new bool[8, 8];
		Array.Copy(boardOccupancy, array, array.Length);
		foreach (var position in positions)
		{
			var (num, _) = position;
			if (num >= 0 && num < 8)
			{
				int item = position.Column;
				if (item >= 0 && item < 8)
				{
					array[position.Row, position.Column] = true;
				}
			}
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < 8; i++)
		{
			bool flag = true;
			for (int j = 0; j < 8; j++)
			{
				if (!array[i, j])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(i);
			}
		}
		for (int k = 0; k < 8; k++)
		{
			bool flag2 = true;
			for (int l = 0; l < 8; l++)
			{
				if (!array[l, k])
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				list2.Add(k);
			}
		}
		return (Rows: list, Cols: list2);
	}

	private List<string> SerializeBoardLines()
	{
		List<string> list = new List<string>();
		TetrisCellData[,] cells = GridModel.Cells;
		for (int i = 0; i < 8; i++)
		{
			string text = "";
			for (int j = 0; j < 8; j++)
			{
				text += (cells[i, j].IsOccupied ? "1" : "0");
			}
			list.Add(text);
		}
		return list;
	}

	private int GetLevelCostTimeSeconds()
	{
		if (LevelStartTime <= 0)
		{
			return 0;
		}
		return (int)Math.Round((double)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - LevelStartTime) / 1000.0);
	}

	private void ResetTraceId()
	{
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		CurrentTraceId = $"{valueOrDefault}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
	}

	private string GetTraceId()
	{
		if (CurrentTraceId.Length <= 0)
		{
			ResetTraceId();
		}
		return CurrentTraceId;
	}

	private string SerializeHandShapes(List<BlockInstance?> shapes)
	{
		List<string> list = new List<string>();
		foreach (BlockInstance shape in shapes)
		{
			if (shape != null)
			{
				list.Add(shape.Config.Id.ToString());
			}
		}
		return string.Join(",", list);
	}

	private string SerializeGemReward()
	{
		if (GetGameMode() != EGameMode.GemCollection)
		{
			return "-1";
		}
		Dictionary<EGemType, int> currentGem = GemModel.GetCurrentGem();
		List<string> list = new List<string>();
		foreach (KeyValuePair<EGemType, int> item in currentGem)
		{
			if (item.Value > 0)
			{
				list.Add($"{(int)item.Key}:{item.Value}");
			}
		}
		return string.Join(",", list);
	}

	public void SendStartLogData()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		TetrisStartLogEvent tetrisStartLogEvent = new TetrisStartLogEvent();
		Nullable currentLevelConfig = CurrentLevelConfig;
		if (currentLevelConfig.HasValue)
		{
			Tetris value = currentLevelConfig.Value;
			int id = value.Id;
			tetrisStartLogEvent.i_activity_id = ActivityTetrisController.Instance.ActivityId;
			tetrisStartLogEvent.i_inst_id = id;
			value = currentLevelConfig.Value;
			tetrisStartLogEvent.i_type = value.Mode;
			tetrisStartLogEvent.i_first_pass = ((ActivityTetrisController.Instance.GetTetrisData()?.CheckChallengeComplete(id) ?? false) ? 1 : 0);
			tetrisStartLogEvent.s_trace_id = GetTraceId();
		}
		LogReportController.Instance.LogReport(tetrisStartLogEvent);
	}

	public void SendResultLogData(int operation)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		RotateCount1 += CurrentRoundRotateCount1;
		RotateCount2 += CurrentRoundRotateCount2;
		RotateCount3 += CurrentRoundRotateCount3;
		RotateCount4 += CurrentRoundRotateCount4;
		ExplosionCount += CurrentRoundExplosionCount;
		TetrisResultLogEvent tetrisResultLogEvent = new TetrisResultLogEvent();
		Nullable currentLevelConfig = CurrentLevelConfig;
		if (currentLevelConfig.HasValue)
		{
			Tetris value = currentLevelConfig.Value;
			int id = value.Id;
			List<string> list = SerializeBoardLines();
			tetrisResultLogEvent.i_activity_id = ActivityTetrisController.Instance.ActivityId;
			tetrisResultLogEvent.i_inst_id = id;
			value = currentLevelConfig.Value;
			tetrisResultLogEvent.i_type = value.Mode;
			tetrisResultLogEvent.i_first_pass = ((ActivityTetrisController.Instance.GetTetrisData()?.CheckChallengeComplete(id) ?? false) ? 1 : 0);
			tetrisResultLogEvent.s_trace_id = GetTraceId();
			tetrisResultLogEvent.i_if_back = ((TakeBackCount > 0) ? 1 : 0);
			tetrisResultLogEvent.i_inst_diff = (int)CurrentDifficulty;
			tetrisResultLogEvent.i_result = operation;
			tetrisResultLogEvent.i_display_mode = ((GetGameMode() != EGameMode.GemCollection) ? 1 : 2);
			tetrisResultLogEvent.i_get_score = ScoreModel.GetScore();
			tetrisResultLogEvent.i_combo_max = ScoreModel.GetMaxComboCount();
			tetrisResultLogEvent.o_reward_items_new = SerializeGemReward();
			tetrisResultLogEvent.i_round = CurrentStageIndex;
			tetrisResultLogEvent.i_count = PlaceCount;
			tetrisResultLogEvent.i_cost_time = GetLevelCostTimeSeconds();
			tetrisResultLogEvent.i_first_tab = FirstRefillHandShapesSerialized;
			tetrisResultLogEvent.i_second_tab = CurrentRoundRefillHandShapesSerialized;
			tetrisResultLogEvent.o_line_end1 = ((list.Count > 0) ? list[0] : "");
			tetrisResultLogEvent.o_line_end2 = ((list.Count > 1) ? list[1] : "");
			tetrisResultLogEvent.o_line_end3 = ((list.Count > 2) ? list[2] : "");
			tetrisResultLogEvent.o_line_end4 = ((list.Count > 3) ? list[3] : "");
			tetrisResultLogEvent.o_line_end5 = ((list.Count > 4) ? list[4] : "");
			tetrisResultLogEvent.o_line_end6 = ((list.Count > 5) ? list[5] : "");
			tetrisResultLogEvent.o_line_end7 = ((list.Count > 6) ? list[6] : "");
			tetrisResultLogEvent.o_line_end8 = ((list.Count > 7) ? list[7] : "");
			tetrisResultLogEvent.i_rotate_count1 = RotateCount1;
			tetrisResultLogEvent.i_rotate_count2 = RotateCount2;
			tetrisResultLogEvent.i_rotate_count3 = RotateCount3;
			tetrisResultLogEvent.i_rotate_count4 = RotateCount4;
			tetrisResultLogEvent.i_explosion_count = ExplosionCount;
		}
		LogReportController.Instance.LogReport(tetrisResultLogEvent);
	}

	private void FillRoundLogBoardLines(TetrisRoundLogEvent logData, List<string> boardLines)
	{
		string text = "";
		logData.o_line_start1 = ((boardLines.Count > 0) ? boardLines[0] : text);
		logData.o_line_start2 = ((boardLines.Count > 1) ? boardLines[1] : text);
		logData.o_line_start3 = ((boardLines.Count > 2) ? boardLines[2] : text);
		logData.o_line_start4 = ((boardLines.Count > 3) ? boardLines[3] : text);
		logData.o_line_start5 = ((boardLines.Count > 4) ? boardLines[4] : text);
		logData.o_line_start6 = ((boardLines.Count > 5) ? boardLines[5] : text);
		logData.o_line_start7 = ((boardLines.Count > 6) ? boardLines[6] : text);
		logData.o_line_start8 = ((boardLines.Count > 7) ? boardLines[7] : text);
		logData.o_line_end1 = ((boardLines.Count > 0) ? boardLines[0] : text);
		logData.o_line_end2 = ((boardLines.Count > 1) ? boardLines[1] : text);
		logData.o_line_end3 = ((boardLines.Count > 2) ? boardLines[2] : text);
		logData.o_line_end4 = ((boardLines.Count > 3) ? boardLines[3] : text);
		logData.o_line_end5 = ((boardLines.Count > 4) ? boardLines[4] : text);
		logData.o_line_end6 = ((boardLines.Count > 5) ? boardLines[5] : text);
		logData.o_line_end7 = ((boardLines.Count > 6) ? boardLines[6] : text);
		logData.o_line_end8 = ((boardLines.Count > 7) ? boardLines[7] : text);
	}

	public void SendRoundLogData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		TetrisRoundLogEvent tetrisRoundLogEvent = new TetrisRoundLogEvent();
		Nullable currentLevelConfig = CurrentLevelConfig;
		if (currentLevelConfig.HasValue)
		{
			Tetris value = currentLevelConfig.Value;
			int id = value.Id;
			List<string> boardLines = SerializeBoardLines();
			tetrisRoundLogEvent.i_activity_id = ActivityTetrisController.Instance.ActivityId;
			tetrisRoundLogEvent.i_inst_id = id;
			tetrisRoundLogEvent.i_type = (int)GetGameMode();
			tetrisRoundLogEvent.i_first_pass = ((ActivityTetrisController.Instance.GetTetrisData()?.CheckChallengeComplete(id) ?? false) ? 1 : 0);
			tetrisRoundLogEvent.s_trace_id = GetTraceId();
			tetrisRoundLogEvent.i_if_back = ((TakeBackCount > 0) ? 1 : 0);
			tetrisRoundLogEvent.i_inst_diff = (int)CurrentDifficulty;
			tetrisRoundLogEvent.i_round = CurrentStageIndex;
			tetrisRoundLogEvent.i_result = 0;
			tetrisRoundLogEvent.i_display_mode = ((GetGameMode() != EGameMode.GemCollection) ? 1 : 2);
			tetrisRoundLogEvent.i_get_score = ScoreModel.GetScore();
			tetrisRoundLogEvent.if_con_combo = ((ScoreModel.GetComboCount() > 0) ? 1 : 0);
			tetrisRoundLogEvent.i_combo_max = ScoreModel.GetComboCount();
			tetrisRoundLogEvent.o_reward_items_new = SerializeGemReward();
			tetrisRoundLogEvent.i_first_tab = CurrentRoundRefillHandShapesSerialized;
			tetrisRoundLogEvent.i_count = PlaceCount;
			tetrisRoundLogEvent.i_cost_time = GetLevelCostTimeSeconds();
			FillRoundLogBoardLines(tetrisRoundLogEvent, boardLines);
			tetrisRoundLogEvent.i_rotate_count1 = CurrentRoundRotateCount1;
			tetrisRoundLogEvent.i_rotate_count2 = CurrentRoundRotateCount2;
			tetrisRoundLogEvent.i_rotate_count3 = CurrentRoundRotateCount3;
			tetrisRoundLogEvent.i_rotate_count4 = CurrentRoundRotateCount4;
			tetrisRoundLogEvent.i_explosion_count = CurrentRoundExplosionCount;
		}
		LogReportController.Instance.LogReport(tetrisRoundLogEvent);
	}
}
