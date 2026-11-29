using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDurabilityStateConfigT
{
	public bool NonDestructable { get; set; }

	public List<IDurabilityStateT> DurabilityStates { get; set; }

	public byte NullMask { get; set; }

	public IDurabilityStateConfigT()
	{
		NonDestructable = false;
		DurabilityStates = null;
		NullMask = 0;
	}
}
