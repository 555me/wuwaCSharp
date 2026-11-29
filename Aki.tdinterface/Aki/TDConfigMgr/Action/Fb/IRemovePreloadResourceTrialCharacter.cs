using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemovePreloadResourceTrialCharacter : IRemovePreloadResourceCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadResourceTrialCharacter Instance;

	private List<int> _CharacterGroupCache;

	private bool _CharacterGroupInited;

	public override ERemovePreloadResourceObjectType Type => (ERemovePreloadResourceObjectType)Instance.Type;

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

	public static IRemovePreloadResourceTrialCharacter Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadResourceTrialCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemovePreloadResourceTrialCharacter
		{
			Instance = instance.Value
		};
	}
}
