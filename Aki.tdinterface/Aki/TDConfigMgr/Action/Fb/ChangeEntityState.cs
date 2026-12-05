using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeEntityState : ActionParams
{
	private IChangeEntityState Instance;

	public virtual EChangeEntityState Type => (EChangeEntityState)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ChangeEntityState Create(IChangeEntityState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeEntityState
		{
			Instance = instance.Value
		};
	}
}
