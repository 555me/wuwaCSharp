using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITwoDimensionTransformT
{
	public IVector2T Position { get; set; }

	public float Rotation { get; set; }

	public ITwoDimensionTransformT()
	{
		Position = null;
		Rotation = 0f;
	}
}
