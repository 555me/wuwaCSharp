namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVisionCaptureComponentT
{
	public bool Disabled { get; set; }

	public int VisionCaptureId { get; set; }

	public int VisionCaptureProb { get; set; }

	public byte NullMask { get; set; }

	public IVisionCaptureComponentT()
	{
		Disabled = false;
		VisionCaptureId = 0;
		VisionCaptureProb = 0;
		NullMask = 0;
	}
}
