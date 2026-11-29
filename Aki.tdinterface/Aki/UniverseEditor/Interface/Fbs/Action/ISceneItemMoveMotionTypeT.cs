namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneItemMoveMotionTypeT
{
	public EMoveMotion Type { get; set; }

	public ISceneItemMoveMotionTypeT()
	{
		Type = EMoveMotion.UniformMotion;
	}
}
