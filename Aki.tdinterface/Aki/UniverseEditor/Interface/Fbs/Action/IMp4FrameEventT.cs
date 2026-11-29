using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMp4FrameEventT
{
	public float Second { get; set; }

	public List<IActionInfoT> EventActions { get; set; }

	public IMp4FrameEventT()
	{
		Second = 0f;
		EventActions = null;
	}
}
