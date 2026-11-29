using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeTeamPosition : ActionParams
{
	private IChangeTeamPosition Instance;

	private Aki.TDConfigMgr.Action.ITeamType _TeamTypeCache;

	private bool _TeamTypeInited;

	public virtual int PositionId => Instance.PositionId;

	public virtual Aki.TDConfigMgr.Action.ITeamType TeamType
	{
		get
		{
			if (_TeamTypeInited)
			{
				return _TeamTypeCache;
			}
			_TeamTypeInited = true;
			_TeamTypeCache = ActionReadHelper.ReadChangeTeamPosition_TeamType(Instance);
			return _TeamTypeCache;
		}
	}

	public static ChangeTeamPosition Create(IChangeTeamPosition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeTeamPosition
		{
			Instance = instance.Value
		};
	}
}
