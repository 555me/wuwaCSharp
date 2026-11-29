using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicChangeLockState : IHitLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitLogicChangeLockState? FbInstance;

	protected new IHitLogicChangeLockState_SetValue? PocoInterface;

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

	private IHitLogicChangeLockState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicChangeLockState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicChangeLockState_SetValue());
	}

	public static IHitLogicChangeLockState Create(Aki.TDConfigMgr.Component.Fb.IHitLogicChangeLockState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicChangeLockState
		{
			FbInstance = instance
		};
	}

	public static IHitLogicChangeLockState CreateFromSetValue(IHitLogicChangeLockState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicChangeLockState
		{
			PocoInterface = value
		};
	}

	public new IHitLogicChangeLockState_SetValue ToSetValue()
	{
		return new IHitLogicChangeLockState_SetValue
		{
			Type = Type
		};
	}
}
