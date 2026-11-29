using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerNewSplineMoveTarget : INewSplineMoveTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerNewSplineMoveTarget Instance;

	public override ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public static IPlayerNewSplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerNewSplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerNewSplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
