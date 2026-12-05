using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseSlideTrackMove : ICloseSplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseSlideTrackMove Instance;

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

	public static ICloseSlideTrackMove Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseSlideTrackMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseSlideTrackMove
		{
			Instance = instance.Value
		};
	}
}
