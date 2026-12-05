using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFurnitureSlotComponentT
{
	public bool Disabled { get; set; }

	public List<IFurnitureSlotT> Slots { get; set; }

	public IFurnitureCameraT FurnitureCamera { get; set; }

	public byte NullMask { get; set; }

	public IFurnitureSlotComponentT()
	{
		Disabled = false;
		Slots = null;
		FurnitureCamera = null;
		NullMask = 0;
	}
}
