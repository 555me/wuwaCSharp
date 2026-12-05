using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchPermission : SwitchSubLevels
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchPermission? FbInstance;

	protected new ISwitchPermission_SetValue? PocoInterface;

	public override ESwitchSubLevelsType Type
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

	public virtual bool IsAllowClientSwitch
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAllowClientSwitch;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsAllowClientSwitch;
		}
		set
		{
			GetOrCreatePoco().IsAllowClientSwitch = value;
		}
	}

	public virtual List<string> Levels
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Levels;
			}
			return PocoInterface?.Levels;
		}
		set
		{
			GetOrCreatePoco().Levels = value;
		}
	}

	private ISwitchPermission_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchPermission 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchPermission_SetValue());
	}

	public static ISwitchPermission Create(Aki.TDConfigMgr.Action.Fb.ISwitchPermission? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchPermission
		{
			FbInstance = instance
		};
	}

	public static ISwitchPermission CreateFromSetValue(ISwitchPermission_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchPermission
		{
			PocoInterface = value
		};
	}

	public new ISwitchPermission_SetValue ToSetValue()
	{
		return new ISwitchPermission_SetValue
		{
			Type = Type,
			IsAllowClientSwitch = IsAllowClientSwitch,
			Levels = Levels
		};
	}
}
