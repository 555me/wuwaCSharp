namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableMapMarkT
{
	public EMapMarkState Type { get; set; }

	public int MarkId { get; set; }

	public IDisableMapMarkT()
	{
		Type = EMapMarkState.Show;
		MarkId = 0;
	}
}
