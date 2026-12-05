namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookFetchMoveModeBaseT
{
	public EHookFetchMoveMode Type { get; set; }

	public IHookFetchMoveModeBaseT()
	{
		Type = EHookFetchMoveMode.Uniform;
	}
}
