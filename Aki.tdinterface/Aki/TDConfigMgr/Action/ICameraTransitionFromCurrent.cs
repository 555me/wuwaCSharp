using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraTransitionFromCurrent
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraTransitionFromCurrent? FbInstance;

	protected ICameraTransitionFromCurrent_SetValue? PocoInterface;

	private ICameraParams _TargetCache;

	private bool _TargetInited;

	public virtual ICameraParams Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			if (FbInstance != null)
			{
				_TargetCache = ICameraParams.Create(FbInstance.Target);
			}
			else
			{
				_TargetCache = PocoInterface?.Target;
			}
			return _TargetCache;
		}
		set
		{
			GetOrCreatePoco().Target = value;
			_TargetInited = false;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private ICameraTransitionFromCurrent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICameraTransitionFromCurrent_SetValue());
	}

	public static ICameraTransitionFromCurrent Create(Aki.TDConfigMgr.Action.Fb.ICameraTransitionFromCurrent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraTransitionFromCurrent
		{
			FbInstance = instance
		};
	}

	public static ICameraTransitionFromCurrent CreateFromSetValue(ICameraTransitionFromCurrent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraTransitionFromCurrent
		{
			PocoInterface = value
		};
	}

	public ICameraTransitionFromCurrent_SetValue ToSetValue()
	{
		return new ICameraTransitionFromCurrent_SetValue
		{
			Target = Target,
			Duration = Duration
		};
	}
}
