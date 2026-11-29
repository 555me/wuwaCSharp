using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterEnterMoveToPoint : IAssistCharacterMoveToPointOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IAssistCharacterEnterMoveToPoint? FbInstance;

	protected new IAssistCharacterEnterMoveToPoint_SetValue? PocoInterface;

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

	private IAssistCharacterEnterMoveToPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterEnterMoveToPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterEnterMoveToPoint_SetValue());
	}

	public static IAssistCharacterEnterMoveToPoint Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterEnterMoveToPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterEnterMoveToPoint
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterEnterMoveToPoint CreateFromSetValue(IAssistCharacterEnterMoveToPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterEnterMoveToPoint
		{
			PocoInterface = value
		};
	}

	public new IAssistCharacterEnterMoveToPoint_SetValue ToSetValue()
	{
		return new IAssistCharacterEnterMoveToPoint_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId,
			MoveType = MoveType,
			Timeout = Timeout
		};
	}
}
