using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillRagDollDestroySolidRock : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillRagDollDestroySolidRock Instance;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public static IExploreSkillRagDollDestroySolidRock Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillRagDollDestroySolidRock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillRagDollDestroySolidRock
		{
			Instance = instance.Value
		};
	}
}
