using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemoveSceneUiSubtitle : ISceneUiSubtitleOperationBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemoveSceneUiSubtitle Instance;

	public override ESceneUiSubtitleOperationType Type => (ESceneUiSubtitleOperationType)Instance.Type;

	public virtual string Mark => Instance.Mark;

	public static IRemoveSceneUiSubtitle Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemoveSceneUiSubtitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemoveSceneUiSubtitle
		{
			Instance = instance.Value
		};
	}
}
