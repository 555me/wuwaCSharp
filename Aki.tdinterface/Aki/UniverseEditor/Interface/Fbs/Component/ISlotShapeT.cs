using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISlotShapeT
{
	public IVectorInfoT Center { get; set; }

	public IVectorInfoT Size { get; set; }

	public IVectorInfoT Rotator { get; set; }

	public ISlotShapeT()
	{
		Center = null;
		Size = null;
		Rotator = null;
	}
}
