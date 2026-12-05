using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoHintStepBase
{
	protected Aki.TDConfigMgr.Component.Fb.IWuWaGoHintStepBase? FbInstance;

	protected IWuWaGoHintStepBase_SetValue? PocoInterface;

	public virtual EWuWaGoHintStepType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoHintStepType.Move;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWuWaGoHintStepBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoHintStepBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoHintStepBase_SetValue());
	}

	public static IWuWaGoHintStepBase Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoHintStepBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoHintStepBase
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoHintStepBase CreateFromSetValue(IWuWaGoHintStepBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoHintStepBase
		{
			PocoInterface = value
		};
	}

	public IWuWaGoHintStepBase_SetValue ToSetValue()
	{
		return new IWuWaGoHintStepBase_SetValue
		{
			Type = Type
		};
	}
}
