using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ITeleportToPosT
{
	public EGmCommand Type { get; set; }

	public IPosAT Pos { get; set; }

	public ITeleportToPosT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Pos = null;
	}
}
