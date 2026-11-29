using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IJigsawPieceMatchT
{
	public int EntityId { get; set; }

	public IPieceIndexT Index { get; set; }

	public IJigsawPieceMatchT()
	{
		EntityId = 0;
		Index = null;
	}
}
