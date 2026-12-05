using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ConveyorBeltComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<IConveyorBeltState> StateGroups;
}
