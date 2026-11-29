using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.Chess.TicTacToe;

public class TicTacToeController
{
	protected ETicTacToeBoardContent SelfCamp = ETicTacToeBoardContent.White;

	protected int SelectIndex = -1;

	protected readonly int WinLineCount = 3;

	protected TicTacToeBoard? ChessBoard;

	protected Action<int, int>? OnPieceMove;

	public bool IsSelecting => SelectIndex > -1;

	public int SelectPieceIndex => SelectIndex;

	public void Init(TicTacToeBoard board, ETicTacToeBoardContent camp)
	{
		ChessBoard = board;
		SelfCamp = camp;
	}

	public virtual void OnStartRound()
	{
	}

	public virtual void OnStartGame()
	{
		SelectIndex = -1;
	}

	public bool SelectPiece(int index)
	{
		if (SelectIndex == index)
		{
			return true;
		}
		if (!ChessBoard.CheckPieceSelect(index, SelfCamp))
		{
			SelectIndex = -1;
			return false;
		}
		SelectIndex = index;
		return true;
	}

	public bool ResetSelectPiece(int index)
	{
		if (SelectIndex == index)
		{
			SelectIndex = -1;
			return true;
		}
		return false;
	}

	public IReadOnlyList<int> GetSelectNeighbor()
	{
		return ChessBoard.GetNoneNeighbors(SelectIndex);
	}

	public void RegisterEvent(Action<int, int> onPieceMove)
	{
		OnPieceMove = onPieceMove;
	}

	public virtual bool MovePiece(int newIndex)
	{
		if (ChessBoard == null || !ChessBoard.CheckPieceMove(SelectIndex, newIndex, SelfCamp))
		{
			SelectIndex = -1;
			return false;
		}
		if (!ChessBoard.OnPieceMove(SelectIndex, newIndex))
		{
			SelectIndex = -1;
			return false;
		}
		if (OnPieceMove != null)
		{
			OnPieceMove(SelectIndex, newIndex);
		}
		SelectIndex = -1;
		return true;
	}

	public void OnResetGame()
	{
		OnStartGame();
	}
}
