using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RestoreTrialCharacter : ActionParams
{
	private IRestoreTrialCharacter Instance;

	public static RestoreTrialCharacter Create(IRestoreTrialCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RestoreTrialCharacter
		{
			Instance = instance.Value
		};
	}
}
