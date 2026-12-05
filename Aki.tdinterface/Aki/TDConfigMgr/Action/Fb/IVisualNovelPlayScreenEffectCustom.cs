using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPlayScreenEffectCustom : IVisualNovelPlayScreenEffectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectCustom Instance;

	public override EVisualNovelScreenEffectType Type => (EVisualNovelScreenEffectType)Instance.Type;

	public virtual EVisualNovelScreenEffectCustomType CustomType => (EVisualNovelScreenEffectCustomType)Instance.CustomType;

	public static IVisualNovelPlayScreenEffectCustom Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPlayScreenEffectCustom? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectCustom
		{
			Instance = instance.Value
		};
	}
}
