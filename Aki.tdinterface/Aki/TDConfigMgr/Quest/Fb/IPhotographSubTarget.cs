using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPhotographSubTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographSubTarget Instance;

	public virtual EPhotographSubTargetType Type => (EPhotographSubTargetType)Instance.Type;

	public static IPhotographSubTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographSubTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographSubTarget
		{
			Instance = instance.Value
		};
	}
}
