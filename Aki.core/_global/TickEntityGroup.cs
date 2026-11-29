using System.Collections.Generic;

public class TickEntityGroup
{
	public readonly Dictionary<int, Entity> Entities = new Dictionary<int, Entity>();

	public readonly int Priority;

	public TickEntityGroup(int priority)
	{
		Priority = priority;
	}
}
