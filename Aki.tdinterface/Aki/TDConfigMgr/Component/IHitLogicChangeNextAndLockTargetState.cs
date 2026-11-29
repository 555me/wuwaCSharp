using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicChangeNextAndLockTargetState : IHitLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitLogicChangeNextAndLockTargetState? FbInstance;

	protected new IHitLogicChangeNextAndLockTargetState_SetValue? PocoInterface;

	public override EHitLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHitLogicType.ChangeNextState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string TargetState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TargetState;
		}
		set
		{
			GetOrCreatePoco().TargetState = value;
		}
	}

	private IHitLogicChangeNextAndLockTargetState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicChangeNextAndLockTargetState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicChangeNextAndLockTargetState_SetValue());
	}

	public static IHitLogicChangeNextAndLockTargetState Create(Aki.TDConfigMgr.Component.Fb.IHitLogicChangeNextAndLockTargetState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicChangeNextAndLockTargetState
		{
			FbInstance = instance
		};
	}

	public static IHitLogicChangeNextAndLockTargetState CreateFromSetValue(IHitLogicChangeNextAndLockTargetState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicChangeNextAndLockTargetState
		{
			PocoInterface = value
		};
	}

	public new IHitLogicChangeNextAndLockTargetState_SetValue ToSetValue()
	{
		return new IHitLogicChangeNextAndLockTargetState_SetValue
		{
			Type = Type,
			TargetState = TargetState
		};
	}
}
