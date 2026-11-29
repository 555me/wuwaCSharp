using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterMoveToPoint : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAssistCharacterMoveToPoint? FbInstance;

	protected new IAssistCharacterMoveToPoint_SetValue? PocoInterface;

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

	public virtual int AssistCharacterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AssistCharacterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AssistCharacterId;
		}
		set
		{
			GetOrCreatePoco().AssistCharacterId = value;
		}
	}

	public virtual IAssistCharacterMoveType MoveType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveType;
			}
			return PocoInterface?.MoveType;
		}
		set
		{
			GetOrCreatePoco().MoveType = value;
		}
	}

	private IAssistCharacterMoveToPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterMoveToPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterMoveToPoint_SetValue());
	}

	public static IAssistCharacterMoveToPoint Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterMoveToPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterMoveToPoint
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterMoveToPoint CreateFromSetValue(IAssistCharacterMoveToPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterMoveToPoint
		{
			PocoInterface = value
		};
	}

	public new IAssistCharacterMoveToPoint_SetValue ToSetValue()
	{
		return new IAssistCharacterMoveToPoint_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId,
			MoveType = MoveType
		};
	}
}
