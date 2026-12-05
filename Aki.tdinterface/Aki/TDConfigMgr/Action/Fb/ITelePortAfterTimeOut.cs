using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITelePortAfterTimeOut : ITeammateTeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITelePortAfterTimeOut Instance;

	public override ETeammateTeleportType Type => (ETeammateTeleportType)Instance.Type;

	public virtual int TimeOut => Instance.TimeOut;

	public static ITelePortAfterTimeOut Create(Aki.UniverseEditor.Interface.Fbs.Action.ITelePortAfterTimeOut? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITelePortAfterTimeOut
		{
			Instance = instance.Value
		};
	}
}
