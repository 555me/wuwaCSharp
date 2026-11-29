using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchSubLevelsDirectly : SwitchSubLevels
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchSubLevelsDirectly? FbInstance;

	protected new ISwitchSubLevelsDirectly_SetValue? PocoInterface;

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

	public virtual List<string> LoadLevels
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoadLevels;
			}
			return PocoInterface?.LoadLevels;
		}
		set
		{
			GetOrCreatePoco().LoadLevels = value;
		}
	}

	public virtual List<string> UnloadLevels
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UnloadLevels;
			}
			return PocoInterface?.UnloadLevels;
		}
		set
		{
			GetOrCreatePoco().UnloadLevels = value;
		}
	}

	public virtual int? TeleportEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleportEntityId;
			}
			return PocoInterface?.TeleportEntityId;
		}
		set
		{
			GetOrCreatePoco().TeleportEntityId = value;
		}
	}

	public virtual bool? IsWaitForSwitchComplete
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsWaitForSwitchComplete;
			}
			return PocoInterface?.IsWaitForSwitchComplete;
		}
		set
		{
			GetOrCreatePoco().IsWaitForSwitchComplete = value;
		}
	}

	private ISwitchSubLevelsDirectly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchSubLevelsDirectly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchSubLevelsDirectly_SetValue());
	}

	public static ISwitchSubLevelsDirectly Create(Aki.TDConfigMgr.Action.Fb.ISwitchSubLevelsDirectly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchSubLevelsDirectly
		{
			FbInstance = instance
		};
	}

	public static ISwitchSubLevelsDirectly CreateFromSetValue(ISwitchSubLevelsDirectly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchSubLevelsDirectly
		{
			PocoInterface = value
		};
	}

	public new ISwitchSubLevelsDirectly_SetValue ToSetValue()
	{
		return new ISwitchSubLevelsDirectly_SetValue
		{
			Type = Type,
			LoadLevels = LoadLevels,
			UnloadLevels = UnloadLevels,
			TeleportEntityId = TeleportEntityId,
			IsWaitForSwitchComplete = IsWaitForSwitchComplete
		};
	}
}
