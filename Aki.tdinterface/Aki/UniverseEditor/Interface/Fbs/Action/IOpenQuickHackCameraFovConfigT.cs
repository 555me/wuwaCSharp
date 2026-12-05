namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenQuickHackCameraFovConfigT
{
	public int DefaultValue { get; set; }

	public int Min { get; set; }

	public int Max { get; set; }

	public IOpenQuickHackCameraFovConfigT()
	{
		DefaultValue = 0;
		Min = 0;
		Max = 0;
	}
}
