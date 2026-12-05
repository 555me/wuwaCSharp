using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPlayScreenEffectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectConfigBase Instance;

	public virtual EVisualNovelScreenEffectType Type => (EVisualNovelScreenEffectType)Instance.Type;

	public static IVisualNovelPlayScreenEffectConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectConfigBase
		{
			Instance = instance.Value
		};
	}
}
