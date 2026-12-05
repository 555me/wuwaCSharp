using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EndCommonTip : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EndCommonTip? FbInstance;

	protected EndCommonTip_SetValue? PocoInterface;

	public virtual string Token
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Token;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Token;
		}
		set
		{
			GetOrCreatePoco().Token = value;
		}
	}

	private EndCommonTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EndCommonTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EndCommonTip_SetValue());
	}

	public static EndCommonTip Create(Aki.TDConfigMgr.Action.Fb.EndCommonTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EndCommonTip
		{
			FbInstance = instance
		};
	}

	public static EndCommonTip CreateFromSetValue(EndCommonTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EndCommonTip
		{
			PocoInterface = value
		};
	}

	public EndCommonTip_SetValue ToSetValue()
	{
		return new EndCommonTip_SetValue
		{
			Token = Token
		};
	}
}
