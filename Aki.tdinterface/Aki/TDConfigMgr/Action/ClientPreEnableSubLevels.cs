using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClientPreEnableSubLevels : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClientPreEnableSubLevels? FbInstance;

	protected ClientPreEnableSubLevels_SetValue? PocoInterface;

	private IEnableSubLevelTransitionWithSceneCapture _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual List<string> EnableLevels
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableLevels;
			}
			return PocoInterface?.EnableLevels;
		}
		set
		{
			GetOrCreatePoco().EnableLevels = value;
		}
	}

	public virtual List<string> DisableLevels
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableLevels;
			}
			return PocoInterface?.DisableLevels;
		}
		set
		{
			GetOrCreatePoco().DisableLevels = value;
		}
	}

	public virtual IEnableSubLevelTransitionWithSceneCapture? TransitionOption
	{
		get
		{
			if (_TransitionOptionInited)
			{
				return _TransitionOptionCache;
			}
			_TransitionOptionInited = true;
			if (FbInstance != null)
			{
				_TransitionOptionCache = IEnableSubLevelTransitionWithSceneCapture.Create(FbInstance.TransitionOption);
			}
			else
			{
				_TransitionOptionCache = PocoInterface?.TransitionOption;
			}
			return _TransitionOptionCache;
		}
		set
		{
			GetOrCreatePoco().TransitionOption = value;
			_TransitionOptionInited = false;
		}
	}

	public virtual bool? IsWaitForEnableComplete
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsWaitForEnableComplete;
			}
			return PocoInterface?.IsWaitForEnableComplete;
		}
		set
		{
			GetOrCreatePoco().IsWaitForEnableComplete = value;
		}
	}

	private ClientPreEnableSubLevels_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientPreEnableSubLevels 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientPreEnableSubLevels_SetValue());
	}

	public static ClientPreEnableSubLevels Create(Aki.TDConfigMgr.Action.Fb.ClientPreEnableSubLevels? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientPreEnableSubLevels
		{
			FbInstance = instance
		};
	}

	public static ClientPreEnableSubLevels CreateFromSetValue(ClientPreEnableSubLevels_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientPreEnableSubLevels
		{
			PocoInterface = value
		};
	}

	public ClientPreEnableSubLevels_SetValue ToSetValue()
	{
		return new ClientPreEnableSubLevels_SetValue
		{
			EnableLevels = EnableLevels,
			DisableLevels = DisableLevels,
			TransitionOption = TransitionOption,
			IsWaitForEnableComplete = IsWaitForEnableComplete
		};
	}
}
