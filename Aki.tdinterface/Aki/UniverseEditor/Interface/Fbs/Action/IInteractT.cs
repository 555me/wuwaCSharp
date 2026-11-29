namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractT
{
	public int Who { get; set; }

	public string Param { get; set; }

	public IInteractT()
	{
		Who = 0;
		Param = null;
	}
}
