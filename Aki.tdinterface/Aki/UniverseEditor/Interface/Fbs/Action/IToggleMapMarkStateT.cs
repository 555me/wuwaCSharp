namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleMapMarkStateT
{
	public EMapMarkState Type { get; set; }

	public IToggleMapMarkStateT()
	{
		Type = EMapMarkState.Show;
	}
}
