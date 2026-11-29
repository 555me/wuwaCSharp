namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckElementalWaterBoxStagnationSeqT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public string StartMark { get; set; }

	public string EndMark { get; set; }

	public ICheckElementalWaterBoxStagnationSeqT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
		StartMark = null;
		EndMark = null;
	}
}
