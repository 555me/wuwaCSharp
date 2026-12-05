using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAiAssistCharacterMoveToPoint : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAiAssistCharacterMoveToPoint? FbInstance;

	protected new IAiAssistCharacterMoveToPoint_SetValue? PocoInterface;

	public override EExecBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecBattleActionType.SetBattleTags;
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

	public virtual int Timeout
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Timeout;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Timeout;
		}
		set
		{
			GetOrCreatePoco().Timeout = value;
		}
	}

	private IAiAssistCharacterMoveToPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAiAssistCharacterMoveToPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAiAssistCharacterMoveToPoint_SetValue());
	}

	public static IAiAssistCharacterMoveToPoint Create(Aki.TDConfigMgr.Action.Fb.IAiAssistCharacterMoveToPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAiAssistCharacterMoveToPoint
		{
			FbInstance = instance
		};
	}

	public static IAiAssistCharacterMoveToPoint CreateFromSetValue(IAiAssistCharacterMoveToPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAiAssistCharacterMoveToPoint
		{
			PocoInterface = value
		};
	}

	public new IAiAssistCharacterMoveToPoint_SetValue ToSetValue()
	{
		return new IAiAssistCharacterMoveToPoint_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId,
			MoveType = MoveType,
			Timeout = Timeout
		};
	}
}
