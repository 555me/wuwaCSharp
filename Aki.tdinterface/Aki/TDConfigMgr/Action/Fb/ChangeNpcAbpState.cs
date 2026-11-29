using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeNpcAbpState : ActionParams
{
	private IChangeNpcAbpState Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual string AbpState => Instance.AbpState;

	public static ChangeNpcAbpState Create(IChangeNpcAbpState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeNpcAbpState
		{
			Instance = instance.Value
		};
	}
}
