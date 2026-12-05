using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableAllPlayerOperation : SetPlayerOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableAllPlayerOperation Instance;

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

	public virtual bool? IsUiFadeEffect
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsUiFadeEffect;
		}
	}

	public static IDisableAllPlayerOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableAllPlayerOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableAllPlayerOperation
		{
			Instance = instance.Value
		};
	}
}
