using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenQuickHackSystemT
{
	public int DeviceId { get; set; }

	public List<int> Entities { get; set; }

	public IOpenQuickHackCameraConfigT CameraConfig { get; set; }

	public byte NullMask { get; set; }

	public IOpenQuickHackSystemT()
	{
		DeviceId = 0;
		Entities = null;
		CameraConfig = null;
		NullMask = 0;
	}
}
