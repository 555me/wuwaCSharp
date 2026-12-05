using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtActionInfoT
{
	public int TaskId { get; set; }

	public IActionInfoT Action { get; set; }

	public ICommonBtActionInfoT()
	{
		TaskId = 0;
		Action = null;
	}
}
