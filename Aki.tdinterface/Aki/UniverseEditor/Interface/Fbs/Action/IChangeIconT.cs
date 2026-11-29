using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeIconT
{
	public int Icon { get; set; }

	public bool ChangeWhenSelectedInCurrentTalk { get; set; }

	public IConditionGroupT ChangeWhenMatchConditions { get; set; }

	public byte NullMask { get; set; }

	public IChangeIconT()
	{
		Icon = 0;
		ChangeWhenSelectedInCurrentTalk = false;
		ChangeWhenMatchConditions = null;
		NullMask = 0;
	}
}
