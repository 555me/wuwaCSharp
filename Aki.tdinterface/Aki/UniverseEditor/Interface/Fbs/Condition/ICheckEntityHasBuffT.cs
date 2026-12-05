namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityHasBuffT
{
	public ECondition Type { get; set; }

	public IMonsterBuffContainerT Target { get; set; }

	public long BuffId { get; set; }

	public bool HasBuff { get; set; }

	public ICheckEntityHasBuffT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		BuffId = 0L;
		HasBuff = false;
	}
}
