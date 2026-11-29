using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallBothSidesStyle : IAirWallSpawnStyle
{
	protected new Aki.TDConfigMgr.Component.Fb.IAirWallBothSidesStyle? FbInstance;

	protected new IAirWallBothSidesStyle_SetValue? PocoInterface;

	public override EAirWallSpawnStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAirWallSpawnStyle.AlongSpline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float GapWidth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GapWidth;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.GapWidth;
		}
		set
		{
			GetOrCreatePoco().GapWidth = value;
		}
	}

	private IAirWallBothSidesStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirWallBothSidesStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallBothSidesStyle_SetValue());
	}

	public static IAirWallBothSidesStyle Create(Aki.TDConfigMgr.Component.Fb.IAirWallBothSidesStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallBothSidesStyle
		{
			FbInstance = instance
		};
	}

	public static IAirWallBothSidesStyle CreateFromSetValue(IAirWallBothSidesStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallBothSidesStyle
		{
			PocoInterface = value
		};
	}

	public new IAirWallBothSidesStyle_SetValue ToSetValue()
	{
		return new IAirWallBothSidesStyle_SetValue
		{
			Type = Type,
			GapWidth = GapWidth
		};
	}
}
