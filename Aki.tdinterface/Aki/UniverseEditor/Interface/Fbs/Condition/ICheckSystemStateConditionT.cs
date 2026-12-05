namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSystemStateConditionT
{
	public ECondition Type { get; set; }

	public TCheckSystemStateUnion Config { get; set; }

	public ICheckSystemStateConditionT()
	{
		Type = ECondition.CompareVar;
		Config = null;
	}
}
