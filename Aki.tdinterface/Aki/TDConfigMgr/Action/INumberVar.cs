using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INumberVar
{
	protected Aki.TDConfigMgr.Action.Fb.INumberVar? FbInstance;

	protected INumberVar_SetValue? PocoInterface;

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual float Value
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Value;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Value;
		}
		set
		{
			GetOrCreatePoco().Value = value;
		}
	}

	private INumberVar_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INumberVar 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INumberVar_SetValue());
	}

	public static INumberVar Create(Aki.TDConfigMgr.Action.Fb.INumberVar? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INumberVar
		{
			FbInstance = instance
		};
	}

	public static INumberVar CreateFromSetValue(INumberVar_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INumberVar
		{
			PocoInterface = value
		};
	}

	public INumberVar_SetValue ToSetValue()
	{
		return new INumberVar_SetValue
		{
			Name = Name,
			Value = Value
		};
	}
}
