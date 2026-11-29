namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbBurnBuffTimeUpDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbBurnBuffTimeUpDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
