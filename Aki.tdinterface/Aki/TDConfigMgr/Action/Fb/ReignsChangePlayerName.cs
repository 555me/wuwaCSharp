using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReignsChangePlayerName : ActionParams
{
	private IReignsChangePlayerName Instance;

	public virtual string PlayerNameId => Instance.PlayerNameId;

	public static ReignsChangePlayerName Create(IReignsChangePlayerName? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReignsChangePlayerName
		{
			Instance = instance.Value
		};
	}
}
