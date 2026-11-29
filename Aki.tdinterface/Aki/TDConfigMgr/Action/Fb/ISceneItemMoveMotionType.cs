using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneItemMoveMotionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneItemMoveMotionType Instance;

	public virtual EMoveMotion Type => (EMoveMotion)Instance.Type;

	public static ISceneItemMoveMotionType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneItemMoveMotionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemMoveMotionType
		{
			Instance = instance.Value
		};
	}
}
