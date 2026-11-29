using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientGroupAiCommunicate : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientGroupAiCommunicate? FbInstance;

	protected new IClientGroupAiCommunicate_SetValue? PocoInterface;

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

	public virtual int GroupEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GroupEntityId;
		}
		set
		{
			GetOrCreatePoco().GroupEntityId = value;
		}
	}

	public virtual IGroupAiCommunicateMode Option
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Option;
			}
			return PocoInterface?.Option;
		}
		set
		{
			GetOrCreatePoco().Option = value;
		}
	}

	private IClientGroupAiCommunicate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientGroupAiCommunicate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientGroupAiCommunicate_SetValue());
	}

	public static IClientGroupAiCommunicate Create(Aki.TDConfigMgr.Action.Fb.IClientGroupAiCommunicate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientGroupAiCommunicate
		{
			FbInstance = instance
		};
	}

	public static IClientGroupAiCommunicate CreateFromSetValue(IClientGroupAiCommunicate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientGroupAiCommunicate
		{
			PocoInterface = value
		};
	}

	public new IClientGroupAiCommunicate_SetValue ToSetValue()
	{
		return new IClientGroupAiCommunicate_SetValue
		{
			Type = Type,
			GroupEntityId = GroupEntityId,
			Option = Option
		};
	}
}
