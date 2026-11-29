using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGridObjectComponentT
{
	public bool Disabled { get; set; }

	public IVector2T CellSize { get; set; }

	public byte NullMask { get; set; }

	public IGridObjectComponentT()
	{
		Disabled = false;
		CellSize = null;
		NullMask = 0;
	}
}
