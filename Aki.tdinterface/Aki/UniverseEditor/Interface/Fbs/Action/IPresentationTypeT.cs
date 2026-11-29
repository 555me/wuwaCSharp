namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPresentationTypeT
{
	public EResetPresentationType Type { get; set; }

	public IPresentationTypeT()
	{
		Type = EResetPresentationType.Failure;
	}
}
