using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillLonelyDollPollutant : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillLonelyDollPollutant Instance;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public static IExploreSkillLonelyDollPollutant Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillLonelyDollPollutant? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillLonelyDollPollutant
		{
			Instance = instance.Value
		};
	}
}
