namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPieceBaseT
{
	public IPieceIndexT Index { get; set; }

	public bool Active { get; set; }

	public IPieceBaseT()
	{
		Index = null;
		Active = false;
	}
}
