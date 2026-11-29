using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelActivityActionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelActivityActionConfigBase Instance;

	public virtual EVisualNovelSubType Type => (EVisualNovelSubType)Instance.Type;

	public static IVisualNovelActivityActionConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelActivityActionConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelActivityActionConfigBase
		{
			Instance = instance.Value
		};
	}
}
