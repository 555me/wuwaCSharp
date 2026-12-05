using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityAngleWeight
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityAngleWeight? FbInstance;

	protected IEntityAngleWeight_SetValue? PocoInterface;

	public virtual int Angle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Angle;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Angle;
		}
		set
		{
			GetOrCreatePoco().Angle = value;
		}
	}

	public virtual int Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	private IEntityAngleWeight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityAngleWeight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityAngleWeight_SetValue());
	}

	public static IEntityAngleWeight Create(Aki.TDConfigMgr.Component.Fb.IEntityAngleWeight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityAngleWeight
		{
			FbInstance = instance
		};
	}

	public static IEntityAngleWeight CreateFromSetValue(IEntityAngleWeight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityAngleWeight
		{
			PocoInterface = value
		};
	}

	public IEntityAngleWeight_SetValue ToSetValue()
	{
		return new IEntityAngleWeight_SetValue
		{
			Angle = Angle,
			Weight = Weight
		};
	}
}
