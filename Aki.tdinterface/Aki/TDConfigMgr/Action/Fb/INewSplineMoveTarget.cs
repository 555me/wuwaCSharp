using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INewSplineMoveTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INewSplineMoveTarget Instance;

	public virtual ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public static INewSplineMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.INewSplineMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INewSplineMoveTarget
		{
			Instance = instance.Value
		};
	}
}
