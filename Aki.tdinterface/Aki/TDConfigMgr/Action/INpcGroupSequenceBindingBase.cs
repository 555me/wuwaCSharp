using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcGroupSequenceBindingBase
{
	protected Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceBindingBase? FbInstance;

	protected INpcGroupSequenceBindingBase_SetValue? PocoInterface;

	public virtual ENpcGroupSequenceBindingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupSequenceBindingType.StaticEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INpcGroupSequenceBindingBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcGroupSequenceBindingBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcGroupSequenceBindingBase_SetValue());
	}

	public static INpcGroupSequenceBindingBase Create(Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceBindingBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcGroupSequenceBindingBase
		{
			FbInstance = instance
		};
	}

	public static INpcGroupSequenceBindingBase CreateFromSetValue(INpcGroupSequenceBindingBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcGroupSequenceBindingBase
		{
			PocoInterface = value
		};
	}

	public INpcGroupSequenceBindingBase_SetValue ToSetValue()
	{
		return new INpcGroupSequenceBindingBase_SetValue
		{
			Type = Type
		};
	}
}
