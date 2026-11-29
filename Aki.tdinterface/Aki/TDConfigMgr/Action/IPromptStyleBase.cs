using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPromptStyleBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPromptStyleBase? FbInstance;

	protected IPromptStyleBase_SetValue? PocoInterface;

	public virtual EPromptStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPromptStyle.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPromptStyleBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPromptStyleBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPromptStyleBase_SetValue());
	}

	public static IPromptStyleBase Create(Aki.TDConfigMgr.Action.Fb.IPromptStyleBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPromptStyleBase
		{
			FbInstance = instance
		};
	}

	public static IPromptStyleBase CreateFromSetValue(IPromptStyleBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPromptStyleBase
		{
			PocoInterface = value
		};
	}

	public IPromptStyleBase_SetValue ToSetValue()
	{
		return new IPromptStyleBase_SetValue
		{
			Type = Type
		};
	}
}
