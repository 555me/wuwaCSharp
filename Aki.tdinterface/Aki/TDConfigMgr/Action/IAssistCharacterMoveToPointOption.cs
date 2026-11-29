using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterMoveToPointOption
{
	protected Aki.TDConfigMgr.Action.Fb.IAssistCharacterMoveToPointOption? FbInstance;

	protected IAssistCharacterMoveToPointOption_SetValue? PocoInterface;

	public virtual EAssistCharacterMoveToPointOption Type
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

	private IAssistCharacterMoveToPointOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterMoveToPointOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterMoveToPointOption_SetValue());
	}

	public static IAssistCharacterMoveToPointOption Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterMoveToPointOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterMoveToPointOption
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterMoveToPointOption CreateFromSetValue(IAssistCharacterMoveToPointOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterMoveToPointOption
		{
			PocoInterface = value
		};
	}

	public IAssistCharacterMoveToPointOption_SetValue ToSetValue()
	{
		return new IAssistCharacterMoveToPointOption_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId
		};
	}
}
