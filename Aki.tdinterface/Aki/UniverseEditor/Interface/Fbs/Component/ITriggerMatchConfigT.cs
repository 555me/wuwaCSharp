namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITriggerMatchConfigT
{
	public TEntityMatchUnion EntityMatch { get; set; }

	public int EntityMatchCount { get; set; }

	public byte NullMask { get; set; }

	public ITriggerMatchConfigT()
	{
		EntityMatch = null;
		EntityMatchCount = 0;
		NullMask = 0;
	}
}
