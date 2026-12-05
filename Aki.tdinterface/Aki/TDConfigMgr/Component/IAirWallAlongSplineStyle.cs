using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallAlongSplineStyle : IAirWallSpawnStyle
{
	protected new Aki.TDConfigMgr.Component.Fb.IAirWallAlongSplineStyle? FbInstance;

	protected new IAirWallAlongSplineStyle_SetValue? PocoInterface;

	private IAirWallCover _CoverCache;

	private bool _CoverInited;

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

	public virtual EAirWallAlignType AlignType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AlignType;
			}
			if (PocoInterface == null)
			{
				return EAirWallAlignType.Center;
			}
			return PocoInterface.AlignType;
		}
		set
		{
			GetOrCreatePoco().AlignType = value;
		}
	}

	public virtual IAirWallCover? Cover
	{
		get
		{
			if (_CoverInited)
			{
				return _CoverCache;
			}
			_CoverInited = true;
			if (FbInstance != null)
			{
				_CoverCache = IAirWallCover.Create(FbInstance.Cover);
			}
			else
			{
				_CoverCache = PocoInterface?.Cover;
			}
			return _CoverCache;
		}
		set
		{
			GetOrCreatePoco().Cover = value;
			_CoverInited = false;
		}
	}

	private IAirWallAlongSplineStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirWallAlongSplineStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallAlongSplineStyle_SetValue());
	}

	public static IAirWallAlongSplineStyle Create(Aki.TDConfigMgr.Component.Fb.IAirWallAlongSplineStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallAlongSplineStyle
		{
			FbInstance = instance
		};
	}

	public static IAirWallAlongSplineStyle CreateFromSetValue(IAirWallAlongSplineStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallAlongSplineStyle
		{
			PocoInterface = value
		};
	}

	public new IAirWallAlongSplineStyle_SetValue ToSetValue()
	{
		return new IAirWallAlongSplineStyle_SetValue
		{
			Type = Type,
			AlignType = AlignType,
			Cover = Cover
		};
	}
}
