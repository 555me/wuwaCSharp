namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckGiantTotalProgressCanActivateNodeT
{
	public ECondition Type { get; set; }

	public bool HasActivateNode { get; set; }

	public ICheckGiantTotalProgressCanActivateNodeT()
	{
		Type = ECondition.CompareVar;
		HasActivateNode = false;
	}
}
