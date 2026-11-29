using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITimeScaledPhotographT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public ETimeScaledPhotographTip ViewFinderTip { get; set; }

	public IPhotographConditionT PhotographCondition { get; set; }

	public ICameraConditionT CameraCondition { get; set; }

	public ITimeScaledPhotographT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		ViewFinderTip = ETimeScaledPhotographTip.NoTip;
		PhotographCondition = null;
		CameraCondition = null;
	}
}
