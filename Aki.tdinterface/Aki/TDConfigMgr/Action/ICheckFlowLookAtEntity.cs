using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICheckFlowLookAtEntity : ICheckFlowLookAtTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtEntity? FbInstance;

	protected new ICheckFlowLookAtEntity_SetValue? PocoInterface;

	public override ECheckFlowLookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECheckFlowLookAtTargetType.Entity;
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

	private ICheckFlowLookAtEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckFlowLookAtEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckFlowLookAtEntity_SetValue());
	}

	public static ICheckFlowLookAtEntity Create(Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckFlowLookAtEntity
		{
			FbInstance = instance
		};
	}

	public static ICheckFlowLookAtEntity CreateFromSetValue(ICheckFlowLookAtEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckFlowLookAtEntity
		{
			PocoInterface = value
		};
	}

	public new ICheckFlowLookAtEntity_SetValue ToSetValue()
	{
		return new ICheckFlowLookAtEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
