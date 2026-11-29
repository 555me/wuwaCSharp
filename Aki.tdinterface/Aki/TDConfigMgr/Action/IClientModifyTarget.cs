using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientModifyTarget
{
	protected Aki.TDConfigMgr.Action.Fb.IClientModifyTarget? FbInstance;

	protected IClientModifyTarget_SetValue? PocoInterface;

	public virtual EClientModifyTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientModifyTargetType.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientModifyTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientModifyTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientModifyTarget_SetValue());
	}

	public static IClientModifyTarget Create(Aki.TDConfigMgr.Action.Fb.IClientModifyTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientModifyTarget
		{
			FbInstance = instance
		};
	}

	public static IClientModifyTarget CreateFromSetValue(IClientModifyTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientModifyTarget
		{
			PocoInterface = value
		};
	}

	public IClientModifyTarget_SetValue ToSetValue()
	{
		return new IClientModifyTarget_SetValue
		{
			Type = Type
		};
	}
}
