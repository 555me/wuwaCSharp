using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RemoveTrialCharacter : ActionParams
{
	private IRemoveTrialCharacter Instance;

	private List<int> _CharacterGroupCache;

	private bool _CharacterGroupInited;

	public virtual int CharacterId => Instance.CharacterId;

	public virtual List<int> CharacterGroup
	{
		get
		{
			if (_CharacterGroupInited)
			{
				return _CharacterGroupCache;
			}
			_CharacterGroupInited = true;
			int characterGroupLength = Instance.CharacterGroupLength;
			_CharacterGroupCache = new List<int>(characterGroupLength);
			for (int i = 0; i < characterGroupLength; i++)
			{
				_CharacterGroupCache.Add(Instance.CharacterGroup(i));
			}
			return _CharacterGroupCache;
		}
	}

	public virtual bool? IsRemoveTips
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsRemoveTips;
		}
	}

	public virtual bool? EnableSeamlessTeamSwitch
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EnableSeamlessTeamSwitch;
		}
	}

	public virtual bool? OnlyLowMemoryDeviceExecute
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.OnlyLowMemoryDeviceExecute;
		}
	}

	public static RemoveTrialCharacter Create(IRemoveTrialCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RemoveTrialCharacter
		{
			Instance = instance.Value
		};
	}
}
