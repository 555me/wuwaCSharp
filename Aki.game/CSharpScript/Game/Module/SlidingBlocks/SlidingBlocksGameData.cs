using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Data.Gameplay.Tetris;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksGameData
{
	public GeneralLogicTreeContext? Context;

	public SlidingBlocksDefine.EGameEndReason GameEndReason;

	public SlidingBlocksGameServerData ServerData = new SlidingBlocksGameServerData();

	public SlidingBlocksGameAudioData AudioData = new SlidingBlocksGameAudioData();

	public Transform? OriginTransform;

	public ETetrisPlayMode PlayMode;

	public ETetrisDirection Direction;

	public readonly List<ITetrominoConfig> AvailableTetrominoConfigs = new List<ITetrominoConfig>();

	public int SequenceEntityPbDataId;

	public string SequenceEntityInitState;

	public double Time;

	public float FallSpeed;

	public float PrepareTime;

	public float InitPrepareTime;

	public double Score;

	public int SpeedLevel = 1;

	public double SpeedUpTime;

	public readonly Vector2D GridSize = Vector2D.Create();

	public readonly Vector2D PlayerCoord = Vector2D.Create();

	public IReadOnlyList<ITetrisSingleIndexGrid>? PresetBlocks;

	public readonly Dictionary<double, TetrisGridColumn> GridColumns = new Dictionary<double, TetrisGridColumn>();

	public readonly Dictionary<double, TetrisGridRow> GridRows = new Dictionary<double, TetrisGridRow>();

	public readonly List<Tetromino> AllTetrominoList = new List<Tetromino>();

	public readonly List<Tetromino> WaitRemoveTetrominoList = new List<Tetromino>();

	public readonly List<Mino> TickMinos = new List<Mino>();

	public List<ITetrominoConfig>? CurSpawnTetrominoList;

	public int CurSpawnTetrominoListIndex;

	private Tetromino? CurTetrominoInternal;

	public double NextTetrominoSpawnCd;

	public bool IsProcessLineClear;

	public bool MainLineSequenceStart;

	public bool MainLineGameCompleteTriggered;

	public List<ITargetDescribeAndScore>? Targets;

	public int AreaLoopEffectHandle;

	public int AreaLoop2EffectHandle;

	public int CharacterOutlineEffectHandle;

	public ItemMaterialControllerActorData? CubeDestroyEffect;

	public readonly double GridMinX = 0.5;

	public Tetromino? CurTetromino
	{
		get
		{
			return CurTetrominoInternal;
		}
		set
		{
			CurTetrominoInternal = value;
		}
	}

	public double GridMaxX => GridSize.X - 0.5;

	public double GridMinY
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)PlayMode != 2)
			{
				return (double)SlidingBlocksGlobal.Setting.PrepareAreaMinY + 0.5;
			}
			return 0.5;
		}
	}

	public double GridMaxY => GridSize.Y - 0.5;

	public float SingleCellMoveTime()
	{
		return (float)TimeUtil.Instance.InverseMillisecond / FallSpeed;
	}

	public void Init(IFinishTetris config, Transform originTransform, Bp_Tetris_C setting, GeneralLogicTreeContext context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected I4, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		OriginTransform = originTransform;
		PlayMode = config.PlayMode.Type;
		Score = 0.0;
		Vector2D gridSize = GridSize;
		ITetrisIndexedBoard presetBlocks = config.PresetBlocks;
		double num = Math.Floor((presetBlocks != null) ? presetBlocks.BoardSize.X : setting.DefaultBoardSize.X);
		ITetrisIndexedBoard presetBlocks2 = config.PresetBlocks;
		gridSize.Set(num, Math.Floor((presetBlocks2 != null) ? presetBlocks2.BoardSize.Y : setting.DefaultBoardSize.Y));
		ETetrisPlayMode type = config.PlayMode.Type;
		switch ((int)type)
		{
		case 0:
		{
			ITetrisPlayModeBase playMode2 = config.PlayMode;
			ITetrisPlayModeBase obj = ((playMode2 is ITetrisPlayModeNormal) ? playMode2 : null);
			Time = ((obj != null) ? ((ITetrisPlayModeNormal)obj).Time : 0);
			break;
		}
		case 1:
		{
			ITetrisPlayModeBase playMode3 = config.PlayMode;
			ITetrisPlayModeBase obj2 = ((playMode3 is ITetrisPlayModeEndless) ? playMode3 : null);
			SpeedLevel = ((obj2 != null) ? ((ITetrisPlayModeEndless)obj2).SpeedLevel : ((int?)null)) ?? 1;
			SpeedUpTime = 0.0;
			break;
		}
		case 2:
		{
			ITetrisPlayModeBase playMode = config.PlayMode;
			ITetrisPlayModeMainLine val = (ITetrisPlayModeMainLine)(object)((playMode is ITetrisPlayModeMainLine) ? playMode : null);
			SequenceEntityPbDataId = val.EntityId;
			SequenceEntityInitState = val.EntityState;
			if (val.FieldHeight.HasValue)
			{
				GridSize.Y = val.FieldHeight.Value;
			}
			break;
		}
		}
		PresetBlocks = null;
		if (config.PresetBlocks != null)
		{
			PresetBlocks = config.PresetBlocks.IndexedGrids;
		}
		CurSpawnTetrominoList = null;
		AllTetrominoList.Clear();
		WaitRemoveTetrominoList.Clear();
		Direction = config.Direction;
		FallSpeed = config.FallSpeed ?? 1f;
		InitPrepareTime = config.PrepareTime ?? setting.CubeControlTime;
		PrepareTime = InitPrepareTime;
		Context = context;
		AreaLoopEffectHandle = 0;
		AreaLoop2EffectHandle = 0;
		AvailableTetrominoConfigs.Clear();
		List<string> availableCombineBlocks = config.AvailableCombineBlocks;
		if (availableCombineBlocks != null && availableCombineBlocks.Count > 0)
		{
			foreach (string availableCombineBlock in config.AvailableCombineBlocks)
			{
				ITetrominoConfig tetrominoConfigByShapeName = SlidingBlocksUtil.GetTetrominoConfigByShapeName(availableCombineBlock);
				if (tetrominoConfigByShapeName != null)
				{
					AvailableTetrominoConfigs.Add(tetrominoConfigByShapeName);
				}
			}
		}
		AudioData.Init();
	}

	public void Reset()
	{
		ServerData.Reset();
		AudioData.Reset();
		TickMinos.Clear();
		foreach (KeyValuePair<double, TetrisGridColumn> gridColumn in GridColumns)
		{
			gridColumn.Value.Clear();
		}
		GridColumns.Clear();
		foreach (KeyValuePair<double, TetrisGridRow> gridRow in GridRows)
		{
			gridRow.Value.Clear();
		}
		GridRows.Clear();
		NextTetrominoSpawnCd = 0.0;
		CurTetrominoInternal = null;
		MainLineGameCompleteTriggered = false;
		MainLineSequenceStart = false;
		CurSpawnTetrominoList = null;
		CharacterOutlineEffectHandle = 0;
		GameEndReason = SlidingBlocksDefine.EGameEndReason.None;
		CubeDestroyEffect = null;
	}

	public bool AddMinoData(double x, double y, Mino minoData, SlidingBlocksDefine.EAddMinoReason reason)
	{
		bool flag = AddColumnData(x, y, minoData);
		bool flag2 = AddRowData(x, y, minoData);
		return flag & flag2;
	}

	public bool RemoveMinoData(double x, double y, SlidingBlocksDefine.ERemoveMinoReason reason)
	{
		bool flag = RemoveColumnData(x, y);
		bool flag2 = RemoveRowData(x, y);
		return flag & flag2;
	}

	private bool AddColumnData(double x, double y, Mino minoData)
	{
		if (x < 0.0 || x >= GridSize.X || y < 0.0 || y >= GridSize.Y)
		{
			return false;
		}
		if (!GridColumns.TryGetValue(x, out TetrisGridColumn value))
		{
			value = new TetrisGridColumn(this, x);
			GridColumns[x] = value;
		}
		return value.AddData(y, minoData);
	}

	private bool RemoveColumnData(double x, double y)
	{
		if (!GridColumns.TryGetValue(x, out TetrisGridColumn value))
		{
			return false;
		}
		return value.RemoveData(y);
	}

	private bool AddRowData(double x, double y, Mino minoData)
	{
		if (x < 0.0 || x >= GridSize.X || y < 0.0 || y >= GridSize.Y)
		{
			return false;
		}
		if (!GridRows.TryGetValue(y, out TetrisGridRow value))
		{
			value = new TetrisGridRow(this, y, GridSize.X);
			GridRows[y] = value;
		}
		return value.AddData(x, minoData);
	}

	private bool RemoveRowData(double x, double y)
	{
		if (!GridRows.TryGetValue(y, out TetrisGridRow value))
		{
			return false;
		}
		return value.RemoveData(x);
	}

	public void RemoveTetromino(Tetromino tetromino)
	{
		WaitRemoveTetrominoList.Add(tetromino);
	}

	public void SetServerData(AvoidBlockRoundInfoNotify notify)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[notify.RewardId.Count];
		notify.RewardId.CopyTo(array, 0);
		ServerData.Init(notify.InstId, notify.HistoryScore, array);
		string rewardTitleTextKey = ServerData.RewardTitleTextKey;
		if (rewardTitleTextKey == null || StringUtils.IsBlank(rewardTitleTextKey))
		{
			return;
		}
		Targets = new List<ITargetDescribeAndScore>();
		string[] array2 = rewardTitleTextKey.Split(';');
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(',');
			int num = int.Parse(array3[1]);
			Nullable config = ConfigAvoidBlockRewardByRewardId.GetConfig(num, true);
			if (config.HasValue)
			{
				TargetDescribeAndScore targetDescribeAndScore = new TargetDescribeAndScore
				{
					DescribeTextKey = array3[0],
					RewardId = num
				};
				AvoidBlockReward value = config.Value;
				targetDescribeAndScore.Score = value.TargetScore;
				TargetDescribeAndScore item = targetDescribeAndScore;
				Targets.Add(item);
			}
		}
	}

	public void SetSettlementData(AvoidBlockSettlementNotify notify)
	{
		if (ServerData == null)
		{
			return;
		}
		ServerData.IsWin = notify.Win;
		ServerData.HistoryScore = notify.HistoryScore;
		ServerData.RewardList.Clear();
		foreach (KeyValuePair<int, int> item in notify.RewardItemMap)
		{
			ServerData.RewardList.Add(new TItem(new InventoryDefine.GetItemData(item.Key, 0), item.Value));
		}
	}
}
