using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenSystemBoardWithReturnType
{
	protected Aki.TDConfigMgr.Action.Fb.IOpenSystemBoardWithReturnType? FbInstance;

	protected IOpenSystemBoardWithReturnType_SetValue? PocoInterface;

	public virtual ESystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESystemType.Shop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IOpenSystemBoardWithReturnType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenSystemBoardWithReturnType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenSystemBoardWithReturnType_SetValue());
	}

	public static IOpenSystemBoardWithReturnType Create(Aki.TDConfigMgr.Action.Fb.IOpenSystemBoardWithReturnType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenSystemBoardWithReturnType
		{
			FbInstance = instance
		};
	}

	public static IOpenSystemBoardWithReturnType CreateFromSetValue(IOpenSystemBoardWithReturnType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenSystemBoardWithReturnType
		{
			PocoInterface = value
		};
	}

	public IOpenSystemBoardWithReturnType_SetValue ToSetValue()
	{
		return new IOpenSystemBoardWithReturnType_SetValue
		{
			Type = Type
		};
	}
}
