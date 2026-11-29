namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTrialActivitiesT
{
	public EShowUiType Type { get; set; }

	public IRoleTrialActivitiesT()
	{
		Type = EShowUiType.All;
	}
}
