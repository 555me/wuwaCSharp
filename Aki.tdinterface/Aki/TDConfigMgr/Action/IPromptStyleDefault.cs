using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPromptStyleDefault : IPromptStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IPromptStyleDefault? FbInstance;

	protected new IPromptStyleDefault_SetValue? PocoInterface;

	public override EPromptStyle Type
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

	private IPromptStyleDefault_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPromptStyleDefault_SetValue());
	}

	public static IPromptStyleDefault Create(Aki.TDConfigMgr.Action.Fb.IPromptStyleDefault? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPromptStyleDefault
		{
			FbInstance = instance
		};
	}

	public static IPromptStyleDefault CreateFromSetValue(IPromptStyleDefault_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPromptStyleDefault
		{
			PocoInterface = value
		};
	}

	public new IPromptStyleDefault_SetValue ToSetValue()
	{
		return new IPromptStyleDefault_SetValue
		{
			Type = Type
		};
	}
}
