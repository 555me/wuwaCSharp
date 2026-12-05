using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ResetEntityPos : ActionParams
{
	private IResetEntityPos Instance;

	public virtual int EntityId => Instance.EntityId;

	public static ResetEntityPos Create(IResetEntityPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ResetEntityPos
		{
			Instance = instance.Value
		};
	}
}
