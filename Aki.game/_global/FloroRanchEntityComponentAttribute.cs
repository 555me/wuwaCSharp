using System;

[AttributeUsage(AttributeTargets.Class)]
public class FloroRanchEntityComponentAttribute : Attribute
{
	public EFloroRanchEntityComponent Type { get; private set; }

	public FloroRanchEntityComponentAttribute(EFloroRanchEntityComponent type)
	{
		type = Type;
	}
}
