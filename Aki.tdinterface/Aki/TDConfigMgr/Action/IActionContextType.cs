using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActionContextType
{
	protected Aki.TDConfigMgr.Action.Fb.IActionContextType? FbInstance;

	protected IActionContextType_SetValue? PocoInterface;

	public virtual TActionContextType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return TActionContextType.commonBt;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IActionContextType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActionContextType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActionContextType_SetValue());
	}

	public static IActionContextType Create(Aki.TDConfigMgr.Action.Fb.IActionContextType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActionContextType
		{
			FbInstance = instance
		};
	}

	public static IActionContextType CreateFromSetValue(IActionContextType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActionContextType
		{
			PocoInterface = value
		};
	}

	public IActionContextType_SetValue ToSetValue()
	{
		return new IActionContextType_SetValue
		{
			Type = Type
		};
	}
}
