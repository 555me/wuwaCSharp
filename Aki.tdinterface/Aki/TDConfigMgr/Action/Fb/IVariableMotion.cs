using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVariableMotion : ISceneItemMoveMotionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVariableMotion Instance;

	public override EMoveMotion Type => (EMoveMotion)Instance.Type;

	public virtual float Acceleration => Instance.Acceleration;

	public virtual float MaxSpeed => Instance.MaxSpeed;

	public static IVariableMotion Create(Aki.UniverseEditor.Interface.Fbs.Action.IVariableMotion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVariableMotion
		{
			Instance = instance.Value
		};
	}
}
