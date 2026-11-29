using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchSubLevelsDirectly : SwitchSubLevels
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchSubLevelsDirectly Instance;

	private List<string> _LoadLevelsCache;

	private bool _LoadLevelsInited;

	private List<string> _UnloadLevelsCache;

	private bool _UnloadLevelsInited;

	public override ESwitchSubLevelsType Type => (ESwitchSubLevelsType)Instance.Type;

	public virtual List<string> LoadLevels
	{
		get
		{
			if (_LoadLevelsInited)
			{
				return _LoadLevelsCache;
			}
			_LoadLevelsInited = true;
			int loadLevelsLength = Instance.LoadLevelsLength;
			_LoadLevelsCache = new List<string>(loadLevelsLength);
			for (int i = 0; i < loadLevelsLength; i++)
			{
				_LoadLevelsCache.Add(Instance.LoadLevels(i));
			}
			return _LoadLevelsCache;
		}
	}

	public virtual List<string> UnloadLevels
	{
		get
		{
			if (_UnloadLevelsInited)
			{
				return _UnloadLevelsCache;
			}
			_UnloadLevelsInited = true;
			int unloadLevelsLength = Instance.UnloadLevelsLength;
			_UnloadLevelsCache = new List<string>(unloadLevelsLength);
			for (int i = 0; i < unloadLevelsLength; i++)
			{
				_UnloadLevelsCache.Add(Instance.UnloadLevels(i));
			}
			return _UnloadLevelsCache;
		}
	}

	public virtual int? TeleportEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TeleportEntityId;
		}
	}

	public virtual bool? IsWaitForSwitchComplete
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsWaitForSwitchComplete;
		}
	}

	public static ISwitchSubLevelsDirectly Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchSubLevelsDirectly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchSubLevelsDirectly
		{
			Instance = instance.Value
		};
	}
}
