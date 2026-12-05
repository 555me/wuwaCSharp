using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISplineMoveTargetType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveTargetType Instance;

	public virtual ESplineMoveTargetType Type => (ESplineMoveTargetType)Instance.Type;

	public static ISplineMoveTargetType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveTargetType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISplineMoveTargetType
		{
			Instance = instance.Value
		};
	}
}
