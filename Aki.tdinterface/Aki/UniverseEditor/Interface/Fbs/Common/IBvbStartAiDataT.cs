namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbStartAiDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbStartAiDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
