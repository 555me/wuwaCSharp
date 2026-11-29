using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowTeam : ITeamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowTeam Instance;

	public override ETeamType Type => (ETeamType)Instance.Type;

	public static IFlowTeam Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowTeam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowTeam
		{
			Instance = instance.Value
		};
	}
}
