namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckVehicleConditionT
{
	public ECondition Type { get; set; }

	public TVehicleConditionUnion Condition { get; set; }

	public ICheckVehicleConditionT()
	{
		Type = ECondition.CompareVar;
		Condition = null;
	}
}
