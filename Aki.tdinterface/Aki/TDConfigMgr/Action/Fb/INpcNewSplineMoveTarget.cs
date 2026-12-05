using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcNewSplineMoveTarget : INewSplineMoveTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcNewSplineMoveTarget Instance;

	public override ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public virtual int NpcId => Instance.NpcId;

	public static INpcNewSplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcNewSplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcNewSplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
