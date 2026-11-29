namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideMapMarkT
{
	public EMapMarkState Type { get; set; }

	public int MarkId { get; set; }

	public IHideMapMarkT()
	{
		Type = EMapMarkState.Show;
		MarkId = 0;
	}
}
