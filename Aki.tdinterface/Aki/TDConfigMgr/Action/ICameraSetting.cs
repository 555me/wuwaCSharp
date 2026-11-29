using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraSetting
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraSetting? FbInstance;

	protected ICameraSetting_SetValue? PocoInterface;

	public virtual float Aperture
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Aperture;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Aperture;
		}
		set
		{
			GetOrCreatePoco().Aperture = value;
		}
	}

	public virtual float FocalLength
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FocalLength;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FocalLength;
		}
		set
		{
			GetOrCreatePoco().FocalLength = value;
		}
	}

	public virtual float FocusDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FocusDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FocusDistance;
		}
		set
		{
			GetOrCreatePoco().FocusDistance = value;
		}
	}

	public virtual float FocalRegion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FocalRegion;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FocalRegion;
		}
		set
		{
			GetOrCreatePoco().FocalRegion = value;
		}
	}

	public virtual float? Fov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Fov;
			}
			return PocoInterface?.Fov;
		}
		set
		{
			GetOrCreatePoco().Fov = value;
		}
	}

	private ICameraSetting_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraSetting 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraSetting_SetValue());
	}

	public static ICameraSetting Create(Aki.TDConfigMgr.Action.Fb.ICameraSetting? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraSetting
		{
			FbInstance = instance
		};
	}

	public static ICameraSetting CreateFromSetValue(ICameraSetting_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraSetting
		{
			PocoInterface = value
		};
	}

	public ICameraSetting_SetValue ToSetValue()
	{
		return new ICameraSetting_SetValue
		{
			Aperture = Aperture,
			FocalLength = FocalLength,
			FocusDistance = FocusDistance,
			FocalRegion = FocalRegion,
			Fov = Fov
		};
	}
}
