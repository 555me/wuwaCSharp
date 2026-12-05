namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBasePos2T
{
	public EPos2 Type { get; set; }

	public IBasePos2T()
	{
		Type = EPos2.Player;
	}
}
