using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkBackgroundClean : ITalkBackground
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundClean Instance;

	public override ETalkBackgroundType Type => (ETalkBackgroundType)Instance.Type;

	public static ITalkBackgroundClean Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundClean? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkBackgroundClean
		{
			Instance = instance.Value
		};
	}
}
