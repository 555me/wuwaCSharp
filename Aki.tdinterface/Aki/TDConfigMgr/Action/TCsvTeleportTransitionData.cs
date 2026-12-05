using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TCsvTeleportTransitionData
{
	private Aki.TDConfigMgr.Action.Fb.TCsvTeleportTransitionData FbInstance;

	public virtual int Id => FbInstance.Id;

	public virtual ITeleportTransitionType Data => FbInstance.Data;

	public static TCsvTeleportTransitionData Create(Aki.TDConfigMgr.Action.Fb.TCsvTeleportTransitionData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TCsvTeleportTransitionData
		{
			FbInstance = instance
		};
	}
}
