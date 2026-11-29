using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPointField : IConveyorBeltField
{
	protected new Aki.TDConfigMgr.Component.Fb.IPointField? FbInstance;

	protected new IPointField_SetValue? PocoInterface;

	public override EConveyorBeltFieldType Type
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

	private IPointField_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPointField 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPointField_SetValue());
	}

	public static IPointField Create(Aki.TDConfigMgr.Component.Fb.IPointField? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPointField
		{
			FbInstance = instance
		};
	}

	public static IPointField CreateFromSetValue(IPointField_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPointField
		{
			PocoInterface = value
		};
	}

	public new IPointField_SetValue ToSetValue()
	{
		return new IPointField_SetValue
		{
			Type = Type
		};
	}
}
