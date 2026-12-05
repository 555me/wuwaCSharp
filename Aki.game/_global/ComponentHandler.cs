using System;

public class ComponentHandler : IHandler
{
	public Type? Component;

	public EHandlerType Type => EHandlerType.Component;

	public bool? IsSync { get; set; }

	public bool? IsCache { get; set; }
}
