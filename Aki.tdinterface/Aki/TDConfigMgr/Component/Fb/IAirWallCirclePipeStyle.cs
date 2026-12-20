using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirWallCirclePipeStyle : IAirWallChannelStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirWallCirclePipeStyle Instance;

	public override EAirWallChannelStyle Type => (EAirWallChannelStyle)Instance.Type;

	public virtual float InnerDiameter => Instance.InnerDiameter;

	public virtual float WallThickness => Instance.WallThickness;

	public virtual int QuarterSegments => Instance.QuarterSegments;

	public virtual bool? HasCap
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.HasCap;
		}
	}

	public static IAirWallCirclePipeStyle Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirWallCirclePipeStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirWallCirclePipeStyle
		{
			Instance = instance.Value
		};
	}
}
