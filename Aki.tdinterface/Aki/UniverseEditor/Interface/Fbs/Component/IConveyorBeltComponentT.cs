using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConveyorBeltComponentT
{
	public bool Disabled { get; set; }

	public List<IConveyorBeltStateT> StateGroups { get; set; }

	public byte NullMask { get; set; }

	public IConveyorBeltComponentT()
	{
		Disabled = false;
		StateGroups = null;
		NullMask = 0;
	}
}
