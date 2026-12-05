using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEnterScreenWeight : IExploreSkillSearchTargetCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEnterScreenWeight Instance;

	public override EExploreSkillSearchTargetCfg Type => (EExploreSkillSearchTargetCfg)Instance.Type;

	public virtual int Weight => Instance.Weight;

	public static IEnterScreenWeight Create(Aki.UniverseEditor.Interface.Fbs.Component.IEnterScreenWeight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterScreenWeight
		{
			Instance = instance.Value
		};
	}
}
