namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrapDefensePlayerOperationConstraintT
{
	public TTrapDefensePlayerOperationTypeUnion DisableOperation { get; set; }

	public bool IsConstrained { get; set; }

	public string TidPromptTxt { get; set; }

	public ITrapDefensePlayerOperationConstraintT()
	{
		DisableOperation = null;
		IsConstrained = false;
		TidPromptTxt = null;
	}
}
