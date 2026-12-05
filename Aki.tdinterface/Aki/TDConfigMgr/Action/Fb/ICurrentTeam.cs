using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICurrentTeam : ITeamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICurrentTeam Instance;

	public override ETeamType Type => (ETeamType)Instance.Type;

	public static ICurrentTeam Create(Aki.UniverseEditor.Interface.Fbs.Action.ICurrentTeam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICurrentTeam
		{
			Instance = instance.Value
		};
	}
}
