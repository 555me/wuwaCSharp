using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SendBattleTag : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SendBattleTag? FbInstance;

	protected SendBattleTag_SetValue? PocoInterface;

	public virtual int TagConfigId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TagConfigId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TagConfigId;
		}
		set
		{
			GetOrCreatePoco().TagConfigId = value;
		}
	}

	private SendBattleTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SendBattleTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SendBattleTag_SetValue());
	}

	public static SendBattleTag Create(Aki.TDConfigMgr.Action.Fb.SendBattleTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SendBattleTag
		{
			FbInstance = instance
		};
	}

	public static SendBattleTag CreateFromSetValue(SendBattleTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SendBattleTag
		{
			PocoInterface = value
		};
	}

	public SendBattleTag_SetValue ToSetValue()
	{
		return new SendBattleTag_SetValue
		{
			TagConfigId = TagConfigId
		};
	}
}
