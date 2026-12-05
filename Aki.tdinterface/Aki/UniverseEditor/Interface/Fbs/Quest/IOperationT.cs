namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IOperationT
{
	public EOperation Type { get; set; }

	public IOperationT()
	{
		Type = EOperation.DisableHLOD;
	}
}
