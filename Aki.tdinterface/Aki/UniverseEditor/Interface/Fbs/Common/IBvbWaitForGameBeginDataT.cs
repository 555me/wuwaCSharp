namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbWaitForGameBeginDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbWaitForGameBeginDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
