using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPromptStyleBattle : IPromptStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IPromptStyleBattle? FbInstance;

	protected new IPromptStyleBattle_SetValue? PocoInterface;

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

	private IPromptStyleBattle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPromptStyleBattle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPromptStyleBattle_SetValue());
	}

	public static IPromptStyleBattle Create(Aki.TDConfigMgr.Action.Fb.IPromptStyleBattle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPromptStyleBattle
		{
			FbInstance = instance
		};
	}

	public static IPromptStyleBattle CreateFromSetValue(IPromptStyleBattle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPromptStyleBattle
		{
			PocoInterface = value
		};
	}

	public new IPromptStyleBattle_SetValue ToSetValue()
	{
		return new IPromptStyleBattle_SetValue
		{
			Type = Type
		};
	}
}
