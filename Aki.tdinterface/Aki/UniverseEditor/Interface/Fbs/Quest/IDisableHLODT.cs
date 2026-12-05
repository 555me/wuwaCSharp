namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDisableHLODT
{
	public EOperation Type { get; set; }

	public bool IsDisable { get; set; }

	public IDisableHLODT()
	{
		Type = EOperation.DisableHLOD;
		IsDisable = false;
	}
}
