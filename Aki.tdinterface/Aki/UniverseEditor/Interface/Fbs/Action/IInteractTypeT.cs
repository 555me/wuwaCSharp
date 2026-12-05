namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractTypeT
{
	public EInteractOption Type { get; set; }

	public IInteractTypeT()
	{
		Type = EInteractOption.Flow;
	}
}
