using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFixedAngleItem
{
	protected Aki.TDConfigMgr.Component.Fb.IFixedAngleItem? FbInstance;

	protected IFixedAngleItem_SetValue? PocoInterface;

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

	public virtual int RotateAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotateAngle;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RotateAngle;
		}
		set
		{
			GetOrCreatePoco().RotateAngle = value;
		}
	}

	private IFixedAngleItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixedAngleItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixedAngleItem_SetValue());
	}

	public static IFixedAngleItem Create(Aki.TDConfigMgr.Component.Fb.IFixedAngleItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixedAngleItem
		{
			FbInstance = instance
		};
	}

	public static IFixedAngleItem CreateFromSetValue(IFixedAngleItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixedAngleItem
		{
			PocoInterface = value
		};
	}

	public IFixedAngleItem_SetValue ToSetValue()
	{
		return new IFixedAngleItem_SetValue
		{
			InitAngle = InitAngle,
			TargetAngle = TargetAngle,
			RotateAngle = RotateAngle
		};
	}
}
