using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractType
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractType? FbInstance;

	protected IInteractType_SetValue? PocoInterface;

	public virtual EInteractOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractOption.Flow;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractType_SetValue());
	}

	public static IInteractType Create(Aki.TDConfigMgr.Action.Fb.IInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractType
		{
			FbInstance = instance
		};
	}

	public static IInteractType CreateFromSetValue(IInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractType
		{
			PocoInterface = value
		};
	}

	public IInteractType_SetValue ToSetValue()
	{
		return new IInteractType_SetValue
		{
			Type = Type
		};
	}
}
