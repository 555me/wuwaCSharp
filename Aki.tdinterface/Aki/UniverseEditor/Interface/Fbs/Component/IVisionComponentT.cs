namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVisionComponentT
{
	public bool Disabled { get; set; }

	public int VisionId { get; set; }

	public byte NullMask { get; set; }

	public IVisionComponentT()
	{
		Disabled = false;
		VisionId = 0;
		NullMask = 0;
	}
}
