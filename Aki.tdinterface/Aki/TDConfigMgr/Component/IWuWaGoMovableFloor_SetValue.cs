using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoMovableFloor_SetValue
{
	public EWuWaGoEntityType Type;

	public IWuWaGoGridLinkData LinkData;

	public IWuWaGoGridLinkData? GearLinkData;

	public List<IWuWaGoMovableGridStatePos> MoveData;
}
