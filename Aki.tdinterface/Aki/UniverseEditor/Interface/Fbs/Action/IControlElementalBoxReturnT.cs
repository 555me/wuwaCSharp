namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlElementalBoxReturnT
{
	public EControlElementalBoxType Type { get; set; }

	public string ReturnBeforeMoveSeq { get; set; }

	public IControlElementalBoxReturnT()
	{
		Type = EControlElementalBoxType.Capture;
		ReturnBeforeMoveSeq = null;
	}
}
