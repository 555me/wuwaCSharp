using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IFurnitureSlot_SetValue
{
	public IFurnitureCamera? SlotCamera;

	public ISlotShape SlotShape;

	public int FurnitureTag;

	public List<int>? ExcludedFurnitureIds;

	public int? EdPreviewFurnitureId;
}
