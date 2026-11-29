using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveTrialCharacter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveTrialCharacter? FbInstance;

	protected RemoveTrialCharacter_SetValue? PocoInterface;

	public virtual int CharacterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CharacterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CharacterId;
		}
		set
		{
			GetOrCreatePoco().CharacterId = value;
		}
	}

	public virtual List<int> CharacterGroup
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CharacterGroup;
			}
			return PocoInterface?.CharacterGroup;
		}
		set
		{
			GetOrCreatePoco().CharacterGroup = value;
		}
	}

	public virtual bool? IsRemoveTips
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRemoveTips;
			}
			return PocoInterface?.IsRemoveTips;
		}
		set
		{
			GetOrCreatePoco().IsRemoveTips = value;
		}
	}

	public virtual bool? EnableSeamlessTeamSwitch
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableSeamlessTeamSwitch;
			}
			return PocoInterface?.EnableSeamlessTeamSwitch;
		}
		set
		{
			GetOrCreatePoco().EnableSeamlessTeamSwitch = value;
		}
	}

	public virtual bool? OnlyLowMemoryDeviceExecute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlyLowMemoryDeviceExecute;
			}
			return PocoInterface?.OnlyLowMemoryDeviceExecute;
		}
		set
		{
			GetOrCreatePoco().OnlyLowMemoryDeviceExecute = value;
		}
	}

	private RemoveTrialCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveTrialCharacter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveTrialCharacter_SetValue());
	}

	public static RemoveTrialCharacter Create(Aki.TDConfigMgr.Action.Fb.RemoveTrialCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveTrialCharacter
		{
			FbInstance = instance
		};
	}

	public static RemoveTrialCharacter CreateFromSetValue(RemoveTrialCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveTrialCharacter
		{
			PocoInterface = value
		};
	}

	public RemoveTrialCharacter_SetValue ToSetValue()
	{
		return new RemoveTrialCharacter_SetValue
		{
			CharacterId = CharacterId,
			CharacterGroup = CharacterGroup,
			IsRemoveTips = IsRemoveTips,
			EnableSeamlessTeamSwitch = EnableSeamlessTeamSwitch,
			OnlyLowMemoryDeviceExecute = OnlyLowMemoryDeviceExecute
		};
	}
}
