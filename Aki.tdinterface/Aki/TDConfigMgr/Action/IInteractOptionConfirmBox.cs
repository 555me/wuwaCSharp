using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractOptionConfirmBox
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractOptionConfirmBox? FbInstance;

	protected IInteractOptionConfirmBox_SetValue? PocoInterface;

	public virtual IInteractionConfirmBoxType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			return PocoInterface?.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractOptionConfirmBox_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractOptionConfirmBox 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractOptionConfirmBox_SetValue());
	}

	public static IInteractOptionConfirmBox Create(Aki.TDConfigMgr.Action.Fb.IInteractOptionConfirmBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractOptionConfirmBox
		{
			FbInstance = instance
		};
	}

	public static IInteractOptionConfirmBox CreateFromSetValue(IInteractOptionConfirmBox_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractOptionConfirmBox
		{
			PocoInterface = value
		};
	}

	public IInteractOptionConfirmBox_SetValue ToSetValue()
	{
		return new IInteractOptionConfirmBox_SetValue
		{
			Type = Type
		};
	}
}
