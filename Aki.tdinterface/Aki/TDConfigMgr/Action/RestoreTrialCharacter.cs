using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RestoreTrialCharacter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RestoreTrialCharacter? FbInstance;

	public static RestoreTrialCharacter Create(Aki.TDConfigMgr.Action.Fb.RestoreTrialCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RestoreTrialCharacter
		{
			FbInstance = instance
		};
	}
}
