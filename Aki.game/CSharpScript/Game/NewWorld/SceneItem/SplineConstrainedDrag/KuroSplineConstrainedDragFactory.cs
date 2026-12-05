using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public class KuroSplineConstrainedDragFactory
{
	public static TsKuroSplineConstrainedDragImpl Create(IKuroSplineConstrainedDragParam param)
	{
		return new TsKuroSplineConstrainedDragImpl(param);
	}
}
