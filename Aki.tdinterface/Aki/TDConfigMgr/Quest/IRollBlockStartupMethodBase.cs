using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRollBlockStartupMethodBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IRollBlockStartupMethodBase? FbInstance;

	protected IRollBlockStartupMethodBase_SetValue? PocoInterface;

	public virtual ERollBlockLaunchMethod Type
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

	private IRollBlockStartupMethodBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRollBlockStartupMethodBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRollBlockStartupMethodBase_SetValue());
	}

	public static IRollBlockStartupMethodBase Create(Aki.TDConfigMgr.Quest.Fb.IRollBlockStartupMethodBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRollBlockStartupMethodBase
		{
			FbInstance = instance
		};
	}

	public static IRollBlockStartupMethodBase CreateFromSetValue(IRollBlockStartupMethodBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRollBlockStartupMethodBase
		{
			PocoInterface = value
		};
	}

	public IRollBlockStartupMethodBase_SetValue ToSetValue()
	{
		return new IRollBlockStartupMethodBase_SetValue
		{
			Type = Type
		};
	}
}
