namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAddTimeStateConditionT
{
	public IEntityStateConditionT Condition { get; set; }

	public int AddTime { get; set; }

	public IAddTimeStateConditionT()
	{
		Condition = null;
		AddTime = 0;
	}
}
