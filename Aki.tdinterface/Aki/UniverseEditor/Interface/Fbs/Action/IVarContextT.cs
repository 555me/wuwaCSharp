namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVarContextT
{
	public EVarContext Type { get; set; }

	public IVarContextT()
	{
		Type = EVarContext.None;
	}
}
