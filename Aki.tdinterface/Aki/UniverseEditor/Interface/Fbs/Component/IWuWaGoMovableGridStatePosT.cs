using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoMovableGridStatePosT
{
	public string EntityState { get; set; }

	public IVectorInfoT GridPos { get; set; }

	public IWuWaGoMovableGridStatePosT()
	{
		EntityState = null;
		GridPos = null;
	}
}
