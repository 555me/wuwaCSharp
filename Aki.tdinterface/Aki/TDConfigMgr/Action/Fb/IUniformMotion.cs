using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUniformMotion : ISceneItemMoveMotionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUniformMotion Instance;

	public override EMoveMotion Type => (EMoveMotion)Instance.Type;

	public virtual float Time => Instance.Time;

	public static IUniformMotion Create(Aki.UniverseEditor.Interface.Fbs.Action.IUniformMotion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUniformMotion
		{
			Instance = instance.Value
		};
	}
}
