using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICloseAirPassageMove : ICloseSplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICloseAirPassageMove Instance;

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

	public static ICloseAirPassageMove Create(Aki.UniverseEditor.Interface.Fbs.Action.ICloseAirPassageMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICloseAirPassageMove
		{
			Instance = instance.Value
		};
	}
}
