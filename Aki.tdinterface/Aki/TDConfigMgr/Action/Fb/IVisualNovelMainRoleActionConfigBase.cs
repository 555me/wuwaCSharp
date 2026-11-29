using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelMainRoleActionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelMainRoleActionConfigBase Instance;

	public virtual EVisualNovelSubType Type => (EVisualNovelSubType)Instance.Type;

	public static IVisualNovelMainRoleActionConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelMainRoleActionConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelMainRoleActionConfigBase
		{
			Instance = instance.Value
		};
	}
}
