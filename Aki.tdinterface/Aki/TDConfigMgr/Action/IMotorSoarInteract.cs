using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorSoarInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorSoarInteract? FbInstance;

	protected new IMotorSoarInteract_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMotorSoarInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorSoarInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorSoarInteract_SetValue());
	}

	public static IMotorSoarInteract Create(Aki.TDConfigMgr.Action.Fb.IMotorSoarInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorSoarInteract
		{
			FbInstance = instance
		};
	}

	public static IMotorSoarInteract CreateFromSetValue(IMotorSoarInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorSoarInteract
		{
			PocoInterface = value
		};
	}

	public new IMotorSoarInteract_SetValue ToSetValue()
	{
		return new IMotorSoarInteract_SetValue
		{
			Type = Type
		};
	}
}
