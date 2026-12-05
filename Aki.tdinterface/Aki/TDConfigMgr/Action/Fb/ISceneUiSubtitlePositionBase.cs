using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitlePositionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitlePositionBase Instance;

	public virtual ESceneUiSubtitlePositionType Type => (ESceneUiSubtitlePositionType)Instance.Type;

	public static ISceneUiSubtitlePositionBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitlePositionBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitlePositionBase
		{
			Instance = instance.Value
		};
	}
}
