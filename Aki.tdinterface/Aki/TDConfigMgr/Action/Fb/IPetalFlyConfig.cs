using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPetalFlyConfig : ISportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPetalFlyConfig Instance;

	public override ESportStateType Type => (ESportStateType)Instance.Type;

	public static IPetalFlyConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPetalFlyConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPetalFlyConfig
		{
			Instance = instance.Value
		};
	}
}
