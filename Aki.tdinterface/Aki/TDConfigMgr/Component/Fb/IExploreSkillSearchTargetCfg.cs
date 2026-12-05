using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillSearchTargetCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillSearchTargetCfg Instance;

	public virtual EExploreSkillSearchTargetCfg Type => (EExploreSkillSearchTargetCfg)Instance.Type;

	public static IExploreSkillSearchTargetCfg Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillSearchTargetCfg? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillSearchTargetCfg
		{
			Instance = instance.Value
		};
	}
}
