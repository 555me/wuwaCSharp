using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityTrackControlPointT
{
	public string State { get; set; }

	public IConditionGroupT LeftCondition { get; set; }

	public IConditionGroupT RightCondition { get; set; }

	public IEntityTrackControlPointT()
	{
		State = null;
		LeftCondition = null;
		RightCondition = null;
	}
}
