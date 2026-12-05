using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICylinderT
{
	public bool IsUse { get; set; }

	public int Radius { get; set; }

	public int Height { get; set; }

	public IPosAT CylinderPos { get; set; }

	public ICylinderT()
	{
		IsUse = false;
		Radius = 0;
		Height = 0;
		CylinderPos = null;
	}
}
