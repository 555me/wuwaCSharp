using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDollComboCameraT
{
	public float Fov { get; set; }

	public List<IDollComboCameraConfigT> ComboCameras { get; set; }

	public IDollComboCameraT()
	{
		Fov = 0f;
		ComboCameras = null;
	}
}
