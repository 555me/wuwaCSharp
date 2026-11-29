namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleSkinTrialActivitiesT
{
	public EShowUiType Type { get; set; }

	public IRoleSkinTrialActivitiesT()
	{
		Type = EShowUiType.All;
	}
}
