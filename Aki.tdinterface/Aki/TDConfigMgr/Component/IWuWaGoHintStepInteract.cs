using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoHintStepInteract : IWuWaGoHintStepBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoHintStepInteract? FbInstance;

	protected new IWuWaGoHintStepInteract_SetValue? PocoInterface;

	public override EWuWaGoHintStepType Type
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

	private IWuWaGoHintStepInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoHintStepInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoHintStepInteract_SetValue());
	}

	public static IWuWaGoHintStepInteract Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoHintStepInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoHintStepInteract
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoHintStepInteract CreateFromSetValue(IWuWaGoHintStepInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoHintStepInteract
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoHintStepInteract_SetValue ToSetValue()
	{
		return new IWuWaGoHintStepInteract_SetValue
		{
			Type = Type
		};
	}
}
