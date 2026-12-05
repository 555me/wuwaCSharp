namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRangeConstraintT
{
	public ERangeConstraint Type { get; set; }

	public IRangeConstraintT()
	{
		Type = ERangeConstraint.SearchSpawnMonsterPoint;
	}
}
