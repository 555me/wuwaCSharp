using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechEscortPoint
{
	protected Aki.TDConfigMgr.Action.Fb.IMechEscortPoint? FbInstance;

	protected IMechEscortPoint_SetValue? PocoInterface;

	public virtual int SplinePointIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplinePointIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplinePointIndex;
		}
		set
		{
			GetOrCreatePoco().SplinePointIndex = value;
		}
	}

	public virtual float ForwardOffset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForwardOffset;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ForwardOffset;
		}
		set
		{
			GetOrCreatePoco().ForwardOffset = value;
		}
	}

	public virtual float Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual float Angle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Angle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Angle;
		}
		set
		{
			GetOrCreatePoco().Angle = value;
		}
	}

	public virtual IEnterMovieCameraType? MovieCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MovieCamera;
			}
			return PocoInterface?.MovieCamera;
		}
		set
		{
			GetOrCreatePoco().MovieCamera = value;
		}
	}

	private IMechEscortPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechEscortPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechEscortPoint_SetValue());
	}

	public static IMechEscortPoint Create(Aki.TDConfigMgr.Action.Fb.IMechEscortPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechEscortPoint
		{
			FbInstance = instance
		};
	}

	public static IMechEscortPoint CreateFromSetValue(IMechEscortPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechEscortPoint
		{
			PocoInterface = value
		};
	}

	public IMechEscortPoint_SetValue ToSetValue()
	{
		return new IMechEscortPoint_SetValue
		{
			SplinePointIndex = SplinePointIndex,
			ForwardOffset = ForwardOffset,
			Radius = Radius,
			Angle = Angle,
			MovieCamera = MovieCamera
		};
	}
}
