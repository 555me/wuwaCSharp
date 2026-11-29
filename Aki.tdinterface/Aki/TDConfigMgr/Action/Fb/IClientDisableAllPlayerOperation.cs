using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientDisableAllPlayerOperation : ClientSetPlayerOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientDisableAllPlayerOperation Instance;

	public override EPlayerOperationType Type => (EPlayerOperationType)Instance.Type;

	public virtual EDisplayModeInPlayerOp? DisplayMode
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EDisplayModeInPlayerOp)Instance.DisplayMode;
		}
	}

	public static IClientDisableAllPlayerOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientDisableAllPlayerOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientDisableAllPlayerOperation
		{
			Instance = instance.Value
		};
	}
}
