using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRotateLimitedByAxis : IRotateSceneItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRotateLimitedByAxis? FbInstance;

	protected new IRotateLimitedByAxis_SetValue? PocoInterface;

	private List<ILimitedRotateAxisConfig>? _AxesCache;

	private bool _AxesInited;

	public override ERotateSceneItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERotateSceneItemType.RotateLimitedByAxis;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ILimitedRotateAxisConfig>? Axes
	{
		get
		{
			if (_AxesInited)
			{
				return _AxesCache;
			}
			_AxesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILimitedRotateAxisConfig> axes = FbInstance.Axes;
				if (axes != null)
				{
					_AxesCache = new List<ILimitedRotateAxisConfig>(axes.Count);
					for (int i = 0; i < axes.Count; i++)
					{
						_AxesCache.Add(ILimitedRotateAxisConfig.Create(axes[i]));
					}
				}
			}
			else
			{
				_AxesCache = PocoInterface?.Axes;
			}
			return _AxesCache;
		}
		set
		{
			GetOrCreatePoco().Axes = value;
			_AxesInited = false;
		}
	}

	public virtual bool? StopOnCollision
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopOnCollision;
			}
			return PocoInterface?.StopOnCollision;
		}
		set
		{
			GetOrCreatePoco().StopOnCollision = value;
		}
	}

	private IRotateLimitedByAxis_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRotateLimitedByAxis_SetValue());
	}

	public static IRotateLimitedByAxis Create(Aki.TDConfigMgr.Action.Fb.IRotateLimitedByAxis? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRotateLimitedByAxis
		{
			FbInstance = instance
		};
	}

	public static IRotateLimitedByAxis CreateFromSetValue(IRotateLimitedByAxis_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRotateLimitedByAxis
		{
			PocoInterface = value
		};
	}

	public new IRotateLimitedByAxis_SetValue ToSetValue()
	{
		return new IRotateLimitedByAxis_SetValue
		{
			Type = Type,
			Axes = Axes,
			StopOnCollision = StopOnCollision
		};
	}
}
