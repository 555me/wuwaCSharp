namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionConditionSolarSchoolT
{
	public ETalkOptionConditionSystem Type { get; set; }

	public int ConditionGroupId { get; set; }

	public ITalkOptionConditionSolarSchoolT()
	{
		Type = ETalkOptionConditionSystem.SolarSchool;
		ConditionGroupId = 0;
	}
}
