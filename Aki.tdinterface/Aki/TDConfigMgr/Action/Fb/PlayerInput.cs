using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayerInput : ActionParams
{
	private IPlayerInput Instance;

	public virtual EPlayerInputType Input => (EPlayerInputType)Instance.Input;

	public static PlayerInput Create(IPlayerInput? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayerInput
		{
			Instance = instance.Value
		};
	}
}
