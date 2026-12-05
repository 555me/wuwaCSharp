using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractionConfirmBoxType
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractionConfirmBoxType? FbInstance;

	protected IInteractionConfirmBoxType_SetValue? PocoInterface;

	public virtual EInteractionConfirmBoxType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractionConfirmBoxType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractionConfirmBoxType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractionConfirmBoxType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractionConfirmBoxType_SetValue());
	}

	public static IInteractionConfirmBoxType Create(Aki.TDConfigMgr.Action.Fb.IInteractionConfirmBoxType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractionConfirmBoxType
		{
			FbInstance = instance
		};
	}

	public static IInteractionConfirmBoxType CreateFromSetValue(IInteractionConfirmBoxType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractionConfirmBoxType
		{
			PocoInterface = value
		};
	}

	public IInteractionConfirmBoxType_SetValue ToSetValue()
	{
		return new IInteractionConfirmBoxType_SetValue
		{
			Type = Type
		};
	}
}
