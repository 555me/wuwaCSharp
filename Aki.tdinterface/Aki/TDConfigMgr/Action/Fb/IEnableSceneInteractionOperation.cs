using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableSceneInteractionOperation : ISceneInteractionOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableSceneInteractionOperation Instance;

	public override ESceneInteractionOperationType Type => (ESceneInteractionOperationType)Instance.Type;

	public static IEnableSceneInteractionOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableSceneInteractionOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableSceneInteractionOperation
		{
			Instance = instance.Value
		};
	}
}
