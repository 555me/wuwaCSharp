using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Prompt : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.Prompt? FbInstance;

	protected Prompt_SetValue? PocoInterface;

	public virtual int GeneralTextId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GeneralTextId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GeneralTextId;
		}
		set
		{
			GetOrCreatePoco().GeneralTextId = value;
		}
	}

	private Prompt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Prompt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Prompt_SetValue());
	}

	public static Prompt Create(Aki.TDConfigMgr.Action.Fb.Prompt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Prompt
		{
			FbInstance = instance
		};
	}

	public static Prompt CreateFromSetValue(Prompt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Prompt
		{
			PocoInterface = value
		};
	}

	public Prompt_SetValue ToSetValue()
	{
		return new Prompt_SetValue
		{
			GeneralTextId = GeneralTextId
		};
	}
}
