using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterMoveType
{
	protected Aki.TDConfigMgr.Action.Fb.IAssistCharacterMoveType? FbInstance;

	protected IAssistCharacterMoveType_SetValue? PocoInterface;

	public virtual EAssistCharacterMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAssistCharacterMoveType.Navigation;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAssistCharacterMoveType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterMoveType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterMoveType_SetValue());
	}

	public static IAssistCharacterMoveType Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterMoveType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterMoveType
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterMoveType CreateFromSetValue(IAssistCharacterMoveType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterMoveType
		{
			PocoInterface = value
		};
	}

	public IAssistCharacterMoveType_SetValue ToSetValue()
	{
		return new IAssistCharacterMoveType_SetValue
		{
			Type = Type
		};
	}
}
