using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractiveItemsFunction : EnableFunction
{
	protected new Aki.TDConfigMgr.Action.Fb.IInteractiveItemsFunction? FbInstance;

	protected new IInteractiveItemsFunction_SetValue? PocoInterface;

	public override EEnableFunctionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool Enable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Enable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Enable;
		}
		set
		{
			GetOrCreatePoco().Enable = value;
		}
	}

	private IInteractiveItemsFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractiveItemsFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractiveItemsFunction_SetValue());
	}

	public static IInteractiveItemsFunction Create(Aki.TDConfigMgr.Action.Fb.IInteractiveItemsFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractiveItemsFunction
		{
			FbInstance = instance
		};
	}

	public static IInteractiveItemsFunction CreateFromSetValue(IInteractiveItemsFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractiveItemsFunction
		{
			PocoInterface = value
		};
	}

	public new IInteractiveItemsFunction_SetValue ToSetValue()
	{
		return new IInteractiveItemsFunction_SetValue
		{
			Type = Type,
			Enable = Enable
		};
	}
}
