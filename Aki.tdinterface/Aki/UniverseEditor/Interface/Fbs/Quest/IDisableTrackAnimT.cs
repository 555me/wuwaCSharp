using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDisableTrackAnimT
{
	public IConditionGroupT Condition { get; set; }

	public IDisableTrackAnimT()
	{
		Condition = null;
	}
}
