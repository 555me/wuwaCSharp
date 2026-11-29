using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICylinder
{
	protected Aki.TDConfigMgr.Component.Fb.ICylinder? FbInstance;

	protected ICylinder_SetValue? PocoInterface;

	private PosA _CylinderPosCache;

	private bool _CylinderPosInited;

	public virtual bool IsUse
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsUse;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsUse;
		}
		set
		{
			GetOrCreatePoco().IsUse = value;
		}
	}

	public virtual int Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual int Height
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Height;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Height;
		}
		set
		{
			GetOrCreatePoco().Height = value;
		}
	}

	public virtual PosA CylinderPos
	{
		get
		{
			if (_CylinderPosInited)
			{
				return _CylinderPosCache;
			}
			_CylinderPosInited = true;
			if (FbInstance != null)
			{
				_CylinderPosCache = PosA.Create(FbInstance.CylinderPos);
			}
			else
			{
				_CylinderPosCache = PocoInterface?.CylinderPos;
			}
			return _CylinderPosCache;
		}
		set
		{
			GetOrCreatePoco().CylinderPos = value;
			_CylinderPosInited = false;
		}
	}

	private ICylinder_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICylinder 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICylinder_SetValue());
	}

	public static ICylinder Create(Aki.TDConfigMgr.Component.Fb.ICylinder? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICylinder
		{
			FbInstance = instance
		};
	}

	public static ICylinder CreateFromSetValue(ICylinder_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICylinder
		{
			PocoInterface = value
		};
	}

	public ICylinder_SetValue ToSetValue()
	{
		return new ICylinder_SetValue
		{
			IsUse = IsUse,
			Radius = Radius,
			Height = Height,
			CylinderPos = CylinderPos
		};
	}
}
