using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAngularVelocityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAngularVelocityConfig Instance;

	private IRangedRandom? _XCache;

	private bool _XInited;

	private IRangedRandom? _YCache;

	private bool _YInited;

	private IRangedRandom? _ZCache;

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
			_XCache = IRangedRandom.Create(Instance.X);
			return _XCache;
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
			_YCache = IRangedRandom.Create(Instance.Y);
			return _YCache;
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
			_ZCache = IRangedRandom.Create(Instance.Z);
			return _ZCache;
		}
	}

	public static IAngularVelocityConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAngularVelocityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAngularVelocityConfig
		{
			Instance = instance.Value
		};
	}
}
