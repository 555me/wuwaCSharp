using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractPointConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractPointConfig? FbInstance;

	protected IInteractPointConfig_SetValue? PocoInterface;

	public virtual EInteractUnlockType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractUnlockType.Sequence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractPointConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractPointConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractPointConfig_SetValue());
	}

	public static IInteractPointConfig Create(Aki.TDConfigMgr.Action.Fb.IInteractPointConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractPointConfig
		{
			FbInstance = instance
		};
	}

	public static IInteractPointConfig CreateFromSetValue(IInteractPointConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractPointConfig
		{
			PocoInterface = value
		};
	}

	public IInteractPointConfig_SetValue ToSetValue()
	{
		return new IInteractPointConfig_SetValue
		{
			Type = Type
		};
	}
}
