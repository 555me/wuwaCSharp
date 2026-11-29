using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAirPassageMoveLimit
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAirPassageMoveLimit Instance;

	public virtual float DirectionAngleLimit => Instance.DirectionAngleLimit;

	public virtual float EdgeLimitCurveFactor => Instance.EdgeLimitCurveFactor;

	public static IAirPassageMoveLimit Create(Aki.UniverseEditor.Interface.Fbs.Action.IAirPassageMoveLimit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirPassageMoveLimit
		{
			Instance = instance.Value
		};
	}
}
