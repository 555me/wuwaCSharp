using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFreeAngleItem
{
	protected Aki.TDConfigMgr.Component.Fb.IFreeAngleItem? FbInstance;

	protected IFreeAngleItem_SetValue? PocoInterface;

	public virtual int InitAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitAngle;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InitAngle;
		}
		set
		{
			GetOrCreatePoco().InitAngle = value;
		}
	}

	public virtual int TargetAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetAngle;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetAngle;
		}
		set
		{
			GetOrCreatePoco().TargetAngle = value;
		}
	}

	private IFreeAngleItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFreeAngleItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFreeAngleItem_SetValue());
	}

	public static IFreeAngleItem Create(Aki.TDConfigMgr.Component.Fb.IFreeAngleItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFreeAngleItem
		{
			FbInstance = instance
		};
	}

	public static IFreeAngleItem CreateFromSetValue(IFreeAngleItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFreeAngleItem
		{
			PocoInterface = value
		};
	}

	public IFreeAngleItem_SetValue ToSetValue()
	{
		return new IFreeAngleItem_SetValue
		{
			InitAngle = InitAngle,
			TargetAngle = TargetAngle
		};
	}
}
