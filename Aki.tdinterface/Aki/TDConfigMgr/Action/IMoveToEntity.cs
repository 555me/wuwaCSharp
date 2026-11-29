using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMoveToEntity : IMoveSceneItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMoveToEntity? FbInstance;

	protected new IMoveToEntity_SetValue? PocoInterface;

	public override EMoveSceneItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveSceneItemType.MoveToPoint;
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

	public virtual ISceneItemMoveMotionType? MoveMotion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveMotion;
			}
			return PocoInterface?.MoveMotion;
		}
		set
		{
			GetOrCreatePoco().MoveMotion = value;
		}
	}

	private IMoveToEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMoveToEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMoveToEntity_SetValue());
	}

	public static IMoveToEntity Create(Aki.TDConfigMgr.Action.Fb.IMoveToEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMoveToEntity
		{
			FbInstance = instance
		};
	}

	public static IMoveToEntity CreateFromSetValue(IMoveToEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMoveToEntity
		{
			PocoInterface = value
		};
	}

	public new IMoveToEntity_SetValue ToSetValue()
	{
		return new IMoveToEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			MoveMotion = MoveMotion
		};
	}
}
