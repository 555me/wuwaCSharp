using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISplineMoveDriveMode
{
	protected Aki.TDConfigMgr.Action.Fb.ISplineMoveDriveMode? FbInstance;

	protected ISplineMoveDriveMode_SetValue? PocoInterface;

	public virtual ESplineMoveDriveMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveDriveMode.InputDriven;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISplineMoveDriveMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISplineMoveDriveMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISplineMoveDriveMode_SetValue());
	}

	public static ISplineMoveDriveMode Create(Aki.TDConfigMgr.Action.Fb.ISplineMoveDriveMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineMoveDriveMode
		{
			FbInstance = instance
		};
	}

	public static ISplineMoveDriveMode CreateFromSetValue(ISplineMoveDriveMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineMoveDriveMode
		{
			PocoInterface = value
		};
	}

	public ISplineMoveDriveMode_SetValue ToSetValue()
	{
		return new ISplineMoveDriveMode_SetValue
		{
			Type = Type
		};
	}
}
