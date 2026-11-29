using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPhotographTargetRolesOnScene : IPhotographTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographTargetRolesOnScene Instance;

	public override EPhotographTargetType Type => (EPhotographTargetType)Instance.Type;

	public static IPhotographTargetRolesOnScene Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographTargetRolesOnScene? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographTargetRolesOnScene
		{
			Instance = instance.Value
		};
	}
}
