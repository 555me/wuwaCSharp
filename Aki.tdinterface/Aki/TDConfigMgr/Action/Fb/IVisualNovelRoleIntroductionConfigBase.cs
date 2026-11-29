using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelRoleIntroductionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelRoleIntroductionConfigBase Instance;

	public virtual EVisualNovelSubType Type => (EVisualNovelSubType)Instance.Type;

	public static IVisualNovelRoleIntroductionConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelRoleIntroductionConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelRoleIntroductionConfigBase
		{
			Instance = instance.Value
		};
	}
}
