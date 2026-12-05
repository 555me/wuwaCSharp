using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseRacingTrackMove : ICloseSplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseRacingTrackMove Instance;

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

	public static ICloseRacingTrackMove Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseRacingTrackMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseRacingTrackMove
		{
			Instance = instance.Value
		};
	}
}
