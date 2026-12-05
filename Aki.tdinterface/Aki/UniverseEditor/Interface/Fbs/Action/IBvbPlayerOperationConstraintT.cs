namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbPlayerOperationConstraintT
{
	public TBvbPlayerOperationTypeUnion EnableOperation { get; set; }

	public bool IsTheLast { get; set; }

	public string TidPromptTxt { get; set; }

	public byte NullMask { get; set; }

	public IBvbPlayerOperationConstraintT()
	{
		EnableOperation = null;
		IsTheLast = false;
		TidPromptTxt = null;
		NullMask = 0;
	}
}
