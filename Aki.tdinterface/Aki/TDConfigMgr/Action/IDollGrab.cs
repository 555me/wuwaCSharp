using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDollGrab : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IDollGrab? FbInstance;

	protected new IDollGrab_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetDollGrabMachineId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetDollGrabMachineId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetDollGrabMachineId;
		}
		set
		{
			GetOrCreatePoco().TargetDollGrabMachineId = value;
		}
	}

	private IDollGrab_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrab 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrab_SetValue());
	}

	public static IDollGrab Create(Aki.TDConfigMgr.Action.Fb.IDollGrab? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrab
		{
			FbInstance = instance
		};
	}

	public static IDollGrab CreateFromSetValue(IDollGrab_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrab
		{
			PocoInterface = value
		};
	}

	public new IDollGrab_SetValue ToSetValue()
	{
		return new IDollGrab_SetValue
		{
			Type = Type,
			TargetDollGrabMachineId = TargetDollGrabMachineId
		};
	}
}
