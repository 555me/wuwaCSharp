namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPlayerPosWithPresentationT
{
	public IResetPresentationFailureT Presentation { get; set; }

	public TResetPosTypeUnion ResetPosConfig { get; set; }

	public bool NeedWaitResetPos { get; set; }

	public byte NullMask { get; set; }

	public IResetPlayerPosWithPresentationT()
	{
		Presentation = null;
		ResetPosConfig = null;
		NeedWaitResetPos = false;
		NullMask = 0;
	}
}
