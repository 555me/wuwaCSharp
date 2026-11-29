using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseMotorcycleTrackMove : ICloseSplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseMotorcycleTrackMove Instance;

	public override ESplineMovePattern Type => (ESplineMovePattern)Instance.Type;

	public override float? GravitySwitchAngularVelocity
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.GravitySwitchAngularVelocity;
		}
	}

	public static ICloseMotorcycleTrackMove Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseMotorcycleTrackMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseMotorcycleTrackMove
		{
			Instance = instance.Value
		};
	}
}
