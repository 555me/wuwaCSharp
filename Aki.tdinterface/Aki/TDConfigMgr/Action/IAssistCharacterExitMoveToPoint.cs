using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterExitMoveToPoint : IAssistCharacterMoveToPointOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IAssistCharacterExitMoveToPoint? FbInstance;

	protected new IAssistCharacterExitMoveToPoint_SetValue? PocoInterface;

	public override EAssistCharacterMoveToPointOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAssistCharacterMoveToPointOption.EnterMove;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int AssistCharacterId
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

	private IAssistCharacterExitMoveToPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterExitMoveToPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterExitMoveToPoint_SetValue());
	}

	public static IAssistCharacterExitMoveToPoint Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterExitMoveToPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterExitMoveToPoint
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterExitMoveToPoint CreateFromSetValue(IAssistCharacterExitMoveToPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterExitMoveToPoint
		{
			PocoInterface = value
		};
	}

	public new IAssistCharacterExitMoveToPoint_SetValue ToSetValue()
	{
		return new IAssistCharacterExitMoveToPoint_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId
		};
	}
}
