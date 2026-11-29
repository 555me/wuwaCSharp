namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActivateAllCorrectPieceT
{
	public EJigsawCompleteCondition Type { get; set; }

	public IActivateAllCorrectPieceT()
	{
		Type = EJigsawCompleteCondition.ActivateAllCorrectPiece;
	}
}
