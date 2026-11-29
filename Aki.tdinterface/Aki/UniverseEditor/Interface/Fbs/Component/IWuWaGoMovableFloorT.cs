using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoMovableFloorT
{
	public EWuWaGoEntityType Type { get; set; }

	public IWuWaGoGridLinkDataT LinkData { get; set; }

	public IWuWaGoGridLinkDataT GearLinkData { get; set; }

	public List<IWuWaGoMovableGridStatePosT> MoveData { get; set; }

	public IWuWaGoMovableFloorT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		LinkData = new IWuWaGoGridLinkDataT();
		GearLinkData = new IWuWaGoGridLinkDataT();
		MoveData = null;
	}
}
