using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHealthBarDisplayClientFunction : EnableClientFunction
{
	protected new Aki.TDConfigMgr.Action.Fb.IHealthBarDisplayClientFunction? FbInstance;

	protected new IHealthBarDisplayClientFunction_SetValue? PocoInterface;

	public override EEnableClientFunctionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableClientFunctionType.HealthBarDisplay;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual bool IsVisible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsVisible;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsVisible;
		}
		set
		{
			GetOrCreatePoco().IsVisible = value;
		}
	}

	private IHealthBarDisplayClientFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHealthBarDisplayClientFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHealthBarDisplayClientFunction_SetValue());
	}

	public static IHealthBarDisplayClientFunction Create(Aki.TDConfigMgr.Action.Fb.IHealthBarDisplayClientFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHealthBarDisplayClientFunction
		{
			FbInstance = instance
		};
	}

	public static IHealthBarDisplayClientFunction CreateFromSetValue(IHealthBarDisplayClientFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHealthBarDisplayClientFunction
		{
			PocoInterface = value
		};
	}

	public new IHealthBarDisplayClientFunction_SetValue ToSetValue()
	{
		return new IHealthBarDisplayClientFunction_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			IsVisible = IsVisible
		};
	}
}
