using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMoneHackingDoorInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMoneHackingDoorInteract? FbInstance;

	protected new IMoneHackingDoorInteract_SetValue? PocoInterface;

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

	private IMoneHackingDoorInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMoneHackingDoorInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMoneHackingDoorInteract_SetValue());
	}

	public static IMoneHackingDoorInteract Create(Aki.TDConfigMgr.Action.Fb.IMoneHackingDoorInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMoneHackingDoorInteract
		{
			FbInstance = instance
		};
	}

	public static IMoneHackingDoorInteract CreateFromSetValue(IMoneHackingDoorInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMoneHackingDoorInteract
		{
			PocoInterface = value
		};
	}

	public new IMoneHackingDoorInteract_SetValue ToSetValue()
	{
		return new IMoneHackingDoorInteract_SetValue
		{
			Type = Type
		};
	}
}
