using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrialCharacterTeamUiOperationBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrialCharacterTeamUiOperationBase Instance;

	public virtual ETrialCharacterTeamUiOperation Type => (ETrialCharacterTeamUiOperation)Instance.Type;

	public static ITrialCharacterTeamUiOperationBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrialCharacterTeamUiOperationBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrialCharacterTeamUiOperationBase
		{
			Instance = instance.Value
		};
	}
}
