using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFixTeleControllerResetPos : ActionParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFixTeleControllerResetPos Instance;

	public virtual int PositionEntityId => Instance.PositionEntityId;

	public static IFixTeleControllerResetPos Create(Aki.UniverseEditor.Interface.Fbs.Action.IFixTeleControllerResetPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixTeleControllerResetPos
		{
			Instance = instance.Value
		};
	}
}
