using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoGridDataT
{
	public EGridShape GridShape { get; set; }

	public IVectorInfoT Position { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public IWuWaGoGridLinkDataT GridLinkData { get; set; }

	public IVectorInfoT AttachedGridCenter { get; set; }

	public IWuWaGoGridDataT()
	{
		GridShape = EGridShape.Vertical;
		Position = null;
		Rotation = null;
		GridLinkData = new IWuWaGoGridLinkDataT();
		AttachedGridCenter = null;
	}
}
