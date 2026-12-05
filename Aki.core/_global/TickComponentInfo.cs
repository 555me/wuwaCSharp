public class TickComponentInfo
{
	public readonly EntityComponent Component;

	public readonly int Index;

	public readonly int Priority;

	public TickComponentInfo(EntityComponent component, int index, int priority)
	{
		Component = component;
		Index = index;
		Priority = priority;
	}
}
