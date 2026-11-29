namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenModeConfigT
{
	public ESubScreenOperationType Type { get; set; }

	public ISubScreenModeConfigT()
	{
		Type = ESubScreenOperationType.Init;
	}
}
