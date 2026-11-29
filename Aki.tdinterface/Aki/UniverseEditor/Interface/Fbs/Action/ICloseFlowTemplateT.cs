namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseFlowTemplateT
{
	public bool IsResetPosition { get; set; }

	public IEndStateT EndState { get; set; }

	public bool ExitFilmAspectRatio { get; set; }

	public byte NullMask { get; set; }

	public ICloseFlowTemplateT()
	{
		IsResetPosition = false;
		EndState = null;
		ExitFilmAspectRatio = false;
		NullMask = 0;
	}
}
