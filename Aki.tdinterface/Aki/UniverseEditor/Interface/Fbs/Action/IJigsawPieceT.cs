namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IJigsawPieceT
{
	public IPieceIndexT Index { get; set; }

	public bool Active { get; set; }

	public bool IsCorrect { get; set; }

	public EJigsawPieceState InitState { get; set; }

	public IJigsawPieceT()
	{
		Index = null;
		Active = false;
		IsCorrect = false;
		InitState = EJigsawPieceState.Disable;
	}
}
