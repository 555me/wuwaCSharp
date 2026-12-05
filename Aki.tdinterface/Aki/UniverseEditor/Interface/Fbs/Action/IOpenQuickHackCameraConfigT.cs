using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenQuickHackCameraConfigT
{
	public bool AutoOpenSystem { get; set; }

	public IVectorInfoT RelativePos { get; set; }

	public IOpenQuickHackCameraFovConfigT FovConfig { get; set; }

	public IAdjustFixedCameraRotateConfigT RotateConfig { get; set; }

	public byte NullMask { get; set; }

	public IOpenQuickHackCameraConfigT()
	{
		AutoOpenSystem = false;
		RelativePos = null;
		FovConfig = null;
		RotateConfig = null;
		NullMask = 0;
	}
}
