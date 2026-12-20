using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallCirclePipeStyle : IAirWallChannelStyle
{
	protected new Aki.TDConfigMgr.Component.Fb.IAirWallCirclePipeStyle? FbInstance;

	protected new IAirWallCirclePipeStyle_SetValue? PocoInterface;

	public override EAirWallChannelStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAirWallChannelStyle.CirclePipe;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float InnerDiameter
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InnerDiameter;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.InnerDiameter;
		}
		set
		{
			GetOrCreatePoco().InnerDiameter = value;
		}
	}

	public virtual float WallThickness
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WallThickness;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.WallThickness;
		}
		set
		{
			GetOrCreatePoco().WallThickness = value;
		}
	}

	public virtual int QuarterSegments
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QuarterSegments;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.QuarterSegments;
		}
		set
		{
			GetOrCreatePoco().QuarterSegments = value;
		}
	}

	public virtual bool? HasCap
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HasCap;
			}
			return PocoInterface?.HasCap;
		}
		set
		{
			GetOrCreatePoco().HasCap = value;
		}
	}

	private IAirWallCirclePipeStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallCirclePipeStyle_SetValue());
	}

	public static IAirWallCirclePipeStyle Create(Aki.TDConfigMgr.Component.Fb.IAirWallCirclePipeStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallCirclePipeStyle
		{
			FbInstance = instance
		};
	}

	public static IAirWallCirclePipeStyle CreateFromSetValue(IAirWallCirclePipeStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallCirclePipeStyle
		{
			PocoInterface = value
		};
	}

	public new IAirWallCirclePipeStyle_SetValue ToSetValue()
	{
		return new IAirWallCirclePipeStyle_SetValue
		{
			Type = Type,
			InnerDiameter = InnerDiameter,
			WallThickness = WallThickness,
			QuarterSegments = QuarterSegments,
			HasCap = HasCap
		};
	}
}
