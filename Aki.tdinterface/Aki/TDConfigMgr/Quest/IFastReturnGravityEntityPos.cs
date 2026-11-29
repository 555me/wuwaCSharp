using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFastReturnGravityEntityPos : IFastReturnPosBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IFastReturnGravityEntityPos? FbInstance;

	protected new IFastReturnGravityEntityPos_SetValue? PocoInterface;

	public override EFastReturnPosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFastReturnPosType.EntityPos;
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

	public virtual ITeleportTransitionType? TransitionOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionOption;
			}
			return PocoInterface?.TransitionOption;
		}
		set
		{
			GetOrCreatePoco().TransitionOption = value;
		}
	}

	private IFastReturnGravityEntityPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFastReturnGravityEntityPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFastReturnGravityEntityPos_SetValue());
	}

	public static IFastReturnGravityEntityPos Create(Aki.TDConfigMgr.Quest.Fb.IFastReturnGravityEntityPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFastReturnGravityEntityPos
		{
			FbInstance = instance
		};
	}

	public static IFastReturnGravityEntityPos CreateFromSetValue(IFastReturnGravityEntityPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFastReturnGravityEntityPos
		{
			PocoInterface = value
		};
	}

	public new IFastReturnGravityEntityPos_SetValue ToSetValue()
	{
		return new IFastReturnGravityEntityPos_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			TransitionOption = TransitionOption
		};
	}
}
