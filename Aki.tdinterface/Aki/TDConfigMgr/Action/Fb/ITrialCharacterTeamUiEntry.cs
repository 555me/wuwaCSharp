using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrialCharacterTeamUiEntry
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrialCharacterTeamUiEntry Instance;

	public virtual int TrialRoleId => Instance.TrialRoleId;

	public static ITrialCharacterTeamUiEntry Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrialCharacterTeamUiEntry? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrialCharacterTeamUiEntry
		{
			Instance = instance.Value
		};
	}
}
