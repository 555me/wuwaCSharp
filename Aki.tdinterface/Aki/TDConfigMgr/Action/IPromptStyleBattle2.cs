using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPromptStyleBattle2 : IPromptStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IPromptStyleBattle2? FbInstance;

	protected new IPromptStyleBattle2_SetValue? PocoInterface;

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

	private IPromptStyleBattle2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPromptStyleBattle2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPromptStyleBattle2_SetValue());
	}

	public static IPromptStyleBattle2 Create(Aki.TDConfigMgr.Action.Fb.IPromptStyleBattle2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPromptStyleBattle2
		{
			FbInstance = instance
		};
	}

	public static IPromptStyleBattle2 CreateFromSetValue(IPromptStyleBattle2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPromptStyleBattle2
		{
			PocoInterface = value
		};
	}

	public new IPromptStyleBattle2_SetValue ToSetValue()
	{
		return new IPromptStyleBattle2_SetValue
		{
			Type = Type
		};
	}
}
