using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleTextKey : ISceneUiSubtitleTextBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleTextKey Instance;

	public override ESceneUiSubtitleTextType Type => (ESceneUiSubtitleTextType)Instance.Type;

	public virtual string TextKey => Instance.TextKey;

	public static ISceneUiSubtitleTextKey Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleTextKey? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleTextKey
		{
			Instance = instance.Value
		};
	}
}
