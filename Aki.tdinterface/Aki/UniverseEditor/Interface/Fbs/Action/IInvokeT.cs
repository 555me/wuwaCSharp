namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInvokeT
{
	public int Who { get; set; }

	public IActionInfoT ActionInfo { get; set; }

	public IInvokeT()
	{
		Who = 0;
		ActionInfo = null;
	}
}
