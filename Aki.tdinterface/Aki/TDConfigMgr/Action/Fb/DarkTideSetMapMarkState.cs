using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideSetMapMarkState : ActionParams
{
	private IDarkTideSetMapMarkState Instance;

	public virtual int MapMarkId => Instance.MapMarkId;

	public virtual EDarkTideMapMarkStateType StateType => (EDarkTideMapMarkStateType)Instance.StateType;

	public static DarkTideSetMapMarkState Create(IDarkTideSetMapMarkState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideSetMapMarkState
		{
			Instance = instance.Value
		};
	}
}
