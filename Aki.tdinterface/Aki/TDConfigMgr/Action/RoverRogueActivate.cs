using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RoverRogueActivate : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RoverRogueActivate? FbInstance;

	protected RoverRogueActivate_SetValue? PocoInterface;

	public virtual ERoverRogueActivateType InteractType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractType;
			}
			if (PocoInterface == null)
			{
				return ERoverRogueActivateType.Shop;
			}
			return PocoInterface.InteractType;
		}
		set
		{
			GetOrCreatePoco().InteractType = value;
		}
	}

	private RoverRogueActivate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RoverRogueActivate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RoverRogueActivate_SetValue());
	}

	public static RoverRogueActivate Create(Aki.TDConfigMgr.Action.Fb.RoverRogueActivate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RoverRogueActivate
		{
			FbInstance = instance
		};
	}

	public static RoverRogueActivate CreateFromSetValue(RoverRogueActivate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RoverRogueActivate
		{
			PocoInterface = value
		};
	}

	public RoverRogueActivate_SetValue ToSetValue()
	{
		return new RoverRogueActivate_SetValue
		{
			InteractType = InteractType
		};
	}
}
