using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientPreEnableSubLevels : ActionParams
{
	private IClientPreEnableSubLevels Instance;

	private List<string> _EnableLevelsCache;

	private bool _EnableLevelsInited;

	private List<string> _DisableLevelsCache;

	private bool _DisableLevelsInited;

	private IEnableSubLevelTransitionWithSceneCapture? _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual List<string> EnableLevels
	{
		get
		{
			if (_EnableLevelsInited)
			{
				return _EnableLevelsCache;
			}
			_EnableLevelsInited = true;
			int enableLevelsLength = Instance.EnableLevelsLength;
			_EnableLevelsCache = new List<string>(enableLevelsLength);
			for (int i = 0; i < enableLevelsLength; i++)
			{
				_EnableLevelsCache.Add(Instance.EnableLevels(i));
			}
			return _EnableLevelsCache;
		}
	}

	public virtual List<string> DisableLevels
	{
		get
		{
			if (_DisableLevelsInited)
			{
				return _DisableLevelsCache;
			}
			_DisableLevelsInited = true;
			int disableLevelsLength = Instance.DisableLevelsLength;
			_DisableLevelsCache = new List<string>(disableLevelsLength);
			for (int i = 0; i < disableLevelsLength; i++)
			{
				_DisableLevelsCache.Add(Instance.DisableLevels(i));
			}
			return _DisableLevelsCache;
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
			_TransitionOptionCache = IEnableSubLevelTransitionWithSceneCapture.Create(Instance.TransitionOption);
			return _TransitionOptionCache;
		}
	}

	public virtual bool? IsWaitForEnableComplete
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsWaitForEnableComplete;
		}
	}

	public static ClientPreEnableSubLevels Create(IClientPreEnableSubLevels? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientPreEnableSubLevels
		{
			Instance = instance.Value
		};
	}
}
