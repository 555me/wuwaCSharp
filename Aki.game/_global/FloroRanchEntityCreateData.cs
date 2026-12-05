using System;
using System.Collections.Generic;

public class FloroRanchEntityCreateData
{
	public EFloroRanchEntityType EntityType;

	public List<(Type ComponentType, Func<FloroRanchEntityComponentBase> Ctor)> Components;

	public FloroRanchEntityCreateData(EFloroRanchEntityType entityType, List<(Type ComponentType, Func<FloroRanchEntityComponentBase> Ctor)> components)
	{
		EntityType = entityType;
		Components = components;
	}
}
