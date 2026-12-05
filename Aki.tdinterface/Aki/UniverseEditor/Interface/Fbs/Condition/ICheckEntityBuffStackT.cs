namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityBuffStackT
{
	public ECondition Type { get; set; }

	public IMonsterBuffContainerT Target { get; set; }

	public long BuffId { get; set; }

	public ECompare Compare { get; set; }

	public int Stack { get; set; }

	public ICheckEntityBuffStackT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		BuffId = 0L;
		Compare = ECompare.Eq;
		Stack = 0;
	}
}
