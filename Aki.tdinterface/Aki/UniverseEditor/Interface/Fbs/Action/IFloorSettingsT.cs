using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFloorSettingsT
{
	public string MeshPath { get; set; }

	public string MaterialPath { get; set; }

	public IVector2T Scale { get; set; }

	public float ShowTime { get; set; }

	public float DisappearTime { get; set; }

	public IFloorSettingsT()
	{
		MeshPath = null;
		MaterialPath = null;
		Scale = null;
		ShowTime = 0f;
		DisappearTime = 0f;
	}
}
