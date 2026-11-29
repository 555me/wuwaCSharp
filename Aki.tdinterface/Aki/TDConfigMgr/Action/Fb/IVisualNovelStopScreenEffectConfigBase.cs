using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelStopScreenEffectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelStopScreenEffectConfigBase Instance;

	public virtual EVisualNovelStopScreenEffectType Type => (EVisualNovelStopScreenEffectType)Instance.Type;

	public static IVisualNovelStopScreenEffectConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelStopScreenEffectConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelStopScreenEffectConfigBase
		{
			Instance = instance.Value
		};
	}
}
