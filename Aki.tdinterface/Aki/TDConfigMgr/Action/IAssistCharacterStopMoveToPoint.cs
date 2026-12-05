using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterStopMoveToPoint : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAssistCharacterStopMoveToPoint? FbInstance;

	protected new IAssistCharacterStopMoveToPoint_SetValue? PocoInterface;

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

	private IAssistCharacterStopMoveToPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterStopMoveToPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterStopMoveToPoint_SetValue());
	}

	public static IAssistCharacterStopMoveToPoint Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterStopMoveToPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterStopMoveToPoint
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterStopMoveToPoint CreateFromSetValue(IAssistCharacterStopMoveToPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterStopMoveToPoint
		{
			PocoInterface = value
		};
	}

	public new IAssistCharacterStopMoveToPoint_SetValue ToSetValue()
	{
		return new IAssistCharacterStopMoveToPoint_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId
		};
	}
}
