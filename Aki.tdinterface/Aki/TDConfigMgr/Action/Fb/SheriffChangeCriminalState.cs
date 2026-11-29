using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SheriffChangeCriminalState : ActionParams
{
	private ISheriffChangeCriminalState Instance;

	public virtual int CriminalId => Instance.CriminalId;

	public virtual ESheriffCriminalState CriminalState => (ESheriffCriminalState)Instance.CriminalState;

	public static SheriffChangeCriminalState Create(ISheriffChangeCriminalState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SheriffChangeCriminalState
		{
			Instance = instance.Value
		};
	}
}
