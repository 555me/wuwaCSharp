using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientSendTagEventToControlCharacter : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientSendTagEventToControlCharacter? FbInstance;

	protected new IClientSendTagEventToControlCharacter_SetValue? PocoInterface;

	public override EExecClientBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string> EventTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventTags;
			}
			return PocoInterface?.EventTags;
		}
		set
		{
			GetOrCreatePoco().EventTags = value;
		}
	}

	private IClientSendTagEventToControlCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientSendTagEventToControlCharacter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientSendTagEventToControlCharacter_SetValue());
	}

	public static IClientSendTagEventToControlCharacter Create(Aki.TDConfigMgr.Action.Fb.IClientSendTagEventToControlCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientSendTagEventToControlCharacter
		{
			FbInstance = instance
		};
	}

	public static IClientSendTagEventToControlCharacter CreateFromSetValue(IClientSendTagEventToControlCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientSendTagEventToControlCharacter
		{
			PocoInterface = value
		};
	}

	public new IClientSendTagEventToControlCharacter_SetValue ToSetValue()
	{
		return new IClientSendTagEventToControlCharacter_SetValue
		{
			Type = Type,
			EventTags = EventTags
		};
	}
}
