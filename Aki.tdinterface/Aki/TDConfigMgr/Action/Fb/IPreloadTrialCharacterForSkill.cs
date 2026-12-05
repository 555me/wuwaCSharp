using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadTrialCharacterForSkill : IPreloadCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadTrialCharacterForSkill Instance;

	private List<ICharacterGroupNew> _CharacterGroupNewCache;

	private bool _CharacterGroupNewInited;

	public override EPreloadObjectType Type => (EPreloadObjectType)Instance.Type;

	public virtual List<ICharacterGroupNew> CharacterGroupNew
	{
		get
		{
			if (_CharacterGroupNewInited)
			{
				return _CharacterGroupNewCache;
			}
			_CharacterGroupNewInited = true;
			int characterGroupNewLength = Instance.CharacterGroupNewLength;
			_CharacterGroupNewCache = new List<ICharacterGroupNew>(characterGroupNewLength);
			for (int i = 0; i < characterGroupNewLength; i++)
			{
				_CharacterGroupNewCache.Add(ICharacterGroupNew.Create(Instance.CharacterGroupNew(i)));
			}
			return _CharacterGroupNewCache;
		}
	}

	public static IPreloadTrialCharacterForSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadTrialCharacterForSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadTrialCharacterForSkill
		{
			Instance = instance.Value
		};
	}
}
