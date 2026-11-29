using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFrequencyPaintConnectLine : IFrequencyPaintLineBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IFrequencyPaintConnectLine? FbInstance;

	protected new IFrequencyPaintConnectLine_SetValue? PocoInterface;

	public override EFrequencyPaintLineType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFrequencyPaintLineType.Straight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityTarget;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityTarget;
		}
		set
		{
			GetOrCreatePoco().EntityTarget = value;
		}
	}

	public virtual string? EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			return PocoInterface?.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	private IFrequencyPaintConnectLine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyPaintConnectLine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaintConnectLine_SetValue());
	}

	public static IFrequencyPaintConnectLine Create(Aki.TDConfigMgr.Component.Fb.IFrequencyPaintConnectLine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaintConnectLine
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaintConnectLine CreateFromSetValue(IFrequencyPaintConnectLine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaintConnectLine
		{
			PocoInterface = value
		};
	}

	public new IFrequencyPaintConnectLine_SetValue ToSetValue()
	{
		return new IFrequencyPaintConnectLine_SetValue
		{
			Type = Type,
			EntityTarget = EntityTarget,
			EntityState = EntityState
		};
	}
}
