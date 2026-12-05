using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBattleTeam : ITeamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBattleTeam Instance;

	public override ETeamType Type => (ETeamType)Instance.Type;

	public static IBattleTeam Create(Aki.UniverseEditor.Interface.Fbs.Action.IBattleTeam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBattleTeam
		{
			Instance = instance.Value
		};
	}
}
