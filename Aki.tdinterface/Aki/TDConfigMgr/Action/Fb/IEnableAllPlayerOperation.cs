using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableAllPlayerOperation : SetPlayerOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableAllPlayerOperation Instance;

	public override EPlayerOperationType Type => (EPlayerOperationType)Instance.Type;

	public virtual bool? IsUiFadeEffect
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsUiFadeEffect;
		}
	}

	public static IEnableAllPlayerOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableAllPlayerOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableAllPlayerOperation
		{
			Instance = instance.Value
		};
	}
}
