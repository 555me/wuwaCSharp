using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SheriffChangeCriminalIdentity : ActionParams
{
	private ISheriffChangeCriminalIdentity Instance;

	public virtual int CriminalId => Instance.CriminalId;

	public virtual int IdentityId => Instance.IdentityId;

	public static SheriffChangeCriminalIdentity Create(ISheriffChangeCriminalIdentity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SheriffChangeCriminalIdentity
		{
			Instance = instance.Value
		};
	}
}
