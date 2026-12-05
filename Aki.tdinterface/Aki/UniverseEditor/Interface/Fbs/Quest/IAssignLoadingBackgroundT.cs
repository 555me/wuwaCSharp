namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAssignLoadingBackgroundT
{
	public EOperation Type { get; set; }

	public string ImagePath { get; set; }

	public IAssignLoadingBackgroundT()
	{
		Type = EOperation.DisableHLOD;
		ImagePath = null;
	}
}
