using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPromptStylePhoto : IPromptStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IPromptStylePhoto? FbInstance;

	protected new IPromptStylePhoto_SetValue? PocoInterface;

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

	private IPromptStylePhoto_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPromptStylePhoto 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPromptStylePhoto_SetValue());
	}

	public static IPromptStylePhoto Create(Aki.TDConfigMgr.Action.Fb.IPromptStylePhoto? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPromptStylePhoto
		{
			FbInstance = instance
		};
	}

	public static IPromptStylePhoto CreateFromSetValue(IPromptStylePhoto_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPromptStylePhoto
		{
			PocoInterface = value
		};
	}

	public new IPromptStylePhoto_SetValue ToSetValue()
	{
		return new IPromptStylePhoto_SetValue
		{
			Type = Type
		};
	}
}
