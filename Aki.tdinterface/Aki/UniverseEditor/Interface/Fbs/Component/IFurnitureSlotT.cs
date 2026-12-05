using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFurnitureSlotT
{
	public IFurnitureCameraT SlotCamera { get; set; }

	public ISlotShapeT SlotShape { get; set; }

	public int FurnitureTag { get; set; }

	public List<int> ExcludedFurnitureIds { get; set; }

	public byte NullMask { get; set; }

	public IFurnitureSlotT()
	{
		SlotCamera = null;
		SlotShape = null;
		FurnitureTag = 0;
		ExcludedFurnitureIds = null;
		NullMask = 0;
	}
}
