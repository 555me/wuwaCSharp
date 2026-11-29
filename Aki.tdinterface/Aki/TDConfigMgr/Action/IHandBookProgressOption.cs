using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHandBookProgressOption
{
	protected Aki.TDConfigMgr.Action.Fb.IHandBookProgressOption? FbInstance;

	protected IHandBookProgressOption_SetValue? PocoInterface;

	public virtual EHandBookProgressType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHandBookProgressType.GrantEmoji;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHandBookProgressOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandBookProgressOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandBookProgressOption_SetValue());
	}

	public static IHandBookProgressOption Create(Aki.TDConfigMgr.Action.Fb.IHandBookProgressOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandBookProgressOption
		{
			FbInstance = instance
		};
	}

	public static IHandBookProgressOption CreateFromSetValue(IHandBookProgressOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandBookProgressOption
		{
			PocoInterface = value
		};
	}

	public IHandBookProgressOption_SetValue ToSetValue()
	{
		return new IHandBookProgressOption_SetValue
		{
			Type = Type
		};
	}
}
