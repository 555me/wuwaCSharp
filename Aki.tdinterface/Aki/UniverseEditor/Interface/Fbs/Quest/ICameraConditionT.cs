using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICameraConditionT
{
	public string TidTip { get; set; }

	public IConditionGroupT Condition { get; set; }

	public ICameraConditionT()
	{
		TidTip = null;
		Condition = null;
	}
}
