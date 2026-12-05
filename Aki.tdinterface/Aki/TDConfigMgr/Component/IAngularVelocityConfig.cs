using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAngularVelocityConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAngularVelocityConfig? FbInstance;

	protected IAngularVelocityConfig_SetValue? PocoInterface;

	private IRangedRandom _XCache;

	private bool _XInited;

	private IRangedRandom _YCache;

	private bool _YInited;

	private IRangedRandom _ZCache;

	private bool _ZInited;

	public virtual IRangedRandom? X
	{
		get
		{
			if (_XInited)
			{
				return _XCache;
			}
			_XInited = true;
			if (FbInstance != null)
			{
				_XCache = IRangedRandom.Create(FbInstance.X);
			}
			else
			{
				_XCache = PocoInterface?.X;
			}
			return _XCache;
		}
		set
		{
			GetOrCreatePoco().X = value;
			_XInited = false;
		}
	}

	public virtual IRangedRandom? Y
	{
		get
		{
			if (_YInited)
			{
				return _YCache;
			}
			_YInited = true;
			if (FbInstance != null)
			{
				_YCache = IRangedRandom.Create(FbInstance.Y);
			}
			else
			{
				_YCache = PocoInterface?.Y;
			}
			return _YCache;
		}
		set
		{
			GetOrCreatePoco().Y = value;
			_YInited = false;
		}
	}

	public virtual IRangedRandom? Z
	{
		get
		{
			if (_ZInited)
			{
				return _ZCache;
			}
			_ZInited = true;
			if (FbInstance != null)
			{
				_ZCache = IRangedRandom.Create(FbInstance.Z);
			}
			else
			{
				_ZCache = PocoInterface?.Z;
			}
			return _ZCache;
		}
		set
		{
			GetOrCreatePoco().Z = value;
			_ZInited = false;
		}
	}

	private IAngularVelocityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAngularVelocityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAngularVelocityConfig_SetValue());
	}

	public static IAngularVelocityConfig Create(Aki.TDConfigMgr.Component.Fb.IAngularVelocityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAngularVelocityConfig
		{
			FbInstance = instance
		};
	}

	public static IAngularVelocityConfig CreateFromSetValue(IAngularVelocityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAngularVelocityConfig
		{
			PocoInterface = value
		};
	}

	public IAngularVelocityConfig_SetValue ToSetValue()
	{
		return new IAngularVelocityConfig_SetValue
		{
			X = X,
			Y = Y,
			Z = Z
		};
	}
}
