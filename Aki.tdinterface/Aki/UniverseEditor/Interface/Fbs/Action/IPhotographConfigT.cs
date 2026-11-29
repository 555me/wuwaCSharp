using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhotographConfigT
{
	public List<int> PhotoTargets { get; set; }

	public IPhotographPlayerPerformT PlayerPerform { get; set; }

	public IPhotographCameraParamsT CameraParams { get; set; }

	public byte NullMask { get; set; }

	public IPhotographConfigT()
	{
		PhotoTargets = null;
		PlayerPerform = null;
		CameraParams = null;
		NullMask = 0;
	}
}
