namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITargetGearGroupSuccessContdionT
{
	public ETargetGearGroupSuccessCondition Type { get; set; }

	public ITargetGearGroupSuccessContdionT()
	{
		Type = ETargetGearGroupSuccessCondition.SameSpecificState;
	}
}
