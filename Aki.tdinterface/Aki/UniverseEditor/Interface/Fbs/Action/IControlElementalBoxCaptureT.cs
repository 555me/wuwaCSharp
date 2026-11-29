namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlElementalBoxCaptureT
{
	public EControlElementalBoxType Type { get; set; }

	public string CaptureCompleteSeq { get; set; }

	public IControlElementalBoxCaptureT()
	{
		Type = EControlElementalBoxType.Capture;
		CaptureCompleteSeq = null;
	}
}
