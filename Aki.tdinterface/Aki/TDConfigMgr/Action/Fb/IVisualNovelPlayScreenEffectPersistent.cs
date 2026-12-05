using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPlayScreenEffectPersistent : IVisualNovelPlayScreenEffectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectPersistent Instance;

	public override EVisualNovelScreenEffectType Type => (EVisualNovelScreenEffectType)Instance.Type;

	public virtual string PersistentEffectPath => Instance.PersistentEffectPath;

	public static IVisualNovelPlayScreenEffectPersistent Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectPersistent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectPersistent
		{
			Instance = instance.Value
		};
	}
}
