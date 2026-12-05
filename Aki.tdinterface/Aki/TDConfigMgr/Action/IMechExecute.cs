using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechExecute : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechExecute? FbInstance;

	protected new IMechExecute_SetValue? PocoInterface;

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

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private IMechExecute_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechExecute 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechExecute_SetValue());
	}

	public static IMechExecute Create(Aki.TDConfigMgr.Action.Fb.IMechExecute? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechExecute
		{
			FbInstance = instance
		};
	}

	public static IMechExecute CreateFromSetValue(IMechExecute_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechExecute
		{
			PocoInterface = value
		};
	}

	public new IMechExecute_SetValue ToSetValue()
	{
		return new IMechExecute_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
