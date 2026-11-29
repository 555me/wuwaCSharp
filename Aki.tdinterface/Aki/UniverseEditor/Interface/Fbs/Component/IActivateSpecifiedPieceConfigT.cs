using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActivateSpecifiedPieceConfigT
{
	public IJigsawConfigT Jigsaw { get; set; }

	public string SelfState { get; set; }

	public IActivateSpecifiedPieceConfigT()
	{
		Jigsaw = null;
		SelfState = null;
	}
}
