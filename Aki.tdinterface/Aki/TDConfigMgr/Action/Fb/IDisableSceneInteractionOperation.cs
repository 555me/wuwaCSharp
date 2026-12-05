using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableSceneInteractionOperation : ISceneInteractionOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableSceneInteractionOperation Instance;

	public override ESceneInteractionOperationType Type => (ESceneInteractionOperationType)Instance.Type;

	public static IDisableSceneInteractionOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableSceneInteractionOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableSceneInteractionOperation
		{
			Instance = instance.Value
		};
	}
}
