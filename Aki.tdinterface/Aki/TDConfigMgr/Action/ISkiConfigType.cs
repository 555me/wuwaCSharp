using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISkiConfigType
{
	protected Aki.TDConfigMgr.Action.Fb.ISkiConfigType? FbInstance;

	protected ISkiConfigType_SetValue? PocoInterface;

	public virtual ESkiConfig Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESkiConfig.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITargetEntityType Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	private ISkiConfigType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkiConfigType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkiConfigType_SetValue());
	}

	public static ISkiConfigType Create(Aki.TDConfigMgr.Action.Fb.ISkiConfigType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkiConfigType
		{
			FbInstance = instance
		};
	}

	public static ISkiConfigType CreateFromSetValue(ISkiConfigType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkiConfigType
		{
			PocoInterface = value
		};
	}

	public ISkiConfigType_SetValue ToSetValue()
	{
		return new ISkiConfigType_SetValue
		{
			Type = Type,
			Target = Target
		};
	}
}
