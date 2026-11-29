using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleOperationBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleOperationBase Instance;

	public virtual ESceneUiSubtitleOperationType Type => (ESceneUiSubtitleOperationType)Instance.Type;

	public static ISceneUiSubtitleOperationBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleOperationBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleOperationBase
		{
			Instance = instance.Value
		};
	}
}
