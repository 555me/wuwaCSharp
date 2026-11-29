using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2TimeConditionT
{
	public IHourToHourT TimeRange { get; set; }

	public ECompare Compare { get; set; }

	public ITakePhoto2TimeConditionT()
	{
		TimeRange = null;
		Compare = ECompare.Eq;
	}
}
