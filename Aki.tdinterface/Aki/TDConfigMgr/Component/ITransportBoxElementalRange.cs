using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITransportBoxElementalRange : IElementalRangeTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ITransportBoxElementalRange? FbInstance;

	protected new ITransportBoxElementalRange_SetValue? PocoInterface;

	public override EElementalRangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EElementalRangeType.BaseShape;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITransportBoxElementalRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITransportBoxElementalRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITransportBoxElementalRange_SetValue());
	}

	public static ITransportBoxElementalRange Create(Aki.TDConfigMgr.Component.Fb.ITransportBoxElementalRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITransportBoxElementalRange
		{
			FbInstance = instance
		};
	}

	public static ITransportBoxElementalRange CreateFromSetValue(ITransportBoxElementalRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITransportBoxElementalRange
		{
			PocoInterface = value
		};
	}

	public new ITransportBoxElementalRange_SetValue ToSetValue()
	{
		return new ITransportBoxElementalRange_SetValue
		{
			Type = Type
		};
	}
}
