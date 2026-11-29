using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillRagDollCrushingRock : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillRagDollCrushingRock Instance;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public static IExploreSkillRagDollCrushingRock Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillRagDollCrushingRock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillRagDollCrushingRock
		{
			Instance = instance.Value
		};
	}
}
