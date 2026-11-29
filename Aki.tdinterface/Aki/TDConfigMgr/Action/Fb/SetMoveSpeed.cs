using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetMoveSpeed : ActionParams
{
	private ISetMoveSpeed Instance;

	public virtual float Speed => Instance.Speed;

	public static SetMoveSpeed Create(ISetMoveSpeed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetMoveSpeed
		{
			Instance = instance.Value
		};
	}
}
