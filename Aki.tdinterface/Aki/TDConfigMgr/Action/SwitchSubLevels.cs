using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SwitchSubLevels : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SwitchSubLevels? FbInstance;

	protected SwitchSubLevels_SetValue? PocoInterface;

	public virtual ESwitchSubLevelsType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESwitchSubLevelsType.Directly;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private SwitchSubLevels_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SwitchSubLevels 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SwitchSubLevels_SetValue());
	}

	public static SwitchSubLevels Create(Aki.TDConfigMgr.Action.Fb.SwitchSubLevels? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SwitchSubLevels
		{
			FbInstance = instance
		};
	}

	public static SwitchSubLevels CreateFromSetValue(SwitchSubLevels_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SwitchSubLevels
		{
			PocoInterface = value
		};
	}

	public SwitchSubLevels_SetValue ToSetValue()
	{
		return new SwitchSubLevels_SetValue
		{
			Type = Type
		};
	}
}
