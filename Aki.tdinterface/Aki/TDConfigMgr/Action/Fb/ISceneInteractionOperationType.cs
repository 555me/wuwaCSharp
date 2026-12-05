using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneInteractionOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneInteractionOperationType Instance;

	public virtual ESceneInteractionOperationType Type => (ESceneInteractionOperationType)Instance.Type;

	public static ISceneInteractionOperationType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneInteractionOperationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneInteractionOperationType
		{
			Instance = instance.Value
		};
	}
}
