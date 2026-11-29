using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEndStateT
{
	public List<int> StayFlowMontageActors { get; set; }

	public byte NullMask { get; set; }

	public IEndStateT()
	{
		StayFlowMontageActors = null;
		NullMask = 0;
	}
}
