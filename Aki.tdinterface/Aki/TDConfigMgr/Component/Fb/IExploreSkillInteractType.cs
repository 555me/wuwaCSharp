using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillInteractType Instance;

	public virtual EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public static IExploreSkillInteractType Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillInteractType
		{
			Instance = instance.Value
		};
	}
}
