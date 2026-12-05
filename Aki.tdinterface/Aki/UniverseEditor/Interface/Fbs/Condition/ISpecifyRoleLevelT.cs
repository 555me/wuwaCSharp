namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISpecifyRoleLevelT
{
	public ERoleLevelType Type { get; set; }

	public int Index { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public ISpecifyRoleLevelT()
	{
		Type = ERoleLevelType.SpecifyRole;
		Index = 0;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
