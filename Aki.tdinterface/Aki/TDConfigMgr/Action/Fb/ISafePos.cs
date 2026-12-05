using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISafePos : ITeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISafePos Instance;

	public override ETeleportType Type => (ETeleportType)Instance.Type;

	public virtual int? FinalSafePosEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FinalSafePosEntityId;
		}
	}

	public static ISafePos Create(Aki.UniverseEditor.Interface.Fbs.Action.ISafePos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISafePos
		{
			Instance = instance.Value
		};
	}
}
