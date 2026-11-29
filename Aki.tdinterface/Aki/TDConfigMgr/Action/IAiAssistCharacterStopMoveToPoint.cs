using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAiAssistCharacterStopMoveToPoint : IExecBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAiAssistCharacterStopMoveToPoint? FbInstance;

	protected new IAiAssistCharacterStopMoveToPoint_SetValue? PocoInterface;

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

	private IAiAssistCharacterStopMoveToPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAiAssistCharacterStopMoveToPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAiAssistCharacterStopMoveToPoint_SetValue());
	}

	public static IAiAssistCharacterStopMoveToPoint Create(Aki.TDConfigMgr.Action.Fb.IAiAssistCharacterStopMoveToPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAiAssistCharacterStopMoveToPoint
		{
			FbInstance = instance
		};
	}

	public static IAiAssistCharacterStopMoveToPoint CreateFromSetValue(IAiAssistCharacterStopMoveToPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAiAssistCharacterStopMoveToPoint
		{
			PocoInterface = value
		};
	}

	public new IAiAssistCharacterStopMoveToPoint_SetValue ToSetValue()
	{
		return new IAiAssistCharacterStopMoveToPoint_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId
		};
	}
}
