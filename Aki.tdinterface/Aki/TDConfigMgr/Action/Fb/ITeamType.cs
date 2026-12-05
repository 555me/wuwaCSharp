using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeamType Instance;

	public virtual ETeamType Type => (ETeamType)Instance.Type;

	public static ITeamType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeamType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeamType
		{
			Instance = instance.Value
		};
	}
}
