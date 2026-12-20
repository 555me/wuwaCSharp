using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchTrialCharacterTeamUiEntry : ITrialCharacterTeamUiEntry
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchTrialCharacterTeamUiEntry Instance;

	public override int TrialRoleId => Instance.TrialRoleId;

	public virtual int TrialRoleHeadId => Instance.TrialRoleHeadId;

	public static ISwitchTrialCharacterTeamUiEntry Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchTrialCharacterTeamUiEntry? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchTrialCharacterTeamUiEntry
		{
			Instance = instance.Value
		};
	}
}
