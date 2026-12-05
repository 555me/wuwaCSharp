using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientChangeTeamPosition : ActionParams
{
	private IClientChangeTeamPosition Instance;

	public virtual int PositionId => Instance.PositionId;

	public static ClientChangeTeamPosition Create(IClientChangeTeamPosition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientChangeTeamPosition
		{
			Instance = instance.Value
		};
	}
}
