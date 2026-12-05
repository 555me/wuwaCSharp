namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetJigsawFoundationTypeT
{
	public ESetJigsawFoundationType Type { get; set; }

	public ISetJigsawFoundationTypeT()
	{
		Type = ESetJigsawFoundationType.SetPieceState;
	}
}
