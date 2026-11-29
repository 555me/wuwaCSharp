using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleTextBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleTextBase Instance;

	public virtual ESceneUiSubtitleTextType Type => (ESceneUiSubtitleTextType)Instance.Type;

	public static ISceneUiSubtitleTextBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleTextBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleTextBase
		{
			Instance = instance.Value
		};
	}
}
