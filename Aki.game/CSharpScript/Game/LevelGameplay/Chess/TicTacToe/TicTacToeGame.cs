using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.AIGearStrategy;

namespace CSharpScript.Game.LevelGamePlay.Chess.TicTacToe;

public class TicTacToeGame
{
	protected readonly TicTacToeController Controller = new TicTacToeController();

	protected readonly TicTacToeAiController AiController = new TicTacToeAiController();

	protected readonly TicTacToeBoard Board = new TicTacToeBoard();

	protected readonly int WinLineCount = 3;

	protected ETicTacToeBoardContent[] CampLoop = new ETicTacToeBoardContent[2]
	{
		ETicTacToeBoardContent.White,
		ETicTacToeBoardContent.Black
	};

	protected readonly ETicTacToeBoardContent PlayerCamp = ETicTacToeBoardContent.White;

	protected readonly ETicTacToeBoardContent AiCamp = ETicTacToeBoardContent.Black;

	protected ETicTacToeBoardContent CurrentCamp;

	protected bool AutoNextRound;

	private int CurrentRound;

	private bool IsAiEnable = true;

	private ETicTacToeBoardContent WinCampInternal;

	public bool IsPlayerRound => CurrentCamp == PlayerCamp;

	public bool PlayerWin => WinCampInternal == PlayerCamp;

	public bool AiWin => WinCampInternal == AiCamp;

	public bool IsFinish => WinCampInternal != ETicTacToeBoardContent.None;

	public TicTacToeGame()
	{
		CurrentCamp = CampLoop[0];
	}

	public void Init(bool isAiOffensive, Action<int, int> onPieceMove)
	{
		Board.Init(WinLineCount, OnGameOverCallback, OnEndRoundCallback);
		Controller.Init(Board, PlayerCamp);
		AiController.InitAi(Board, AiCamp, PlayerCamp);
		Controller.RegisterEvent(onPieceMove);
		AiController.RegisterEvent(onPieceMove);
		SetOffensive(isAiOffensive);
	}

	public void RefreshAiEnable(bool enable)
	{
		if (IsAiEnable != enable)
		{
			if (!IsAiEnable && CurrentCamp == AiCamp)
			{
				StartRound();
			}
			IsAiEnable = enable;
		}
	}

	public void StartRound()
	{
		if (CurrentCamp == PlayerCamp)
		{
			Controller.OnStartRound();
		}
		else if (CurrentCamp == AiCamp)
		{
			if (IsAiEnable)
			{
				AiController.OnStartRound();
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)37, "[TicTacToe]当前回合阵营错误", default(ReadOnlySpan<(string, object)>));
		}
	}

	public bool OnIndexSelect(int index)
	{
		if (!Controller.IsSelecting)
		{
			return Controller.SelectPiece(index);
		}
		if (Controller.ResetSelectPiece(index))
		{
			return true;
		}
		return Controller.MovePiece(index);
	}

	public bool OnIndexMove(int oldIndex, int newIndex)
	{
		Controller.SelectPiece(oldIndex);
		if (!Controller.IsSelecting)
		{
			return false;
		}
		return Controller.MovePiece(newIndex);
	}

	public void NextRound()
	{
		CurrentRound++;
		int num = CampLoop.Length;
		CurrentCamp = CampLoop[CurrentRound % num];
		StartRound();
	}

	public void SetCurrentRound(int round)
	{
		CurrentRound = round;
		int num = CampLoop.Length;
		CurrentCamp = CampLoop[CurrentRound % num];
		WinCampInternal = ETicTacToeBoardContent.None;
		StartRound();
	}

	public void StartGame()
	{
		CurrentRound = 0;
		CurrentCamp = CampLoop[0];
		WinCampInternal = ETicTacToeBoardContent.None;
		StartRound();
	}

	public void ResetGame()
	{
		Controller.OnResetGame();
		AiController.OnResetGame();
		Board.ResetGame();
		StartGame();
	}

	protected void OnGameOver(ETicTacToeBoardContent winCamp)
	{
		WinCampInternal = winCamp;
	}

	protected void OnGameOverCallback(ETicTacToeBoardContent winCamp)
	{
		OnGameOver(winCamp);
	}

	protected void OnEndRound()
	{
		if (AutoNextRound)
		{
			NextRound();
		}
	}

	protected void OnEndRoundCallback()
	{
		OnEndRound();
	}

	public void RefreshAiInfo(BP_AIGearStrategy_C aiInfo)
	{
		AiController.RefreshAiInfo(aiInfo);
	}

	public void InitBoardInfo(IList<int> aiPieces, IList<int> playerPieces, bool initOriginBoardInfo = false)
	{
		ETicTacToeBoardContent[] array = new ETicTacToeBoardContent[Board.BoardLength * Board.BoardLength];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ETicTacToeBoardContent.None;
		}
		foreach (int aiPiece in aiPieces)
		{
			if (aiPiece < array.Length)
			{
				array[aiPiece] = AiCamp;
			}
		}
		foreach (int playerPiece in playerPieces)
		{
			if (playerPiece < array.Length)
			{
				array[playerPiece] = PlayerCamp;
			}
		}
		if (initOriginBoardInfo)
		{
			Board.InitOriginBoardInfo(array);
		}
		else
		{
			Board.InitBoardInfo(array);
		}
	}

	public int[] GetPlayerPieces()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Board.GetBoardInfo(list2);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i] == (int)PlayerCamp)
			{
				list.Add(i);
			}
		}
		return list.ToArray();
	}

	public void SetOffensive(bool isAiOffensive)
	{
		CampLoop = ((!isAiOffensive) ? new ETicTacToeBoardContent[2] { PlayerCamp, AiCamp } : new ETicTacToeBoardContent[2] { AiCamp, PlayerCamp });
	}

	public IReadOnlyList<int> GetNoneNeighbors(int selectIndex)
	{
		return Board.GetNoneNeighbors(selectIndex);
	}

	public bool CheckCanMove(int index)
	{
		return Board.CheckBoardValue(index, ETicTacToeBoardContent.None);
	}

	public bool CheckIsPlayerPiece(int index)
	{
		return Board.CheckBoardValue(index, PlayerCamp);
	}

	public bool CheckIsCenter(int index)
	{
		return Board.CenterIndex == index;
	}

	public bool CheckGameOver(int index)
	{
		return Board.CheckGameOver(index);
	}
}
