using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISeasonLoopConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISeasonLoopConfig Instance;

	public virtual float HoldTime => Instance.HoldTime;

	public virtual float SwitchTime => Instance.SwitchTime;

	public static ISeasonLoopConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISeasonLoopConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISeasonLoopConfig
		{
			Instance = instance.Value
		};
	}
}
