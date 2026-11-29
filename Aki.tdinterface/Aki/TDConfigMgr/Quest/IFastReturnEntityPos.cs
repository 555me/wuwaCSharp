using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFastReturnEntityPos : IFastReturnPosBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IFastReturnEntityPos? FbInstance;

	protected new IFastReturnEntityPos_SetValue? PocoInterface;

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

	private IFastReturnEntityPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFastReturnEntityPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFastReturnEntityPos_SetValue());
	}

	public static IFastReturnEntityPos Create(Aki.TDConfigMgr.Quest.Fb.IFastReturnEntityPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFastReturnEntityPos
		{
			FbInstance = instance
		};
	}

	public static IFastReturnEntityPos CreateFromSetValue(IFastReturnEntityPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFastReturnEntityPos
		{
			PocoInterface = value
		};
	}

	public new IFastReturnEntityPos_SetValue ToSetValue()
	{
		return new IFastReturnEntityPos_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			TransitionOption = TransitionOption
		};
	}
}
