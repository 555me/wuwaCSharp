using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPhotographTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographTarget Instance;

	public virtual EPhotographTargetType Type => (EPhotographTargetType)Instance.Type;

	public static IPhotographTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographTarget
		{
			Instance = instance.Value
		};
	}
}
