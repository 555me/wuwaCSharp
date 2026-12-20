using System;

public class FloroRanchEntityCreateData(EFloroRanchEntityType entityType, (Type ComponentType, Func<FloroRanchEntityComponentBase> Ctor)[] components)
{
	public EFloroRanchEntityType EntityType = entityType;

	public (Type ComponentType, Func<FloroRanchEntityComponentBase> Ctor)[] Components = components;
}
