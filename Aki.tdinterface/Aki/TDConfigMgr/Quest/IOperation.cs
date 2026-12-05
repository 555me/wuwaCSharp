using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IOperation
{
	protected Aki.TDConfigMgr.Quest.Fb.IOperation? FbInstance;

	protected IOperation_SetValue? PocoInterface;

	public virtual EOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOperation.DisableHLOD;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOperation_SetValue());
	}

	public static IOperation Create(Aki.TDConfigMgr.Quest.Fb.IOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOperation
		{
			FbInstance = instance
		};
	}

	public static IOperation CreateFromSetValue(IOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOperation
		{
			PocoInterface = value
		};
	}

	public IOperation_SetValue ToSetValue()
	{
		return new IOperation_SetValue
		{
			Type = Type
		};
	}
}
