using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelOptionGroupConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelOptionGroupConfigBase Instance;

	public virtual EVisualNovelOptionGroupType Type => (EVisualNovelOptionGroupType)Instance.Type;

	public static IVisualNovelOptionGroupConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelOptionGroupConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelOptionGroupConfigBase
		{
			Instance = instance.Value
		};
	}
}
