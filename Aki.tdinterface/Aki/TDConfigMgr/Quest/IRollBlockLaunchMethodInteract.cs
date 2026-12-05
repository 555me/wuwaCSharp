using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRollBlockLaunchMethodInteract : IRollBlockStartupMethodBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRollBlockLaunchMethodInteract? FbInstance;

	protected new IRollBlockLaunchMethodInteract_SetValue? PocoInterface;

	public override ERollBlockLaunchMethod Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERollBlockLaunchMethod.Interact;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetId;
		}
		set
		{
			GetOrCreatePoco().TargetId = value;
		}
	}

	private IRollBlockLaunchMethodInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRollBlockLaunchMethodInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRollBlockLaunchMethodInteract_SetValue());
	}

	public static IRollBlockLaunchMethodInteract Create(Aki.TDConfigMgr.Quest.Fb.IRollBlockLaunchMethodInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRollBlockLaunchMethodInteract
		{
			FbInstance = instance
		};
	}

	public static IRollBlockLaunchMethodInteract CreateFromSetValue(IRollBlockLaunchMethodInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRollBlockLaunchMethodInteract
		{
			PocoInterface = value
		};
	}

	public new IRollBlockLaunchMethodInteract_SetValue ToSetValue()
	{
		return new IRollBlockLaunchMethodInteract_SetValue
		{
			Type = Type,
			TargetId = TargetId
		};
	}
}
