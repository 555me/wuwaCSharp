using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class FurnitureSlotComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<IFurnitureSlot> Slots;

	public IFurnitureCamera? FurnitureCamera;
}
