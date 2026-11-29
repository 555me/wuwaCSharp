using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPlayScreenEffectOneShot : IVisualNovelPlayScreenEffectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectOneShot Instance;

	public override EVisualNovelScreenEffectType Type => (EVisualNovelScreenEffectType)Instance.Type;

	public virtual string OneShotEffectPath => Instance.OneShotEffectPath;

	public static IVisualNovelPlayScreenEffectOneShot Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectOneShot? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectOneShot
		{
			Instance = instance.Value
		};
	}
}
