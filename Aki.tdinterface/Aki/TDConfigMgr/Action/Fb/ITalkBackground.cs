using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkBackground
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackground Instance;

	public virtual ETalkBackgroundType Type => (ETalkBackgroundType)Instance.Type;

	public static ITalkBackground Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackground? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkBackground
		{
			Instance = instance.Value
		};
	}
}
