using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcNewSplineStopTarget : INewSplineStopTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcNewSplineStopTarget Instance;

	public override ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public virtual int NpcId => Instance.NpcId;

	public static INpcNewSplineStopTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcNewSplineStopTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcNewSplineStopTarget
		{
			Instance = instance.Value
		};
	}
}
