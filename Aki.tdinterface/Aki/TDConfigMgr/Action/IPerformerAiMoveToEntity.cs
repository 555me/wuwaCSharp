using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPerformerAiMoveToEntity : IPerformerAiMoveConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IPerformerAiMoveToEntity? FbInstance;

	protected new IPerformerAiMoveToEntity_SetValue? PocoInterface;

	public override EPerformerAiMoveToType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPerformerAiMoveToType.Position;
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

	private IPerformerAiMoveToEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerformerAiMoveToEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerformerAiMoveToEntity_SetValue());
	}

	public static IPerformerAiMoveToEntity Create(Aki.TDConfigMgr.Action.Fb.IPerformerAiMoveToEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerformerAiMoveToEntity
		{
			FbInstance = instance
		};
	}

	public static IPerformerAiMoveToEntity CreateFromSetValue(IPerformerAiMoveToEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerformerAiMoveToEntity
		{
			PocoInterface = value
		};
	}

	public new IPerformerAiMoveToEntity_SetValue ToSetValue()
	{
		return new IPerformerAiMoveToEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
