using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPositionDrivenMoveDriveMode : ISplineMoveDriveMode
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPositionDrivenMoveDriveMode Instance;

	public override ESplineMoveDriveMode Type => (ESplineMoveDriveMode)Instance.Type;

	public virtual bool? IsFixedPitch
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsFixedPitch;
		}
	}

	public static IPositionDrivenMoveDriveMode Create(Aki.UniverseEditor.Interface.Fbs.Action.IPositionDrivenMoveDriveMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPositionDrivenMoveDriveMode
		{
			Instance = instance.Value
		};
	}
}
