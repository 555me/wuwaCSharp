using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhotoTimeConditionT
{
	public IHourToHourT TimeRange { get; set; }

	public ECompare Compare { get; set; }

	public string TidDescription { get; set; }

	public ITakePhotoTimeConditionT()
	{
		TimeRange = null;
		Compare = ECompare.Eq;
		TidDescription = null;
	}
}
