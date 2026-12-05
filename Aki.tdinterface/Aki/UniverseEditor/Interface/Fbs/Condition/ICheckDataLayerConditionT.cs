namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDataLayerConditionT
{
	public int DataLayerId { get; set; }

	public bool IsLoad { get; set; }

	public ECondition Type { get; set; }

	public ICheckDataLayerConditionT()
	{
		DataLayerId = 0;
		IsLoad = false;
		Type = ECondition.CompareVar;
	}
}
