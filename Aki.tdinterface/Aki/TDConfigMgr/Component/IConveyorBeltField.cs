using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConveyorBeltField
{
	protected Aki.TDConfigMgr.Component.Fb.IConveyorBeltField? FbInstance;

	protected IConveyorBeltField_SetValue? PocoInterface;

	public virtual EConveyorBeltFieldType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EConveyorBeltFieldType.DirectionalField;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IConveyorBeltField_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConveyorBeltField 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConveyorBeltField_SetValue());
	}

	public static IConveyorBeltField Create(Aki.TDConfigMgr.Component.Fb.IConveyorBeltField? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConveyorBeltField
		{
			FbInstance = instance
		};
	}

	public static IConveyorBeltField CreateFromSetValue(IConveyorBeltField_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConveyorBeltField
		{
			PocoInterface = value
		};
	}

	public IConveyorBeltField_SetValue ToSetValue()
	{
		return new IConveyorBeltField_SetValue
		{
			Type = Type
		};
	}
}
