namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbEventDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbEventDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
