using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeFightTeam : ActionParams
{
	private IChangeFightTeam Instance;

	public virtual int? TeamIndex
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TeamIndex;
		}
	}

	public static ChangeFightTeam Create(IChangeFightTeam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeFightTeam
		{
			Instance = instance.Value
		};
	}
}
