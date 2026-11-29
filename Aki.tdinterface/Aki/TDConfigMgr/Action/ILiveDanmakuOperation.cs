using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveDanmakuOperation
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveDanmakuOperation? FbInstance;

	protected ILiveDanmakuOperation_SetValue? PocoInterface;

	public virtual ELiveDanmakuOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiveDanmakuOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveDanmakuOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveDanmakuOperation_SetValue());
	}

	public static ILiveDanmakuOperation Create(Aki.TDConfigMgr.Action.Fb.ILiveDanmakuOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveDanmakuOperation
		{
			FbInstance = instance
		};
	}

	public static ILiveDanmakuOperation CreateFromSetValue(ILiveDanmakuOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveDanmakuOperation
		{
			PocoInterface = value
		};
	}

	public ILiveDanmakuOperation_SetValue ToSetValue()
	{
		return new ILiveDanmakuOperation_SetValue
		{
			Type = Type
		};
	}
}
