namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckChessWinnerT
{
	public ECondition Type { get; set; }

	public int ChessboardId { get; set; }

	public ERenjuController Winner { get; set; }

	public ICheckChessWinnerT()
	{
		Type = ECondition.CompareVar;
		ChessboardId = 0;
		Winner = ERenjuController.Computer;
	}
}
