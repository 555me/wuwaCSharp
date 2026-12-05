using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelStopScreenEffectPersistent : IVisualNovelStopScreenEffectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelStopScreenEffectPersistent Instance;

	public override EVisualNovelStopScreenEffectType Type => (EVisualNovelStopScreenEffectType)Instance.Type;

	public virtual string PersistentEffectPath => Instance.PersistentEffectPath;

	public static IVisualNovelStopScreenEffectPersistent Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelStopScreenEffectPersistent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelStopScreenEffectPersistent
		{
			Instance = instance.Value
		};
	}
}
