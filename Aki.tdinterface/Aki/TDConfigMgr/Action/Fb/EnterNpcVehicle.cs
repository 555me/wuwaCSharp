using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnterNpcVehicle : ActionParams
{
	private IEnterNpcVehicle Instance;

	public virtual int Target => Instance.Target;

	public virtual int Seat => Instance.Seat;

	public static EnterNpcVehicle Create(IEnterNpcVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnterNpcVehicle
		{
			Instance = instance.Value
		};
	}
}
